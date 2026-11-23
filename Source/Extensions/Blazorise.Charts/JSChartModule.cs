#region Using directives
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Blazorise.Modules;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.Charts;

/// <summary>
/// Supports js chart module behavior in chart components.
/// </summary>
public class JSChartModule : BaseJSModule,
    IJSDestroyableModule
{
    #region Constructors

    /// <summary>
    /// Default module constructor.
    /// </summary>
    /// <param name="jsRuntime">JavaScript runtime instance.</param>
    /// <param name="versionProvider">Version provider.</param>
    /// <param name="options">Blazorise options.</param>
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( BarChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( BarChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( BubbleChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( BubbleChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( BubbleChartPoint ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAnimation ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartArcElements ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAxis ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAxisBorder ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAxisGridLine ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAxisMajorTick ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAxisScaleLabel ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAxisTicks ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAxisTime ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartAxisTimeDisplayFormat ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartBarElements ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartData<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartDecimation ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartElements ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartFont ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartInteraction ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartLayout ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartLegend ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartLegendLabel ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartLegendTitle ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartLineElements ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartPadding ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartParsing ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartPlugins ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartPointElements ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartPointStyle ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartScaleTitle ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartScales ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartSize ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartSubtitle ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartTitle ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartTooltip ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartTooltipCallbacks ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ChartTooltipItemContext ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( DoughnutChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( DoughnutChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( LineChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( LineChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( PieChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( PieChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( PolarAreaChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( PolarAreaChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( RadarChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( RadarChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ScatterChartDataset<> ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ScatterChartOptions ) )]
    [DynamicDependency( DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields, typeof( ScatterChartPoint ) )]
    public JSChartModule( IJSRuntime jsRuntime, IVersionProvider versionProvider, BlazoriseOptions options )
        : base( jsRuntime, versionProvider, options )
    {
    }

    #endregion

    #region Methods

    /// <summary>
    /// Initializes browser integration for the js chart module.
    /// </summary>
    public virtual async ValueTask Initialize<TItem, TOptions>( DotNetObjectReference<ChartAdapter> dotNetObjectReference, object eventOptions, ElementReference canvasRef, string canvasId, ChartType type, ChartData<TItem> data, TOptions options, string dataJsonString, string optionsJsonString, object optionsObject, IReadOnlyList<string> pluginNames )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "initialize",
            dotNetObjectReference,
            eventOptions,
            canvasRef,
            canvasId,
            ToChartTypeString( type ),
            ToChartData( data ),
            (object)options,
            dataJsonString,
            optionsJsonString,
            optionsObject,
            pluginNames );
    }

    /// <summary>
    /// Changes the rendered chart to another visualization type.
    /// </summary>
    public virtual async ValueTask ChangeType( ElementReference canvasRef, string canvasId, ChartType type )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "changeChartType",
            canvasRef,
            canvasId,
            ToChartTypeString( type ) );
    }

    /// <summary>
    /// Releases resources held by the js chart module.
    /// </summary>
    public virtual async ValueTask Destroy( ElementReference canvasRef, string canvasId )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "destroy", canvasRef, canvasId );
    }

    /// <summary>
    /// Updates options.
    /// </summary>
    public virtual async ValueTask SetOptions<TOptions>( string canvasId, TOptions options, string optionsJsonString, object optionsObject )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "setOptions", canvasId, options, optionsJsonString, optionsObject );
    }

    /// <summary>
    /// Refreshes the chart with its current data and options.
    /// </summary>
    public virtual async ValueTask Update( string canvasId )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "update", canvasId );
    }

    /// <summary>
    /// Clears all data from the rendered chart.
    /// </summary>
    public virtual async ValueTask Clear( string canvasId )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "clear", canvasId );
    }

    /// <summary>
    /// Adds label.
    /// </summary>
    public virtual async ValueTask AddLabel( string canvasId, IReadOnlyCollection<object> newLabels )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "addLabel", canvasId, newLabels );
    }

    /// <summary>
    /// Adds data set.
    /// </summary>
    public virtual async ValueTask AddDataSet( string canvasId, IReadOnlyCollection<object> newDataSet )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "addDataset", canvasId, ToChartDataSet( newDataSet ) );
    }

    /// <summary>
    /// Removes data set.
    /// </summary>
    public virtual async ValueTask RemoveDataSet( string canvasId, int dataSetIndex )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "removeDataset", canvasId, dataSetIndex );
    }

    /// <summary>
    /// Adds datasets and update.
    /// </summary>
    public virtual async ValueTask AddDatasetsAndUpdate( string canvasId, IReadOnlyCollection<object> newDataSet )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "addDatasetsAndUpdate", canvasId, ToChartDataSet( newDataSet ) );
    }

    /// <summary>
    /// Adds labels datasets and update.
    /// </summary>
    public virtual async ValueTask AddLabelsDatasetsAndUpdate( string canvasId, IReadOnlyCollection<object> newLabels, IReadOnlyCollection<object> newDataSet )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "addLabelsDatasetsAndUpdate", canvasId, newLabels, ToChartDataSet( newDataSet ) );
    }

    /// <summary>
    /// Updates data.
    /// </summary>
    public virtual async ValueTask SetData<TItem>( string canvasId, int dataSetIndex, IReadOnlyCollection<TItem> newData )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "setData", canvasId, dataSetIndex, newData );
    }

    /// <summary>
    /// Adds data.
    /// </summary>
    public virtual async ValueTask AddData<TItem>( string canvasId, int dataSetIndex, IReadOnlyCollection<TItem> newData )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "addData", canvasId, dataSetIndex, newData );
    }

    /// <summary>
    /// Removes the first label from the chart.
    /// </summary>
    public virtual async ValueTask ShiftLabel( string canvasId )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "shiftLabel", canvasId );
    }

    /// <summary>
    /// Removes the first data point from the chart.
    /// </summary>
    public virtual async ValueTask ShiftData( string canvasId, int dataSetIndex )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "shiftData", canvasId, dataSetIndex );
    }

    /// <summary>
    /// Removes the last label from the chart.
    /// </summary>
    public virtual async ValueTask PopLabel( string canvasId )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "popLabel", canvasId );
    }

    /// <summary>
    /// Removes the last data point from the chart.
    /// </summary>
    public virtual async ValueTask PopData( string canvasId, int dataSetIndex )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "popData", canvasId, dataSetIndex );
    }

    /// <summary>
    /// Resizes the chart to fit its container.
    /// </summary>
    public virtual async ValueTask Resize( string canvasId )
    {
        var moduleInstance = await Module;

        await moduleInstance.InvokeVoidAsync( "resize", canvasId );
    }

    /// <summary>
    /// Returns the JavaScript identifier for a chart type.
    /// </summary>
    public static string ToChartTypeString( ChartType type )
    {
        return type switch
        {
            ChartType.Bar => "bar",
            ChartType.Pie => "pie",
            ChartType.Doughnut => "doughnut",
            ChartType.Radar => "radar",
            ChartType.PolarArea => "polarArea",
            ChartType.Scatter => "scatter",
            ChartType.Bubble => "bubble",
            _ => "line",
        };
    }

    private static object ToChartData<T>( ChartData<T> data )
    {
        return new Dictionary<string, object>
        {
            ["labels"] = data?.Labels,
            ["datasets"] = data?.Datasets?.ToList<object>(),
        };
    }

    private static object ToChartDataSet( IReadOnlyCollection<object> dataSet )
    {
        return dataSet?.ToList<object>();
    }

    #endregion

    #region Properties

    /// <inheritdoc/>
    public override string ModuleFileName => $"./_content/Blazorise.Charts/charts.js?v={VersionProvider.Version}";

    #endregion
}