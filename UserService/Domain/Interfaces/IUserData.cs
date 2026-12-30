namespace UserService.Interfaces;
public interface IUserData
{
    int Id { get; }
    string Username { get; }
    string Email { get; }
    string State { get; }
}
