using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Application.DTOs.Class;
using School.Application.DTOs.User;
using School.Application.Interfaces;
using School.Application.Services;
using School.Domain.Account;

namespace School.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IAuthenticate _authenticateService;
        public UserController(IUserService userService, IAuthenticate authenticateService)
        {
            _userService = userService;
            _authenticateService = authenticateService;
        }
        
        [HttpPost]
        public async Task<ActionResult> CreateUser(UserPostDTO userPostDTO)
        {
            var user = await _userService.AddUserAsync(userPostDTO);
            var token = _authenticateService.GenerateToken(user.Id, user.Email.ToLower(), user.Role);
            return Ok(new { Name = user.Name, Token = token });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Teste()
        {
            return Ok(new { Message = "Usuário logado com sucesso!" });
        }
    }
}
