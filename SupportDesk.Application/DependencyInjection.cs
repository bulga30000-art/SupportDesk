using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SupportDesk.Application.Behaviors;
using SupportDesk.Application.Departments;

namespace SupportDesk.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, string? mediatRLicenseKey)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddMediatR(cfg =>
        {
            cfg.LicenseKey = mediatRLicenseKey;
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));        // الأول: الأبعد عن الـ Handler
            cfg.AddOpenBehavior(typeof(DomainExceptionBehavior<,>));   // التاني: الأقرب للـ Handler
        });

        return services;
    }
}