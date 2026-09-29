USE [GPB_PathoSoft];
GO
IF OBJECT_ID(N'dbo.GPB_RESULT_OVERRIDE_AUDIT', N'U') IS NULL
CREATE TABLE dbo.GPB_RESULT_OVERRIDE_AUDIT
(
    AuditID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    SoTieuBan varchar(20) NOT NULL,
    LoaiKetQua varchar(10) NOT NULL,
    PreviousDoctor varchar(100) NOT NULL,
    NewDoctor varchar(100) NOT NULL,
    PerformedBy nvarchar(100) NOT NULL,
    PerformedAt datetime2(3) NOT NULL DEFAULT SYSDATETIME(),
    Reason nvarchar(1000) NOT NULL,
    WasSigned bit NOT NULL,
    PreviousSignatureLogID bigint NULL,
    BeforeMaster nvarchar(max) NOT NULL,
    BeforePAPDetail nvarchar(max) NULL,
    AfterTakeover nvarchar(max) NOT NULL,
    RolledBackAt datetime2(3) NULL,
    RolledBackBy nvarchar(100) NULL,
    RollbackReason nvarchar(1000) NULL,
    CONSTRAINT CK_GPB_RESULT_OVERRIDE_AUDIT_Json CHECK
        (ISJSON(BeforeMaster)=1 AND ISJSON(AfterTakeover)=1 AND
         (BeforePAPDetail IS NULL OR ISJSON(BeforePAPDetail)=1))
);
GO
IF COL_LENGTH(N'dbo.GPB_RESULT_OVERRIDE_AUDIT',N'RollbackReason') IS NULL
    ALTER TABLE dbo.GPB_RESULT_OVERRIDE_AUDIT ADD RollbackReason nvarchar(1000) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id=OBJECT_ID(N'dbo.GPB_RESULT_OVERRIDE_AUDIT')
                 AND name=N'IX_GPB_ResultOverride_Specimen')
    CREATE INDEX IX_GPB_ResultOverride_Specimen
      ON dbo.GPB_RESULT_OVERRIDE_AUDIT(SoTieuBan,LoaiKetQua,AuditID DESC);
GO
IF OBJECT_ID(N'dbo.GPB_RESULT_OVERRIDE_CHANGE', N'U') IS NULL
CREATE TABLE dbo.GPB_RESULT_OVERRIDE_CHANGE
(
    ChangeID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    AuditID bigint NOT NULL REFERENCES dbo.GPB_RESULT_OVERRIDE_AUDIT(AuditID),
    TableName sysname NOT NULL,
    SoTieuBan varchar(20) NOT NULL,
    ChangedAt datetime2(3) NOT NULL DEFAULT SYSDATETIME(),
    LoginName nvarchar(100) NULL,
    SqlLogin sysname NOT NULL DEFAULT SUSER_SNAME(),
    Workstation nvarchar(128) NULL DEFAULT HOST_NAME(),
    BeforeJson nvarchar(max) NULL,
    AfterJson nvarchar(max) NULL
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id=OBJECT_ID(N'dbo.GPB_RESULT_OVERRIDE_CHANGE')
                 AND name=N'IX_GPB_ResultOverride_Change_Audit')
    CREATE INDEX IX_GPB_ResultOverride_Change_Audit
      ON dbo.GPB_RESULT_OVERRIDE_CHANGE(AuditID,ChangeID);
