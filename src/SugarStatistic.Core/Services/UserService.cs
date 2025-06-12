using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Services;

public class UserService(SugarStatisticContext context) : IUserService
{
    public async Task<User?> LoginAsync(string username, string password, CancellationToken cancellationToken)
    {
        return await context
            .Users
            .FirstOrDefaultAsync(us => 
                us.Email == username && 
                us.Password == password &&
                us.IsDeleted == false, cancellationToken: cancellationToken);
    }
}