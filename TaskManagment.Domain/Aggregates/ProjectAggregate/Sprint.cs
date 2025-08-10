

using System.Net.WebSockets;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TaskManagment.Domain.Common;

namespace TaskManagment.Domain.Aggregates.ProjectAggregate
{
    public class Sprint : BaseEntity
    {
        public string ? SprintTitle { get; private set; }
        public string ? SprintDescription { get; private set; }
        public DateTime ? StartDate {  get; private set; }
        public DateTime ? EndDate { get; private set; }
        public int ProjectId { get; private set; }

        public List<Tasks> _tasks { get; private set; } = new List<Tasks>();
        public Project? _projects { get; private set; }



        #region Sprints
        private Sprint() { }

        internal Sprint(string sprintTitle, string sprintDescription, DateTime? startDate, DateTime? endDate)
        {
            SprintTitle = sprintTitle;
            SprintDescription = sprintDescription;
            StartDate = startDate;
            EndDate = endDate;
        }

        public void EditSprintInfo(int sprintId, string ? sprintTitle, string ? sprintDescription, DateTime ? startDate, DateTime ? endDate)
        {
            Id = sprintId;
            SprintTitle = sprintTitle;
            SprintDescription = sprintDescription;
            StartDate = startDate;
            EndDate = endDate;
        }

        #endregion


        #region Tasks
        public void AddTask(Tasks task)
        {
            _tasks?.Add(task);
        }

        public void EditTaskInfo(string taskTitle, string taskDescription, string taskDuration, int developerId, int sprintId , int taskId)
        {
            var editTaskInfo = _tasks?.FirstOrDefault(s => s.Id == taskId);
            if (editTaskInfo != null)
            {
                editTaskInfo.EditTaskInfo(taskTitle, taskDescription, taskDuration, sprintId, developerId);
            }
        }

        public void RemoveTask(int taskId)
        {
            Console.WriteLine($"Removing task with ID: {taskId}");

            Console.WriteLine("Task IDs in sprint:");
            foreach (var task in _tasks)
            {
                Console.WriteLine(task.Id);
            }

            var taskToRemove = _tasks?.FirstOrDefault(t => t.Id == taskId);

            if (taskToRemove != null)
            {
                _tasks?.Remove(taskToRemove);
                Console.WriteLine("Task removed successfully.");
            }
            else
            {
                Console.WriteLine("Task not found in sprint");
            }
        }

        #endregion

    }
}
