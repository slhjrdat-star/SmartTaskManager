

namespace SmartTaskManager
{
    public class StudyTask : TaskApp
    {
        public StudyTask(int id, string title, string description, DateTime dueDate) : base(id, title, description, dueDate)
        {
        }

        public string Subject {  get; set; }
    }
}
