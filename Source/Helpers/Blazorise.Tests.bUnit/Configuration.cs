#region Using directives
using Blazorise.Modules;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
#endregion

namespace Blazorise.Tests.bUnit;

public static class Configuration
{
    public static IServiceCollection AddEmptyIconProvider( this IServiceCollection services )
    {
        services.AddSingleton<IIconProvider, EmptyIconProvider>();
        return services;
    }

    public static IServiceCollection AddBlazoriseTests( this IServiceCollection services )
    {
        services.AddBlazorise();

        services.RemoveAll<IComponentActivator>();
        services.AddTransient<IComponentActivator, ComponentActivator>();
        services.Replace( ServiceDescriptor.Singleton( Mock.Of<IComponentDisposer>() ) );
        services.Replace( ServiceDescriptor.Singleton<IVersionProvider, MockVersionProvider>() );
        services.Replace( ServiceDescriptor.Scoped<IMessageService, MockMessageService>() );
        services.Replace( ServiceDescriptor.Scoped<IGestureService>( sp => Mock.Of<IGestureService>() ) );
        services.Replace( ServiceDescriptor.Scoped<IJSUtilitiesModule, MockJsUtilitiesModule>() );

        services.Replace( ServiceDescriptor.Singleton<IEditContextValidator, EditContextValidator>() );
        services.Replace( ServiceDescriptor.Singleton<IValidationHandlerFactory, ValidationHandlerFactory>() );
        services.Replace( ServiceDescriptor.Singleton<ValidatorValidationHandler, ValidatorValidationHandler>() );
        services.Replace( ServiceDescriptor.Singleton<PatternValidationHandler, PatternValidationHandler>() );
        services.Replace( ServiceDescriptor.Singleton<DataAnnotationValidationHandler, DataAnnotationValidationHandler>() );

        return services;
    }
}