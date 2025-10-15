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
    public class TaskBLL
    {
        public static void addTask(TASK task)
        {
            TaskDAO.addTask(task);
        }

        public static void approveTask(int taskID, bool isAdmin)
        {
            TaskDAO.approveTask(taskID, isAdmin);
        }

        public static void deleteTask(int taskID)
        {
            TaskDAO.deleteTask(taskID);
        }

        public static TaskDTO getAll()
        {
            TaskDTO taskdto = new TaskDTO();
            taskdto.Employees = EmployeeDAO.getEmployees();
            taskdto.Departments = DepartmentDAO.getDepartments();
            taskdto.Positions = PositionDAO.getPositions();
            taskdto.TaskStates = TaskDAO.GettaskStates();
            taskdto.Tasks = TaskDAO.getTasks();
            return taskdto;
        }

        public static void updateTask(TASK task)
        {
           TaskDAO.updateTask(task);    
        }
    }
}
