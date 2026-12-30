namespace ChatService.Entities;
public class ChatRoom
{
    public static string ValidateRoomName(string? name)
    {
        var roomName = name?.Trim();
        if (string.IsNullOrWhiteSpace(roomName) || roomName.Length > 50)
        {
            throw new ArgumentException("Room name must contain between 1 and 50 characters.");
        }

        if (roomName.Contains('/') || roomName.Contains('\\') 
                                   || roomName == "." || roomName == ".."
                                   || roomName.Any(char.IsControl))
        {
            throw new ArgumentException("Room name contains invalid characters.");
        }

        if (string.Equals(roomName, "global", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The room name 'global' is reserved.");
        }

        return roomName;
    }

    public int Id { get; set; }
    public string RoomName { get; set; } = null!;
    public int? OwnerId { get; set; }
    public ICollection<ChatRoomMember> ChatRoomMembers { get; set; } = new List<ChatRoomMember>();
}
