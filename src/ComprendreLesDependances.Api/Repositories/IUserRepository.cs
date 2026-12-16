using ComprendreLesDependances.Api.Models;

namespace ComprendreLesDependances.Api.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
}
