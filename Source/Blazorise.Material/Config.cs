#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Blazorise.Material.Providers;
using Blazorise.Modules;
using Microsoft.Extensions.DependencyInjection;
using static Blazorise.Utilities.ReflectionHelper;
#endregion

namespace Blazorise.Material;

public static class Config
{
    [UnconditionalSuppressMessage( "Trimming", "IL2072", Justification = "ComponentMap returns a fresh dictionary whose implementation types are preserved by PreserveComponentMembers." )]
    public static IServiceCollection AddMaterialProviders( this IServiceCollection serviceCollection, Action<IClassProvider> configureClassProvider = null )
    {
        var classProvider = new MaterialClassProvider();

        configureClassProvider?.Invoke( classProvider );

        serviceCollection.AddSingleton<IClassProvider>( classProvider );
        serviceCollection.AddSingleton<IStyleProvider, MaterialStyleProvider>();
        serviceCollection.AddSingleton<IBehaviourProvider, MaterialBehaviourProvider>();
        serviceCollection.AddScoped<IThemeGenerator, MaterialThemeGenerator>();

        foreach ( var mapping in ComponentMap )
        {
            serviceCollection.AddTransient( mapping.Key, mapping.Value );
        }

        serviceCollection.AddScoped<IJSModalModule, Modules.MaterialJSModalModule>();

        Enumeration<Background>.SetNameBuilder( new MaterialEnumerationNameBuilder<Background>() );
        Enumeration<TextColor>.SetNameBuilder( new MaterialEnumerationNameBuilder<TextColor>() );

        return serviceCollection;
    }

    public static IDictionary<Type, Type> ComponentMap => new Dictionary<Type, Type>
    {
        { typeof( Blazorise.Addons ), PreserveComponentMembers( typeof( Components.Addons ) ) },
        { typeof( Blazorise.BarDropdownToggle ), PreserveComponentMembers( typeof( Components.BarDropdownToggle ) ) },
        { typeof( Blazorise.Badge ), PreserveComponentMembers( typeof( Components.Badge ) ) },
        { typeof( Blazorise.Button ), PreserveComponentMembers( typeof( Components.Button ) ) },
        { typeof( Blazorise.BreadcrumbLink ), PreserveComponentMembers( typeof( Components.BreadcrumbLink ) ) },
        { typeof( Blazorise.Carousel ), PreserveComponentMembers( typeof( Components.Carousel ) ) },
        { typeof( Blazorise.Check<> ), PreserveComponentMembers( typeof( Components.Check<> ) ) },
        { typeof( Blazorise.CarouselSlide ), PreserveComponentMembers( typeof( Components.CarouselSlide ) ) },
        { typeof( Blazorise.ColorInput ), PreserveComponentMembers( typeof( Components.ColorInput ) ) },
        { typeof( Blazorise.ColorPicker ), PreserveComponentMembers( typeof( Components.ColorPicker ) ) },
        { typeof( Blazorise._DatePickerCalendar<> ), PreserveComponentMembers( typeof( Components._DatePickerCalendar<> ) ) },
        { typeof( Blazorise._TimePickerMenu<> ), PreserveComponentMembers( typeof( Components._TimePickerMenu<> ) ) },
        { typeof( Blazorise.DropdownToggle ), PreserveComponentMembers( typeof( Components.DropdownToggle ) ) },
        { typeof( Blazorise.Field ), PreserveComponentMembers( typeof( Components.Field ) ) },
        { typeof( Blazorise.FileInput ), PreserveComponentMembers( typeof( Components.FileInput ) ) },
        { typeof( Blazorise.NumericPicker<> ), PreserveComponentMembers( typeof( Components.NumericPicker<> ) ) },
        { typeof( Blazorise.Progress ), PreserveComponentMembers( typeof( Components.Progress ) ) },
        { typeof( Blazorise.ProgressBar ), PreserveComponentMembers( typeof( Components.ProgressBar ) ) },
        { typeof( Blazorise.Radio<> ), PreserveComponentMembers( typeof( Components.Radio<> ) ) },
        { typeof( Blazorise.Slider<> ), PreserveComponentMembers( typeof( Components.Slider<> ) ) },
        { typeof( Blazorise.Switch<> ), PreserveComponentMembers( typeof( Components.Switch<> ) ) },
        { typeof( Blazorise.Step ), PreserveComponentMembers( typeof( Components.Step ) ) },
        { typeof( Blazorise.Steps ), PreserveComponentMembers( typeof( Components.Steps ) ) },
    };
}