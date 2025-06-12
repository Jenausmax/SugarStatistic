using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.Interfaces;

public interface IUserService
{
    Task<User?> LoginAsync(string username, string password, CancellationToken cancellationToken);
}