using School.Application.DTOs.Class;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.Interfaces
{
    public interface IClassService 
    {
        Task<ClassGetDetailDTO> GetByIdAsync(int id);
        Task<List<ClassGetDetailDTO>> GetAllAsync();
        Task<ClassGetDTO> AddAsync(ClassPostDTO classPostDTO);
        Task<ClassGetDTO> UpdateAsync(ClassPutDTO classPutDTO);
        Task<ClassGetDTO> DeleteAsync(int id);
    }
}
