using Application.DtosAndServices.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserApplication _userApplication;
        public AuthController(IUserApplication userApplication)
        {
            _userApplication = userApplication;
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateUpdateUserDto dto)
        {
            await _userApplication.Create(dto);
            return Ok("User Created successfully");
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userApplication.GetAll();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _userApplication.GetById(id);
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, CreateUpdateUserDto dto)
        {
            await _userApplication.Update(id, dto);
            return Ok("User Updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _userApplication.Delete(id);
            return Ok("User Deleted successfully");
        }
    }
}
