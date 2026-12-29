#region Using directives
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
#endregion

namespace Blazorise.Charts.Svg;

internal static class SvgChartLegendRenderer
{
    #region Methods

    public static SvgChartLegendLayout ResolveLayout(
        SvgChartRenderModel model,
        SvgChartOptions options,
        SvgChartLegendOptions legend,
        SvgChartTextOptions title,
        SvgChartTextOptions subtitle,
        Func<string, Task> toggleSeries,
        Func<string, int, Task> toggleDataPoint,
        Func<string, int, bool> isDataPointHidden )
    {
        var layout = new SvgChartLegendLayout();

        if ( !legend.Visible || legend.Position == SvgChartLegendPosition.None )
        {
            return layout;
        }

        var items = ResolveItems( model, toggleSeries, toggleDataPoint, isDataPointHidden );

        if ( items.Count == 0 )
        {
            return layout;
        }

        var fontSize = SvgChartTextRenderer.ResolveFontSize( options, legend.Labels?.Font, 12 );
        var rowHeight = ResolveRowHeight( fontSize, legend );
        var gap = Math.Max( 0, legend.Labels?.Padding ?? 10 );
        var padding = legend.Padding ?? new();
        var top = SvgChartTextRenderer.GetTopTextHeight( title ) + SvgChartTextRenderer.GetTopTextHeight( subtitle ) + Math.Max( 0, padding.Top );
        var bottom = options.Height - SvgChartTextRenderer.GetBottomTextHeight( title ) - SvgChartTextRenderer.GetBottomTextHeight( subtitle ) - Math.Max( 0, padding.Bottom );

        if ( legend.Position is SvgChartLegendPosition.Start or SvgChartLegendPosition.End )
        {
            var bounds = new SvgChartPlotArea
            {
                Left = SvgChartTextRenderer.GetStartTextWidth( title ) + SvgChartTextRenderer.GetStartTextWidth( subtitle ),
                Right = options.Width - SvgChartTextRenderer.GetEndTextWidth( title ) - SvgChartTextRenderer.GetEndTextWidth( subtitle ),
                Top = top,
                Bottom = Math.Max( top, bottom ),
            };

            LayoutColumns( layout, items, options, legend, bounds, rowHeight, gap, fontSize );

            return layout;
        }

        var availableWidth = ResolveAvailableWidth( options, legend );
        var rows = ResolveRows( items, options, legend, availableWidth, fontSize, gap );
        var height = rows.Count * rowHeight + ( rows.Count - 1 ) * gap;
        var reservedHeight = Math.Max( 0, padding.Top ) + height + Math.Max( 0, padding.Bottom );
        var y = top + rowHeight / 2;

        if ( legend.Position == SvgChartLegendPosition.Top )
        {
            layout.ReservedSpace.Top = reservedHeight;
        }
        else
        {
            layout.ReservedSpace.Bottom = reservedHeight;
            y = bottom - height + rowHeight / 2;
        }

        foreach ( var row in rows )
        {
            var x = Math.Max( 0, padding.Start ) + ResolveAlignmentOffset( availableWidth - row.Width, legend.Alignment );

            foreach ( var rowItem in row.Items )
            {
                layout.Items.Add( (rowItem.Item, x, y, availableWidth) );
                x += rowItem.Width + gap;
            }

            y += rowHeight + gap;
        }

        return layout;
    }

    private static void LayoutColumns(
        SvgChartLegendLayout layout,
        List<SvgChartLegendItem> items,
        SvgChartOptions options,
        SvgChartLegendOptions legend,
        SvgChartPlotArea bounds,
        double rowHeight,
        double gap,
        double fontSize )
    {
        var itemsPerColumn = rowHeight + gap > 0
            ? Math.Clamp( (int)Math.Floor( ( bounds.Height + gap ) / ( rowHeight + gap ) ), 1, items.Count )
            : items.Count;

        var columns = items.Chunk( itemsPerColumn ).ToArray();

        // Leave at least half the chart width for the plot and its axes.
        var maxWidth = Math.Max( 0, bounds.Width / 2 );
        var startPadding = Math.Clamp( legend.Padding?.Start ?? 0, 0, maxWidth / 2 );
        var endPadding = Math.Clamp( legend.Padding?.End ?? 0, 0, maxWidth / 2 );
        var availableWidth = maxWidth - startPadding - endPadding;
        var columnGap = Math.Min( gap, availableWidth / columns.Length );
        var columnGaps = ( columns.Length - 1 ) * columnGap;

        var widths = columns
            .Select( column => column.Max( item => ResolveVisibleItemWidth( item, availableWidth, fontSize, options, legend ) ) )
            .ToArray();

        var maxColumnWidth = widths.Sum() + columnGaps > availableWidth ? ( availableWidth - columnGaps ) / columns.Length : availableWidth;
        var width = startPadding + widths.Sum( columnWidth => Math.Min( columnWidth, maxColumnWidth ) ) + columnGaps + endPadding;
        var x = bounds.Left + startPadding;

        if ( legend.Position == SvgChartLegendPosition.Start )
        {
            layout.ReservedSpace.Start = width;
        }
        else
        {
            layout.ReservedSpace.End = width;
            x = bounds.Right - width + startPadding;
        }

        for ( var i = 0; i < columns.Length; i++ )
        {
            var column = columns[i];
            var height = column.Length * rowHeight + ( column.Length - 1 ) * gap;
            var y = bounds.Top + ResolveAlignmentOffset( bounds.Height - height, legend.Alignment ) + rowHeight / 2;

            foreach ( var item in column )
            {
                layout.Items.Add( (item, x, y, maxColumnWidth) );
                y += rowHeight + gap;
            }

            x += Math.Min( widths[i], maxColumnWidth ) + columnGap;
        }
    }

