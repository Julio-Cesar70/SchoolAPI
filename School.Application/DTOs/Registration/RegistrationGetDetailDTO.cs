using School.Application.DTOs.Class;
using School.Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.DTOs.Registration
{
    public class RegistrationGetDetailDTO
    {
        public int Id { get; set; }
        public UserGetDTO User { get; set; }
        public ClassGetDTO Class { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
