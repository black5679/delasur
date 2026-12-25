using System.Text;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.ElectronicInvoicing;
using DeLaSur.Infrastructure.Authentication;
using DeLaSur.Infrastructure.Authorization;
using DeLaSur.Infrastructure.Database;
using DeLaSur.Infrastructure.DomainEvents;
using DeLaSur.Infrastructure.ElectronicInvoicing;
using DeLaSur.Infrastructure.Email;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Application.Abstractions.Storage;
using DeLaSur.Infrastructure.Storage;
using DeLaSur.Infrastructure.Time;
using DeLaSur.SharedKernel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace DeLaSur.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddServices()
            .AddStorage(configuration)
            .AddDatabase(configuration)
            .AddIzipay()
            .AddElectronicInvoicing(configuration)
            .AddHealthChecks(configuration)
            .AddAuthenticationInternal(configuration)
            .AddAuthorizationInternal();

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddHttpClient("Resend");
        services.AddScoped<IEmailSender, ResendEmailSender>();
        services.AddScoped<IStoreAccountEmailSender, StoreAccountEmailSender>();

        services.AddTransient<IDomainEventsDispatcher, DomainEventsDispatcher>();

        return services;
    }

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("Database");

        services.AddScoped<AuditableEntityInterceptor>();
        services.AddDbContext<ApplicationDbContext>(
            (serviceProvider, options) => options
                .UseSqlServer(connectionString, sqlServerOptions =>
                    sqlServerOptions.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Default))
                .AddInterceptors(serviceProvider.GetRequiredService<AuditableEntityInterceptor>()));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        return services;
    }

    private static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddHealthChecks()
            .AddSqlServer(configuration.GetConnectionString("Database")!);

        return services;
    }

    private static IServiceCollection AddElectronicInvoicing(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<NubefactOptions>(configuration.GetSection(NubefactOptions.SectionName));
        services.AddHttpClient("Nubefact");
        services.AddScoped<IElectronicInvoiceProvider, NubefactElectronicInvoiceProvider>();
        services.AddHostedService<ElectronicInvoiceProcessingService>();

        return services;
    }

    private static IServiceCollection AddStorage(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<S3StorageOptions>(configuration.GetSection(S3StorageOptions.SectionName));
        services.AddSingleton<IFileStorage, S3FileStorage>();
        services.AddHostedService<ProductImageStorageMigrationService>();
        return services;
    }

    private static IServiceCollection AddIzipay(this IServiceCollection services)
    {
        services.AddHttpClient("Izipay");
        services.AddScoped<DeLaSur.Application.Abstractions.Payments.IStoreCheckoutSettings, DeLaSur.Infrastructure.Payments.StoreCheckoutSettings>();
        services.AddScoped<DeLaSur.Application.Abstractions.Payments.IStorePaymentGateway, DeLaSur.Infrastructure.Payments.IzipayPaymentGateway>();
        return services;
    }

    private static IServiceCollection AddAuthenticationInternal(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!)),
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenProvider, TokenProvider>();

        return services;
    }

    private static IServiceCollection AddAuthorizationInternal(this IServiceCollection services)
    {
        services.AddAuthorization();

        services.AddScoped<PermissionProvider>();

        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

        return services;
    }
}




