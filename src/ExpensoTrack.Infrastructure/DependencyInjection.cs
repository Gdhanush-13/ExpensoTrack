using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ExpensoTrack.Domain.Interfaces;
using ExpensoTrack.Infrastructure.Data;
using ExpensoTrack.Infrastructure.Repositories;
using ExpensoTrack.Infrastructure.Services;

namespace ExpensoTrack.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        if (connectionString.Contains(".db", StringComparison.OrdinalIgnoreCase) || connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase) && !connectionString.Contains("Server"))
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));
        }
        else
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString,
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));
        }

        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IApprovalRepository, ApprovalRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IEmailNotificationService, EmailNotificationService>();

        // AWS S3 — only register if AWS config is present
        var awsSection = configuration.GetSection("AWS");
        if (awsSection.Exists())
        {
            services.AddDefaultAWSOptions(new Amazon.Extensions.NETCore.Setup.AWSOptions
            {
                Region = Amazon.RegionEndpoint.GetBySystemName(configuration["AWS:Region"] ?? "us-east-1")
            });
            services.AddAWSService<IAmazonS3>();
            services.AddScoped<IFileStorageService, AwsS3Service>();
        }

        return services;
    }
}
