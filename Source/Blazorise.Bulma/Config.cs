#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Blazorise.Bulma.Providers;
using Blazorise.Modules;
using Microsoft.Extensions.DependencyInjection;
using static Blazorise.Utilities.ReflectionHelper;
#endregion

namespace Blazorise.Bulma;

public static class Config
{
    [UnconditionalSuppressMessage( "Trimming", "IL2072", Justification = "ComponentMap returns a fresh dictionary whose implementation types are preserved by PreserveComponentMembers." )]
    public static IServiceCollection AddBulmaProviders( this IServiceCollection serviceCollection, Action<IClassProvider> configureClassProvider = null )
    {
        var classProvider = new BulmaClassProvider();

        configureClassProvider?.Invoke( classProvider );

        serviceCollection.AddSingleton<IClassProvider>( classProvider );
        serviceCollection.AddSingleton<IStyleProvider, BulmaStyleProvider>();
        serviceCollection.AddSingleton<IBehaviourProvider, BulmaBehaviourProvider>();
        serviceCollection.AddScoped<IThemeGenerator, BulmaThemeGenerator>();

        foreach ( var mapping in ComponentMap )
        {
            serviceCollection.AddTransient( mapping.Key, mapping.Value );
        }

        serviceCollection.AddScoped<IJSModalModule, Modules.BulmaJSModalModule>();

        Enumeration<Background>.SetNameBuilder( new BulmaEnumerationNameBuilder<Background>() );
        Enumeration<TextColor>.SetNameBuilder( new BulmaEnumerationNameBuilder<TextColor>() );

        return serviceCollection;
    }

    public static IDictionary<Type, Type> ComponentMap => new Dictionary<Type, Type>
    {
        { typeof( Blazorise.AccordionBody ), PreserveComponentMembers( typeof( Components.AccordionBody ) ) },
        { typeof( Blazorise.AccordionToggle ), PreserveComponentMembers( typeof( Components.AccordionToggle ) ) },
        { typeof( Blazorise.Addons ), PreserveComponentMembers( typeof( Components.Addons ) ) },
        { typeof( Blazorise.Badge ), PreserveComponentMembers( typeof( Components.Badge ) ) },
        { typeof( Blazorise.BarToggler ), PreserveComponentMembers( typeof( Components.BarToggler ) ) },
        { typeof( Blazorise.BarDropdown ), PreserveComponentMembers( typeof( Components.BarDropdown ) ) },
        { typeof( Blazorise.BarDropdownToggle ), PreserveComponentMembers( typeof( Components.BarDropdownToggle ) ) },
        { typeof( Blazorise.Breadcrumb ), PreserveComponentMembers( typeof( Components.Breadcrumb ) ) },
        { typeof( Blazorise.BreadcrumbLink ), PreserveComponentMembers( typeof( Components.BreadcrumbLink ) ) },
        { typeof( Blazorise.CardImage ), PreserveComponentMembers( typeof( Components.CardImage ) ) },
        { typeof( Blazorise.CardTitle ), PreserveComponentMembers( typeof( Components.CardTitle ) ) },
        { typeof( Blazorise.CardSubtitle ), PreserveComponentMembers( typeof( Components.CardSubtitle ) ) },
        { typeof( Blazorise.Carousel ), PreserveComponentMembers( typeof( Components.Carousel ) ) },
        { typeof( Blazorise.CarouselSlide ), PreserveComponentMembers( typeof( Components.CarouselSlide ) ) },
        { typeof( Blazorise.Check<> ), PreserveComponentMembers( typeof( Components.Check<> ) ) },
        { typeof( Blazorise.CollapseBody ), PreserveComponentMembers( typeof( Components.CollapseBody ) ) },
        { typeof( Blazorise.DateInput<> ), PreserveComponentMembers( typeof( Components.DateInput<> ) ) },
        { typeof( Blazorise.DropdownDivider ), PreserveComponentMembers( typeof( Components.DropdownDivider ) ) },
        { typeof( Blazorise.Dropdown ), PreserveComponentMembers( typeof( Components.Dropdown ) ) },
        { typeof( Blazorise.DropdownMenu ), PreserveComponentMembers( typeof( Components.DropdownMenu ) ) },
        { typeof( Blazorise.DropdownToggle ), PreserveComponentMembers( typeof( Components.DropdownToggle ) ) },
        { typeof( Blazorise.Field ), PreserveComponentMembers( typeof( Components.Field ) ) },
        { typeof( Blazorise.FieldLabel ), PreserveComponentMembers( typeof( Components.FieldLabel ) ) },
        { typeof( Blazorise.FieldHelp ), PreserveComponentMembers( typeof( Components.FieldHelp ) ) },
        { typeof( Blazorise.FieldBody ), PreserveComponentMembers( typeof( Components.FieldBody ) ) },
        { typeof( Blazorise.Fields ), PreserveComponentMembers( typeof( Components.Fields ) ) },
        { typeof( Blazorise.FileInput ), PreserveComponentMembers( typeof( Components.FileInput ) ) },
        { typeof( Blazorise.Heading ), PreserveComponentMembers( typeof( Components.Heading ) ) },
        { typeof( Blazorise.Jumbotron ), PreserveComponentMembers( typeof( Components.Jumbotron ) ) },
        { typeof( Blazorise.JumbotronSubtitle ), PreserveComponentMembers( typeof( Components.JumbotronSubtitle ) ) },
        { typeof( Blazorise.ModalContent ), PreserveComponentMembers( typeof( Components.ModalContent ) ) },
        { typeof( Blazorise.Radio<> ), PreserveComponentMembers( typeof( Components.Radio<> ) ) },
        { typeof( Blazorise.Select<> ), PreserveComponentMembers( typeof( Components.Select<> ) ) },
        { typeof( Blazorise.Switch<> ), PreserveComponentMembers( typeof( Components.Switch<> ) ) },
        { typeof( Blazorise.Button ), PreserveComponentMembers( typeof( Components.Button ) ) },
        { typeof( Blazorise.Table ), PreserveComponentMembers( typeof( Components.Table ) ) },
        { typeof( Blazorise.Tabs ), PreserveComponentMembers( typeof( Components.Tabs ) ) },
        { typeof( Blazorise.TextInput ), PreserveComponentMembers( typeof( Components.TextInput ) ) },
        { typeof( Blazorise.TimeInput<> ), PreserveComponentMembers( typeof( Components.TimeInput<> ) ) },
        { typeof( Blazorise.NumericInput<> ), PreserveComponentMembers( typeof( Components.NumericInput<> ) ) },
        { typeof( Blazorise.NumericPicker<> ), PreserveComponentMembers( typeof( Components.NumericPicker<> ) ) },
        { typeof( Blazorise.Pagination ), PreserveComponentMembers( typeof( Components.Pagination ) ) },
        { typeof( Blazorise.PaginationLink ), PreserveComponentMembers( typeof( Components.PaginationLink ) ) },
        { typeof( Blazorise.Progress ), PreserveComponentMembers( typeof( Components.Progress ) ) },
        { typeof( Blazorise.ProgressBar ), PreserveComponentMembers( typeof( Components.ProgressBar ) ) },
        { typeof( Blazorise.Steps ), PreserveComponentMembers( typeof( Components.Steps ) ) },
        { typeof( Blazorise.Step ), PreserveComponentMembers( typeof( Components.Step ) ) },
    };
}