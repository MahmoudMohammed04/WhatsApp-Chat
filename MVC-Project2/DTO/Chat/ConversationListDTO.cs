namespace MVC_Project2.DTO.Chat
{
    public class ConversationListDTO
    {
        public int Id { get; set; }
        public bool IsGroup { get; set; }

        public string? Name { get; set; }
        public string? Image { get; set; }

        public string? LastMessage { get; set; }
        public DateTime? LastMessageTime { get; set; }

        public int UnreadMessageCount { get; set; }

       
    }
}
