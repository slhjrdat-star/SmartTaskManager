

namespace SmartTaskManager
{
    public class WorkTask : TaskApp
    {
        public WorkTask(int id, string title, string description, DateTime dueDate) : base(id, title, description, dueDate)
        {
        }

        public string Company { get; set; }
    }
}
