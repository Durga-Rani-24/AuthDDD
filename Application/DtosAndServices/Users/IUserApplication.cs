using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DtosAndServices.Users
{
    public interface IUserApplication
    {
        Task Create(CreateUpdateUserDto dto);
        Task Update(Guid id, CreateUpdateUserDto dto);
        Task Delete(Guid id);
        Task<GetUserDto> GetById(Guid id);
        Task<List<GetUserDto>> GetAll();
    }
}
