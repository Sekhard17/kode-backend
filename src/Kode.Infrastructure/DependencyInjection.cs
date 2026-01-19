using Amazon.S3;
using Kode.Application.Common.Interfaces;
using Kode.Domain.Interfaces;
using Kode.Infrastructure.Persistence;
using Kode.Infrastructure.Persistence.Repositories;
using Kode.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kode.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<KodeDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IWishlistRepository, WishlistRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<KodeDbContext>());

        // Services
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Cloudflare R2 (S3 Compatible)
        var r2Config = configuration.GetSection("CloudflareR2");
        if (!string.IsNullOrEmpty(r2Config["AccountId"]))
        {
            services.AddSingleton<IAmazonS3>(_ =>
            {
                var config = new AmazonS3Config
                {
                    ServiceURL = $"https://{r2Config["AccountId"]}.r2.cloudflarestorage.com",
                    ForcePathStyle = true
                };

                return new AmazonS3Client(
                    r2Config["AccessKeyId"],
                    r2Config["SecretAccessKey"],
                    config);
            });

            services.AddScoped<IStorageService, StorageService>();
        }

        return services;
    }
}
