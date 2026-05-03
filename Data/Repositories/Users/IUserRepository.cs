using Domain;

namespace Data.Repositories.Users
{
    public interface IUserRepository
    {
        Task Create(User user);
        Task Delete(User user);
        Task Update(User user);
        Task<User> GetById(Guid id);
        Task<List<User>> GetAll();
    }
}
