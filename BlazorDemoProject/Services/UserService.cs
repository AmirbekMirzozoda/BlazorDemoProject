using BlazorDemoProject.Data;
using BlazorDemoProject.Models.DTOs;
using BlazorDemoProject.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorDemoProject.Services;

public class UserService(ApplicationDbContext dbContext) : IUserService
{
    public async Task<List<UserDto>> GetListAsync()
    {
        return await dbContext.Users
            .Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email
            })
            .ToListAsync();
    }

    public UserDto? GetById(long id)
    {
        var user = dbContext.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return null;

        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }

    public void Create(UserDto userDto)
    {
        var user = new User
        {
            Name = userDto.Name,
            Email = userDto.Email
        };
        dbContext.Users.Add(user);
        dbContext.SaveChanges();
    }

    public void Update(UserDto userDto)
    {
        var user = dbContext.Users.FirstOrDefault(u => u.Id == userDto.Id);
        if (user != null)
        {
            user.Name = userDto.Name;
            user.Email = userDto.Email;
            dbContext.SaveChanges();
        }
    }

    public void Delete(long id)
    {
        var user = dbContext.Users.FirstOrDefault(u => u.Id == id);
        if (user != null)
        {
            dbContext.Users.Remove(user);
            dbContext.SaveChanges();
        }
    }
}