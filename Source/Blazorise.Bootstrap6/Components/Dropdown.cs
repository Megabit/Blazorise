namespace Blazorise.Bootstrap6.Components;

public class Dropdown : Blazorise.Dropdown
{
    /// <summary>
    /// Gets whether this dropdown is nested or explicitly configured as a submenu.
    /// </summary>
    public bool IsSubmenu => IsDropdownSubmenu;
}