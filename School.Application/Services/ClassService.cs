using School.Application.DTOs.Class;
using School.Application.DTOs.Course;
using School.Application.Exceptions;
using School.Application.Interfaces;
using School.Domain.Entities;
using School.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace School.Application.Services
{
    public class ClassService : IClassService
    {
        private readonly IClassRepository _classRepository;
        private readonly ICourseRepository _courseRepository;
        public ClassService(IClassRepository classRepository, ICourseRepository courseRepository)
        {
            _classRepository = classRepository;
            _courseRepository = courseRepository;
        }
        public async Task<ClassGetDTO> AddAsync(ClassPostDTO classPostDTO)
        {
            var course = await _courseRepository.GetCourseByIdAsync(classPostDTO.CourseId);
            if (course == null)
                throw new NotFoundException("Curso não encontrado.");
            var classEntity = new Class
            {
                CourseId = classPostDTO.CourseId,
                Name = classPostDTO.Name,
                Description = classPostDTO.Description
            };
            var createdClass = await _classRepository.AddClassAsync(classEntity);
            return new ClassGetDTO
            {
                Id = createdClass.Id,
                CourseId = createdClass.CourseId,
                Name = createdClass.Name,
                Description = createdClass.Description
            };
        }

        public async Task<ClassGetDTO> DeleteAsync(int id)
        {
            var classEntity = await _classRepository.DeleteClassAsync(id);
            if (classEntity == null)
                throw new NotFoundException("Turma não encontrada.");

            return new ClassGetDTO
            {
                Id = classEntity.Id,
                CourseId = classEntity.CourseId,
                Name = classEntity.Name,
                Description = classEntity.Description
            };
        }

        public async Task<List<ClassGetDetailDTO>> GetAllAsync()
        {
            var classes = await _classRepository.GetAllClassesAsync();
            var classGetDetailDTOs = new List<ClassGetDetailDTO>();
            classGetDetailDTOs.AddRange(classes.Select(classEntity => new ClassGetDetailDTO
            {
                Id = classEntity.Id,
                Name = classEntity.Name,
                Description = classEntity.Description,
                Course = new CourseGetDTO
                {
                    Id = classEntity.Course.Id,
                    Name = classEntity.Course.Name,
                    Description = classEntity.Course.Description
                }
            }));
            return classGetDetailDTOs;
        }

        public async Task<ClassGetDetailDTO> GetByIdAsync(int id)
        {
            var classEntity = await _classRepository.GetClassByIdAsync(id);
            if (classEntity == null)
                throw new NotFoundException("Turma não encontrada.");

            return new ClassGetDetailDTO
            {
                Id = classEntity.Id,
                Name = classEntity.Name,
                Description = classEntity.Description,
                Course = new CourseGetDTO
                {
                    Id = classEntity.Course.Id,
                    Name = classEntity.Course.Name,
                    Description = classEntity.Course.Description
                }
            };
        }

        public async Task<ClassGetDTO> UpdateAsync(ClassPutDTO classPutDTO)
        {
            var classEntity = await _classRepository.GetClassByIdAsync(classPutDTO.Id);
            if (classEntity == null)
                throw new NotFoundException("Turma não encontrada.");

            var course = await _courseRepository.GetCourseByIdAsync(classPutDTO.CourseId);
            if (course == null)
                throw new NotFoundException("Curso não encontrado.");

            classEntity.Id = classPutDTO.Id;
            classEntity.CourseId = classPutDTO.CourseId;
            classEntity.Name = classPutDTO.Name;
            classEntity.Description = classPutDTO.Description;

            var updatedClass = await _classRepository.UpdateClassAsync(classEntity);    
            return new ClassGetDTO
            {
                Id = updatedClass.Id,
                CourseId = updatedClass.CourseId,
                Name = updatedClass.Name,
                Description = updatedClass.Description
            };
        }
    }
}
