using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.DAO;

namespace BLL
{
    public class DepartmentBLL
    {
        public static void AddDepartment(DEPARTMENT department)
        {
            DepartmentDAO.AddDepartment(department);
        }

        public static void deleteDepartment(int ID)
        {
            DepartmentDAO.deleteDepartment(ID);
        }

        public static List<DEPARTMENT> getDepartments()
        {
            return DepartmentDAO.getDepartments();
        }

        public static void UpdateDepartment(DEPARTMENT department)
        {
            DepartmentDAO.updateDepartment(department);
        }
    }
}
