using System;
using System.Collections.Generic;
using System.Text;
using Data.Repositories.Users;
using Domain;

namespace Application.DtosAndServices.Users
{
    public class UserApplication : IUserApplication
    {
        private readonly IUserRepository _userRepository;
        public UserApplication(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task Create(CreateUpdateUserDto dto)
        {
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password,
                MobileNumber = dto.MobileNumber,    

            };

            await _userRepository.Create(user);
        }

        public async Task Delete(Guid id)
        {
            var user = await _userRepository.GetById(id);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            await _userRepository.Delete(user);
        }

        public async Task<List<GetUserDto>> GetAll()
        {
            var users = await _userRepository.GetAll();

            var result = users.Select(x => new GetUserDto
            {
                Id = x.Id,
                Username = x.Username,
                MobileNumber=x.MobileNumber,
                Email = x.Email,

            }).ToList();

            return result;
        }

        public async Task<GetUserDto> GetById(Guid id)
        {
            var user = await _userRepository.GetById(id);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            var result = new GetUserDto
            {
                Id = user.Id,
                Username = user.Username,
                MobileNumber=user.MobileNumber,
                Email = user.Email,           
            };

            return result;
        }

        public async Task Update(Guid id, CreateUpdateUserDto dto)
        {
            var user = await _userRepository.GetById(id);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.MobileNumber = dto.MobileNumber;
            user.Password = dto.Password;
            

            await _userRepository.Update(user);
        }
    }
}
