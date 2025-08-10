using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Common;

namespace TaskManagment.Domain.Aggregates.ProjectAggregate
{
    public class Tasks : BaseEntity
    {
        public string ? TaskTitle { get; private set; }
        public string? TaskDescription { get; private set; }
        public string? TaskDuration { get; private set; }
        public int SprintId { get; private set; }
        public Sprint ? Sprint { get; private set; }
        public int DeveloperId { get; private set; }
        private Tasks() { }


        public Tasks(string taskTitle, string taskDescription, string taskDuration, int sprintId, int developerId)
        {
            TaskTitle = taskTitle;
            TaskDescription = taskDescription;
            TaskDuration = taskDuration;
            DeveloperId = developerId;
            SprintId = sprintId;
        }

        public void EditTaskInfo( string taskTitle, string taskDescription, string taskDuration, int developerId, int sprintId)
        {
            TaskTitle = taskTitle;
            TaskDescription = taskDescription;
            TaskDuration = taskDuration;
            SprintId = sprintId;
            DeveloperId = developerId;
        }
    }
}
