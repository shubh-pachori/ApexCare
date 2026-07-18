using System.Text;
using ApexCare.Application.Common.Interfaces;
using ApexCare.Infrastructure.Persistence;
using ApexCare.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace ApexCare.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Register DbContext with PostgreSQL
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? "Host=localhost;Database=apexcare_db;Username=postgres;Password=password";
        
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // 2. Register AWS and Helper Services
        services.AddScoped<IAwsService, AwsService>();
        services.AddScoped<ISignalRService, SignalRService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddHttpContextAccessor();

        // 3. Configure Authentication & JWT Bearer
        var useMock = configuration.GetValue<bool>("Aws:UseMockAws", true);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            if (useMock)
            {
                // In local mock mode, validate symmetric key tokens
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "ApexCareIssuer",
                    ValidAudience = "ApexCareAudience",
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["Jwt:MockSecret"] ?? "ApexCareSuperSecretMockSecurityKey123!"))
                };
            }
            else
            {
                // In live production mode, validate AWS Cognito UserPool tokens
                var region = configuration["Aws:Region"] ?? "us-east-1";
                var userPoolId = configuration["Aws:UserPoolId"] ?? "us-east-1_xxxxxxxxx";
                
                options.Authority = $"https://cognito-idp.{region}.amazonaws.com/{userPoolId}";
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = $"https://cognito-idp.{region}.amazonaws.com/{userPoolId}",
                    ValidateAudience = false, // Cognito access tokens do not contain client ID in aud
                    ValidateLifetime = true
                };
            }
        });

        return services;
    }
}
