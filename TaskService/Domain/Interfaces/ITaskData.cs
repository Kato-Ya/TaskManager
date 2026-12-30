namespace TaskService.Interfaces;
public interface ITaskData
{
    int Id { get; }
    string Title { get; }
    string? Description { get; }
    string Status { get; }
    string Priority { get; }
}
