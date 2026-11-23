#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Blazorise.AntDesign.Modules;
using Blazorise.AntDesign.Providers;
using Blazorise.Modules;
using Microsoft.Extensions.DependencyInjection;
using static Blazorise.Utilities.ReflectionHelper;
#endregion

namespace Blazorise.AntDesign;

public static class Config
{
    /// <summary>
    /// Adds a ant design providers and component mappings.
    /// </summary>
    /// <param name="serviceCollection"></param>
    /// <returns></returns>
    [UnconditionalSuppressMessage( "Trimming", "IL2072", Justification = "ComponentMap returns a fresh dictionary whose implementation types are preserved by PreserveComponentMembers." )]
    public static IServiceCollection AddAntDesignProviders( this IServiceCollection serviceCollection, Action<IClassProvider> configureClassProvider = null )
    {
        var classProvider = new AntDesignClassProvider();

        configureClassProvider?.Invoke( classProvider );

        serviceCollection.AddSingleton<IClassProvider>( classProvider );
        serviceCollection.AddSingleton<IStyleProvider, AntDesignStyleProvider>();
        serviceCollection.AddSingleton<IBehaviourProvider, AntDesignBehaviourProvider>();
        serviceCollection.AddScoped<IThemeGenerator, AntDesignThemeGenerator>();
        serviceCollection.AddScoped<AntDesignJSSegmentedModule>();
        serviceCollection.AddScoped<AntDesignJSWaveModule>();

        foreach ( var mapping in ComponentMap )
        {
            serviceCollection.AddTransient( mapping.Key, mapping.Value );
        }

        serviceCollection.AddScoped<IJSModalModule, Modules.AntDesignJSModalModule>();

        Enumeration<Background>.SetNameBuilder( new AntDesignEnumerationNameBuilder<Background>() );
        Enumeration<TextColor>.SetNameBuilder( new AntDesignEnumerationNameBuilder<TextColor>() );

        return serviceCollection;
    }

