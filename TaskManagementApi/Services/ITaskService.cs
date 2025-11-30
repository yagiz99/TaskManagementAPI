namespace TaskManagementApi.Services
{
    public interface ITaskService
    {
        // 1. Get All Tasks
        IEnumerable<TaskManagementApi.Models.Task> GetAll();

        // 2. Get Task By Id
        TaskManagementApi.Models.Task? GetById(int id);

        // 3. Create Task
        TaskManagementApi.Models.Task Create(TaskManagementApi.Models.Task newTask);

        // 4. Update Task 
        bool Update(TaskManagementApi.Models.Task updatedTask);

        // 5. Delete Task 
        bool Delete(int id);
    }
}