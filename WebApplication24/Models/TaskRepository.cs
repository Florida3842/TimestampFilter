using System.Threading.Tasks;

namespace WebApplication24.Models
{
    public class TaskRepository
    {
        private List<Task> _tasks;
        public TaskRepository()
        {
            _tasks = new List<Task>()
            {
                new Task
                {
                    Id = 1,
                    Name = "Buy a cat",
                    Description = "Test",
                    Timestamp = DateTime.Now
                },
                new Task
                {
                    Id = 2,
                    Name = "Buy a dog",
                    Description = "Test1",
                    Timestamp = DateTime.Now,
                }
            };
            
        }

        public IEnumerable<Task> GetAllTasks()
        {
            return _tasks;
        }

        public Task GetTask(int taskId) 
        {
            return _tasks.FirstOrDefault(e => e.Id == taskId);
        }
        public void UpdateTask(Task task)
        {
            var currentTask = _tasks.FirstOrDefault(e => e.Id == task.Id);
            if (currentTask != null)
            {
                currentTask.Name = task.Name;
                currentTask.Description = task.Description;

                if(task.Timestamp > DateTime.MinValue) 
                { 
                    currentTask.Timestamp = task.Timestamp;
                }
            }
        }
    }

}
