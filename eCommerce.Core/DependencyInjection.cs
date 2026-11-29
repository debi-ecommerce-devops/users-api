using eCommerce.Core.Mappers;
using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using FluentValidation.AspNetCore;
using eCommerce.Core.Validators;

namespace eCommerce.Core;

/// <summary>
/// Provides an extension method for registering the Core layer's
/// services, validators, and mapping profiles into the DI container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers Core layer dependencies, including FluentValidation validators,
    /// AutoMapper profiles, and application services such as <see cref="IUserService"/>.
    /// </summary>
    /// <param name="services">The service collection to add registrations to.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance, for chaining.</returns>
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        services.AddAutoMapper(confg =>
        {
            confg.AddMaps(typeof(ApplicationUserMappingProfile).Assembly);
        });
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}