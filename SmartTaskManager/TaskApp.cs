
using System.Threading.Tasks;

namespace SmartTaskManager
{
    public class TaskApp
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime DueDate { get; set; }

        public enum Status
        {
            Pending ,
            InProgress,
            Done,
        }
        public Status StatusValue { get; private set; } = Status.Pending;

        public List<TaskApp> Tasks { get; set; } = new List<TaskApp>();


        public TaskApp(int id, string title, string description, DateTime dueDate)
        {
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;



        }

        //-------------------------------------------Methods--------------------------------------

        //(1)
        public void MarkAsDone()
        {

            StatusValue = Status.Done;
        }
        //(2)
        public void AddTask(TaskApp task)
        {

            Tasks.Add(task);
        }
        //(3)
        public List<string> ListAllTasks()
        {
            var r = new List<string>();

            foreach (var item in Tasks)
            {
                r.Add(item.Title);
            }
            return r;
        }

        public string ShowTaskInfo(string inputTitle)
        {
            foreach (var item in Tasks)
            {
                if (item.Title == inputTitle) 
                {
                    return $"Task ID: {item.Id}\n" +
                           $"Title: {item.Title}\n" +
                           $"Description: {item.Description}\n" +
                           $"Due Date: {item.DueDate.ToShortDateString()}\n" +
                           $"Status: {item.StatusValue}";
                }
            }

            return "No results found";
        }
    }
}
        
