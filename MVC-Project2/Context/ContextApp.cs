using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC_Project2.Models.JobModels;
namespace MVC_Project2.Context
{
    public class ContextApp:IdentityDbContext<User,Role,int>
    {
        public ContextApp(DbContextOptions<ContextApp> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().ToTable("Users").HasKey(u => u.Id);
            modelBuilder.Entity<Role>().ToTable("Roles").HasKey(r => r.Id);


            #region Relations_ManyToMany

            modelBuilder.Entity<JobCategory>()
                .HasKey(jc => new { jc.JobId, jc.CategoryId });
            modelBuilder.Entity<JobCategory>()
                .HasOne(jc => jc.Job)
                .WithMany(j => j.JobCategories)
                .HasForeignKey(jc => jc.JobId);
            modelBuilder.Entity<JobCategory>()
                .HasOne(jc => jc.Category)
                .WithMany(c => c.JobCategories)
                .HasForeignKey(jc => jc.CategoryId);

            modelBuilder.Entity<UserCategory>()
                .HasKey(uc => new { uc.userId, uc.categoryId });
            modelBuilder.Entity<UserCategory>()
                .HasOne(uc => uc.User)
                .WithMany(u => u.Categorys)
                .HasForeignKey(uc => uc.userId);
            modelBuilder.Entity<UserCategory>()
                .HasOne(uc => uc.Category)
                .WithMany(c => c.UserCategories)
                .HasForeignKey(uc => uc.categoryId);

            modelBuilder.Entity<ProjectCategory>()
                .HasKey(pc => new { pc.ProjectId, pc.CategoryId });
            modelBuilder.Entity<ProjectCategory>()
                .HasOne(pc => pc.Project)
                .WithMany(p => p.Categories)
                .HasForeignKey(pc => pc.ProjectId);
            modelBuilder.Entity<ProjectCategory>()
                .HasOne(pc => pc.Category)
                .WithMany(c => c.ProjectCategories)
                .HasForeignKey(pc => pc.CategoryId);

            modelBuilder.Entity<UserConnection>()
                .HasKey(uc => new { uc.UserId, uc.ConnectedId });
            modelBuilder.Entity<UserConnection>()
                .HasOne(uc => uc._User)
                .WithMany(f => f.SentConnections)
                .HasForeignKey(uc => uc.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<UserConnection>()
                .HasOne(uc => uc._Connected)
                .WithMany(f => f.ReceivedConnections)
                .HasForeignKey(uc => uc.ConnectedId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Offer>()
                .HasKey(of => new {of.JobId,of.ApplicantId,of.EmployerId});
            modelBuilder.Entity<Offer>()
                .HasOne(of => of.Job)
                .WithMany(J => J.Offers)
                .HasForeignKey(J=>J.JobId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Offer>()
                .HasOne(of => of.User)
                .WithMany(A => A.ReceivedOffers)
                .HasForeignKey(of => of.ApplicantId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Offer>()
                .HasOne(of => of.Employer)
                .WithMany(E => E.Offers)
                .HasForeignKey(of => of.EmployerId)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion


            #region ChatConfig
            modelBuilder.Entity<ConversationParticipant>()
                .HasKey(cp => new { cp.ConversationId, cp.UserId });
            modelBuilder.Entity<ConversationParticipant>()
                .HasOne(cp => cp.Conversation)
                .WithMany(c => c.Participants)
                .HasForeignKey(cp => cp.ConversationId);
            modelBuilder.Entity<ConversationParticipant>()
                .HasOne(cp => cp.User)
                .WithMany(u => u.Conversations)
                .HasForeignKey(cp => cp.UserId);

            modelBuilder.Entity<Message>()
                .HasIndex(m => new { m.ConversationId, m.Id });

            modelBuilder.Entity<MessageFile>()
                .HasIndex(m => m.MessageId);

            modelBuilder.Entity<MessageStatus>()
                .HasKey(ms => new { ms.MessageId, ms.UserId });
            modelBuilder.Entity<MessageStatus>()
                .HasOne(ms => ms.Message)
                .WithMany(m => m.Status)
                .HasForeignKey(ms => ms.MessageId);
            modelBuilder.Entity<MessageStatus>()
                .HasOne(ms => ms.User)
                .WithMany(u => u.MessageStatuses)
                .HasForeignKey(ms => ms.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversation>()
                .HasMany(c => c.Messages)
                .WithOne(m => m.Conversation)
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            // 2️⃣ Conversation → LastMessage (One-To-One optional)
            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.LastMessage)
                .WithMany()
                .HasForeignKey(c => c.LastMessageId)
                .OnDelete(DeleteBehavior.Restrict);


            #endregion

            //modelBuilder.Entity<Status>().HasData(
            //    new Status { Id = 1, Name = "Submitted"},
            //    new Status { Id = 2, Name = "Reviewed" },
            //    new Status { Id = 3, Name = "Accepted" },
            //    new Status { Id = 4, Name = "Rejected" }
            //);

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Employer", NormalizedName = "EMPLOYER" },
                new Role { Id = 2, Name = "Applicant", NormalizedName = "APPLICANT" }
                );

            modelBuilder.Entity<Application>()
            .HasOne(a => a.Job)
            .WithMany(j => j.Applications)
            .HasForeignKey(a => a.JobId)
            .OnDelete(DeleteBehavior.Restrict);

        }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<JobCategory> JobCategories { get; set; }
        public DbSet<Application> Applications { get; set; }
        //public DbSet<Status> Status { get; set; }
        public DbSet<Offer> Offers { get; set; }

        public DbSet<University> Universities { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<UserCategory> UserCategories { get; set; }

        public DbSet<UserConnection> UserConnections { get; set; }

        public DbSet<Project> Projects { get; set; }

        public DbSet<ProjectCategory> ProjectCategories { get; set; }

        public DbSet<Location> locations { get; set; }

        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ConversationParticipant> ConversationsParticipant { get; set; }
        public DbSet<Message> Messages { get; set; }

        public DbSet<MessageFile> MessageFiles { get; set; }

        public DbSet<MessageStatus> MessageStatuses { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}
