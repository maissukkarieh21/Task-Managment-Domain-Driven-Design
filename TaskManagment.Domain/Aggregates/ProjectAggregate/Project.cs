using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Common;

namespace TaskManagment.Domain.Aggregates.ProjectAggregate
{
    public class Project : BaseEntity , IAggregateRoot
    {
        public string ? ProjectName { get; private set; }
        public string ? ProjectDescription { get; private set; }

        public List<Sprint>? _sprints;

        public IReadOnlyCollection<Sprint> ?Sprints => _sprints;



        #region ProjectMethods
        private Project() 
        {
            _sprints = new List<Sprint>();
        }

        public Project(int projectId,string? projectName, string? projectDescription)
        {
            Id = projectId;
            ProjectName = projectName;
            ProjectDescription = projectDescription;
        }

        public void DeleteProject(int projectId)
        {
            var deleteProjact = _sprints?.SingleOrDefault(s => s.ProjectId == projectId);
            _sprints?.Remove(deleteProjact);
        }

        public void EditProjectInfo(int projectId, string? projectName, string? projectDescription)
        {
            Id = projectId;
            ProjectName = projectName;
            ProjectDescription = projectDescription;
        }
        #endregion


        #region SprintMethods
        public void AddSprint(string sprintTitle , string sprintDescription , DateTime ? startDate , DateTime ? endDate) 
        {
            var addSprint = new Sprint(sprintTitle, sprintDescription, startDate, endDate);
            _sprints?.Add(addSprint);
        }

        public void EditSprintInfo (int sprintId , string ? sprintTitle, string ? sprintDescription, DateTime ? startDate, DateTime ? endDate)
        {
            var getSprintId = _sprints?.SingleOrDefault(s => s.Id == sprintId);
            if (getSprintId != null)
            {
                getSprintId.EditSprintInfo(sprintId, sprintTitle, sprintDescription,startDate, endDate);
            }
        }

        public void DeleteSprint(int sprintId)
        {
            var getSprintId = _sprints?.FirstOrDefault(s => s.Id == sprintId);

            if (getSprintId != null)
            {
                _sprints?.Remove(getSprintId);
            }
            else
            {
                Console.WriteLine($"Sprint with ID {sprintId} not found.");
            }
        }

        #endregion


        #region TaskMethods

        public void AddTask(int sprintId, Tasks task)
        {
            var sprint = _sprints?.FirstOrDefault(s => s.Id == sprintId);
            sprint?.AddTask(task);
        }

        public void EditTaskInfo( string taskTitle, string taskDescription, string taskDuration, int sprintId, int developerId , int taskId)
        {
            var sprint = _sprints?.SingleOrDefault(s => s.Id == sprintId);
            if (sprint != null)
            {
                sprint.EditTaskInfo(taskTitle, taskDescription, taskDuration, sprintId, developerId, taskId);
            }
        }

        public void RemoveTaskFromSprint(int sprintId, int taskId)
        {
            var sprint = _sprints?.FirstOrDefault(s => s.Id == sprintId);

            if (sprint != null)
            {
                sprint.RemoveTask(taskId);
            }
            else
            {
                Console.WriteLine("sprintnot fount in project");
            }
        }

        #endregion

    }
}
