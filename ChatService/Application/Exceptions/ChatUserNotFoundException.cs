namespace ChatService.Exceptions;

public class ChatUserNotFoundException : Exception
{
    public ChatUserNotFoundException(string message) : base(message)
    {
    }
}
