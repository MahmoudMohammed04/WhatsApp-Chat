using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Project2.Repository;
using MVC_Project2.ViewModels.Profile;
using System.Security.Claims;

namespace MVC_Project2.ViewComponents
{
    public class LayoutProfileViewComponent : ViewComponent
    {
        private readonly UserRepository _userRepository;

        public LayoutProfileViewComponent(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = int.Parse(HttpContext.User
            .FindFirstValue(ClaimTypes.NameIdentifier));

            var user = await _userRepository.DBSet.Where(u => u.Id == userId)
                .Select(u => new LayoutProfileViewModel
                {
                    UserName = u.UserName,
                    Avatar = $"{Request.Scheme}://{Request.Host}/{u.AvatarImage}" ?? $"{Request.Scheme}://{Request.Host}/avatars/user-png-33842.png",
                    CVFile = u.CvFile,
                    location = u.Location!.Name,
                    JobTitle = u.JobTitle,
                    connections = u.SentConnections.Count,
                    jobOffers = u.ReceivedOffers.Count

                })
                .FirstOrDefaultAsync();

            return View(user);
        }
    }
}
