using ChatService.Data;
using ChatService.Entities;
using ChatService.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ChatService.Repositories;
public class EfRepositoryChatRoom : EfRepositoryMessage<ChatRoom>
{
    public EfRepositoryChatRoom(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public override async Task<ChatRoom> AddAsync(ChatRoom room, CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.AddAsync(room, cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException postgresException
                  && postgresException.SqlState == PostgresErrorCodes.UniqueViolation
                  && postgresException.ConstraintName == "IX_chat_room_room_name")
        {
            throw new RoomAlreadyExistsException("Room with this name already exists.");
        }
    }
}
