

namespace SmartTaskManager
{
    public class HomeTask : TaskApp
    {
        public HomeTask(int id, string title, string description, DateTime dueDate) : base(id, title, description, dueDate)
        {
        }

        public string Room { get; set; }
    }
}
