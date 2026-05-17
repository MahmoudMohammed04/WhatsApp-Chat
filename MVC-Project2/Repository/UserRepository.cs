using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Project2.Context;
using MVC_Project2.DTO;
using MVC_Project2.Models.JobModels;
using MVC_Project2.ViewModels.Profile;

namespace MVC_Project2.Repository
{
    public class UserRepository : Repository<User>
    {
        public UserRepository(ContextApp context) : base(context)
        {

        }

        public Task<User> GetUserByEmail(string email)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }


       public async Task<OverViewModel?> GetAboutWithTags(int id)
       {
            return await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new OverViewModel
                {
                    AboutMe = u.AboutMe,
                    UserCategorys = u.Categorys
                    .Select(c => c.Category)
                    .ToList(),

                    Projects = u.Projects
                    .OrderByDescending(u => u.Id)
                    .Take(4)
                    .Select(p => new ProjectDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Image = p.Image,
                        Category = p.Categories
                        .Select(c => new Category {
                            Name = c.Category!.Name,
                            Id = c.CategoryId
                        })
                        .Take(1)
                        .ToList()
                    })
                    .ToList()

                })
                .FirstOrDefaultAsync();
                
       }

        public async Task UpdateAboutMeAndTags(UpdateProfileDto model,int id)
        {
            var user = await _context.Users.Include(u => u.Categorys).FirstOrDefaultAsync(u => u.Id == id);
            user.AboutMe = model.AboutMe;

            var toRemove = user.Categorys.Where(c => !model.CategoryIds.Any(c2 => c2 == c.categoryId)).ToList();
            var toAdd = model.CategoryIds.Where(c => !user.Categorys.Any(c2 => c2.categoryId == c)).ToList();

            List<UserCategory> toUpdate = new List<UserCategory>();

            for(int i = 0; i < toAdd.Count; i++)
            {
                toUpdate.Add(new UserCategory
                {
                    categoryId = toAdd[i],
                    userId = id
                });
            }

            _context.UserCategories.RemoveRange(toRemove);
            _context.UserCategories.AddRange(toUpdate);
            await _context.SaveChangesAsync();
            
        }

        
       
    }
}