    public static IDictionary<Type, Type> ComponentMap => new Dictionary<Type, Type>
    {
        { typeof( Blazorise.AccordionHeader ), PreserveComponentMembers( typeof( Components.AccordionHeaderCollapse ) ) },
        { typeof( Blazorise.AccordionToggle ), PreserveComponentMembers( typeof( Components.AccordionToggle ) ) },
        { typeof( Blazorise.Addon ), PreserveComponentMembers( typeof( Components.Addon ) ) },
        { typeof( Blazorise.AddonLabel ), PreserveComponentMembers( typeof( Components.AddonLabel ) ) },
        { typeof( Blazorise.Addons ), PreserveComponentMembers( typeof( Components.Addons ) ) },
        { typeof( Blazorise.Alert ), PreserveComponentMembers( typeof( Components.Alert ) ) },
        { typeof( Blazorise.AlertDescription ), PreserveComponentMembers( typeof( Components.AlertDescription ) ) },
        { typeof( Blazorise.AlertMessage ), PreserveComponentMembers( typeof( Components.AlertMessage ) ) },
        { typeof( Blazorise.Badge ), PreserveComponentMembers( typeof( Components.Badge ) ) },
        { typeof( Blazorise.Bar ), PreserveComponentMembers( typeof( Components.Bar ) ) },
        { typeof( Blazorise.BarBrand ), PreserveComponentMembers( typeof( Components.BarBrand ) ) },
        { typeof( Blazorise.BarDropdown ), PreserveComponentMembers( typeof( Components.BarDropdown ) ) },
        { typeof( Blazorise.BarDropdownDivider ), PreserveComponentMembers( typeof( Components.BarDropdownDivider ) ) },
        { typeof( Blazorise.BarDropdownItem ), PreserveComponentMembers( typeof( Components.BarDropdownItem ) ) },
        { typeof( Blazorise.BarDropdownMenu ), PreserveComponentMembers( typeof( Components.BarDropdownMenu ) ) },
        { typeof( Blazorise.BarDropdownToggle ), PreserveComponentMembers( typeof( Components.BarDropdownToggle ) ) },
        { typeof( Blazorise.BarEnd ), PreserveComponentMembers( typeof( Components.BarEnd ) ) },
        { typeof( Blazorise.BarIcon ), PreserveComponentMembers( typeof( Components.BarIcon ) ) },
        { typeof( Blazorise.BarItem ), PreserveComponentMembers( typeof( Components.BarItem ) ) },
        { typeof( Blazorise.BarLink ), PreserveComponentMembers( typeof( Components.BarLink ) ) },
        { typeof( Blazorise.BarMenu ), PreserveComponentMembers( typeof( Components.BarMenu ) ) },
        { typeof( Blazorise.BarStart ), PreserveComponentMembers( typeof( Components.BarStart ) ) },
        { typeof( Blazorise.BarToggler ), PreserveComponentMembers( typeof( Components.BarToggler ) ) },
        { typeof( Blazorise.Breadcrumb ), PreserveComponentMembers( typeof( Components.Breadcrumb ) ) },
        { typeof( Blazorise.BreadcrumbItem ), PreserveComponentMembers( typeof( Components.BreadcrumbItem ) ) },
        { typeof( Blazorise.BreadcrumbLink ), PreserveComponentMembers( typeof( Components.BreadcrumbLink ) ) },
        { typeof( Blazorise.Button ), PreserveComponentMembers( typeof( Components.Button ) ) },
        { typeof( Blazorise.CardActions ), PreserveComponentMembers( typeof( Components.CardActions ) ) },
        { typeof( Blazorise.CardHeader ), PreserveComponentMembers( typeof( Components.CardHeader ) ) },
        { typeof( Blazorise.CardImage ), PreserveComponentMembers( typeof( Components.CardImage ) ) },
        { typeof( Blazorise.CardLink ), PreserveComponentMembers( typeof( Components.CardLink ) ) },
        { typeof( Blazorise.Carousel ), PreserveComponentMembers( typeof( Components.Carousel ) ) },
        { typeof( Blazorise.CarouselSlide ), PreserveComponentMembers( typeof( Components.CarouselSlide ) ) },
        { typeof( Blazorise.Check<> ), PreserveComponentMembers( typeof( Components.Check<> ) ) },
        { typeof( Blazorise.CloseButton ), PreserveComponentMembers( typeof( Components.CloseButton ) ) },
        { typeof( Blazorise.CollapseHeader ), PreserveComponentMembers( typeof( Components.CollapseHeader ) ) },
        { typeof( Blazorise.ColorInput ), PreserveComponentMembers( typeof( Components.ColorInput ) ) },
        { typeof( Blazorise.ColorPicker ), PreserveComponentMembers( typeof( Components.ColorPicker ) ) },
        { typeof( Blazorise.DateInput<> ), PreserveComponentMembers( typeof( Components.DateInput<> ) ) },
        { typeof( Blazorise.DatePicker<> ), PreserveComponentMembers( typeof( Components.DatePicker<> ) ) },
        { typeof( Blazorise.Divider ), PreserveComponentMembers( typeof( Components.Divider ) ) },
        { typeof( Blazorise.Dropdown ), PreserveComponentMembers( typeof( Components.Dropdown ) ) },
        { typeof( Blazorise.DropdownDivider ), PreserveComponentMembers( typeof( Components.DropdownDivider ) ) },
        { typeof( Blazorise.DropdownHeader ), PreserveComponentMembers( typeof( Components.DropdownHeader ) ) },
        { typeof( Blazorise.DropdownItem ), PreserveComponentMembers( typeof( Components.DropdownItem ) ) },
        { typeof( Blazorise.DropdownMenu ), PreserveComponentMembers( typeof( Components.DropdownMenu ) ) },
        { typeof( Blazorise.DropdownToggle ), PreserveComponentMembers( typeof( Components.DropdownToggle ) ) },
        { typeof( Blazorise.Field ), PreserveComponentMembers( typeof( Components.Field ) ) },
        { typeof( Blazorise.FieldBody ), PreserveComponentMembers( typeof( Components.FieldBody ) ) },
        { typeof( Blazorise.FieldLabel ), PreserveComponentMembers( typeof( Components.FieldLabel ) ) },
        { typeof( Blazorise.FieldsLabel ), PreserveComponentMembers( typeof( Components.FieldsLabel ) ) },
        { typeof( Blazorise.FigureImage ), PreserveComponentMembers( typeof( Components.FigureImage ) ) },
        { typeof( Blazorise.FileInput ), PreserveComponentMembers( typeof( Components.FileInput ) ) },
        { typeof( Blazorise.FilePicker ), PreserveComponentMembers( typeof( Components.FilePicker ) ) },
        { typeof( Blazorise.ListGroup ), PreserveComponentMembers( typeof( Components.ListGroup ) ) },
        { typeof( Blazorise.MemoInput ), PreserveComponentMembers( typeof( Components.MemoInput ) ) },
        { typeof( Blazorise.ModalContent ), PreserveComponentMembers( typeof( Components.ModalContent ) ) },
        { typeof( Blazorise.NumericInput<> ), PreserveComponentMembers( typeof( Components.NumericInput<> ) ) },
        { typeof( Blazorise.NumericPicker<> ), PreserveComponentMembers( typeof( Components.NumericPicker<> ) ) },
        { typeof( Blazorise.Offcanvas ), PreserveComponentMembers( typeof( Components.Offcanvas ) ) },
        { typeof( Blazorise.OffcanvasHeader ), PreserveComponentMembers( typeof( Components.OffcanvasHeader ) ) },
        { typeof( Blazorise.PageProgress ), PreserveComponentMembers( typeof( Components.PageProgress ) ) },
        { typeof( Blazorise.Progress ), PreserveComponentMembers( typeof( Components.Progress ) ) },
        { typeof( Blazorise.ProgressBar ), PreserveComponentMembers( typeof( Components.ProgressBar ) ) },
        { typeof( Blazorise.Radio<> ), PreserveComponentMembers( typeof( Components.Radio<> ) ) },
        { typeof( Blazorise.RadioGroup<> ), PreserveComponentMembers( typeof( Components.RadioGroup<> ) ) },
        { typeof( Blazorise.RangeSlider<> ), PreserveComponentMembers( typeof( Components.RangeSlider<> ) ) },
        { typeof( Blazorise.Rating ), PreserveComponentMembers( typeof( Components.Rating ) ) },
        { typeof( Blazorise.RatingItem ), PreserveComponentMembers( typeof( Components.RatingItem ) ) },
        { typeof( Blazorise.Select<> ), PreserveComponentMembers( typeof( Components.Select<> ) ) },
        { typeof( Blazorise.SelectGroup ), PreserveComponentMembers( typeof( Components.SelectGroup ) ) },
        { typeof( Blazorise.SelectItem<> ), PreserveComponentMembers( typeof( Components.SelectItem<> ) ) },
        { typeof( Blazorise.Skeleton ), PreserveComponentMembers( typeof( Components.Skeleton ) ) },
        { typeof( Blazorise.SkeletonItem ), PreserveComponentMembers( typeof( Components.SkeletonItem ) ) },
        { typeof( Blazorise.Slider<> ), PreserveComponentMembers( typeof( Components.Slider<> ) ) },
        { typeof( Blazorise.Step ), PreserveComponentMembers( typeof( Components.Step ) ) },
        { typeof( Blazorise.StepPanel ), PreserveComponentMembers( typeof( Components.StepPanel ) ) },
        { typeof( Blazorise.Steps ), PreserveComponentMembers( typeof( Components.Steps ) ) },
        { typeof( Blazorise.StepsContent ), PreserveComponentMembers( typeof( Components.StepsContent ) ) },
        { typeof( Blazorise.Switch<> ), PreserveComponentMembers( typeof( Components.Switch<> ) ) },
        { typeof( Blazorise.Tab ), PreserveComponentMembers( typeof( Components.Tab ) ) },
        { typeof( Blazorise.Table ), PreserveComponentMembers( typeof( Components.Table ) ) },
        { typeof( Blazorise.TableBody ), PreserveComponentMembers( typeof( Components.TableBody ) ) },
        { typeof( Blazorise.TableCaption ), PreserveComponentMembers( typeof( Components.TableCaption ) ) },
        { typeof( Blazorise.TableFooter ), PreserveComponentMembers( typeof( Components.TableFooter ) ) },
        { typeof( Blazorise.TableHeader ), PreserveComponentMembers( typeof( Components.TableHeader ) ) },
        { typeof( Blazorise.TableRowHeader ), PreserveComponentMembers( typeof( Components.TableRowHeader ) ) },
        { typeof( Blazorise.TabPanel ), PreserveComponentMembers( typeof( Components.TabPanel ) ) },
        { typeof( Blazorise.Tabs ), PreserveComponentMembers( typeof( Components.Tabs ) ) },
        { typeof( Blazorise.TabsContent ), PreserveComponentMembers( typeof( Components.TabsContent ) ) },
        { typeof( Blazorise.TextInput ), PreserveComponentMembers( typeof( Components.TextInput ) ) },
        { typeof( Blazorise.TimeInput<> ), PreserveComponentMembers( typeof( Components.TimeInput<> ) ) },
        { typeof( Blazorise.TimePicker<> ), PreserveComponentMembers( typeof( Components.TimePicker<> ) ) },
        { typeof( Blazorise.Toast ), PreserveComponentMembers( typeof( Components.Toast ) ) },
        { typeof( Blazorise.ToastBody ), PreserveComponentMembers( typeof( Components.ToastBody ) ) },
        { typeof( Blazorise.Toaster ), PreserveComponentMembers( typeof( Components.Toaster ) ) },
        { typeof( Blazorise.ToastHeader ), PreserveComponentMembers( typeof( Components.ToastHeader ) ) },
        { typeof( Blazorise.ValidationWarning ), PreserveComponentMembers( typeof( Components.ValidationWarning ) ) },
    };
}