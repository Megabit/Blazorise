#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Blazorise.FluentUI2.Providers;
using Blazorise.Modules;
using Microsoft.Extensions.DependencyInjection;
using static Blazorise.Utilities.ReflectionHelper;
#endregion

namespace Blazorise.FluentUI2;

public static class Config
{
    [UnconditionalSuppressMessage( "Trimming", "IL2072", Justification = "ComponentMap returns a fresh dictionary whose implementation types are preserved by PreserveComponentMembers." )]
    public static IServiceCollection AddFluentUI2Providers( this IServiceCollection serviceCollection, Action<IClassProvider> configureClassProvider = null )
    {
        var classProvider = new FluentUI2ClassProvider();

        configureClassProvider?.Invoke( classProvider );

        serviceCollection.AddSingleton<IClassProvider>( classProvider );
        serviceCollection.AddSingleton<IStyleProvider, FluentUI2StyleProvider>();
        serviceCollection.AddSingleton<IBehaviourProvider, FluentUI2BehaviourProvider>();
        serviceCollection.AddScoped<IThemeGenerator, FluentUI2ThemeGenerator>();

        foreach ( var mapping in ComponentMap )
        {
            serviceCollection.AddTransient( mapping.Key, mapping.Value );
        }

        serviceCollection.AddScoped<IJSModalModule, Modules.FluentUI2JSModalModule>();

        Enumeration<Background>.SetNameBuilder( new FluentUI2EnumerationNameBuilder<Background>() );
        Enumeration<TextColor>.SetNameBuilder( new FluentUI2EnumerationNameBuilder<TextColor>() );

        return serviceCollection;
    }

