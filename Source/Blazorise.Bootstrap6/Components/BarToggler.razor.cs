#region Using directives
using System.Threading.Tasks;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components.Web;
#endregion

namespace Blazorise.Bootstrap6.Components;

public partial class BarToggler
{
    #region Constructors

    public BarToggler()
    {
        IconClassBuilder = new( BuildIconClasses );
    }

    #endregion

    #region Methods

    private void BuildIconClasses( ClassBuilder builder ) => builder.Append( ClassProvider.BarTogglerIcon( ParentBarState?.Mode ?? BarMode.Horizontal ) );

    protected override void DirtyClasses()
    {
        IconClassBuilder?.Dirty();

        base.DirtyClasses();
    }

    private Task OnClickHandler( MouseEventArgs eventArgs ) => ClickHandler( eventArgs );

    #endregion

    #region Properties

    protected ClassBuilder IconClassBuilder { get; }

    protected string IconClassNames => IconClassBuilder.Class;

    #endregion
}