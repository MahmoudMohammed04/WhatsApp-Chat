using Microsoft.EntityFrameworkCore;
using MVC_Project2.Context;
using MVC_Project2.Models.Enums;
using MVC_Project2.Models.JobModels;

namespace MVC_Project2.Managers.Users
{
    public class ConnectionManager
    {
        private readonly ContextApp _context;

        public ConnectionManager(ContextApp context)
        {
            _context = context;
        }


        public async Task<(UserConnection, UserConnection)> AddConnection(int sender, int receiver)
        {
            var senderConnection = await _context.UserConnections.FirstOrDefaultAsync(c => c.UserId == sender && c.ConnectedId == receiver);
            var receiverConnection = await _context.UserConnections.FirstOrDefaultAsync(c => c.UserId == receiver && c.ConnectedId == sender);

            if(senderConnection == null )
            {
                senderConnection = new UserConnection { UserId = sender, ConnectedId = receiver, ConnectionState = ConnectStateEnum.accepted };
                _context.UserConnections.Add(senderConnection);
            }

            if (receiverConnection == null)
            {
                receiverConnection = new UserConnection { UserId = receiver, ConnectedId = sender, ConnectionState = ConnectStateEnum.pending };
                _context.UserConnections.Add(receiverConnection);
            }
            
            await _context.SaveChangesAsync();
            return (senderConnection, receiverConnection);
        }

        public async Task DeleteConnection(int sender, int receiver)
        {
            var senderConnection = await _context.UserConnections.FirstOrDefaultAsync(c => c.UserId == sender && c.ConnectedId == receiver);
            var receiverConnection = await _context.UserConnections.FirstOrDefaultAsync(c => c.UserId == receiver && c.ConnectedId == sender);

            if (senderConnection is not null)              
                _context.UserConnections.Remove(senderConnection);
 

            if (receiverConnection is not null)
                _context.UserConnections.Remove(receiverConnection);
            
          
            await _context.SaveChangesAsync();
        }

        public async Task<IManagerResult<UserConnection?>> UpdateConnection(int senderId, int receiver,ConnectStateEnum state)
        {
            var sender = _context.Users.FirstOrDefault(u => u.Id == senderId);
            if (sender == null) return new ManagerResult<UserConnection?>("Sender not found",ErrorType.NotFound);

            var connection = await _context.UserConnections.FirstOrDefaultAsync(c => c.UserId == senderId && c.ConnectedId == receiver);
            if (connection == null) return new ManagerResult<UserConnection?>("Connection not found",ErrorType.NotFound);

            connection.ConnectionState = state;
            await _context.SaveChangesAsync();
            return new ManagerResult<UserConnection?>(connection);
        }

        

        public async Task<List<UserDTO>> GetConnections(int userId,string domain, int page,ConnectStateEnum state = ConnectStateEnum.accepted,int pageSize=15)
        {
            var Users = new List<UserDTO>();

            Users = await _context.UserConnections
                .Where(u => u.UserId == userId && u.ConnectionState == state)
                .Join(_context.Users,
                us => us.ConnectedId,
                u => u.Id, (us, u) => new { us, u })
                .Select(u => new UserDTO
                {
                    Id = u.u.Id,
                    UserName = u.u.UserName,
                    AvatarImage = $"{domain}/{u.u.AvatarImage}" ?? $"{domain}/avatars/user-png-33842.png",
                    ConnectionStatus = u.us.ConnectionState
                    
                })
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Users;
        }

    }
}
