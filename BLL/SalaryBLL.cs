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
    public class SalaryBLL
    {
        public static void addSalary(SALARY salary, bool control)
        {
            SalaryDAO.addSalary(salary);
            if (control)
            {
                EmployeeDAO.updateEmployeeFromSalary(salary.EmployeeID, salary.Amount);
            }
        }

        public static void deleteSalary(int salaryID)
        {
            SalaryDAO.deleteSalary(salaryID);
        }

        public static SalaryDTO getAll()
        {
            SalaryDTO dto = new SalaryDTO();
            dto.Employees = EmployeeDAO.getEmployees();
            dto.Departments = DepartmentDAO.getDepartments();
            dto.Positions = PositionDAO.getPositions();
            dto.Months = SalaryDAO.getMonths();
            dto.Salaries = SalaryDAO.getSalaries();

            return dto;
        }

        public static void updateSalary(SALARY salary, bool control)
        {
            SalaryDAO.updateSalary(salary);

            if(control)
            {
                EmployeeDAO.updateEmployeeFromSalary(salary.EmployeeID, salary.Amount);
            }
        }
    }
}
