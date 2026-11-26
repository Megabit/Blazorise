#region Using directives
using System.Text.Json.Serialization;
#endregion

namespace Blazorise.Charts;

[JsonSourceGenerationOptions( GenerationMode = JsonSourceGenerationMode.Metadata )]
[JsonSerializable( typeof( LineChartModel ) )]
[JsonSerializable( typeof( BarChartModel ) )]
[JsonSerializable( typeof( PieChartModel ) )]
[JsonSerializable( typeof( DoughnutChartModel ) )]
[JsonSerializable( typeof( PolarChartModel ) )]
[JsonSerializable( typeof( RadarChartModel ) )]
[JsonSerializable( typeof( ScatterChartModel ) )]
[JsonSerializable( typeof( BubbleChartModel ) )]
internal partial class ChartModelJsonContext : JsonSerializerContext
{
}