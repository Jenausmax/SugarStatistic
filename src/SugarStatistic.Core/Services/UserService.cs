using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Services;

public class UserService(SugarStatisticContextBase context) : IUserService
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

    public async Task<int> CreateAsync(long telegramId, 
        string? email,
        string? password,
        CancellationToken cancellationToken)
    {
        var user = await context.Users.AddAsync(new User()
        {
            TelegramId = telegramId,
            IsDeleted = false,
            Email = email,
            Password = password
        }, cancellationToken);
        
        await context.SaveChangesAsync(cancellationToken);
        
        return user.Entity.Id;
    }
}