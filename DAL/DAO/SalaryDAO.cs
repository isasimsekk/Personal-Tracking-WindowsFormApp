using DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DAO
{
    public class SalaryDAO : EmployeeContext
    {
        public static void addSalary(SALARY salary)
        {
            try
            {
                db.SALARies.InsertOnSubmit(salary);
                db.SubmitChanges();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static void deleteSalary(int salaryID)
        {
            try
            {
                SALARY s = db.SALARies.First(x => x.ID == salaryID);
                db.SALARies.DeleteOnSubmit(s);
                db.SubmitChanges();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static List<MONTH> getMonths()
        {
           return db.MONTHs.ToList();
        }

        public static List<SalaryDetailDTO> getSalaries()
        {
            List<SalaryDetailDTO> Salarylist = new List<SalaryDetailDTO>();

            var lsit = (from s  in db.SALARies
                        join e in db.EMPLOYEEs on s.EmployeeID equals e.ID
                        join m in db.MONTHs on s.MonthID equals m.ID
                        select new
                        {
                            UserNo = e.UserNo,
                            name = e.Name,
                            surname = e.Surname,
                            EmployeeID = s.EmployeeID,
                            amount = s.Amount,
                            year = s.Year,
                            monthName = m.MonthName,
                            monthID = s.MonthID,
                            salaryID = s.ID,
                            departmentID = e.DepartmentID,
                            positionID = e.PositionID
                        }).OrderBy(x => x.year).ToList();

            foreach (var item in lsit)
            {
                SalaryDetailDTO dto = new SalaryDetailDTO();

                dto.UserNo = item.UserNo;
                dto.SalaryID = item.salaryID;
                dto.Name = item.name;
                dto.Surname = item.surname;
                dto.DepartmentID = item.departmentID;
                dto.PositionID = item.positionID;
                dto.EmployeeID = item.EmployeeID;
                dto.SalaryAmount = item.amount;
                dto.SalaryYear = item.year;
                dto.MonthName = item.monthName;
                dto.MonthID = item.monthID;
                dto.SalaryID = item.salaryID;
                dto.OldSalary = item.amount;

                Salarylist.Add(dto);
            }
            
            
            return Salarylist;
        }

        public static void updateSalary(SALARY salary)
        {
            try
            {
                SALARY s = db.SALARies.First(x => x.ID == salary.ID);
                s.Amount = salary.Amount;
                s.Year = salary.Year;
                s.MonthID = salary.MonthID;

                db.SubmitChanges();

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
