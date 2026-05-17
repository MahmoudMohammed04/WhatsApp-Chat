using System.Text.Json.Serialization;

namespace MVC_Project2.Models.JobModels
{
    public class Conversation:Imodel
    {
        public int id { get; set; }
        
        public DateTime CreatedAt { get; set; }

        public bool IsGroup { get; set; } = false;

        public string? Name { get; set; }
        public string? Image { get; set; }

        public int? LastMessageId { get; set; }
        public Message? LastMessage { get; set; }
        public DateTime? LastMessageTime { get; set; }

        [JsonIgnore]
        public List<ConversationParticipant> Participants { get; set; } = new List<ConversationParticipant>();
        [JsonIgnore]
        public List<Message> Messages { get; set; } = new List<Message>();
    }
}