    private static double ResolveAlignmentOffset( double remaining, SvgChartLegendAlignment alignment )
        => alignment switch
        {
            SvgChartLegendAlignment.Start => 0,
            SvgChartLegendAlignment.End => Math.Max( 0, remaining ),
            _ => Math.Max( 0, remaining / 2 ),
        };

    public static void Render(
        RenderTreeBuilder builder,
        ref int sequence,
        SvgChartLegendLayout layout,
        SvgChartOptions options,
        SvgChartLegendOptions legend,
        object eventReceiver,
        SvgChartLegend component )
    {
        if ( layout.Items.Count == 0 )
        {
            return;
        }

        var fontSize = SvgChartTextRenderer.ResolveFontSize( options, legend.Labels?.Font, 12 );
        var boxHeight = Math.Max( 0, legend.Labels?.BoxHeight ?? fontSize );
        var boxWidth = Math.Max( 0, legend.Labels?.BoxWidth ?? 12 );
        var labelOffset = boxWidth + Math.Max( 0, legend.Labels?.LabelGap ?? fontSize / 2 );

        builder.OpenElement( sequence++, "g" );
        SvgChartRenderHelpers.AddClassAndStyleAttributes( builder, ref sequence, component, "svg-chart-legend" );

        foreach ( var (item, x, y, maxWidth) in layout.Items )
        {
            builder.OpenElement( sequence++, "g" );
            builder.AddAttribute( sequence++, "class", "svg-chart-legend-item" );
            builder.AddAttribute( sequence++, "role", "button" );
            builder.AddAttribute( sequence++, "tabindex", "0" );
            builder.AddAttribute( sequence++, "onclick", EventCallback.Factory.Create<MouseEventArgs>( eventReceiver, item.Toggle ) );

            builder.OpenElement( sequence++, "rect" );
            builder.AddAttribute( sequence++, "x", SvgChartRenderHelpers.Format( x ) );
            builder.AddAttribute( sequence++, "y", SvgChartRenderHelpers.Format( y - boxHeight / 2 ) );
            builder.AddAttribute( sequence++, "width", SvgChartRenderHelpers.Format( Math.Min( boxWidth, maxWidth ) ) );
            builder.AddAttribute( sequence++, "height", SvgChartRenderHelpers.Format( boxHeight ) );
            builder.AddAttribute( sequence++, "rx", "3" );
            builder.AddAttribute( sequence++, "fill", item.Color );
            builder.AddAttribute( sequence++, "opacity", item.Hidden ? "0.35" : "1" );
            builder.CloseElement();

            builder.OpenElement( sequence++, "text" );
            builder.AddAttribute( sequence++, "x", SvgChartRenderHelpers.Format( x + labelOffset ) );
            builder.AddAttribute( sequence++, "y", SvgChartRenderHelpers.Format( y ) );
            SvgChartTextRenderer.AddFontAttributes( builder, ref sequence, options, legend.Labels?.Font, fallbackSize: 12, opacity: item.Hidden ? 0.45 : 0.8 );
            builder.AddAttribute( sequence++, "dominant-baseline", "central" );
            builder.AddContent( sequence++, SvgChartAxesRenderer.TruncateLabel( item.Label, Math.Max( 0, maxWidth - labelOffset ), fontSize, options, legend.Labels?.Font ) );
            builder.CloseElement();

            builder.CloseElement();
        }

        builder.CloseElement();
    }

