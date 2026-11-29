using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.DTOs.Score
{
    public class ScoreGetDTO
    {
        public int Id { get; set; }
        public int RegistrationId { get; set; }
        public int ScoreValue { get; set; }
        public bool IsAproved { get; set; }
        public DateTime ScoreDate { get; set; }
    }
}
