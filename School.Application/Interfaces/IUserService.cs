using School.Application.DTOs.User;
using School.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserGetDTO?> GetUserByIdAsync(int id);
        Task<List<UserGetDTO>> GetAllUsersAsync();
        Task<UserGetDTO> AddUserAsync(UserPostDTO userPostDTO);
        Task<UserGetDTO> UpdateUserAsync(int userId, UserPutDTO userPutDTO);
        Task<UserGetDTO> DeleteUserAsync(int id);
        Task<bool> ExistUser();
    }
}
