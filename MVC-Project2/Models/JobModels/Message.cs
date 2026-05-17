using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Project2.Models.JobModels
{
    public class Message:Imodel
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;

        public int ConversationId { get; set; }
        public Conversation Conversation { get; set; }

        public int DeliveredCount { get; set; } = 0;
        public int ReadCount { get; set; } = 0;
        public int ExpectedRecipientsCount { get; set; } = 0;


        public int UserId { get; set; }
        public User Sender { get; set; }

        public DateTime SentAt { get; set; }

        public List<MessageFile>? Files { get; set; } = new();
        public List<MessageStatus>? Status { get; set; } = new();
    }
}
