#region Using directives
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Web;
#endregion

namespace Blazorise.Bootstrap6.Components;

public partial class AccordionToggle
{
    private Task OnClickHandler( MouseEventArgs eventArgs ) => ClickHandler( eventArgs );
}