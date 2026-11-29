using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace School.Application.DTOs.User
{
    public class UserPostDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        [MaxLength(250, ErrorMessage = "O nome deve ter no máximo 250 caracteres")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "O email é obrigatório")]
        [MaxLength(250, ErrorMessage = "O email deve ter no máximo 250 caracteres")]
        [EmailAddress(ErrorMessage = "O email não é válido")]
        public string? Email { get; set; }
        
        [Required(ErrorMessage = "A senha é obrigatória")]
        [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres")]
        [MaxLength(250, ErrorMessage = "A senha deve ter no máximo 250 caracteres")]
        public string? Password { get; set; }
    }
}
