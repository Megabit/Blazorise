#region Using directives
using System;
using System.Collections.Generic;
using Blazorise.Bootstrap6.Providers;
using Blazorise.Modules;
using Microsoft.Extensions.DependencyInjection;
#endregion

namespace Blazorise.Bootstrap6;

public static class Config
{
    /// <summary>
    /// Adds the experimental Bootstrap 6 providers and component mappings.
    /// </summary>
    /// <param name="serviceCollection"></param>
    /// <returns></returns>
    public static IServiceCollection AddBootstrap6Providers( this IServiceCollection serviceCollection, Action<IClassProvider> configureClassProvider = null )
    {
        var classProvider = new Bootstrap6ClassProvider();

        configureClassProvider?.Invoke( classProvider );

        serviceCollection.AddSingleton<IClassProvider>( classProvider );
        serviceCollection.AddSingleton<IStyleProvider, Bootstrap6StyleProvider>();
        serviceCollection.AddSingleton<IBehaviourProvider, Bootstrap6BehaviourProvider>();
        serviceCollection.AddScoped<IThemeGenerator, Bootstrap6ThemeGenerator>();

        serviceCollection.AddBootstrap6Components();

        serviceCollection.AddScoped<IJSModalModule, Modules.BootstrapJSModalModule>();

        Enumeration<Background>.SetNameBuilder( new Bootstrap6EnumerationNameBuilder<Background>() );
        Enumeration<TextColor>.SetNameBuilder( new Bootstrap6EnumerationNameBuilder<TextColor>() );

        return serviceCollection;
    }

    public static IServiceCollection AddBootstrap6Components( this IServiceCollection serviceCollection )
    {
        foreach ( var mapping in ComponentMap )
        {
            serviceCollection.AddTransient( mapping.Key, mapping.Value );
        }

        return serviceCollection;
    }

    public static IDictionary<Type, Type> ComponentMap => new Dictionary<Type, Type>
    {
        { typeof( Blazorise.AccordionBody ), typeof( Components.AccordionBody ) },
        { typeof( Blazorise.CollapseBody ), typeof( Components.CollapseBody ) },
        { typeof( Blazorise.AccordionToggle ), typeof( Components.AccordionToggle ) },
        { typeof( Blazorise.Addon ), typeof( Components.Addon ) },
        { typeof( Blazorise.Addons ), typeof( Components.Addons ) },
        { typeof( Blazorise.BarToggler ), typeof( Components.BarToggler ) },
        { typeof( Blazorise.BarDropdown ), typeof( Components.BarDropdown ) },
        { typeof( Blazorise.BarDropdownMenu ), typeof( Components.BarDropdownMenu ) },
        { typeof( Blazorise.Button ), typeof( Components.Button ) },
        { typeof( Blazorise.Card ), typeof( Components.Card ) },
        { typeof( Blazorise.CardTitle ), typeof( Components.CardTitle ) },
        { typeof( Blazorise.CardSubtitle ), typeof( Components.CardSubtitle ) },
        { typeof( Blazorise.Carousel ), typeof( Components.Carousel ) },
        { typeof( Blazorise.CloseButton ), typeof( Components.CloseButton ) },
        { typeof( Blazorise.Check<> ), typeof( Components.Check<> ) },
        { typeof( Blazorise.Dropdown ), typeof( Components.Dropdown ) },
        { typeof( Blazorise.DropdownToggle ), typeof( Components.DropdownToggle ) },
        { typeof( Blazorise.Fields ), typeof( Components.Fields ) },
        { typeof( Blazorise.Field ), typeof( Components.Field ) },
        { typeof( Blazorise.FieldBody ), typeof( Components.FieldBody ) },
        { typeof( Blazorise.FileInput ), typeof( Components.FileInput ) },
        { typeof( Blazorise.Offcanvas ), typeof( Components.Offcanvas ) },
        { typeof( Blazorise.Slider<> ), typeof( Components.Slider<> ) },
        { typeof( Blazorise.Modal ), typeof( Components.Modal ) },
        { typeof( Blazorise.ModalContent ), typeof( Components.ModalContent ) },
        { typeof( Blazorise.NumericPicker<> ), typeof( Components.NumericPicker<> ) },
        { typeof( Blazorise.Radio<> ), typeof( Components.Radio<> ) },
        { typeof( Blazorise.Switch<> ), typeof( Components.Switch<> ) },
        { typeof( Blazorise.Step ), typeof( Components.Step ) },
        { typeof( Blazorise.Steps ), typeof( Components.Steps ) },
    };
}