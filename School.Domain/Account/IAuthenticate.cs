using School.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Account
{
    public interface IAuthenticate
    {
        string GenerateToken(int id, string email, string profile);
        Task<User> GetUserByEmail(string email);
        Task<bool> UserExistis(string email);
    }
}
