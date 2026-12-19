#region Using directives
using System;
using System.Globalization;
using System.Threading.Tasks;
using Blazorise.Extensions;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Bootstrap6.Components;

public partial class Slider<TValue> : Blazorise.Slider<TValue>
{
    #region Constructors

    public Slider()
    {
        RangeStyleBuilder = new( BuildRangeStyles );
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override void CaptureParameters( ParameterView parameters )
    {
        if ( parameters.IsParameterChanged( Value )
            || parameters.IsParameterChanged( Min )
            || parameters.IsParameterChanged( Max ) )
        {
            RangeStyleBuilder.Dirty();
        }

        base.CaptureParameters( parameters );
    }

    /// <inheritdoc />
    protected override Task OnInternalValueChanged( TValue value )
    {
        RangeStyleBuilder.Dirty();

        return base.OnInternalValueChanged( value );
    }

    private void BuildRangeStyles( StyleBuilder builder )
    {
        var minimum = MinDefined ? Convert.ToDouble( Min, CultureInfo.InvariantCulture ) : 0d;
        var maximum = MaxDefined ? Convert.ToDouble( Max, CultureInfo.InvariantCulture ) : 100d;
        var value = Convert.ToDouble( Value, CultureInfo.InvariantCulture );
        var fill = maximum > minimum ? Math.Clamp( ( value - minimum ) / ( maximum - minimum ), 0d, 1d ) : 0d;

        builder.Append( $"--bs-range-fill: {fill.ToString( CultureInfo.InvariantCulture )}" );
    }

    #endregion

    #region Properties

    protected StyleBuilder RangeStyleBuilder { get; }

    protected string RangeStyleNames => RangeStyleBuilder.Styles;

    #endregion
}