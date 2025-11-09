using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.Models.Identity;
using SBGRV.Identity.Models;
using SBGRV.Identity.Services;
using System;
using System.Text;

namespace SBGRV.Identity
{
    public static class IdentityServicesRegistration
    {
        public static IServiceCollection ConfigureIdentityServices(this IServiceCollection services, IConfiguration configuration)
        {
            // 🔹 Configure JWT settings from appsettings.json
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            // 🔹 Configure Identity DB context
            services.AddDbContext<SBGRVIdentityDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("SBGRVIdentityConnectionString"),
                    b => b.MigrationsAssembly(typeof(SBGRVIdentityDbContext).Assembly.FullName))
            );

            // 🔹 Add ASP.NET Core Identity
            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<SBGRVIdentityDbContext>()
                .AddDefaultTokenProviders();

            // 🔹 Register custom identity-related services
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IRoleService, RoleService>();
            services.AddTransient<ITokenService, TokenService>();
            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<IUserService, UserService>();

            // 🔹 Configure JWT Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidAudience = configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]))
                };
            });

            return services;
        }
    }
}
