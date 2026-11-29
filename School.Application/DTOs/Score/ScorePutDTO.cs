using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace School.Application.DTOs.Score
{
    public class ScorePutDTO
    {
        [Required(ErrorMessage = "O identificador é obrigatório")]
        public int Id { get; set; }
        [Required(ErrorMessage = "A matricula é obrigatória")]
        public int RegistrationId { get; set; }
        [Required(ErrorMessage = "A nota é obrigatória")]
        [Range(0, 100, ErrorMessage = "A nota deve estar entre 0 e 100.")]
        public int ScoreValue { get; set; }
    }
}
