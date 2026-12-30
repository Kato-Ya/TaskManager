namespace TaskService.Interfaces;
public interface ITaskUserData
{
    int Id { get; }
    int TaskId { get; }
    int UserId { get; }
}
