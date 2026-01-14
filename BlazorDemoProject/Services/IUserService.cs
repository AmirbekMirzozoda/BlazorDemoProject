using BlazorDemoProject.Models.DTOs;
using BlazorDemoProject.Models.Entities;

namespace BlazorDemoProject.Services;

public interface IUserService
{
    Task<List<UserDto>> GetListAsync();
    UserDto? GetById(long id);
    void Create(UserDto user);
    void Update(UserDto user);
    void Delete(long id);
}