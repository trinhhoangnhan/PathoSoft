using System;
using DAO;
using DTO;

namespace BUS
{
    public class CopyUserPermissionBus
    {
        private readonly CopyUserPermissionDao _dao;

        public CopyUserPermissionBus()
        {
            _dao = new CopyUserPermissionDao();
        }

        public bool ValidateCopy(CopyUserPermissionDto dto, out string message)
        {
            message = string.Empty;
            if (dto == null)
            {
                message = "D? li?u copy không h?p l?.";
                return false;
            }

            if (dto.SourceUserID <= 0 || dto.TargetUserID <= 0)
            {
                message = "Ch?a ch?n user ngu?n ho?c user ?ích.";
                return false;
            }

            if (dto.SourceUserID == dto.TargetUserID)
            {
                message = "User ngu?n và user ?ích không ???c trùng nhau.";
                return false;
            }

            if (!dto.CopyFunctionPermission && !dto.CopyActionPermission)
            {
                message = "Ch?a ch?n lo?i quy?n c?n copy.";
                return false;
            }

            return true;
        }

        public int ExecuteCopy(CopyUserPermissionDto dto)
        {
            if (!ValidateCopy(dto, out string error))
            {
                throw new InvalidOperationException(error);
            }

            return _dao.CopyPermissions(dto);
        }
    }
}
