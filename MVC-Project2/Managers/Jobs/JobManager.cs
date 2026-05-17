using Microsoft.EntityFrameworkCore;
using MVC_Project2.Context;
using MVC_Project2.Extentions;
using MVC_Project2.Models.Enums;
using MVC_Project2.Models.JobModels;
using System.ComponentModel.DataAnnotations;

namespace MVC_Project2.Managers.Jobs
{
    public class JobManager
    {

        private readonly ContextApp _context;

        public JobManager(ContextApp context)
        {
            _context = context;
        }


        public async Task<List<Job>?> Search(JobFilter filter,int page=1,int pageSize=15)
        {
            if(filter.CategoryIds is not null)
                filter.CategoryIds = filter.CategoryIds.Distinct().ToList();

            var query = _context.Jobs
                .Where(q => q.IsActive == true)
                .AsNoTracking()
                .AsQueryable();

            query = query
                .WhereIf(filter.CategoryIds?.Any() ?? false,
                    q =>
                    filter.CategoryIds
                    .All(catId => q.JobCategories.Any(jc => jc.CategoryId == catId)))
                .WhereIf(filter.LocationId != null,
                    q => q.LocationId == filter.LocationId)
                .WhereIf(filter.MinSalary != null,
                    q => q.MaxSalary >= filter.MinSalary)
                .WhereIf(filter.MaxSalary != null,
                    q => q.MinSalary <= filter.MaxSalary)
                .WhereIf(filter.ctreatedAt != null,
                    q => q.CreatedAt >= filter.ctreatedAt);

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        }

        public async Task<IManagerResult<Job>> CreateJob(int UserId, JobReciver job)
        {
            var location = await _context.locations.AnyAsync(l => l.Id == job.LocationId);

            job.CategoryIds = job.CategoryIds.Distinct().ToList();
            var categories = await _context.Categories.CountAsync(c => job.CategoryIds.Contains(c.Id));

            if(job.CategoryIds.Count == 0 || 
                !location ||
                categories != job.CategoryIds.Count) return new ManagerResult<Job>("Invalid Data Categories or Location",ErrorType.BadRequest);

            Job newJob = new Job { 
                EmployerId = UserId,
                Title = job.Title,
                Description = job.Description,
                LocationId = job.LocationId, 
                MaxSalary = job.MaxSalary, 
                MinSalary = job.MinSalary,
                JobCategories = job.CategoryIds.Select(c => new JobCategory { CategoryId = c }).ToList() };

            _context.Jobs.Add(newJob);
            await _context.SaveChangesAsync();
            return new ManagerResult<Job>(newJob);
        }

        public async Task<JobDTO?> GetJob(int id)
        {
           return await _context.Jobs
                .Include(j => j.JobCategories)
                .Include(j => j.Location)
                .Where(j => j.Id == id)
                .Select(j => new JobDTO
                {
                    Title = j.Title,
                    Description = j.Description,
                    Location = j.Location.Name,
                    MaxSalary = j.MaxSalary,
                    MinSalary = j.MinSalary,
                    Categorys = j.JobCategories.Select(c => c.Category.Name).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task DeleteJob(int id)
        {
            _context.Jobs.Remove(new Job { Id = id });
            await _context.SaveChangesAsync();
        }

        public async Task<Application?> ApplyJob(int UserId, int JobId)
        {
            var Application = await _context.Applications.FirstOrDefaultAsync(a => a.ApplicantId == UserId && a.JobId == JobId);

            if (Application is not null) return Application;

            Application = new Application { ApplicantId = UserId, JobId = JobId, Status = ApplicationStatusEnum.Submitted};
            _context.Applications.Add(Application);
            await _context.SaveChangesAsync();

            return Application;
            
        }

        public async Task<ManagerResult<Application>> ChangeApplicationStatus(int UserId, int JobId, ApplicationStatusEnum StatusId)
        {
            var Application = await _context.Applications.FirstOrDefaultAsync(a => a.ApplicantId == UserId && a.JobId == JobId);
            
            

            if (Application is null ) return new ManagerResult<Application>("Application not found",ErrorType.NotFound);

            Application.Status = StatusId;
            _context.Applications.Update(Application);
            await _context.SaveChangesAsync();
            return new ManagerResult<Application>(Application);
        }

        public async Task<Offer?> CreateOffer(int UserId, int ApplicantId,int JobId)
        {
            var application = await _context.Offers.FirstOrDefaultAsync(a =>  a.EmployerId == UserId && a.ApplicantId == ApplicantId && a.JobId == JobId);
            if (application is not null) return application;
            var Offer = new Offer { EmployerId = UserId, ApplicantId = ApplicantId, JobId = JobId };
            _context.Offers.Add(Offer);
            await _context.SaveChangesAsync();
            return Offer;
        }
    }

    public class JobFilter: IValidatableObject
    {
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public List<int>? CategoryIds { get; set; }
        public int? LocationId { get; set; }
        public DateTime? ctreatedAt { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (MinSalary > MaxSalary)
            {
                yield return new ValidationResult(
                    "MinSalary cannot be greater than MaxSalary",
                    new[] { nameof(MinSalary), nameof(MaxSalary) });
            }

            if(MinSalary < 0 || MaxSalary < 0) yield return new ValidationResult("Salary cannot be negative", new[] { nameof(MinSalary), nameof(MaxSalary) });
        }

    }

   
    public class JobReciver: IValidatableObject
    {
            public string Title { get; set; }
            public string? Description { get; set; }
            public int LocationId  { get; set; }
            public decimal MaxSalary { get; set; }
            public decimal MinSalary   { get; set; }
            [Required]
            public List<int> CategoryIds { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (MinSalary > MaxSalary)
            {
                yield return new ValidationResult(
                    "MinSalary cannot be greater than MaxSalary",
                    new[] { nameof(MinSalary), nameof(MaxSalary) });
            }

            if (MinSalary < 0 || MaxSalary < 0) yield return new ValidationResult("Salary cannot be negative", new[] { nameof(MinSalary), nameof(MaxSalary) });
        }
    }

    public class JobDTO
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public string Location { get; set; }
        public decimal MaxSalary { get; set; }
        public decimal MinSalary { get; set; }
        public List<string> Categorys { get; set; }
    }
}
