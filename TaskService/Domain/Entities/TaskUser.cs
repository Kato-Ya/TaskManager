using TaskService.Interfaces;

namespace TaskService.Entities;

public class TaskUser
{
    public TaskUser() { }

    public TaskUser(ITaskUserData dto)
    {
        Id = dto.Id;
        TaskId = dto.TaskId;
        UserId = dto.UserId;
    }
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }

    public Tasks? Task { get; set; }
}
