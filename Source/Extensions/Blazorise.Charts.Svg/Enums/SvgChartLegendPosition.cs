namespace Blazorise.Charts.Svg;

/// <summary>
/// Defines the legend position in an SVG chart.
/// </summary>
public enum SvgChartLegendPosition
{
    #region Values

    /// <summary>
    /// Do not render the legend.
    /// </summary>
    None,

    /// <summary>
    /// Render the legend above the chart plot area.
    /// </summary>
    Top,

    /// <summary>
    /// Render the legend below the chart plot area.
    /// </summary>
    Bottom,

    /// <summary>
    /// Render the legend at the start of the chart plot area.
    /// </summary>
    Start,

    /// <summary>
    /// Render the legend at the end of the chart plot area.
    /// </summary>
    End

    #endregion
}