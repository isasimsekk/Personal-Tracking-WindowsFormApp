using DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DAO
{
    public class PositionDAO : EmployeeContext
    {
        public static void addPosition(POSITION position)
        {
			try
			{
				db.POSITIONs.InsertOnSubmit(position);
				db.SubmitChanges(); 
			}
			catch (Exception ex)
			{

				throw ex;
			}
        }

        public static void deletePosition(int ID)
        {
			try
			{
				POSITION ps = db.POSITIONs.First(x => x.ID == ID);
				db.POSITIONs.DeleteOnSubmit(ps);
				db.SubmitChanges();
            }
			catch (Exception ex)
			{

				throw ex;
			}
        }

        public static List<PositionDTO> getPositions()
        {
			try
			{
				var list = (from p in db.POSITIONs
							join d in db.DEPARTMENTs on p.DepartmentID equals d.ID
							select new
							{
								positionID = p.ID,
								positionName = p.PositionName,
								departmentName = d.DepartmentName,
								departmentID = p.DepartmentID
							}).OrderBy(x => x.positionID).ToList();	

				List<PositionDTO> positionlist = new List<PositionDTO>();
				foreach (var item in list) { 
					PositionDTO dto = new PositionDTO();
					dto.ID = item.positionID;
					dto.PositionName = item.positionName;
                    dto.DepartmentName = item.departmentName;
                    dto.DepartmentID = item.departmentID;
					positionlist.Add(dto);
				}
				return positionlist;
			}
			catch (Exception ex)
			{

				throw ex;
			}
        }

        public static void updatePosition(POSITION position)
        {
			try
			{
				POSITION ps = db.POSITIONs.First(x => x.ID == position.ID);
				ps.PositionName = position.PositionName;
				ps.DepartmentID = position.DepartmentID;
				db.SubmitChanges();
			}
			catch (Exception ex)
			{

				throw ex;
			}
        }
    }
}
