using DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.DAO;
using DAL;

namespace BLL
{
    public class EmployeeBLL
    {
        public static void addEmployee(EMPLOYEE employee)
        {
            EmployeeDAO.addEmployee(employee);
        }

        public static void DeleteEmployee(int employeeID)
        {
            EmployeeDAO.DeleteEmployee(employeeID);
        }

        public static EmployeeDTO getAll()
        {
            EmployeeDTO dto = new EmployeeDTO();
            dto.Departments = DepartmentDAO.getDepartments();
            dto.Positions = PositionDAO.getPositions();
            dto.Employees = EmployeeDAO.getEmployees();
            return dto;
        }

        public static List<EMPLOYEE> GetEmployees(int v, string text)
        {
            return EmployeeDAO.getEmployees(v, text);
        }

        public static bool isUnique(int v)
        {
            List<EMPLOYEE> list = EmployeeDAO.GetUsers(v);
            if (list.Count > 0)
            {
                return false;

            }
            else return true;

        }

        public static void updateEmployee(EMPLOYEE employee)
        {
            EmployeeDAO.updateEmployee(employee);
        }
    }
}
