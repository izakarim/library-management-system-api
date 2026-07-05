using LibraryManagement.Application.Abstractions;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySql.EntityFrameworkCore.Extensions;

namespace LibraryManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("LibraryDatabase")
            ?? throw new InvalidOperationException("Connection string 'LibraryDatabase' is missing.");

        services.AddDbContext<LibraryDbContext>(options =>
            options.UseMySQL(connectionString, mysql =>
                mysql.MigrationsAssembly(typeof(LibraryDbContext).Assembly.FullName)));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}
