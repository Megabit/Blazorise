#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Blazorise.Modules;
using Blazorise.Tailwind.Providers;
using Microsoft.Extensions.DependencyInjection;
using static Blazorise.Utilities.ReflectionHelper;
#endregion

namespace Blazorise.Tailwind;

public static class Config
{
    /// <summary>
    /// Adds a bootstrap providers and component mappings.
    /// </summary>
    /// <param name="serviceCollection"></param>
    /// <returns></returns>
    public static IServiceCollection AddTailwindProviders( this IServiceCollection serviceCollection, Action<IClassProvider> configureClassProvider = null )
    {
        var classProvider = new TailwindClassProvider();

        configureClassProvider?.Invoke( classProvider );

        serviceCollection.AddSingleton<IClassProvider>( classProvider );
        serviceCollection.AddSingleton<IStyleProvider, TailwindStyleProvider>();
        serviceCollection.AddSingleton<IBehaviourProvider, TailwindBehaviourProvider>();
        serviceCollection.AddScoped<IThemeGenerator, TailwindThemeGenerator>();

        serviceCollection.AddTailwindComponents();

        serviceCollection.AddScoped<IJSModalModule, Modules.TailwindJSModalModule>();

        Enumeration<Background>.SetNameBuilder( new TailwindEnumerationNameBuilder<Background>() );
        Enumeration<TextColor>.SetNameBuilder( new TailwindEnumerationNameBuilder<TextColor>() );

        return serviceCollection;
    }

    [UnconditionalSuppressMessage( "Trimming", "IL2072", Justification = "ComponentMap returns a fresh dictionary whose implementation types are preserved by PreserveComponentMembers." )]
    public static IServiceCollection AddTailwindComponents( this IServiceCollection serviceCollection )
    {
        foreach ( var mapping in ComponentMap )
        {
            serviceCollection.AddTransient( mapping.Key, mapping.Value );
        }

        return serviceCollection;
    }

