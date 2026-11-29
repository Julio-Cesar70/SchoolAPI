using School.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace School.Application.DTOs.Registration
{
    public class RegistrationPutDTO
    {
        [Required(ErrorMessage = "A matrícula é obrigatória")]
        public int Id { get; set; }
        [Required(ErrorMessage = "O usuário é obrigatório")]
        public int UserId { get; set; }
        [Required(ErrorMessage = "A turma é obrigatória")]
        public int ClassId { get; set; }
        [Required(ErrorMessage = "A data de expiração é obrigatória")]
        public DateTime ExpirationDate { get; set; }
    }
}
