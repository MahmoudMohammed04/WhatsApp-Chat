namespace MVC_Project2.Models.JobModels
{
    public class ConversationParticipant:Imodel
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int ConversationId { get; set; }
        public Conversation Conversation { get; set; }

        public int? LastReadMessageId { get; set; }
        

        public int? LastDeliveredMessageId { get; set; }
       

        public DateTime JoinedAt { get; set; }

    }
}
