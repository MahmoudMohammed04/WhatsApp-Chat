namespace MVC_Project2.DTO.Chat
{
    public class MessageDTO
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public DateTime Time { get; set; }
        public bool FromUser { get; set; }

        public List<string> FilesUrl { get; set; } = new();

        public int SenderId { get; set; }
        public string? SenderName { get; set; }
        public string? SenderAvatar { get; set; }

        public bool Delivered { get; set; }
        public bool IsRead { get; set; }
    }
}
