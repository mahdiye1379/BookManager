using BookManager.Application.Interface;
using BookManager.Infrastructure.Repository.EfRepository;
using BookManager.Infrastructure.Repository.RestRepository;
using BookManager.Infrastructure.Users.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace BookManager.Infrastructure
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddRestInjection(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, RestUserRepository>();
            services.AddScoped<IAuthorRepository, RestAuthorRepository>();
            services.AddScoped<ICategoryRepository, RestCategoryRepository>();
            services.AddScoped<IBookRepository, RestBookRepository>();
            services.AddScoped<IFileRepository, RestFileRepository>();

            return services;
        }

        public static IServiceCollection AddEfInjection(this IServiceCollection services)
        {
            services.AddScoped<IAuthorRepository, EfAuthorRepository>();
            services.AddScoped<ICategoryRepository, EfCategoryRepository>();
            services.AddScoped<IBookRepository, EfBookRepository>();
            services.AddScoped<IUserRepository, EfUserRepository>();

            return services;
        }

        public static IServiceCollection AddInfrastructureIdentity(this IServiceCollection services)
        {
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                // Password
                options.Password.RequiredLength = 15;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                // Lockout
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User
                options.User.RequireUniqueEmail = true;
            })  
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<BookManager_DbContext>()
            .AddSignInManager() 
            .AddDefaultTokenProviders();

            return services;
        }
    }
}
