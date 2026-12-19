#region Using directives
using Blazorise.Utilities;
#endregion

namespace Blazorise.Bootstrap6.Components;

public partial class Radio<TValue>
{
    #region Constructors

    public Radio()
    {
        LabelButtonClassBuilder = new( BuildLabelButtonClasses );
        LabelButtonStyleBuilder = new( BuildLabelButtonStyles );
    }

    #endregion

    #region Methods

    protected override void DirtyClasses()
    {
        LabelButtonClassBuilder?.Dirty();

        base.DirtyClasses();
    }

    protected override void DirtyStyles()
    {
        LabelButtonStyleBuilder?.Dirty();

        base.DirtyStyles();
    }

    private void BuildLabelButtonClasses( ClassBuilder builder )
    {
        builder.Append( "btn-check" );
        builder.Append( ClassProvider.Button( false ) );
        builder.Append( ClassProvider.ButtonColor( ButtonColor, false ) );
        builder.Append( ClassProvider.ButtonActive( false, IsActive ) );
        builder.Append( ClassProvider.ButtonDisabled( false, IsDisabled ) );
    }

    private void BuildLabelButtonStyles( StyleBuilder builder )
    {
        builder.Append( StyleProvider.ButtonColor( ButtonColor ) );
    }

    #endregion

    #region Properties

    protected ClassBuilder LabelButtonClassBuilder { get; }

    protected StyleBuilder LabelButtonStyleBuilder { get; }

    protected string LabelButtonClassNames => LabelButtonClassBuilder.Class;

    protected string LabelButtonStyleNames => LabelButtonStyleBuilder.Styles;

    #endregion
}