    public static IDictionary<Type, Type> ComponentMap => new Dictionary<Type, Type>
    {
        { typeof( Blazorise.AccordionToggle ), PreserveComponentMembers( typeof( Components.AccordionToggle ) ) },
        { typeof( Blazorise.Addon ), PreserveComponentMembers( typeof( Components.Addon ) ) },
        { typeof( Blazorise.Addons ), PreserveComponentMembers( typeof( Components.Addons ) ) },
        { typeof( Blazorise.Alert ), PreserveComponentMembers( typeof( Components.Alert ) ) },
        { typeof( Blazorise.AlertDescription ), PreserveComponentMembers( typeof( Components.AlertDescription ) ) },
        { typeof( Blazorise.AlertMessage ), PreserveComponentMembers( typeof( Components.AlertMessage ) ) },
        { typeof( Blazorise.BarDropdownItem ), PreserveComponentMembers( typeof( Components.BarDropdownItem ) ) },
        { typeof( Blazorise.BarDropdownMenu ), PreserveComponentMembers( typeof( Components.BarDropdownMenu ) ) },
        { typeof( Blazorise.BarDropdownToggle ), PreserveComponentMembers( typeof( Components.BarDropdownToggle ) ) },
        { typeof( Blazorise.BarToggler ), PreserveComponentMembers( typeof( Components.BarToggler ) ) },
        { typeof( Blazorise.Breadcrumb ), PreserveComponentMembers( typeof( Components.Breadcrumb ) ) },
        { typeof( Blazorise.BreadcrumbItem ), PreserveComponentMembers( typeof( Components.BreadcrumbItem ) ) },
        { typeof( Blazorise.BreadcrumbLink ), PreserveComponentMembers( typeof( Components.BreadcrumbLink ) ) },
        { typeof( Blazorise.Button ), PreserveComponentMembers( typeof( Components.Button ) ) },
        { typeof( Blazorise.CardHeader ), PreserveComponentMembers( typeof( Components.CardHeader ) ) },
        { typeof( Blazorise.Carousel ), PreserveComponentMembers( typeof( Components.Carousel ) ) },
        { typeof( Blazorise.Check<> ), PreserveComponentMembers( typeof( Components.Check<> ) ) },
        { typeof( Blazorise.CloseButton ), PreserveComponentMembers( typeof( Components.CloseButton ) ) },
        { typeof( Blazorise.ColorInput ), PreserveComponentMembers( typeof( Components.ColorInput ) ) },
        { typeof( Blazorise.ColorPicker ), PreserveComponentMembers( typeof( Components.ColorPicker ) ) },
        { typeof( Blazorise.DateInput<> ), PreserveComponentMembers( typeof( Components.DateInput<> ) ) },
        { typeof( Blazorise.DatePicker<> ), PreserveComponentMembers( typeof( Components.DatePicker<> ) ) },
        { typeof( Blazorise.Divider ), PreserveComponentMembers( typeof( Components.Divider ) ) },
        { typeof( Blazorise.DropdownHeader ), PreserveComponentMembers( typeof( Components.DropdownHeader ) ) },
        { typeof( Blazorise.DropdownItem ), PreserveComponentMembers( typeof( Components.DropdownItem ) ) },
        { typeof( Blazorise.DropdownMenu ), PreserveComponentMembers( typeof( Components.DropdownMenu ) ) },
        { typeof( Blazorise.DropdownToggle ), PreserveComponentMembers( typeof( Components.DropdownToggle ) ) },
        { typeof( Blazorise.Field ), PreserveComponentMembers( typeof( Components.Field ) ) },
        { typeof( Blazorise.FieldHelp ), PreserveComponentMembers( typeof( Components.FieldHelp ) ) },
        { typeof( Blazorise.FieldLabel ), PreserveComponentMembers( typeof( Components.FieldLabel ) ) },
        { typeof( Blazorise.FileInput ), PreserveComponentMembers( typeof( Components.FileInput ) ) },
        { typeof( Blazorise.InputMask ), PreserveComponentMembers( typeof( Components.InputMask ) ) },
        { typeof( Blazorise.MemoInput ), PreserveComponentMembers( typeof( Components.MemoInput ) ) },
        { typeof( Blazorise.Modal ), PreserveComponentMembers( typeof( Components.Modal ) ) },
        { typeof( Blazorise.ModalContent ), PreserveComponentMembers( typeof( Components.ModalContent ) ) },
        { typeof( Blazorise.NumericInput<> ), PreserveComponentMembers( typeof( Components.NumericInput<> ) ) },
        { typeof( Blazorise.NumericPicker<> ), PreserveComponentMembers( typeof( Components.NumericPicker<> ) ) },
        { typeof( Blazorise.Offcanvas ), PreserveComponentMembers( typeof( Components.Offcanvas ) ) },
        { typeof( Blazorise.ProgressBar ), PreserveComponentMembers( typeof( Components.ProgressBar ) ) },
        { typeof( Blazorise.Radio<> ), PreserveComponentMembers( typeof( Components.Radio<> ) ) },
        { typeof( Blazorise.RangeSlider<> ), PreserveComponentMembers( typeof( Components.RangeSlider<> ) ) },
        { typeof( Blazorise.Rating ), PreserveComponentMembers( typeof( Components.Rating ) ) },
        { typeof( Blazorise.RatingItem ), PreserveComponentMembers( typeof( Components.RatingItem ) ) },
        { typeof( Blazorise.Select<> ), PreserveComponentMembers( typeof( Components.Select<> ) ) },
        { typeof( Blazorise.Skeleton ), PreserveComponentMembers( typeof( Components.Skeleton ) ) },
        { typeof( Blazorise.SkeletonItem ), PreserveComponentMembers( typeof( Components.SkeletonItem ) ) },
        { typeof( Blazorise.Slider<> ), PreserveComponentMembers( typeof( Components.Slider<> ) ) },
        { typeof( Blazorise.Step ), PreserveComponentMembers( typeof( Components.Step ) ) },
        { typeof( Blazorise.Switch<> ), PreserveComponentMembers( typeof( Components.Switch<> ) ) },
        { typeof( Blazorise.Tab ), PreserveComponentMembers( typeof( Components.Tab ) ) },
        { typeof( Blazorise.Tabs ), PreserveComponentMembers( typeof( Components.Tabs ) ) },
        { typeof( Blazorise.TextInput ), PreserveComponentMembers( typeof( Components.TextInput ) ) },
        { typeof( Blazorise.TimeInput<> ), PreserveComponentMembers( typeof( Components.TimeInput<> ) ) },
        { typeof( Blazorise.TimePicker<> ), PreserveComponentMembers( typeof( Components.TimePicker<> ) ) },
        { typeof( Blazorise.Toast ), PreserveComponentMembers( typeof( Components.Toast ) ) },
        { typeof( Blazorise.ValidationError ), PreserveComponentMembers( typeof( Components.ValidationError ) ) },
        { typeof( Blazorise.ValidationSuccess ), PreserveComponentMembers( typeof( Components.ValidationSuccess ) ) },
        { typeof( Blazorise.ValidationWarning ), PreserveComponentMembers( typeof( Components.ValidationWarning ) ) },
    };
}