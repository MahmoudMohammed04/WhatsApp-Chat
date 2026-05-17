using MVC_Project2.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Text.Json.Serialization;

namespace MVC_Project2.Models.JobModels
{
    public class UserConnection
    {
        
        public int UserId { get; set; }
        [JsonIgnore]
        public User _User { get; set; }

      
        public int ConnectedId { get; set; }
        [JsonIgnore]
        public User _Connected { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ConnectStateEnum ConnectionState { get; set; } = ConnectStateEnum.pending;
    }
}
