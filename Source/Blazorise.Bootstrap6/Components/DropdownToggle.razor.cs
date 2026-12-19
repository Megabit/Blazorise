#region Using directives
using Blazorise.Utilities;
#endregion

namespace Blazorise.Bootstrap6.Components;

public partial class DropdownToggle : Blazorise.DropdownToggle
{
    #region Methods

    /// <inheritdoc />
    protected override void BuildClasses( ClassBuilder builder )
    {
        var isSubmenu = IsSubmenu;

        builder.Append( ClassProvider.DropdownToggle( isSubmenu, EffectiveOutline ) );

        if ( Ghost )
        {
            builder.Append( ClassProvider.DropdownToggleGhost( Ghost, Color ) );
        }
        else if ( isSubmenu )
        {
            builder.Append( ClassProvider.DropdownToggleColor( Color, EffectiveOutline ) );
        }
        else
        {
            builder.Append( ClassProvider.ButtonColor( Color, EffectiveOutline ) );
        }

        builder.Append( ClassProvider.DropdownToggleSize( ThemeSize, EffectiveOutline ) );
        builder.Append( ClassProvider.DropdownToggleSplit( Split ) );
        builder.Append( ClassProvider.DropdownToggleIcon( IsToggleIconVisible ) );
        builder.Append( Class );
        builder.Append( UtilityClassBuilder.Class );
    }

    #endregion

    #region Properties

    protected bool IsSubmenu => ParentDropdown is Dropdown { IsSubmenu: true } || ParentDropdown?.Submenu == true;

    #endregion
}