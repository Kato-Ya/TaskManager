using TaskService.Interfaces;

namespace TaskService.Dto;
public class TaskUserDto : ITaskUserData
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
}