GO
CREATE OR ALTER PROCEDURE dbo.usp_GPB_ResultOverride_Takeover
    @SoTieuBan varchar(20), @LoaiKetQua varchar(10),
    @LoginName nvarchar(100), @Reason nvarchar(1000),
    @ExpectedDoctor varchar(100),
    @WasSigned bit = 0, @PreviousSignatureLogID bigint = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @LoaiKetQua = UPPER(LTRIM(RTRIM(@LoaiKetQua)));
    IF @LoaiKetQua NOT IN ('GPB','FNA','PAP') OR NULLIF(LTRIM(RTRIM(@Reason)),N'') IS NULL
        THROW 51100, N'Loại kết quả hoặc lý do ghi đè không hợp lệ.', 1;

    BEGIN TRAN;
    DECLARE @CurrentDoctor varchar(100), @NewDoctor varchar(100),
            @Signed bit, @IsChief bit, @HasOverride bit,
            @Before nvarchar(max), @Detail nvarchar(max), @After nvarchar(max);
    SELECT @NewDoctor=b.IDBS,
           @IsChief=CONVERT(bit,CASE WHEN p.MaPhanLoai='BACSI_TRUONGKHOA' THEN 1 ELSE 0 END),
           @HasOverride=CONVERT(bit,CASE WHEN u.ChoPhepGhiDe=1 AND b.ChoPhepGhiDe=1 THEN 1 ELSE 0 END)
    FROM dbo.GPB_PQ_User u
    JOIN dbo.GPB_DM_BACSI b ON b.IDBS=u.IDBS AND b.TinhTrang=0
    JOIN dbo.GPB_DM_PHANLOAINHANVIEN p
      ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien AND p.TinhTrang=0
    WHERE u.LoginName=@LoginName AND u.IsActive=1;
    IF @NewDoctor IS NULL OR (@IsChief=0 AND @HasOverride=0)
        THROW 51101, N'Tài khoản không có quyền ghi đè kết quả.', 1;
    IF @WasSigned=1 AND @IsChief=0
        THROW 51102, N'Chỉ bác sĩ trưởng khoa được tiếp quản kết quả từng ký số.', 1;
    IF @WasSigned=1 AND (@PreviousSignatureLogID IS NULL OR NOT EXISTS
       (SELECT 1 FROM dbo.GPB_CKS_SIGNATURE_LOG WHERE LogID=@PreviousSignatureLogID
          AND SoTieuBan=@SoTieuBan AND LoaiKetQua=@LoaiKetQua
          AND CancelStage=4 AND CancelledDate IS NOT NULL))
        THROW 51103, N'Chưa hoàn tất hủy ký số/HIS của bản phát hành trước.', 1;

    IF @LoaiKetQua='PAP'
    BEGIN
        SELECT @CurrentDoctor=BSTH, @Signed=CONVERT(bit,ISNULL(isKySo,0))
        FROM dbo.GPB_KQBENHPAP WITH (UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan;
        SET @Before=(SELECT * FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan
                     FOR JSON PATH,INCLUDE_NULL_VALUES);
        SET @Detail=(SELECT * FROM dbo.GPB_KQBENHPAP_dtl WHERE SoTieuBan=@SoTieuBan
                     FOR JSON PATH,INCLUDE_NULL_VALUES);
    END
    ELSE
    BEGIN
        SELECT TOP (1) @CurrentDoctor=IDBacSiTH, @Signed=CONVERT(bit,ISNULL(isKySo,0))
        FROM dbo.GPB_KETQUAGPB WITH (UPDLOCK,HOLDLOCK)
        WHERE SoTieuBan=@SoTieuBan AND
            ((@LoaiKetQua='FNA' AND Lan=3) OR (@LoaiKetQua='GPB' AND Lan IN (1,2)))
        ORDER BY Lan DESC;
        SET @Before=(SELECT * FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
          AND ((@LoaiKetQua='FNA' AND Lan=3) OR (@LoaiKetQua='GPB' AND Lan IN (1,2)))
          FOR JSON PATH,INCLUDE_NULL_VALUES);
    END;
    IF @CurrentDoctor IS NULL OR @Signed=1
        THROW 51104, N'Kết quả không tồn tại hoặc vẫn đang ký số.', 1;
    IF @LoaiKetQua<>'PAP' AND EXISTS
       (SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
         AND ISNULL(isKySo,0)=1 AND
         ((@LoaiKetQua='FNA' AND Lan=3) OR (@LoaiKetQua='GPB' AND Lan IN (1,2))))
        THROW 51104, N'Còn bản kết quả đang ký số.', 1;
    IF @CurrentDoctor<>@ExpectedDoctor
        THROW 51107, N'Bác sĩ thực hiện đã thay đổi; hãy tải lại hồ sơ.', 1;
    IF @CurrentDoctor=@NewDoctor AND @WasSigned=0
        THROW 51105, N'Bác sĩ hiện tại đã sở hữu kết quả; không cần ghi đè.', 1;
    IF @LoaiKetQua='PAP'
    BEGIN
        UPDATE dbo.GPB_KQBENHPAP SET BSTH=@NewDoctor,
            UserNameUpdate=@LoginName,cDateUpdate=GETDATE(),HostUpdate=HOST_NAME()
        WHERE SoTieuBan=@SoTieuBan AND ISNULL(isKySo,0)=0;
        SET @After=(SELECT * FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan
                    FOR JSON PATH,INCLUDE_NULL_VALUES);
    END
    ELSE
    BEGIN
        UPDATE dbo.GPB_KETQUAGPB SET IDBacSiTH=@NewDoctor,
            UserUpdate=@LoginName,CDateUpdate=GETDATE(),HostUpdate=HOST_NAME()
        WHERE SoTieuBan=@SoTieuBan AND ISNULL(isKySo,0)=0 AND
          ((@LoaiKetQua='FNA' AND Lan=3) OR (@LoaiKetQua='GPB' AND Lan IN (1,2)));
        IF @@ROWCOUNT<>(SELECT COUNT(*) FROM OPENJSON(@Before))
            THROW 51106, N'Có bản kết quả thay đổi trong lúc tiếp quản.', 1;
        SET @After=(SELECT * FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
          AND ((@LoaiKetQua='FNA' AND Lan=3) OR (@LoaiKetQua='GPB' AND Lan IN (1,2)))
          FOR JSON PATH,INCLUDE_NULL_VALUES);
    END;
    IF @Before='[]' OR @After='[]'
        THROW 51106, N'Không thể ghi nhận kết quả sau tiếp quản.', 1;
    INSERT dbo.GPB_RESULT_OVERRIDE_AUDIT
       (SoTieuBan,LoaiKetQua,PreviousDoctor,NewDoctor,PerformedBy,Reason,
        WasSigned,PreviousSignatureLogID,BeforeMaster,BeforePAPDetail,AfterTakeover)
    VALUES (@SoTieuBan,@LoaiKetQua,@CurrentDoctor,@NewDoctor,@LoginName,@Reason,
        @WasSigned,@PreviousSignatureLogID,@Before,@Detail,@After);
    DECLARE @AuditID bigint=SCOPE_IDENTITY();
    COMMIT TRAN;
    SELECT @AuditID AS AuditID;
END;
GO

-- Every mutation after a takeover is recorded with before and after row images.
CREATE OR ALTER TRIGGER dbo.trg_ResultOverride_KQGPB_Audit ON dbo.GPB_KETQUAGPB
AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    ;WITH touched AS
    (
        SELECT DISTINCT SoTieuBan, CASE WHEN Lan=3 THEN 'FNA' ELSE 'GPB' END AS LoaiKetQua FROM inserted
        UNION SELECT DISTINCT SoTieuBan, CASE WHEN Lan=3 THEN 'FNA' ELSE 'GPB' END FROM deleted
    )
    INSERT dbo.GPB_RESULT_OVERRIDE_CHANGE
       (AuditID,TableName,SoTieuBan,LoginName,BeforeJson,AfterJson)
    SELECT a.AuditID,N'GPB_KETQUAGPB',t.SoTieuBan,
           CONVERT(nvarchar(100),SESSION_CONTEXT(N'GPB_Actor')),
           (SELECT d.* FROM deleted d WHERE d.SoTieuBan=t.SoTieuBan AND
              ((t.LoaiKetQua='FNA' AND d.Lan=3) OR
               (t.LoaiKetQua='GPB' AND d.Lan IN (1,2)))
             FOR JSON PATH,INCLUDE_NULL_VALUES),
           (SELECT i.* FROM inserted i WHERE i.SoTieuBan=t.SoTieuBan AND
              ((t.LoaiKetQua='FNA' AND i.Lan=3) OR
               (t.LoaiKetQua='GPB' AND i.Lan IN (1,2)))
             FOR JSON PATH,INCLUDE_NULL_VALUES)
    FROM touched t
    CROSS APPLY (SELECT TOP (1) x.AuditID FROM dbo.GPB_RESULT_OVERRIDE_AUDIT x
      WHERE x.SoTieuBan=t.SoTieuBan AND x.LoaiKetQua=t.LoaiKetQua
        AND x.RolledBackAt IS NULL ORDER BY x.AuditID DESC) a;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_ResultOverride_PAP_Audit ON dbo.GPB_KQBENHPAP
AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    ;WITH touched AS
    (
        SELECT DISTINCT SoTieuBan, 'PAP' AS LoaiKetQua FROM inserted
        UNION SELECT DISTINCT SoTieuBan, 'PAP' FROM deleted
    )
    INSERT dbo.GPB_RESULT_OVERRIDE_CHANGE
       (AuditID,TableName,SoTieuBan,LoginName,BeforeJson,AfterJson)
    SELECT a.AuditID,N'GPB_KQBENHPAP',t.SoTieuBan,
           CONVERT(nvarchar(100),SESSION_CONTEXT(N'GPB_Actor')),
           (SELECT d.* FROM deleted d WHERE d.SoTieuBan=t.SoTieuBan
             FOR JSON PATH,INCLUDE_NULL_VALUES),
           (SELECT i.* FROM inserted i WHERE i.SoTieuBan=t.SoTieuBan
             FOR JSON PATH,INCLUDE_NULL_VALUES)
    FROM touched t
    CROSS APPLY (SELECT TOP (1) x.AuditID FROM dbo.GPB_RESULT_OVERRIDE_AUDIT x
      WHERE x.SoTieuBan=t.SoTieuBan AND x.LoaiKetQua=t.LoaiKetQua
        AND x.RolledBackAt IS NULL ORDER BY x.AuditID DESC) a;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_ResultOverride_PAPDetail_Audit ON dbo.GPB_KQBENHPAP_dtl
AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    ;WITH touched AS
    (
        SELECT DISTINCT SoTieuBan, 'PAP' AS LoaiKetQua FROM inserted
        UNION SELECT DISTINCT SoTieuBan, 'PAP' FROM deleted
    )
    INSERT dbo.GPB_RESULT_OVERRIDE_CHANGE
       (AuditID,TableName,SoTieuBan,LoginName,BeforeJson,AfterJson)
    SELECT a.AuditID,N'GPB_KQBENHPAP_dtl',t.SoTieuBan,
           CONVERT(nvarchar(100),SESSION_CONTEXT(N'GPB_Actor')),
           (SELECT d.* FROM deleted d WHERE d.SoTieuBan=t.SoTieuBan
             FOR JSON PATH,INCLUDE_NULL_VALUES),
           (SELECT i.* FROM inserted i WHERE i.SoTieuBan=t.SoTieuBan
             FOR JSON PATH,INCLUDE_NULL_VALUES)
    FROM touched t
    CROSS APPLY (SELECT TOP (1) x.AuditID FROM dbo.GPB_RESULT_OVERRIDE_AUDIT x
      WHERE x.SoTieuBan=t.SoTieuBan AND x.LoaiKetQua=t.LoaiKetQua
        AND x.RolledBackAt IS NULL ORDER BY x.AuditID DESC) a;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_GPB_ResultOverride_Rollback
    @AuditID bigint, @LoginName nvarchar(100), @Reason nvarchar(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NULLIF(LTRIM(RTRIM(@Reason)),N'') IS NULL
        THROW 51120, N'Phải nêu lý do hoàn tác.', 1;
    BEGIN TRAN;
    DECLARE @Specimen varchar(20), @Type varchar(10),
      @Before nvarchar(max), @Detail nvarchar(max);
    SELECT @Specimen=SoTieuBan,@Type=LoaiKetQua,
           @Before=BeforeMaster,@Detail=BeforePAPDetail
    FROM dbo.GPB_RESULT_OVERRIDE_AUDIT WITH (UPDLOCK,HOLDLOCK)
    WHERE AuditID=@AuditID AND RolledBackAt IS NULL;
    IF @Specimen IS NULL OR EXISTS
       (SELECT 1 FROM dbo.GPB_RESULT_OVERRIDE_AUDIT
        WHERE SoTieuBan=@Specimen AND LoaiKetQua=@Type AND AuditID>@AuditID)
        THROW 51121, N'Chỉ có thể hoàn tác lần ghi đè mới nhất, chưa từng hoàn tác.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_User u
       JOIN dbo.GPB_DM_BACSI b ON b.IDBS=u.IDBS AND b.TinhTrang=0
       JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien
       WHERE u.LoginName=@LoginName AND u.IsActive=1 AND p.TinhTrang=0
         AND (p.MaPhanLoai='BACSI_TRUONGKHOA' OR
             (u.ChoPhepGhiDe=1 AND b.ChoPhepGhiDe=1)))
        THROW 51122, N'Tài khoản không có quyền hoàn tác.', 1;
    IF EXISTS (SELECT 1 FROM dbo.GPB_CKS_SIGNATURE_LOG l
       WHERE l.SoTieuBan=@Specimen AND l.LoaiKetQua=@Type
         AND l.IsSignedSuccess=1 AND l.CancelStage<4
         AND l.CreatedDate>(SELECT PerformedAt FROM dbo.GPB_RESULT_OVERRIDE_AUDIT WHERE AuditID=@AuditID))
        THROW 51123, N'Kết quả đã được ký lại: phải hủy ký và cập nhật HIS trước khi hoàn tác.', 1;
    IF (@Type='PAP' AND EXISTS (SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@Specimen AND ISNULL(isKySo,0)=1))
      OR (@Type<>'PAP' AND EXISTS (SELECT 1 FROM dbo.GPB_KETQUAGPB
          WHERE SoTieuBan=@Specimen AND ISNULL(isKySo,0)=1 AND
          ((@Type='FNA' AND Lan=3) OR (@Type='GPB' AND Lan IN (1,2)))))
        THROW 51124, N'Không thể hoàn tác khi bản hiện tại còn chữ ký số.', 1;
    EXEC sys.sp_set_session_context @key=N'GPB_Actor', @value=@LoginName;
    IF @Type='PAP'
    BEGIN
        UPDATE k SET [SoPhieu]=j.[SoPhieu],
        [SoHS]=j.[SoHS],
        [KetLuan]=j.[KetLuan],
        [BSTH]=j.[BSTH],
        [KTV]=j.[KTV],
        [LoaiBenhPham]=j.[LoaiBenhPham],
        [Host]=j.[Host],
        [UserName]=j.[UserName],
        [cDate]=j.[cDate],
        [pDate]=j.[pDate],
        [HostUpdate]=j.[HostUpdate],
        [UserNameUpdate]=j.[UserNameUpdate],
        [cDateUpdate]=j.[cDateUpdate],
        [GhiChu]=j.[GhiChu],
        [isPhatHanh]=j.[isPhatHanh],
        [IDDoiTac]=j.[IDDoiTac],
        [KetLuan_ENG]=j.[KetLuan_ENG],
        [KetLuanRtf]=j.[KetLuanRtf],
        [KetLuan_ENGRtf]=j.[KetLuan_ENGRtf],
        [isKySo]=j.[isKySo],
        [ChatLuongPhet]=j.[ChatLuongPhet]
        FROM dbo.GPB_KQBENHPAP k
        JOIN OPENJSON(@Before) WITH (
        [SoTieuBan] varchar(20) '$."SoTieuBan"',
        [SoPhieu] varchar(20) '$."SoPhieu"',
        [SoHS] varchar(20) '$."SoHS"',
        [KetLuan] nvarchar(2500) '$."KetLuan"',
        [BSTH] varchar(50) '$."BSTH"',
        [KTV] varchar(50) '$."KTV"',
        [LoaiBenhPham] smallint '$."LoaiBenhPham"',
        [Host] varchar(100) '$."Host"',
        [UserName] varchar(100) '$."UserName"',
        [cDate] datetime '$."cDate"',
        [pDate] datetime '$."pDate"',
        [HostUpdate] varchar(100) '$."HostUpdate"',
        [UserNameUpdate] varchar(100) '$."UserNameUpdate"',
        [cDateUpdate] datetime '$."cDateUpdate"',
        [GhiChu] nvarchar(2500) '$."GhiChu"',
        [isPhatHanh] int '$."isPhatHanh"',
        [IDDoiTac] int '$."IDDoiTac"',
        [KetLuan_ENG] nvarchar(2500) '$."KetLuan_ENG"',
        [KetLuanRtf] nvarchar(max) '$."KetLuanRtf"',
        [KetLuan_ENGRtf] nvarchar(max) '$."KetLuan_ENGRtf"',
        [isKySo] int '$."isKySo"',
        [ChatLuongPhet] tinyint '$."ChatLuongPhet"'
        ) j ON j.SoTieuBan=k.SoTieuBan WHERE k.SoTieuBan=@Specimen;
        IF @@ROWCOUNT<>1 THROW 51125, N'Không tìm thấy kết quả PAP cần hoàn tác.', 1;
        DELETE FROM dbo.GPB_KQBENHPAP_dtl WHERE SoTieuBan=@Specimen;
        IF @Detail IS NOT NULL AND @Detail<>N'[]'
        BEGIN
            SET IDENTITY_INSERT dbo.GPB_KQBENHPAP_dtl ON;
            INSERT dbo.GPB_KQBENHPAP_dtl ([IDKQCT],[SoTieuBan],[IDBenh],[IDNhomBenh])
            SELECT j.[IDKQCT],j.[SoTieuBan],j.[IDBenh],j.[IDNhomBenh]
            FROM OPENJSON(@Detail) WITH (
              [IDKQCT] bigint '$."IDKQCT"',
        [SoTieuBan] varchar(20) '$."SoTieuBan"',
        [IDBenh] smallint '$."IDBenh"',
        [IDNhomBenh] smallint '$."IDNhomBenh"'
            ) j;
            SET IDENTITY_INSERT dbo.GPB_KQBENHPAP_dtl OFF;
        END;
    END
    ELSE
    BEGIN
        UPDATE k SET [SoBN]=j.[SoBN],
        [KQDaiThe]=j.[KQDaiThe],
        [KQDaiThe_Uni]=j.[KQDaiThe_Uni],
        [KQViThe]=j.[KQViThe],
        [KQViThe_Uni]=j.[KQViThe_Uni],
        [KetLuan]=j.[KetLuan],
        [KetLuan_Uni]=j.[KetLuan_Uni],
        [urlHinh]=j.[urlHinh],
        [IDBacSiTH]=j.[IDBacSiTH],
        [IDKTV]=j.[IDKTV],
        [LoaiKQ]=j.[LoaiKQ],
        [Host]=j.[Host],
        [UserName]=j.[UserName],
        [CDate]=j.[CDate],
        [HostUpdate]=j.[HostUpdate],
        [UserUpdate]=j.[UserUpdate],
        [CDateUpdate]=j.[CDateUpdate],
        [SoLam]=j.[SoLam],
        [IDNguoiCat]=j.[IDNguoiCat],
        [NgayCat]=j.[NgayCat],
        [NgayLenLam]=j.[NgayLenLam],
        [IDPPNhuom]=j.[IDPPNhuom],
        [SoLamHM]=j.[SoLamHM],
        [SlgMauCat]=j.[SlgMauCat],
        [GhiChu]=j.[GhiChu],
        [isPhatHanh]=j.[isPhatHanh],
        [IDDoiTac]=j.[IDDoiTac],
        [isKySo]=j.[isKySo]
        FROM dbo.GPB_KETQUAGPB k
        JOIN OPENJSON(@Before) WITH (
        [SoTieuBan] varchar(20) '$."SoTieuBan"',
        [Lan] int '$."Lan"',
        [SoBN] varchar(20) '$."SoBN"',
        [KQDaiThe] nvarchar(4000) '$."KQDaiThe"',
        [KQDaiThe_Uni] nvarchar(3500) '$."KQDaiThe_Uni"',
        [KQViThe] nvarchar(4000) '$."KQViThe"',
        [KQViThe_Uni] nvarchar(4000) '$."KQViThe_Uni"',
        [KetLuan] nvarchar(3500) '$."KetLuan"',
        [KetLuan_Uni] nvarchar(3500) '$."KetLuan_Uni"',
        [urlHinh] varchar(500) '$."urlHinh"',
        [IDBacSiTH] varchar(50) '$."IDBacSiTH"',
        [IDKTV] varchar(50) '$."IDKTV"',
        [LoaiKQ] int '$."LoaiKQ"',
        [Host] varchar(100) '$."Host"',
        [UserName] varchar(100) '$."UserName"',
        [CDate] datetime '$."CDate"',
        [HostUpdate] varchar(100) '$."HostUpdate"',
        [UserUpdate] varchar(100) '$."UserUpdate"',
        [CDateUpdate] datetime '$."CDateUpdate"',
        [SoLam] int '$."SoLam"',
        [IDNguoiCat] varchar(100) '$."IDNguoiCat"',
        [NgayCat] datetime '$."NgayCat"',
        [NgayLenLam] datetime '$."NgayLenLam"',
        [IDPPNhuom] nvarchar(50) '$."IDPPNhuom"',
        [SoLamHM] int '$."SoLamHM"',
        [SlgMauCat] int '$."SlgMauCat"',
        [GhiChu] nvarchar(2500) '$."GhiChu"',
        [isPhatHanh] int '$."isPhatHanh"',
        [IDDoiTac] int '$."IDDoiTac"',
        [isKySo] int '$."isKySo"'
        ) j ON j.SoTieuBan=k.SoTieuBan AND j.Lan=k.Lan
        WHERE k.SoTieuBan=@Specimen AND
           ((@Type='FNA' AND k.Lan=3) OR (@Type='GPB' AND k.Lan IN (1,2)));
        IF @@ROWCOUNT<>(SELECT COUNT(*) FROM OPENJSON(@Before))
            THROW 51126, N'Số bản ghi kết quả đã thay đổi: không thể hoàn tác an toàn.', 1;
    END;
    UPDATE dbo.GPB_RESULT_OVERRIDE_AUDIT
      SET RolledBackAt=SYSDATETIME(), RolledBackBy=@LoginName,
          RollbackReason=@Reason
      WHERE AuditID=@AuditID;
    EXEC sys.sp_set_session_context @key=N'GPB_Actor', @value=NULL;
    COMMIT TRAN;
END;
GO