    private static List<SvgChartLegendRow> ResolveRows(
        IReadOnlyList<SvgChartLegendItem> legendItems,
        SvgChartOptions options,
        SvgChartLegendOptions legend,
        double availableWidth,
        double fontSize,
        double gap )
    {
        var rows = new List<SvgChartLegendRow>();
        var row = new SvgChartLegendRow();

        foreach ( var item in legendItems )
        {
            var itemWidth = ResolveVisibleItemWidth( item, availableWidth, fontSize, options, legend );
            var rowWidth = row.Items.Count == 0 ? itemWidth : row.Width + gap + itemWidth;

            if ( row.Items.Count > 0 && rowWidth > availableWidth )
            {
                rows.Add( row );
                row = new();
            }

            row.Add( item, itemWidth, gap );
        }

        if ( row.Items.Count > 0 )
        {
            rows.Add( row );
        }

        return rows;
    }

    private static double ResolveVisibleItemWidth( SvgChartLegendItem item, double availableWidth, double fontSize, SvgChartOptions options, SvgChartLegendOptions legend )
    {
        var textWidth = SvgChartRenderHelpers.EstimateTextWidth( item.Label, fontSize, options, legend.Labels?.Font );

        return Math.Min( availableWidth, Math.Max( 0, legend.Labels?.BoxWidth ?? 12 ) + Math.Max( 0, legend.Labels?.LabelGap ?? fontSize / 2 ) + textWidth );
    }

    private static double ResolveAvailableWidth( SvgChartOptions options, SvgChartLegendOptions legend )
    {
        return Math.Max( 1, options.Width - Math.Max( 0, legend.Padding?.Start ?? 0 ) - Math.Max( 0, legend.Padding?.End ?? 0 ) );
    }

    private static double ResolveRowHeight( double fontSize, SvgChartLegendOptions legend )
    {
        return Math.Max( Math.Max( 0, legend.Labels?.BoxHeight ?? fontSize ), fontSize );
    }

    private static List<SvgChartLegendItem> ResolveItems( SvgChartRenderModel model, Func<string, Task> toggleSeries, Func<string, int, Task> toggleDataPoint, Func<string, int, bool> isDataPointHidden )
    {
        if ( model.Series.Count == 0 )
            return [];

        if ( SvgChartGeometry.IsRadialCategoryLegendChart( model ) )
            return ResolveRadialItems( model, toggleDataPoint, isDataPointHidden );

        return model.Series.Select( series => new SvgChartLegendItem
        {
            Label = series.Name,
            Color = series.RenderColor,
            Hidden = series.Hidden,
            Toggle = () => toggleSeries( series.Name )
        } ).ToList();
    }

    private static List<SvgChartLegendItem> ResolveRadialItems( SvgChartRenderModel model, Func<string, int, Task> toggleDataPoint, Func<string, int, bool> isDataPointHidden )
    {
        var series = model.Series.FirstOrDefault();

        if ( series is null )
            return [];

        var count = Math.Max( model.Labels.Count, series.Values.Count );
        var result = new List<SvgChartLegendItem>();

        for ( var i = 0; i < count; i++ )
        {
            var pointIndex = i;
            var category = i < model.Labels.Count ? model.Labels[i] : i + 1;

            result.Add( new()
            {
                Label = category?.ToString() ?? string.Empty,
                Color = ResolvePointColor( series, i ),
                Hidden = series.Hidden || isDataPointHidden( series.Name, pointIndex ),
                Toggle = () => toggleDataPoint( series.Name, pointIndex )
            } );
        }

        return result;
    }

    private static string ResolvePointColor( SvgChartRenderSeries series, int pointIndex )
    {
        return pointIndex >= 0 && pointIndex < ( series.PointColors?.Count ?? 0 ) && !string.IsNullOrWhiteSpace( series.PointColors[pointIndex] )
            ? series.PointColors[pointIndex]
            : series.RenderColor;
    }

    #endregion

    #region Classes

    internal sealed class SvgChartLegendLayout
    {
        public SvgChartSpacing ReservedSpace { get; } = new();

        public List<(SvgChartLegendItem Item, double X, double Y, double MaxWidth)> Items { get; } = [];
    }

    private sealed class SvgChartLegendRow
    {
        #region Properties

        public List<SvgChartLegendRowItem> Items { get; } = [];

        public double Width { get; private set; }

        #endregion

        #region Methods

        public void Add( SvgChartLegendItem item, double width, double gap )
        {
            if ( Items.Count > 0 )
            {
                Width += gap;
            }

            Items.Add( new( item, width ) );
            Width += width;
        }

        #endregion
    }

    private sealed record SvgChartLegendRowItem( SvgChartLegendItem Item, double Width );

    #endregion
}