    public static IDictionary<Type, Type> ComponentMap => new Dictionary<Type, Type>
    {
        { typeof( Blazorise.Accordion ), PreserveComponentMembers( typeof( Components.Accordion ) ) },
        { typeof( Blazorise.AccordionBody ), PreserveComponentMembers( typeof( Components.AccordionBody ) ) },
        { typeof( Blazorise.AccordionToggle ), PreserveComponentMembers( typeof( Components.AccordionToggle ) ) },
        { typeof( Blazorise.Addon ), PreserveComponentMembers( typeof( Components.Addon ) ) },
        { typeof( Blazorise.Addons ), PreserveComponentMembers( typeof( Components.Addons ) ) },
        { typeof( Blazorise.Badge ), PreserveComponentMembers( typeof( Components.Badge ) ) },
        { typeof( Blazorise.Bar ), PreserveComponentMembers( typeof( Components.Bar ) ) },
        { typeof( Blazorise.BarDropdown ), PreserveComponentMembers( typeof( Components.BarDropdown ) ) },
        { typeof( Blazorise.BarDropdownItem ), PreserveComponentMembers( typeof( Components.BarDropdownItem ) ) },
        { typeof( Blazorise.BarDropdownMenu ), PreserveComponentMembers( typeof( Components.BarDropdownMenu ) ) },
        { typeof( Blazorise.BarDropdownToggle ), PreserveComponentMembers( typeof( Components.BarDropdownToggle ) ) },
        { typeof( Blazorise.BarEnd ), PreserveComponentMembers( typeof( Components.BarEnd ) ) },
        { typeof( Blazorise.BarItem ), PreserveComponentMembers( typeof( Components.BarItem ) ) },
        { typeof( Blazorise.BarLink ), PreserveComponentMembers( typeof( Components.BarLink ) ) },
        { typeof( Blazorise.BarMenu ), PreserveComponentMembers( typeof( Components.BarMenu ) ) },
        { typeof( Blazorise.BarStart ), PreserveComponentMembers( typeof( Components.BarStart ) ) },
        { typeof( Blazorise.BarToggler ), PreserveComponentMembers( typeof( Components.BarToggler ) ) },
        { typeof( Blazorise.Breadcrumb ), PreserveComponentMembers( typeof( Components.Breadcrumb ) ) },
        { typeof( Blazorise.BreadcrumbItem ), PreserveComponentMembers( typeof( Components.BreadcrumbItem ) ) },
        { typeof( Blazorise.BreadcrumbLink ), PreserveComponentMembers( typeof( Components.BreadcrumbLink ) ) },
        { typeof( Blazorise.CardImage ), PreserveComponentMembers( typeof( Components.CardImage ) ) },
        { typeof( Blazorise.CardText ), PreserveComponentMembers( typeof( Components.CardText ) ) },
        { typeof( Blazorise.Carousel ), PreserveComponentMembers( typeof( Components.Carousel ) ) },
        { typeof( Blazorise.CarouselSlide ), PreserveComponentMembers( typeof( Components.CarouselSlide ) ) },
        { typeof( Blazorise.Check<> ), PreserveComponentMembers( typeof( Components.Check<> ) ) },
        { typeof( Blazorise.CloseButton ), PreserveComponentMembers( typeof( Components.CloseButton ) ) },
        { typeof( Blazorise.CollapseBody ), PreserveComponentMembers( typeof( Components.CollapseBody ) ) },
        { typeof( Blazorise.ColorPicker ), PreserveComponentMembers( typeof( Components.ColorPicker ) ) },
        { typeof( Blazorise.Dropdown ), PreserveComponentMembers( typeof( Components.Dropdown ) ) },
        { typeof( Blazorise.DropdownHeader ), PreserveComponentMembers( typeof( Components.DropdownHeader ) ) },
        { typeof( Blazorise.DropdownItem ), PreserveComponentMembers( typeof( Components.DropdownItem ) ) },
        { typeof( Blazorise.DropdownMenu ), PreserveComponentMembers( typeof( Components.DropdownMenu ) ) },
        { typeof( Blazorise.DropdownToggle ), PreserveComponentMembers( typeof( Components.DropdownToggle ) ) },
        { typeof( Blazorise.Button ), PreserveComponentMembers( typeof( Components.Button ) ) },
        { typeof( Blazorise.Field ), PreserveComponentMembers( typeof( Components.Field ) ) },
        { typeof( Blazorise.FileInput ), PreserveComponentMembers( typeof( Components.FileInput ) ) },
        { typeof( Blazorise.Modal ), PreserveComponentMembers( typeof( Components.Modal ) ) },
        { typeof( Blazorise.ModalContent ), PreserveComponentMembers( typeof( Components.ModalContent ) ) },
        { typeof( Blazorise.NumericPicker<> ), PreserveComponentMembers( typeof( Components.NumericPicker<> ) ) },
        { typeof( Blazorise.Offcanvas ), PreserveComponentMembers( typeof( Components.Offcanvas ) ) },
        { typeof( Blazorise.Progress ), PreserveComponentMembers( typeof( Components.Progress ) ) },
        { typeof( Blazorise.ProgressBar ), PreserveComponentMembers( typeof( Components.ProgressBar ) ) },
        { typeof( Blazorise.Radio<> ), PreserveComponentMembers( typeof( Components.Radio<> ) ) },
        { typeof( Blazorise.RadioGroup<> ), PreserveComponentMembers( typeof( Components.RadioGroup<> ) ) },
        { typeof( Blazorise.RangeSlider<> ), PreserveComponentMembers( typeof( Components.RangeSlider<> ) ) },
        { typeof( Blazorise.Step ), PreserveComponentMembers( typeof( Components.Step ) ) },
        { typeof( Blazorise.Switch<> ), PreserveComponentMembers( typeof( Components.Switch<> ) ) },
        { typeof( Blazorise.Toast ), PreserveComponentMembers( typeof( Components.Toast ) ) },
    };
}