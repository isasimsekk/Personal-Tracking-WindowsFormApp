using DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DAO
{
    public class EmployeeDAO : EmployeeContext
    {
        public static void addEmployee(EMPLOYEE employee)
        {
			try
			{
				db.EMPLOYEEs.InsertOnSubmit(employee);
				db.SubmitChanges();
			}
			catch (Exception ex)
			{

				throw ex;
			}
        }

        public static void DeleteEmployee(int employeeID)
        {
            try
            {
                EMPLOYEE emp = db.EMPLOYEEs.First(x => x.ID == employeeID);
                db.EMPLOYEEs.DeleteOnSubmit(emp);
                db.SubmitChanges();

                /*
                List<TASK> tasks = db.TASKs.Where(x => x.EmployeeID == employeeID).ToList();
                db.TASKs.DeleteAllOnSubmit(tasks);
                db.SubmitChanges();
                List<SALARY> salaries = db.SALARies.Where(x => x.EmployeeID == employeeID).ToList();
                db.SALARies.DeleteAllOnSubmit(salaries);
                db.SubmitChanges();
                List<PERMISSION> permisions = db.PERMISSIONs.Where(x => x.EmployeeID == employeeID).ToList();
                db.PERMISSIONs.DeleteAllOnSubmit(permisions);
                db.SubmitChanges();
                */
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static List<EmployeeDetailDTO> getEmployees()
        {
            List <EmployeeDetailDTO> EmployeeList = new List<EmployeeDetailDTO>();
            var list = (from e in  db.EMPLOYEEs
                        join d in db.DEPARTMENTs on e.DepartmentID equals d.ID
                        join p in db.POSITIONs on e.PositionID equals p.ID
                        select new
                        {
                            UserNo = e.UserNo,
                            Name = e.Name,
                            Surname = e.Surname,
                            EmployeeID = e.ID,
                            Password = e.Password,
                            DepartmentName = d.DepartmentName,
                            PositionName = p.PositionName,
                            DepartmentID = d.ID,
                            PositionID = p.ID,
                            isAdmin = e.isAdmin,
                            Address = e.Adress,
                            Salary = e.Salary,
                            ImagePath = e.ImagePath,
                            BirthDay = e.BirthDay,
                        }).OrderBy(x=>x.UserNo).ToList();

            foreach (var item in list) { 
                EmployeeDetailDTO dto = new EmployeeDetailDTO();
                dto.UserNo = item.UserNo;
                dto.Name = item.Name;
                dto.Surname = item.Surname;
                dto.EmployeeID = item.EmployeeID;
                dto.Passworrd = item.Password;
                dto.DepartmentName = item.DepartmentName;
                dto.PositionName = item.PositionName;
                dto.DepartmentID = item.DepartmentID;
                dto.PositionID = item.PositionID;
                dto.isAdmin = item.isAdmin;
                dto.Salary = item.Salary;
                dto.ImagePath = item.ImagePath;
                dto.BirthDay = item.BirthDay;
                dto.Address = item.Address;

                EmployeeList.Add(dto);  
            }

            return EmployeeList;
        }

        public static List<EMPLOYEE> getEmployees(int v, string text)
        {
            try
            {
                List<EMPLOYEE> list = db.EMPLOYEEs.Where(x => x.UserNo == v && x.Password == text).ToList();
                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<EMPLOYEE> GetUsers(int v)
        {
           return db.EMPLOYEEs.Where(x=>x.UserNo == v).ToList();
        }

        public static void updateEmployee(EMPLOYEE employee)
        {
            try
            {
                EMPLOYEE emp = db.EMPLOYEEs.First(x => x.ID == employee.ID);
                emp.UserNo = employee.UserNo;
                emp.Name = employee.Name;   
                emp.Surname = employee.Surname;
                emp.isAdmin = employee.isAdmin;
                emp.Password = employee.Password;
                emp.Adress = employee.Adress;
                emp.BirthDay = employee.BirthDay;
                emp.DepartmentID = employee.DepartmentID;
                emp.PositionID = employee.PositionID;
                emp.ImagePath = employee.ImagePath;
                emp.Salary = employee.Salary;
                db.SubmitChanges();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static void updateEmployee(POSITION position)
        {
            List<EMPLOYEE> list = db.EMPLOYEEs.Where(x => x.PositionID == position.ID).ToList();
            foreach (var item in list)
            {
                item.DepartmentID = position.DepartmentID;
            }
            db.SubmitChanges();
        }

        public static void updateEmployeeFromSalary(int employeeID, int amount)
        {
            try
            {
                EMPLOYEE emp = db.EMPLOYEEs.First(x => x.ID == employeeID);
                emp.Salary = amount;

                db.SubmitChanges();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
