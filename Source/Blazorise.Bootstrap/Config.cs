#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Blazorise.Bootstrap.Providers;
using Blazorise.Modules;
using Microsoft.Extensions.DependencyInjection;
using static Blazorise.Utilities.ReflectionHelper;
#endregion

namespace Blazorise.Bootstrap;

public static class Config
{
    /// <summary>
    /// Adds a bootstrap providers and component mappings.
    /// </summary>
    /// <param name="serviceCollection"></param>
    /// <returns></returns>
    public static IServiceCollection AddBootstrapProviders( this IServiceCollection serviceCollection, Action<IClassProvider> configureClassProvider = null )
    {
        var classProvider = new BootstrapClassProvider();

        configureClassProvider?.Invoke( classProvider );

        serviceCollection.AddSingleton<IClassProvider>( classProvider );
        serviceCollection.AddSingleton<IStyleProvider, BootstrapStyleProvider>();
        serviceCollection.AddSingleton<IBehaviourProvider, BootstrapBehaviourProvider>();
        serviceCollection.AddScoped<IThemeGenerator, BootstrapThemeGenerator>();

        serviceCollection.AddBootstrapComponents();

        serviceCollection.AddScoped<IJSModalModule, Modules.BootstrapJSModalModule>();

        Enumeration<Background>.SetNameBuilder( new BootstrapEnumerationNameBuilder<Background>() );
        Enumeration<TextColor>.SetNameBuilder( new BootstrapEnumerationNameBuilder<TextColor>() );

        return serviceCollection;
    }

    [UnconditionalSuppressMessage( "Trimming", "IL2072", Justification = "ComponentMap returns a fresh dictionary whose implementation types are preserved by PreserveComponentMembers." )]
    public static IServiceCollection AddBootstrapComponents( this IServiceCollection serviceCollection )
    {
        foreach ( var mapping in ComponentMap )
        {
            serviceCollection.AddTransient( mapping.Key, mapping.Value );
        }

        return serviceCollection;
    }

    public static IDictionary<Type, Type> ComponentMap => new Dictionary<Type, Type>
    {
        { typeof( Blazorise.AccordionBody ), PreserveComponentMembers( typeof( Components.AccordionBody ) ) },
        { typeof( Blazorise.CollapseBody ), PreserveComponentMembers( typeof( Components.CollapseBody ) ) },
        { typeof( Blazorise.Addon ), PreserveComponentMembers( typeof( Components.Addon ) ) },
        { typeof( Blazorise.Addons ), PreserveComponentMembers( typeof( Components.Addons ) ) },
        { typeof( Blazorise.BarToggler ), PreserveComponentMembers( typeof( Components.BarToggler ) ) },
        { typeof( Blazorise.BarDropdown ), PreserveComponentMembers( typeof( Components.BarDropdown ) ) },
        { typeof( Blazorise.BarDropdownMenu ), PreserveComponentMembers( typeof( Components.BarDropdownMenu ) ) },
        { typeof( Blazorise.CardTitle ), PreserveComponentMembers( typeof( Components.CardTitle ) ) },
        { typeof( Blazorise.CardSubtitle ), PreserveComponentMembers( typeof( Components.CardSubtitle ) ) },
        { typeof( Blazorise.Carousel ), PreserveComponentMembers( typeof( Components.Carousel ) ) },
        { typeof( Blazorise.CloseButton ), PreserveComponentMembers( typeof( Components.CloseButton ) ) },
        { typeof( Blazorise.Check<> ), PreserveComponentMembers( typeof( Components.Check<> ) ) },
        { typeof( Blazorise.DropdownToggle ), PreserveComponentMembers( typeof( Components.DropdownToggle ) ) },
        { typeof( Blazorise.Field ), PreserveComponentMembers( typeof( Components.Field ) ) },
        { typeof( Blazorise.FieldBody ), PreserveComponentMembers( typeof( Components.FieldBody ) ) },
        { typeof( Blazorise.FileInput ), PreserveComponentMembers( typeof( Components.FileInput ) ) },
        { typeof( Blazorise.Modal ), PreserveComponentMembers( typeof( Components.Modal ) ) },
        { typeof( Blazorise.ModalContent ), PreserveComponentMembers( typeof( Components.ModalContent) ) },
        { typeof( Blazorise.NumericPicker<> ), PreserveComponentMembers( typeof( Components.NumericPicker<> ) ) },
        { typeof( Blazorise.Button ), PreserveComponentMembers( typeof( Components.Button ) ) },
        { typeof( Blazorise.Radio<> ), PreserveComponentMembers( typeof( Components.Radio<> ) ) },
        { typeof( Blazorise.Switch<> ), PreserveComponentMembers( typeof( Components.Switch<> ) ) },
        { typeof( Blazorise.Step ), PreserveComponentMembers( typeof( Components.Step ) ) },
    };
}