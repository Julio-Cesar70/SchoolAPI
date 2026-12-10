using School.Application.DTOs.User;
using School.Application.Exceptions;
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

            var existingUser = await _userRepository.ExistUser();

            var user = new User
            {
                Name = userPostDTO.Name,
                Email = userPostDTO.Email,
                IsExcluded = false,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Role = existingUser ? "User" : "Admin"
            };
            var createdUser = await _userRepository.AddUserAsync(user);
            return new UserGetDTO
            {
                Id = createdUser.Id,
                Name = createdUser.Name,
                Email = createdUser.Email,
                Role = createdUser.Role
            };
        }

        public async Task<UserGetDTO> DeleteUserAsync(int id)
        {
            var deletedUser = await _userRepository.DeleteUserAsync(id);
            if (deletedUser == null) throw new NotFoundException("Usuário não encontrado");
            return new UserGetDTO
            {
                Id = deletedUser.Id,
                Name = deletedUser.Name,
                Email = deletedUser.Email,
                Role = deletedUser.Role
            };
        }

        public async Task<bool> ExistUser()
        {
            return await _userRepository.ExistUser();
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
                Role = user.Role
            }));
            return userGetDTOs;
        }

        public async Task<UserGetDTO?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null) throw new NotFoundException("Usuário não encontrado");

            return new UserGetDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }

        public async Task<UserGetDTO> UpdateUserAsync(int userId, UserPutDTO userPutDTO)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null) throw new NotFoundException("Usuário não encontrado");
            user.Name = userPutDTO.Name;
            user.Email = userPutDTO.Email;
            var updatedUser = await _userRepository.UpdateUserAsync(user);
            return new UserGetDTO
            {
                Id = updatedUser.Id,
                Name = updatedUser.Name,
                Email = updatedUser.Email,
                Role = updatedUser.Role
            };
        }
    }
}
