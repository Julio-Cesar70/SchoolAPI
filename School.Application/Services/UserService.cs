using School.Application.DTOs.User;
using School.Application.Interfaces;
using School.Domain.Entities;
using School.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace School.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserGetDTO> AddUserAsync(UserPostDTO userPostDTO)
        {
            using var hmac = new HMACSHA512();
            byte[] passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(userPostDTO.Password));
            byte[] passwordSalt = hmac.Key;
            var user = new User
            {
                Name = userPostDTO.Name,
                Email = userPostDTO.Email,
                IsExcluded = false,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Profile = "Aluno"
            };
            var createdUser = await _userRepository.AddUserAsync(user);
            return new UserGetDTO
            {
                Id = createdUser.Id,
                Name = createdUser.Name,
                Email = createdUser.Email,
            };
        }

        public async Task<UserGetDTO> DeleteUserAsync(int id)
        {
            var deletedUser = await _userRepository.DeleteUserAsync(id);
            if (deletedUser == null) throw new InvalidOperationException("User not found");
            return new UserGetDTO
            {
                Id = deletedUser.Id,
                Name = deletedUser.Name,
                Email = deletedUser.Email,
            };
        }

        public async Task<List<UserGetDTO>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            var userGetDTOs = new List<UserGetDTO>();
            userGetDTOs.AddRange(users.Select(user => new UserGetDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
            }));
            return userGetDTOs;
        }

        public async Task<UserGetDTO?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null) return null;

            return new UserGetDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
            };
        }

        public async Task<UserGetDTO> UpdateUserAsync(int userId, UserPutDTO userPutDTO)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null) throw new InvalidOperationException("User not found");
            user.Name = userPutDTO.Name;
            user.Email = userPutDTO.Email;
            var updatedUser = await _userRepository.UpdateUserAsync(user);
            return new UserGetDTO
            {
                Id = updatedUser.Id,
                Name = updatedUser.Name,
                Email = updatedUser.Email,
            };
        }
    }
}
