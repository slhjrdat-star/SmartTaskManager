
using System.Threading.Tasks;

namespace SmartTaskManager
{
    public class User 
    {
        public int Id { get; set; }

        private string _Name { get; set; }
        public string Name
        {

            get
            {
                return _Name;
            }

            set 
            {
                if (value.Length < 3)
                {
                    throw new InvalidOperationException(" Invalid Name");
                }
                _Name = value;
            }
        
        
        }
        private string _Email { get; set; }
        public string Email 
        {
            get 
            { 
                return _Email;
            }
            set
            {
            if (Email.Contains("@") && Email.Contains("."))
                {
                    _Email = value;
                }
                else {  throw new InvalidOperationException("InValid Email"); }

                   
            }
        

        }
        public List<User>? Users { get; set; } = new List<User>();

        public List<TaskApp>? UserTasks { get; set; } = new List<TaskApp>();

        //-------------------------Methods---------------------------------------------

        //1)
        public void AddTask(User users)
        {

            Users.Add(users);
        }
        //2)
        public void AddUserTask(TaskApp task)
        {

            UserTasks.Add(task);
        }
        //3)
        public void RemoveUserTask(TaskApp task)

        {
            UserTasks.Remove(task);
        }

        //4)
        public string GetActiveUserTasks()
        {

            var r2 = new List<string>();

            foreach (var item in UserTasks)
            {
                if (item.StatusValue != TaskApp.Status.Done)
                { 
                r2.Add(item.Title);
                }

            }


            if (r2.Count == 0)
                throw new InvalidOperationException("No Tasks Ends yet");

            return string.Join(", ", r2);
        }
    
    
    
    
    }

}  

