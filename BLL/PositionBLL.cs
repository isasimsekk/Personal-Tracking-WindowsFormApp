using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.DAO;
using DAL.DTO;

namespace BLL
{
    public class PositionBLL
    {
        public static void AddPosition(POSITION position)
        {
            PositionDAO.addPosition(position);
        }

        public static void deletePosition(int ID)
        {
            PositionDAO.deletePosition(ID);
        }

        public static List<PositionDTO> getPositions()
        {
            return PositionDAO.getPositions();
        }

        public static void updatePosition(POSITION position, bool control)
        {
            PositionDAO.updatePosition(position);

            if (control)
                EmployeeDAO.updateEmployee(position);
        }
    }
}
