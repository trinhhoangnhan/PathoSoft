/*
  LEGACY SNAPSHOT 2023 - KHÔNG DÙNG ĐỂ TRIỂN KHAI PATHOSOFT v1.2.0.
  Stored procedure đang sử dụng nằm trong Database/GPB_PathoSoft_structure.sql;
  nâng cấp DB hiện hữu bằng Database/UPGRADE_v1.2.0_HIS_Integration.sql.
*/
USE [GPB_PathoSoft]
GO
/****** Object:  View [dbo].[View_1]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[View_1]
AS
SELECT        SoTieuBan, SoPhieu, SoHS, KetLuan, BSTH, KTV, LoaiBenhPham, Host, UserName, cDate, pDate, HostUpdate, UserNameUpdate, cDateUpdate, GhiChu, isPhatHanh
FROM            dbo.GPB_KQBENHPAP
WHERE        (SoTieuBan = 'P20-00202')

GO
/****** Object:  StoredProcedure [dbo].[GetMDDungDichCD]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[GetMDDungDichCD]

AS
BEGIN
	SELECT [IDDungDichCD]
      ,[TenDungDichCD]
      ,[TenDDCDVNI]
	FROM utb_DM_GPB_DungDichCD
END

GO
/****** Object:  StoredProcedure [dbo].[usp_check_User]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_check_User]
@UserID AS varchar(50)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
		UserID
		,MatKhau
		,TenUser
		,Cdate
	FROM 
		dbo.GPB_User
	WHERE 
		UserID  = @UserID
END

GO
/****** Object:  StoredProcedure [dbo].[usp_check_User_MK]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_check_User_MK]
@UserID AS varchar(50),
@MatKhau AS VARCHAR(250)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
		UserID
		,MatKhau
		,TenUser
		,Cdate
	FROM 
		dbo.GPB_User
	WHERE 
		UserID  = @UserID
		AND MatKhau = @MatKhau
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_KQ_CT]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_KQ_CT]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
,@LoaiKQ INT 
AS
BEGIN
	SELECT 
		kq.*
		INTO #dt_KQPAP
	FROM 
		GPB_KQBENHPAP AS kq 
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay	
		AND 5			= @LoaiKQ		
	ORDER BY		
		kq.cDate
-- =============================================		
	SELECT 
		kq.*
		INTO #dt_KQGPB
	FROM 
		GPB_KETQUAGPB AS kq 
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay
		AND kq.LoaiKQ	= @LoaiKQ			
	ORDER BY		
		kq.cDate
-- =============================================		
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia          
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ   
	FROM 
		GPB_NHANMAU					AS xn      
		INNER JOIN GPB_DICHVU		AS gd 
			ON gd.DVuCode = xn.DVuCode         
		LEFT  JOIN GPB_KETQUAGPB	AS kq 
			ON xn.SoBN = kq.SoBN
			AND xn.SoTieuBan = kq.SoTieuBan	
			AND xn.bKetQua1 <>'0'							
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay
		AND kq.LoaiKQ	=	@LoaiKQ
		AND left(kq.SoTieuBan,2) ='FS'	
	UNION ALL
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia         
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ   
	FROM 
		GPB_NHANMAU			AS xn      
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode         
		LEFT  JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
							AND xn.SoTieuBan = kq.SoTieuBan		
							AND xn.bKetQua1 <>'0'						
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay
		AND kq.LoaiKQ	=	@LoaiKQ		
		AND left(kq.SoTieuBan,2) <>'FS'	
	UNION ALL
	
	SELECT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia             
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ   
	FROM 
		GPB_NHANMAU			AS xn
		INNER  JOIN GPB_KQBENHPAP AS kq ON xn.SoBN = kq.SoPhieu
							AND xn.SoTieuBan = kq.SoTieuBan
							AND xn.SoHS = kq.SoHS
							AND xn.bKetQua1 <>'0'
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay		
		AND 5			= 	@LoaiKQ
	ORDER BY 
		xn.CDate	
		,xn.SoTieuBan 
-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_KQ_CT_All]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_KQ_CT_All]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
AS
BEGIN
	
-- =============================================	
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia         
		,xn.SLg					AS SLg    
		,xn.DVuCode    
		,xn.CDate				AS NgayNhan     
		,kq.CDate				AS NgayKQ   
	FROM 
		dbo.GPB_NHANMAU			AS xn      
		INNER JOIN dbo.GPB_DICHVU	AS gd 
		ON gd.DVuCode = xn.DVuCode         
		INNER  JOIN dbo.GPB_KETQUAGPB AS kq 
		ON xn.SoBN = kq.SoBN
		AND xn.SoTieuBan = kq.SoTieuBan	
						
											
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay
		AND LEFT(xn.SoTieuBan,2) <> 'FS'	
		
	UNION ALL	
	
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia           
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ   
	FROM 
		dbo.GPB_NHANMAU			AS xn 
		INNER  JOIN GPB_KETQUAGPB AS kq 
			ON xn.SoBN = kq.SoBN
			 AND xn.SoTieuBan = kq.SoTieuBan								
			 AND kq.LoaiKQ =3
		INNER JOIN GPB_DICHVU	AS gd 
			ON gd.DVuCode = xn.DVuCode							
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay	
		AND LEFT(xn.SoTieuBan,2) = 'FS'			
		
		
	UNION ALL
	
	SELECT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia       
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ   
	FROM 
		dbo.GPB_NHANMAU			AS xn
		INNER  JOIN GPB_KQBENHPAP AS kq 
			ON xn.SoBN = kq.SoPhieu
			AND xn.SoTieuBan = kq.SoTieuBan
			AND xn.SoHS = kq.SoHS						
		INNER JOIN GPB_DICHVU	AS gd 
			ON gd.DVuCode = xn.DVuCode
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay		
	ORDER BY 
		xn.CDate,
		kq.cDate
-- =============================================
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_KQXN_CT]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_KQXN_CT]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
,@LoaiKQ INT 
AS
BEGIN
	
-- =============================================		
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia         
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ   
		,0		  AS bKQ
		,kq.KetLuan
		,kq.KQDaiThe
		,kq.KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU			AS xn      
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode         
		LEFT  JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
							AND xn.SoTieuBan = kq.SoTieuBan		
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS		
	WHERE 
		xn.CDate		>= 	@tungay
		AND xn.CDate	<= 	@denngay				
		AND left(kq.SoTieuBan,2) ='FS'	
		AND LEFT(xn.SoTieuBan,1) <> 'P'
		AND kq.LoaiKQ	=	@LoaiKQ			
	UNION ALL
	
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia     
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ   
		,0		  AS bKQ
		,kq.KetLuan
		,kq.KQDaiThe
		,kq.KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU			AS xn      
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode         
		LEFT  JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
							AND xn.SoTieuBan = kq.SoTieuBan		
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS				
	WHERE 
		xn.CDate		>= 	@tungay
		AND xn.CDate	<= 	@denngay		
		AND left(kq.SoTieuBan,2) <>'FS'	
		AND LEFT(xn.SoTieuBan,1) <> 'P'
		AND kq.LoaiKQ	=	@LoaiKQ			
	UNION ALL
	
	SELECT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia          
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ   
		,0		  AS bKQ
		,kq.KetLuan
		,'' AS KQDaiThe
		,'' AS KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU			AS xn
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
		LEFT  JOIN GPB_KQBENHPAP AS kq ON xn.SoBN = kq.SoPhieu
							AND xn.SoTieuBan = kq.SoTieuBan
							AND xn.SoHS = kq.SoHS
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.BSTH = bs.IDBS							
		
	WHERE 
		xn.CDate		>= 	@tungay
		AND xn.CDate	<= 	@denngay
		AND LEFT(xn.SoTieuBan,1) = 'P'
		AND 5			= 	@LoaiKQ
	ORDER BY 
		xn.SoTieuBan
-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_KQXN_CT_All]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_KQXN_CT_All]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
AS
BEGIN
	
-- =============================================	
	SELECT DISTINCT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia             
		,xn.SLg			AS SLg    
		,xn.DVuCode    
		,xn.CDate		AS NgayNhan     
		,kq.CDate		AS NgayKQ   
		,0				AS bKQ   
		,kq.KetLuan
		,kq.KQDaiThe
		,kq.KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU	AS xn	
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
		LEFT JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
							AND xn.SoTieuBan = kq.SoTieuBan	
							--AND xn.bKetQua1 <>'0'
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS					
	WHERE 
		xn.CDate		>= 	@tungay
		AND xn.CDate	<= 	@denngay	
		AND LEFT(xn.SoTieuBan,2) <> 'FS'
		AND LEFT(xn.SoTieuBan,1) <> 'P'
-- =============================================		
	UNION ALL	
	
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia            
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate AS NgayNhan     
		,kq.CDate AS NgayKQ  
		,0				AS bKQ 
		,kq.KetLuan
		,kq.KQDaiThe
		,kq.KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU	AS xn	
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
		LEFT  JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
							AND xn.SoTieuBan = kq.SoTieuBan	
							--AND xn.bKetQua1 <>'0'
							AND kq.LoaiKQ =	 3			
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS			
	WHERE 
		xn.CDate		>= 	@tungay
		AND xn.CDate	<= 	@denngay	
		AND LEFT(xn.SoTieuBan,2) = 'FS'	
		AND LEFT(xn.SoTieuBan,1) <> 'P'
	UNION ALL
-- =============================================	
	SELECT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien	AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.SoTien / xn.Slg as DonGia     
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.CDate			AS NgayNhan     
		,kq.CDate			AS NgayKQ  
		,0				AS bKQ 
		,kq.KetLuan
		,'' AS KQDaiThe
		,'' AS KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU	AS xn	
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
		LEFT  JOIN GPB_KQBENHPAP AS kq ON xn.SoBN = kq.SoPhieu
							AND xn.SoTieuBan = kq.SoTieuBan	
							--AND xn.bKetQua1 <>'0'
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.BSTH = bs.IDBS			
	WHERE 
		xn.CDate		>= 	@tungay
		AND xn.CDate	<= 	@denngay
		AND LEFT(xn.SoTieuBan,1) = 'P'
	ORDER BY 
		--xn.CDate,
		xn.SoTieuBan
-- =============================================
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_Del_BSiBV]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_Del_BSiBV]
@MaBSi varchar(100)

AS
BEGIN
	DELETE dbo.utb_DM_BacSi_BV
    WHERE MaBSi = @MaBSi
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DeleteDaXacNhanDV]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_DeleteDaXacNhanDV]
@SoTieuBan AS VARCHAR(12)
AS
BEGIN
	DELETE 
	FROM 
		dbo.GPB_NHANMAU
    WHERE 
		SoTieuBan = @SoTieuBan

END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DeleteKQGPB_FNA]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
create PROCEDURE [dbo].[usp_GPB_DeleteKQGPB_FNA]
 @SoTieuBan AS VARCHAR(20)
AS
BEGIN
	DELETE FROM [dbo].[GPB_KETQUAGPB]
     WHERE SoTieuBan = @SoTieuBan
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DeleteKQPAP]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
Create PROCEDURE [dbo].[usp_GPB_DeleteKQPAP]
 @SoTieuBan AS VARCHAR(20)
AS
BEGIN
	
	
	DELETE 
	FROM [dbo].[GPB_KQBENHPAP_dtl]
    WHERE SoTieuBan =@SoTieuBan

    DELETE 
	FROM [dbo].[GPB_KQBENHPAP]
    WHERE SoTieuBan =@SoTieuBan
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DeleteKQPAP_dtl]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_DeleteKQPAP_dtl]
 @SoTieuBan AS VARCHAR(15)
AS
BEGIN
	
	
	DELETE 
	FROM [dbo].[GPB_KQBENHPAP_dtl]
    WHERE SoTieuBan =@SoTieuBan
    
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DonViGuiMau]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_DonViGuiMau]  
   
AS  
BEGIN  
 SELECT  
	  dvi.MaDonVi  
	  ,dvi.TenDonVi   
	  ,dvi.NgungSD 
 FROM   
	GPB_DVGUIMAU dvi   
 WHERE   
	dvi.NgungSD = 0  
 ORDER BY 
	dvi.MaDonVi  
END  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetBSiBV_byID]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetBSiBV_byID]
@MaBSi VARCHAR(100)
AS
BEGIN
	SELECT 
		bs.MaBSi		AS ptvid
		,bs.MaBSi		
		,bs.TenBacSi	AS HoTen
		,ROW_NUMBER() OVER(ORDER BY MaBSi ASC) AS  STT
	FROM 
		utb_DM_BacSi_BV bs --HIS.dbo.utb_DM_BacSi bs 
	WHERE 
		bs.MaBSi = @MaBSi
		
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsBenhPAP]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_GetDsBenhPAP]

AS
BEGIN
	SELECT 
		gb.IDBenh
		,gb.IDNhomBenh
		,gb.TenBenh
		,nb.TenNhom
		, 0 AS Chon
		
	FROM 	
		GPB_BENHPAP gb
		,GPB_NHOMBENH nb
	WHERE 
		nb.IDNhomBenh= gb.IDNhomBenh
		AND gb.[Stop] =0
		AND nb.[Stop] =0
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsBSi]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[usp_GPB_GetDsBSi]  
AS  
BEGIN  
 SELECT   
  bs.IDBS AS IDNhanVien  
  ,bs.ChucDanh + ' '+bs.HoTen AS HoTen  
 FROM   
  dbo.GPB_DM_BACSI AS  bs --HIS.dbo.utb_DM_BacSi bs   
 WHERE   
  bs.TinhTrang =0  
  
END  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsBSi_ALLBV]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetDsBSi_ALLBV]
AS
BEGIN
	SELECT 
		bs.MaBSi		AS ptvid
		,bs.MaBSi		
		,bs.TenBacSi	AS HoTen
		,ROW_NUMBER() OVER(ORDER BY MaBSi ASC) AS  STT
	FROM 
		utb_DM_BacSi_BV bs --HIS.dbo.utb_DM_BacSi bs 
	WHERE 
		bs.TinhTrang =0
		
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsBSiCD]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetDsBSiCD]
AS
BEGIN
	SELECT 
		bs.IDBS AS IDNhanVien
		,bs.ChucDanh + ' '+bs.HoTen AS HoTen
	FROM 
		uvw_HIS_BacSi bs --HIS.dbo.utb_DM_BacSi bs 
	WHERE 
		bs.NgungSD =0
		
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsDaNhan]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
-- usp_GPB_GetDsDaNhan '20140303','20140310',2,0,1
CREATE PROCEDURE [dbo].[usp_GPB_GetDsDaNhan]
@tungay AS DATETIME
,@denngay AS DATETIME	
,@loaiBN AS SMALLINT
,@kq AS SMALLINT
--,@lan AS SMALLINT 
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT distinct
		xn.HoTen AS hoten
		, xn.GioiTinh	AS gioi
		, ''			AS gioitinh
		, xn.NamSinh	AS namsinh
		, ''			AS tuoi
		, xn.Nghe		AS Nghe
		, xn.SoHS		AS sohs
		, xn.SoBN		AS sobn
		, xn.SoNhapVien AS sonhapvien		
		, xn.DVuCode	AS dvucode
		, pl.IDLoai
		--, ddv.TenDonVi	AS tendonvi --dv chi dinh
		, xn.DViChiDinh	AS madonvi	--dv chi dinh		
		, xn.NgayLayMau	AS ngaylaymau
		, xn.NgayNhan	AS ngaynhan
		, xn.ChuanDoan	AS chandoan
		, xn.PPMo		AS ppmoid
		, xn.PTVien		AS ptvid
		, xn.bKetQua1
		, xn.bKetQua2
		, xn.IDDViGuiMau
		, xn.SoXanh
		, xn.BSiChiDinh AS idbscd
		, dv.tendvu		
		, xn.SoTien		AS sotien
		, '' AS KQ
		, xn.DiaChi		AS diachi
		, xn.SoTieuBan 
		, xn.LanMo	
		, xn.ChatBP		AS chatbp
		, xn.DienThoai
		, xn.SlgMau		AS SoluongBP
		, xn.NgayGioCDMau		AS NgGioCoDinh
		, xn.DDCoDinhMau		AS IDdungdichcd
		, '' AS ngaytao
		, xn.NgayTraKQ
		,NgayChiDInh
	FROM
		GPB_NHANMAU			xn		
		,GPB_DICHVU				dv
		,GPB_PHANLOAIDVU		pl
	WHERE	
			dv.dvucode	= pl.dvucode
		AND pl.dvucode	= xn.DVuCode
		AND xn.LoaiBN	= @loaiBN 
		AND xn.NgayNhan	>=@tungay
		AND xn.NgayNhan	<=@denngay
		--AND xn.bKetQua1 = @kq
	ORDER BY 
		DViChiDinh
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsDaNhanBySoTB]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[usp_GPB_GetDsDaNhanBySoTB]  
@SoTieuBan AS VARCHAR(12)  
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
 SELECT TOP 1  
    xn.SoHS  
  , xn.SoBN  
  , xn.HoTen  
  , xn.GioiTinh  
  , ''				AS gioi  
  , xn.NamSinh		AS namsinh  
  , ''				AS tuoi  
  , xn.DiaChi  
  , xn.SoTieuBan  
  , dv.tendvu  
  , xn.Nghe			AS Nghe   
  , xn.SoNhapVien	AS sonhapvien    
  , xn.DVuCode		AS dvucode  
  --, ISNULL(ddv.TenDonVi ,'') AS tendonvi --dv chi dinh  
  --, ''				AS tendonvi
  , xn.DViChiDinh	AS madonvi --dv chi dinh    
  , xn.NgayLayMau	AS ngaylaymau  
  , xn.NgayNhan		AS ngaynhan  
  , xn.ChuanDoan	AS chandoan  
  , xn.PPMo			AS ppmoid  
  , xn.PTVien		AS ptvid  
  , xn.BSiChiDinh  
  , xn.bKetQua1  
  , xn.bKetQua2  
  , xn.IDDViGuiMau  
  , xn.IDDViGuiMau  MaDonVi
  , xn.SoXanh  
  , xn.BSiChiDinh	AS idbscd  
  , ''				AS KQ   
  , xn.LanMo
  , xn.ChatBP		AS chatbp
  , xn.DienThoai
  , xn.LoaiBN
  , xn.SlgMau
  , xn.NgayChiDInh
FROM  
  GPB_NHANMAU			xn  
  LEFT JOIN GPB_DICHVU	dv	
		ON xn.DVuCode	= dv.DVuCode  
  --LEFT JOIN uvw_HIS_DonVi		ddv 
		--ON xn.DViChiDinh	= ddv.MaDonVi
 WHERE  
	xn.SoTieuBan = @SoTieuBan
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsKTV]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetDsKTV]
AS
BEGIN
	SELECT 
		bs.IDKTV AS IDNhanVien
		,bs.ChucDanh+' '+ bs.HoTen  AS HoTen
	FROM 
		GPB_KTV bs 
	WHERE 
		bs.stop =0
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDV]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE  PROCEDURE [dbo].[usp_GPB_GetDV]  
@DVuCode AS VARCHAR(20)  
AS  
BEGIN  
	SELECT 
		pl.dvucode
		,l.IDLoai
		,l.TenLoai
	FROM 
		dbo.GPB_PHANLOAIDVU pl
		, dbo.GPB_LOAI l
	where 
		pl.IDLoai = l.IDLoai
		and pl.dvucode = @DVuCode
	order by 
		l.IDLoai
END  
  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetKQ]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[usp_GPB_GetKQ]  
@sobn		AS VARCHAR(15)  
,@sohs		AS VARCHAR(20)  
,@sotieuban AS VARCHAR(10)  
,@lan		AS SMALLINT
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
 SELECT  
  kq.SoTieuBan  
  ,kq.KQDaiThe  
  ,kq.KQViThe  
  ,kq.KetLuan  
  ,kq.IDBacSiTH  
  ,kq.IDKTV  
  ,kq.CDate   
  ,gn.DiaChi AS DiaChi  
  ,kq.SoTieuBan  
  ,gn.PTVien   
  ,kq.KQDaiThe AS  ChatBP
  ,gn.NamSinh
  ,YEAR(kq.CDate) - gn.Tuoi Tuoi
  ,kq.SoLam
  ,kq.IDNguoiCat
  ,kq.NgayCat
  ,kq.NgayLenLam
  ,kq.IDPPNhuom  
  ,kq.SoLamHM
  ,gn.SlgMau
  ,kq.SlgMauCat
  ,nvi.HoTen AS UserName
  ,nv2.HoTen AS UserUpdate
  ,kq.CDateUpdate
  ,kq.GhiChu
  ,gn.DViChiDinh
  ,gn.BSiChiDinh
  ,gn.GhiChuTraKQ AS GhiChuTraKQ

  ,gn.SoNhapVien
  ,gn.NgayTraKQ
  ,kq.isPhatHanh
  ,kq.KQDaiThe_Uni  
  ,kq.KQViThe_Uni  
  ,kq.KetLuan_Uni  
 FROM  
	dbo.GPB_NHANMAU gn  
	INNER JOIN GPB_KETQUAGPB kq  
			ON kq.SoBN				= gn.SoBN  
				AND kq.SoTieuBan	= gn.SoTieuBan
	LEFT JOIN GPB_DM_NHANVIEN nvi	
			ON nvi.MaNhanVien		= kq.UserName
	LEFT JOIN GPB_DM_NHANVIEN nv2	
			ON nv2.MaNhanVien		= kq.UserUpdate
 WHERE  
  kq.SoBN			= @sobn  
  AND kq.SoTieuBan	= @sotieuban  
  AND kq.Lan		= @lan
END  
  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetKQ_STB]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[usp_GPB_GetKQ_STB]  
@sotieuban AS VARCHAR(10)  
,@lan AS SMALLINT
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
 SELECT  
  kq.SoTieuBan  
  ,kq.KQDaiThe  
  ,kq.KQViThe  
  ,kq.KetLuan  
  ,kq.IDBacSiTH  
  ,kq.IDKTV  
  ,kq.CDate   
  ,gn.DiaChi AS DiaChi  
  ,kq.SoTieuBan  
  ,kq.UserName  
  ,gn.GioiTinh
  ,gn.SoHS
  ,gn.SoNhapVien
  ,gn.SoBN
  ,udv.TenDonVi as TenDViChiDinh--dvguimau
  ,gn.DienThoai  
  ,gn.ChatBP
  ,gn.HoTen
  ,gn.NamSinh
  ,gn.Tuoi
  ,gn.Nghe
  ,gn.ChuanDoan
  ,gn.NgayLayMau
  ,ptv.ChucDanh +' '+ ptv.HoTen AS PTVien
  ,''							AS  PPMo
  ,gn.NgayNhan
  ,ubs.ChucDanh +' '+ ubs.HoTen AS HoTenBSTH
  ,bsc.ChucDanh +' '+ bsc.HoTen AS HoTenBSCD   
  ,kq.IDPPNhuom
  ,kq.SoLam
  ,kq.SoLamHM
  ,gk.ChucDanh +' '+ gk.HoTen	AS HoTenKTV
  ,kq.NgayLenLam
  ,ncl.ChucDanh +' '+ ncl.HoTen AS HoTenCat
  ,kq.NgayCat
  ,gn.SlgMau
  ,gn.NgayNhan
  ,nvi.HoTen AS UserName
  ,nv2.HoTen AS UserUpdate
  ,kq.SlgMauCat
  ,kq.GhiChu
  ,gn.SoNhapVien
  ,kq.isPhatHanh
  ,gn.GhiChuTraKQ AS GhiChuTraKQ
 FROM  
  GPB_KETQUAGPB kq  
  INNER JOIN dbo.GPB_NHANMAU	AS gn	
		ON gn.SoTieuBan		= kq.SoTieuBan
		AND gn.SoBN			= kq.SoBN   
  INNER JOIN GPB_DVGUIMAU		AS udv	
		ON gn.IDDViGuiMau	= udv.MaDonVi
  INNER JOIN GPB_DM_BACSI		AS ubs	
		ON kq.IDBacSiTH		= ubs.IDBS
  LEFT JOIN uvw_HIS_BacSi		AS ptv	
		ON gn.PTVien	= ptv.IDBS
  LEFT JOIN uvw_HIS_BacSi		AS bsc	
		ON gn.BSiChiDinh = bsc.IDBS
  --LEFT JOIN uvw_phongmo_PPMo	AS upp	
		--ON gn.PPMo	= upp.ppmoid
  LEFT JOIN GPB_KTV				AS gk	
		ON kq.IDKTV = gk.IDKTV
  LEFT JOIN GPB_DM_BACSI		AS ncl	
		ON kq.IDNguoiCat		= ncl.IDBS
  LEFT JOIN GPB_DM_NHANVIEN		AS nvi	
		ON nvi.MaNhanVien = kq.UserName
  LEFT JOIN GPB_DM_NHANVIEN		AS nv2	
		ON nv2.MaNhanVien = kq.UserName
 WHERE  
  kq.SoTieuBan = @sotieuban    
  AND kq.Lan = @lan  
END  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetKQPAP]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_GetKQPAP]
@SoPhieu AS VARCHAR(15)
,@SoHS AS VARCHAR(20)
AS
BEGIN
	SELECT
	ms.SoPhieu
	,ms.SoHS
	,ms.SoTieuBan AS SoTieuBan
	,ms.KetLuan
	,ms.BSTH AS IDBacSiTH
	,ms.KTV AS IDKTV
	,ms.LoaiBenhPham
	,ms.cDate
	,dt.IDBenh
	,dt.IDNhomBenh
	,gn.DiaChi 
	,gn.PTVien
	,gn.IDDViGuiMau
	,dvg.TenDonVi AS TenDViGuiMau
	--,ms.UserName
	,gn.ChatBP
	--,gn.Tuoi
	,gn.NamSinh
	,YEAR(ms.cDate) - gn.NamSinh Tuoi
	,ms.GhiChu
	,nvi.HoTen AS UserName
	,nv2.HoTen AS UserUpdate
	,ms.CDateUpdate
	,ms.isPhatHanh
FROM
	dbo.GPB_KQBENHPAP					ms
	INNER JOIN dbo.GPB_KQBENHPAP_dtl	dt
			 ON dt.SoTieuBan = ms.SoTieuBan
	INNER JOIN dbo.GPB_NHANMAU		gn 
			ON  gn.SoTieuBan = ms.SoTieuBan											
	LEFT JOIN GPB_DVGUIMAU				dvg 
			ON gn.IDDViGuiMau = dvg.MaDonVi
	LEFT JOIN GPB_DM_NHANVIEN nvi	
			ON nvi.MaNhanVien = ms.UserName
	LEFT JOIN GPB_DM_NHANVIEN nv2	
			ON nv2.MaNhanVien = ms.UserNameUpdate
WHERE 
	ms.SoPhieu	=	@SoPhieu	
	AND ms.SoHS		=	@SoHS	
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetKQPAP_STB]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_GetKQPAP_STB]
@sotieuban AS VARCHAR(10)  =''
AS
BEGIN
	SELECT
	ms.SoPhieu
	,ms.SoHS
	,ms.SoTieuBan AS SoTieuBan
	,ms.KetLuan
	,ms.BSTH AS IDBacSiTH
	,ms.KTV AS IDKTV
	,ms.LoaiBenhPham
	,ms.cDate
	,ms.UserName
	,dt.IDBenh
	,dt.IDNhomBenh
	,gn.DiaChi 	
	,gn.IDDViGuiMau
	,gn.DiaChi AS DiaChi  
	,gn.ChatBP
	,gn.NgayNhan
	,gn.GioiTinh
	,gn.SoHS
	,gn.SoNhapVien
	,gn.SoBN
	,udv.TenDonVi as TenDViChiDinh
	,gn.DienThoai  
	,gn.ChatBP
	,gn.HoTen
	,gn.NamSinh
	,gn.Tuoi
	,gn.Nghe
	,gn.ChuanDoan
	,gn.NgayLayMau
	,ubs.ChucDanh +' '+ ubs.HoTen AS HoTenBSTH
	,ptv.ChucDanh +' '+ ptv.HoTen AS PTVien
	,ms.GhiChu
	,ms.isPhatHanh
FROM
	dbo.GPB_NHANVATPHAM					AS gn
	INNER JOIN	dbo.GPB_KQBENHPAP		AS ms	
			ON ms.SoTieuBan		= gn.SoTieuBan				
	INNER JOIN	dbo.GPB_KQBENHPAP_dtl	AS dt	
			ON dt.SoTieuBan		= ms.SoTieuBan
	INNER JOIN	GPB_DVGUIMAU 			AS udv	
			ON gn.IDDViGuiMau	= udv.MaDonVi
	INNER JOIN	uvw_HIS_BacSi			AS ubs	
			ON ms.BSTH			= ubs.IDBS
	LEFT JOIN	uvw_HIS_BacSi			AS ptv	
			ON gn.PTVien		= ptv.IDBS
WHERE 
	ms.SoTieuBan =	@sotieuban		
		
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetPPMo]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetPPMo] 
AS 
BEGIN 
 SELECT 
 MaSo [ppmoid] 
 ,TenPhuongPhapMo --[chidanh] 
 FROM utb_DM_PPMo
END 
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetSoMax]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_GetSoMax]
@LoaiSo SMALLINT
,@Nam SMALLINT
,@Thang SMALLINT

AS
BEGIN
	IF(@Thang =0)
	BEGIN
		SELECT 
			sm.SoMax
			,sm.Thang  
			,sm.Nam
			,sm.KyHieu
		FROM GPB_SOMAX sm
		WHERE LoaiSo = @LoaiSo
			AND Nam = @Nam
	END
	ELSE
	BEGIN
		SELECT 
			sm.SoMax
			,sm.Thang  
			,sm.Nam
			,sm.KyHieu
		FROM GPB_SOMAX sm
		WHERE LoaiSo = @LoaiSo
			AND Nam = @Nam
			AND Thang = @Thang
	END
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_Ins_BSiBV]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_Ins_BSiBV]
@MaBSi varchar(100),
@TenBacSi nvarchar(500),
@TinhTrang smallint
AS
BEGIN
	INSERT INTO dbo.utb_DM_BacSi_BV
           (MaBSi
           ,TenBacSi
           ,TinhTrang)
     VALUES
           (@MaBSi
           ,@TenBacSi
           ,@TinhTrang)
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_InsertDaXacNhan]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
    
-- =============================================    
-- Author:  <Author,,Name>    
-- Create date: <Create Date,,>    
-- Description: <Description,,>    
-- =============================================    
CREATE PROCEDURE [dbo].[usp_GPB_InsertDaXacNhan]    
 @SoHS			VARCHAR(20)    
,@SoBN			VARCHAR(20)    
,@SoNhapVien	varchar(20)    
,@LoaiBN		INT    
,@HoTen			NVARCHAR(150)    
,@NamSinh		INT    
,@GioiTinh		BIT    
,@NgayLayMau	VARCHAR(30)    
,@NgayNhan		VARCHAR(30)    
,@ChuanDoan		NVARCHAR(900)    
,@DViChiDinh	NVARCHAR(20)    
,@PTVien		NVARCHAR(50) 
,@DVuCode		VARCHAR(30)    
,@DViThucHien	NVARCHAR(30)    
,@BSiChiDinh	INT    
,@Nghe			NVARCHAR(50)    
,@IDDViGuiMau	NVARCHAR(20) 
,@SoTien		INT
,@DiaChi		NVARCHAR(850)=''    
,@SoTieuBan		VARCHAR(20)    
,@Tuoi			INT =0    
,@ChatBP		NVARCHAR(1050) =''
,@DienThoai		VARCHAR(22) =''
,@NgayGioCDMau	VARCHAR(50)=''    
,@SlgMau		INT =0    
,@DDCoDinhMau	INT =0
,@Slg			INT =0    
,@NgayDongTien	varchar(30) 
,@NgayChiDinh	varchar(30)   
,@PPMo			VARCHAR(50)
AS    
BEGIN    
 INSERT INTO [dbo].GPB_NHANMAU
           ([SoHS]    
           ,[SoBN]    
           ,[SoNhapVien]    
           ,[LoaiBN]    
           ,[HoTen]    
           ,[NamSinh]    
           ,[GioiTinh]    
           ,[NgayLayMau] 
		   ,NgayNhan
           ,[ChuanDoan] 
           ,[DVuCode]    
           ,[DViThucHien]    
           ,[BSiChiDinh]    
           ,[Nghe]    
           ,[IDDViGuiMau]    
           ,[SoTien]    
           ,[DiaChi]    
           ,[SoTieuBan]    
           ,[Tuoi]		
		   ,[ChatBP]
		   ,[DienThoai]
           ,[NgayGioCDMau]
           ,[SlgMau]
           ,[DDCoDinhMau]
           ,Slg
           ,NgayDongTien
		   ,PTVien
		   ,NgayChiDinh
		   ,DViChiDinh
		   ,PPMo
           )    
     VALUES    
           (@SoHS    
           ,@SoBN    
           ,@SoNhapVien    
           ,@LoaiBN    
           ,@HoTen    
           ,@NamSinh    
           ,@GioiTinh    
           ,@NgayLayMau      
		   ,@NgayNhan           
           ,@ChuanDoan     
           ,@DVuCode    
           ,@DViThucHien    
           ,@BSiChiDinh    
           ,@Nghe    
           ,@IDDViGuiMau    
           ,@SoTien    
           ,@DiaChi    
           ,@SoTieuBan    
           ,@Tuoi   
		   ,@ChatBP
		   ,@DienThoai
		   ,@NgayGioCDMau 
		   ,@SlgMau
		   ,@DDCoDinhMau
		   ,@Slg
		   ,@NgayDongTien
		   ,@PTVien
		   ,@NgayChiDinh
		   ,@DViChiDinh
		   ,@PPMo
           )    
END    

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_InsertKQ]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
        
-- =============================================        
-- Author:  <Author,,Name>        
-- Create date: <Create Date,,>        
-- Description: <Description,,>        
-- =============================================        
CREATE PROCEDURE [dbo].[usp_GPB_InsertKQ]        
 @SoBN AS VARCHAR(15)        
,@Lan AS int         
,@KQDaiThe AS NVARCHAR(3500)        
,@KQViThe AS NVARCHAR(3500)        
,@KetLuan AS NVARCHAR(3500)        
,@urlHinh AS NVARCHAR(500)        
,@IDBacSiTH AS VARCHAR(50)         
,@CDate AS DATETIME        
,@SoTB AS VARCHAR(10)        
,@IDKTV AS VARCHAR(50)         
,@LoaiKQ AS SMALLINT =0        
,@Host AS VARCHAR(10)=''        
,@UserName AS VARCHAR(10)=''     
--add 23.01.2015  
,@SoLam AS int=NULL    
,@IDNguoiCat AS VARCHAR(50)=NULL        
,@NgayCat AS DATETIME=NULL        
,@NgayLenLam AS DATETIME=NULL       
,@IDPPNhuom AS VARCHAR(50)=NULL    
,@SoLamHM AS int=NULL
,@SoMauCat AS INT = NULL     
,@GhiChu AS NVARCHAR(2500)  =NULL
--end add 
    
AS        
BEGIN        
 INSERT INTO [dbo].[GPB_KETQUAGPB]        
           ( [SoBN]        
			 ,[Lan]            
			 ,[KQDaiThe]        
			 ,[KQViThe]        
			 ,[KetLuan]          
			 ,[urlHinh]              
			 ,[IDBacSiTH]           
			 ,[CDate]        
			 ,[SoTieuBan]        
			 ,[IDKTV]        
			 ,[LoaiKQ]        
			 ,[Host]        
			 ,[UserName]
			 ,[SoLam]
			 ,[IDNguoiCat]
			 ,[NgayCat]
			 ,[NgayLenLam]
			 ,[IDPPNhuom]      
			 ,SoLamHM
			,SlgMauCat
			,GhiChu
			,[KQDaiThe_Uni]        
			,[KQViThe_Uni]        
			,[KetLuan_Uni]     )        
     VALUES        
           ( @SoBN          
		   ,@Lan              
		   ,@KQDaiThe        
		   ,@KQViThe        
		   ,@KetLuan        
		   ,@urlHinh         
		   ,@IDBacSiTH          
		   ,{fn CURRENT_DATE()} -- "date only"
            ,@SoTB        
            ,@IDKTV        
            ,@LoaiKQ        
            ,HOST_NAME()       
            ,@UserName
			,@SoLam 
			,@IDNguoiCat   
			,@NgayCat  
			,@NgayLenLam    
			,@IDPPNhuom
            ,@SoLamHM 
            ,@SoMauCat
			,@GhiChu
			,@KQDaiThe      
		    ,@KQViThe      
		    ,@KetLuan   )        
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_InsertKQPAP]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
      
-- =============================================      
-- Author:  <Author,,Name>      
-- Create date: <Create Date,,>      
-- Description: <Description,,>      
-- =============================================      
CREATE PROCEDURE [dbo].[usp_GPB_InsertKQPAP]      
 @SoPhieu AS  varchar(20)      
,@SoTieuBan AS varchar(10)      
,@SoHS AS varchar(20)      
,@KetLuan AS nvarchar(2500)      
,@BSTH AS varchar(50)      
,@KTV AS varchar(50)      
,@LoaiBenhPham AS smallint      
,@Host AS varchar(100)      
,@UserName AS varchar(100)      
,@cDate AS datetime      
,@pDate AS datetime      
,@GhiChu  AS nvarchar(2500)  =''
AS      
BEGIN      
  INSERT INTO [dbo].[GPB_KQBENHPAP]      
           ([SoPhieu]      
           ,[SoTieuBan]      
           ,[SoHS]      
           ,[KetLuan]      
           ,[BSTH]      
           ,[KTV]      
           ,[LoaiBenhPham]      
           ,[Host]      
           ,[UserName]      
           ,[cDate]      
           ,[pDate]
           ,[GhiChu])     
     VALUES      
           (@SoPhieu      
           ,@SoTieuBan      
           ,@SoHS      
           ,@KetLuan      
           ,@BSTH      
           ,@KTV      
           ,@LoaiBenhPham      
           ,HOST_NAME()      
           ,@UserName      
           ,{fn CURRENT_DATE()} -- "date only"
           ,{fn CURRENT_TIMESTAMP()}
           ,@GhiChu) --"date & time"      
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_InsertKQPAP_dtl]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_InsertKQPAP_dtl]
@SoTieuBan AS varchar(15)
,@IDBenh AS smallint
,@IDNhomBenh AS smallint
AS
BEGIN
	 INSERT INTO [dbo].[GPB_KQBENHPAP_dtl]
           (SoTieuBan
           ,[IDBenh]
           ,[IDNhomBenh])
     VALUES
           (@SoTieuBan
           ,@IDBenh
           ,@IDNhomBenh)           
  
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_Upd_DaXacNhan]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================    
-- Author:  <Author,,Name>    
-- Create date: <Create Date,,>    
-- Description: <Description,,>    
-- =============================================    
CREATE PROCEDURE [dbo].[usp_GPB_Upd_DaXacNhan]    
@HoTen			NVARCHAR(150)    
,@NamSinh		INT    
,@GioiTinh		BIT    
,@NgayLayMau	VARCHAR(30)    
,@NgayNhan		VARCHAR(30)    
,@ChuanDoan		NVARCHAR(900)    
,@DViChiDinh	NVARCHAR(900)    
,@PTVien		NVARCHAR(50) 
,@DVuCode		VARCHAR(30)    
,@BSiChiDinh	INT    
,@Nghe			NVARCHAR(50)    
,@IDDViGuiMau	NVARCHAR(50) 
,@SoTien		INT
,@DiaChi		NVARCHAR(850)=''    
,@SoTieuBan		VARCHAR(20)    
,@Tuoi			INT =0    
,@ChatBP		NVARCHAR(1050) =''
,@DienThoai		VARCHAR(22) =''
,@NgayGioCDMau	VARCHAR(50)=''    
,@SlgMau		INT =0    
,@DDCoDinhMau	INT =0
,@SoBN			VARCHAR(20)
,@SoHS			VARCHAR(20)
,@SoNhapVien	VARCHAR(20)
,@PPMo			VARCHAR(50)
AS    
BEGIN    
	
UPDATE dbo.GPB_NHANMAU
	SET      
     DVuCode		= @DVuCode
    ,HoTen			= @HoTen
    ,NamSinh		= @NamSinh
    ,GioiTinh		= @GioiTinh
    ,DiaChi			= @DiaChi
    ,Nghe			= @Nghe
    ,NgayLayMau		= @NgayLayMau
    ,NgayNhan		= @NgayNhan
    ,ChuanDoan		= @ChuanDoan   
    ,DViChiDinh		= @DViChiDinh
    ,PTVien			= @PTVien          
    ,BSiChiDinh		= @BSiChiDinh
    ,IDDViGuiMau	= @IDDViGuiMau
    ,SoTien			= @SoTien
    ,Tuoi			= @Tuoi    
    ,ChatBP			= @ChatBP
    ,DienThoai		= @DienThoai
    ,NgayGioCDMau	= @NgayGioCDMau
    ,SlgMau			= @SlgMau
    ,DDCoDinhMau	= @DDCoDinhMau
	,SoHS			= @SoHS
    ,SoBN			= @SoBN
    ,SoNhapVien		= @SoNhapVien
	,PPMo			= @PPMo
WHERE 
	SoTieuBan		= @SoTieuBan

	IF(EXISTS (SELECT SoTieuBan 
				FROM dbo.GPB_KETQUAGPB 
				WHERE SoTieuBan = @SoTieuBan))
	BEGIN
		UPDATE dbo.GPB_KETQUAGPB
		SET SoBN = @SoBN
		WHERE SoTieuBan = @SoTieuBan
    END

    IF(EXISTS (SELECT SoTieuBan 
				FROM dbo.GPB_KQBENHPAP 
				WHERE SoTieuBan = @SoTieuBan))
	BEGIN
		UPDATE dbo.GPB_KQBENHPAP
		SET SoHS = @SoHS
		WHERE SoTieuBan = @SoTieuBan
    END
END    

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_UpdateKQ]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
     
-- =============================================        
-- Author:  <Author,,Name>        
-- Create date: <Create Date,,>        
-- Description: <Description,,>        
-- =============================================        
CREATE PROCEDURE [dbo].[usp_GPB_UpdateKQ]        
 @SoBN		AS VARCHAR(15)         
,@KQDaiThe	AS NVARCHAR(max)        
,@KQViThe	AS NVARCHAR(max)        
,@KetLuan	AS NVARCHAR(max)        
,@urlHinh	AS NVARCHAR(500)        
,@IDBacSiTH AS VARCHAR(50)         
,@CDate		AS DATETIME        
,@SoTieuBan AS VARCHAR(10)        
,@Host		AS VARCHAR(10)=''        
,@UserName	AS VARCHAR(10)=''        
,@Lan		AS SMALLINT   
--add 23.01.2015  
,@SoLam			AS int=0     
,@IDNguoiCat	AS VARCHAR(50)         
,@NgayCat		AS DATETIME= ''        
,@NgayLenLam	AS DATETIME= ''       
,@IDPPNhuom		AS nVARCHAR(50)=''       
,@IDKTV			AS VARCHAR(50)  
,@SoLamHM		AS INT =0
,@SoMauCat		AS INT =0
,@GhiChu		AS NVARCHAR(2500)
--end add  

    
AS        
BEGIN        
         
  UPDATE         
   [GPB_KETQUAGPB]        
   SET               
	[KQDaiThe] = @KQDaiThe        
	,[KQViThe] = @KQViThe        
	,[KetLuan] = @KetLuan            
	,[urlHinh] = @urlHinh              
	,[IDBacSiTH]	= @IDBacSiTH           
	,[CDateUpdate]	= {fn CURRENT_DATE()} 
	,[HostUpdate]	= HOST_NAME()      
	,[UserUpdate]	= @UserName      
	,[SoLam]		= @SoLam 
	,[IDNguoiCat]	= @IDNguoiCat   
	,[NgayCat]		= @NgayCat  
	,[NgayLenLam]	= @NgayLenLam    
	,[IDPPNhuom]	= @IDPPNhuom
	,[IDKTV]		= @IDKTV
	,SoLamHM		= @SoLamHM
	,SlgMauCat		= @SoMauCat
	,GhiChu			= @GhiChu
	,[KQDaiThe_Uni]	= @KQDaiThe
	,[KQViThe_Uni]	= @KQViThe
	,[KetLuan_Uni]	= @KetLuan
  WHERE         
	[SoBN]			= @SoBN          
	AND SoTieuBan	= @SoTieuBan        
	AND Lan			= @Lan      
         
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_UpdateKQPAP]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
      
-- =============================================      
-- Author:  <Author,,Name>      
-- Create date: <Create Date,,>      
-- Description: <Description,,>      
-- =============================================      
CREATE PROCEDURE [dbo].[usp_GPB_UpdateKQPAP]      
 @SoBN   AS VARCHAR(20)       
,@KetLuan  AS NVARCHAR(2500)      
,@BSTH   AS varchar(50)      
,@KTV   AS varchar(50)      
,@LoaiBenhPham AS smallint      
,@Host   AS varchar(100)      
,@UserName  AS varchar(100)      
,@CDate   AS DATETIME      
,@GhiChu  AS NVARCHAR(2500)     ='' 
AS      
BEGIN      
       
  UPDATE       
   [dbo].[GPB_KQBENHPAP]      
  SET       
     [KetLuan]  = @KetLuan        
    ,[BSTH]   = @BSTH         
    ,[KTV]   = @KTV         
    ,[LoaiBenhPham] = @LoaiBenhPham       
    ,[HostUpdate]   = HOST_NAME()         
    ,[UserNameUpdate]  = @UserName        
    ,[cDateUpdate]   = {fn CURRENT_DATE()} -- "date only"
    ,[GhiChu]   = @GhiChu        
  WHERE  SoPhieu = @SoBN      
       
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_UpdateSoMax]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_UpdateSoMax]
@Loai SMALLINT
,@Nam SMALLINT
,@Thang SMALLINT
,@SoMax BIGINT
AS
BEGIN
	UPDATE [dbo].[GPB_SOMAX]
   SET [Nam] = @Nam
      ,[Thang] = @Thang
      ,[SoMax] = @SoMax
 WHERE [LoaiSo] = @Loai
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_UpdateXN]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_UpdateXN]
 @SoBN AS VARCHAR(16)
 ,@SoTB AS VARCHAR(12)
 ,@lan AS SMALLINT
 ,@TinhTrang AS SMALLINT
AS
BEGIN
	UPDATE	
		GPB_NHANMAU
	SET       
		bKetQua1 = @TinhTrang
		,bKetQua2 = @TinhTrang
		,NgayKetQua = {fn curdate()}
	WHERE 
		SoBN = @SoBN  
		AND SoTieuBan  =@SoTB
END

GO
/****** Object:  StoredProcedure [dbo].[usp_ins_User]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_ins_User]
@UserID varchar(50),
@MatKhau varchar(250),
@TenUser nvarchar(80)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	INSERT INTO [dbo].[GPB_User]
           ([UserID]
           ,[MatKhau]
           ,[TenUser])
     VALUES
           (@UserID
           ,@MatKhau
           ,@TenUser
		   )
END

GO
/****** Object:  StoredProcedure [dbo].[usp_upd_User]    Script Date: 12/22/2023 2:23:22 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_upd_User]
@UserID varchar(50),
@MatKhau varchar(250),
@TenUser nvarchar(80)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

   UPDATE [dbo].[GPB_User]
	SET 
		[MatKhau] = @MatKhau
		,[TenUser] = @TenUser
	 WHERE 
		[UserID] = @UserID
	END

GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "GPB_KQBENHPAP"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 220
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
      Begin ColumnWidths = 9
         Width = 284
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'View_1'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'View_1'
GO
