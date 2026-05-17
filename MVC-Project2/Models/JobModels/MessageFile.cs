using Microsoft.EntityFrameworkCore;
using MVC_Project2.Models.Enums;

namespace MVC_Project2.Models.JobModels
{
    
    public class MessageFile:Imodel
    {
        public int Id { get; set; }
        public int MessageId { get; set; }
        public Message Message { get; set; }

        public string FileUrl { get; set; }
        public FileTypeEnum FileType { get; set; }
        public long FileSize { get; set; }
    }
}
