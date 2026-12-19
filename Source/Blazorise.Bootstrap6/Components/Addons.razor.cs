#region Using directives
using Blazorise.Utilities;
#endregion

namespace Blazorise.Bootstrap6.Components;

public partial class Addons
{
    protected override void BuildFeedbackClasses( ClassBuilder builder ) => builder.Append( "input-group-validation-feedback" );
}