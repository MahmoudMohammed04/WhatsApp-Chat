using Microsoft.AspNetCore.Identity;
using MVC_Project2.Models.Enums;
using System.Text.Json.Serialization;

namespace MVC_Project2.Models.JobModels
{
    public class User : IdentityUser<int>,Imodel
    {

        public string? AvatarImage { get; set; }
        public string? AboutMe { get; set; }
        public string? CvFile { get; set; }

        public string? JobTitle { get; set; }


        public int? LocationId { get; set; }

        [JsonIgnore]
        public Location? Location { get; set; }

        public List<UserConnection>? SentConnections { get; set; }
        public List<UserConnection>? ReceivedConnections { get; set; }

        public List<Offer>? Offers { get; set; }

        public List<Offer>? ReceivedOffers { get; set; }

        public List<UserCategory>? Categorys { get; set; }
        [JsonIgnore]
        public List<Job>? Jobs { get; set; }
        [JsonIgnore]
        public List<Application>? Applications { get; set; }

        public List<Project>? Projects { get; set; } = new List<Project>();

        public List<ConversationParticipant>? Conversations { get; set; } = new();

        public List<MessageStatus>? MessageStatuses { get; set; }

        public ConnectionStateEnum ConectionState { get; set; } = ConnectionStateEnum.Offline;

        public List<Education>? Educations { get; set; } = new List<Education>();
    }
}
