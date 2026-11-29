using School.Application.DTOs.Class;
using School.Application.DTOs.Registration;
using School.Application.DTOs.User;
using School.Application.Interfaces;
using School.Domain.Entities;
using School.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRegistrationRepository _registrationRepository;
        public RegistrationService(IRegistrationRepository registrationRepository)
        {
            _registrationRepository = registrationRepository;
        }
        public async Task<RegistrationGetDTO> AddAsync(RegistrationPostDTO registrationPostDTO)
        {
            var registrationEntity = new Registration
            {
                UserId = registrationPostDTO.UserId,
                ClassId = registrationPostDTO.ClassId,
                RegistrationDate = DateTime.UtcNow,
                ExpirationDate = registrationPostDTO.ExpirationDate,
                IsActive = true
            };
            var createdRegistration = await _registrationRepository.AddRegistrationAsync(registrationEntity);
            return new RegistrationGetDTO
            {
                Id = createdRegistration.Id,
                UserId = createdRegistration.UserId,
                ClassId = createdRegistration.ClassId,
                RegistrationDate = createdRegistration.RegistrationDate,
                ExpirationDate = createdRegistration.ExpirationDate,
                IsActive = createdRegistration.IsActive
            };
        }

        public async Task<RegistrationGetDTO> DeleteAsync(int id)
        {
            var deletedRegistration = await _registrationRepository.DeleteRegistrationAsync(id);
            if (deletedRegistration == null)
                throw new ArgumentException("Registration not found");
            return new RegistrationGetDTO
            {
                Id = deletedRegistration.Id,
                UserId = deletedRegistration.UserId,
                ClassId = deletedRegistration.ClassId,
                RegistrationDate = deletedRegistration.RegistrationDate,
                ExpirationDate = deletedRegistration.ExpirationDate,
                IsActive = deletedRegistration.IsActive
            };
        }

        public async Task<List<RegistrationGetDetailDTO>> GetAllAsync()
        {
            var registrations = await _registrationRepository.GetAllRegistrationsAsync();
            var registrationGetDetailDTOs = new List<RegistrationGetDetailDTO>();
            registrationGetDetailDTOs.AddRange(registrations.Select(registration => new RegistrationGetDetailDTO
            {
                Id = registration.Id,
                RegistrationDate = registration.RegistrationDate,
                ExpirationDate = registration.ExpirationDate,
                User = new UserGetDTO
                {
                    Id = registration.User.Id,
                    Name = registration.User.Name,
                    Email = registration.User.Email
                },
                Class = new ClassGetDTO
                {
                    Id = registration.Class.Id,
                    Name = registration.Class.Name,
                    Description = registration.Class.Description
                },
            }));
            return registrationGetDetailDTOs;
        }

        public async Task<RegistrationGetDetailDTO> GetByIdAsync(int id)
        {
            var registration = await _registrationRepository.GetRegistrationByIdAsync(id);
            if (registration == null)
                throw new ArgumentException("Registration not found");
            return new RegistrationGetDetailDTO
            {
                Id = registration.Id,
                RegistrationDate = registration.RegistrationDate,
                ExpirationDate = registration.ExpirationDate,
                User = new UserGetDTO
                {
                    Id = registration.User.Id,
                    Name = registration.User.Name,
                    Email = registration.User.Email
                },
                Class = new ClassGetDTO
                {
                    Id = registration.Class.Id,
                    Name = registration.Class.Name,
                    Description = registration.Class.Description
                },
            };
        }

        public async Task<RegistrationGetDTO> UpdateAsync(RegistrationPutDTO registrationPutDTO)
        {
            var registrationEntity = new Registration
            {
                Id = registrationPutDTO.Id,
                ClassId = registrationPutDTO.ClassId,
                ExpirationDate = registrationPutDTO.ExpirationDate,
            };
            var updatedRegistration = await _registrationRepository.UpdateRegistrationAsync(registrationEntity);
            return new RegistrationGetDTO
            {
                Id = updatedRegistration.Id,
                UserId = updatedRegistration.UserId,
                ClassId = updatedRegistration.ClassId,
                RegistrationDate = updatedRegistration.RegistrationDate,
                ExpirationDate = updatedRegistration.ExpirationDate,
                IsActive = updatedRegistration.IsActive
            };
        }
    }
}
