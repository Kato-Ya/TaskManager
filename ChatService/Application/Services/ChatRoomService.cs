using Ardalis.Specification;
using ChatService.Dto;
using ChatService.Entities;
using ChatService.Exceptions;
using ChatService.Interfaces;
using ChatService.Specifications;

namespace ChatService.Services;
public class ChatRoomService : IChatRoomService
{
    private readonly IRepositoryBase<ChatRoom> _repository;
    private readonly IRepositoryBase<ChatMessage> _messageRepository;

    public ChatRoomService(IRepositoryBase<ChatRoom> repository, IRepositoryBase<ChatMessage> messageRepository)
    {
        _repository = repository;
        _messageRepository = messageRepository;
    }

    public async Task<IEnumerable<ChatRoomDto>> GetUserRoomsAsync(int userId)
    {
        return await _repository.ListAsync(new ChatRoomByUserSpecification(userId));
    }

    public async Task<ChatRoomDto> CreateRoomAsync(CreateChatRoomDto createChatRoomDto, int userId)
    {
        if (userId <= 0)
        {
            throw new ArgumentException("Invalid user id.");
        }

        var roomName = ChatRoom.ValidateRoomName(createChatRoomDto.RoomName);

        var hasHistory = await _messageRepository.AnyAsync(new GroupMessageByRoomSpecification(roomName));
        if (hasHistory)
        {
            throw new RoomAlreadyExistsException("Room with this name already exists.");
        }

        var room = new ChatRoom
        {
            RoomName = roomName,
            OwnerId = userId,
            ChatRoomMembers = new List<ChatRoomMember>
            {
                new ChatRoomMember
                {
                    UserId = userId
                }
            }
        };

        await _repository.AddAsync(room);

        return new ChatRoomDto
        {
            Id = room.Id,
            RoomName = room.RoomName,
            OwnerId = room.OwnerId
        };
    }
}
