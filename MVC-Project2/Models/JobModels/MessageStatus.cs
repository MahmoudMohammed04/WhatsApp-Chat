using MVC_Project2.Models.Enums;

namespace MVC_Project2.Models.JobModels
{
    public class MessageStatus:Imodel
    {
        public int MessageId { get; set; }
        public Message Message { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public MessageStatusEnum Status { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
