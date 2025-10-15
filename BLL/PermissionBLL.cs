using DAL;
using DAL.DAO;
using DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PermissionBLL
    {
        public static void addPermission(PERMISSION permission)
        {
            PermissionDAO.addPermission(permission);
        }

        public static void deletePermission(int permissionID)
        {
            PermissionDAO.deletePermission(permissionID);
        }

        public static PermissionDTO getALl()
        {
            PermissionDTO dto = new PermissionDTO();
            dto.departments = DepartmentDAO.getDepartments();   
            dto.positions = PositionDAO.getPositions();
            dto.states = PermissionDAO.getStates();
            dto.permissions = PermissionDAO.getPermissions();
            return dto;

        }

        public static void updatePermission(PERMISSION permission)
        {
            PermissionDAO.updatePermission(permission);
        }

        public static void updatePermission(int permissionID, int approved)
        {
           PermissionDAO.updatePermission(permissionID, approved);
        }
    }
}
