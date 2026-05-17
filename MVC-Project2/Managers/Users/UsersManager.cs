using Microsoft.EntityFrameworkCore;
using MVC_Project2.Context;
using MVC_Project2.Extentions;
using MVC_Project2.Models.Enums;
using MVC_Project2.Models.JobModels;

namespace MVC_Project2.Managers.Users
{
    public class UsersManager
    {
        private readonly ContextApp _context;
        public UsersManager( ContextApp context)
        {
            _context = context;
        }

        public async Task<List<UserDTO>> SearchUsers(
            int UserId,
            int page,
            string Name,
            int? Role,
            List<int> CategoryIds,
            int? LocationId,
            string domain,
            int pageSize = 15)
        {

            if(page < 1) page = 1;


            List<UserDTO> users = new List<UserDTO>();

            var query = _context.Users.AsQueryable();
            
            query = query
                .WhereIf(Name != null, x => x.UserName.Contains(Name))
                .WhereIf(Role is not null and  > 0, user => _context.UserRoles.Any(userR => userR.UserId == user.Id && userR.RoleId == Role))
                .WhereIf(CategoryIds is not null and { Count: > 0 }, x => x.Categorys.Any(x => CategoryIds.Contains(x.categoryId)))
                .WhereIf(LocationId is not null and > 0, x => x.LocationId == LocationId);

            users = await query.Where(x => x.Id != UserId).Skip((page - 1) * pageSize).Take(pageSize)
                .Select(x=> new UserDTO
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    AvatarImage = $"{domain}/{x.AvatarImage}",
                    ConnectionStatus = x.ReceivedConnections.Where(x => x.UserId == UserId).FirstOrDefault().ConnectionState
                })
                .ToListAsync();

            return users;
        }
    }

    public class UserReciver
    {
        public int page { get; set; } = 1;
        public string? Name { get; set; }
        public int? Role { get; set; }
        public List<int>? CategoryIds { get; set; }
        public int? LocationId { get; set; }

        public int pageSize = 15;
    }
    public class UserDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string? AvatarImage { get; set; }
        public ConnectStateEnum? ConnectionStatus { get; set; }
    }
}
