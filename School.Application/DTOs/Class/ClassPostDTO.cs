using School.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace School.Application.DTOs.Class
{
    public class ClassPostDTO
    {
        [Required(ErrorMessage = "O curso é obrigatório")]
        public int CourseId { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório")]
        [MaxLength(50, ErrorMessage = "O nome não pode exceder 50 caracteres")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "A descrição é obrigatória")]
        [MaxLength(150, ErrorMessage = "A descrição não pode exceder 150 caracteres")]
        public string? Description { get; set; }
    }
}
