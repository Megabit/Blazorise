#region Using directives
using System;
using System.Reflection;
using System.Threading.Tasks;
using Blazorise.Licensing.Signing;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.Licensing;

/// <summary>
/// Runs the license validation process.
/// </summary>
public sealed class BlazoriseLicenseProvider
{
    #region Members

    /// <summary>
    /// The default maximum number of rows allowed in a data grid for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_DATAGRID_MAX_ROWS = 1000;

    /// <summary>
    /// The default maximum number of rows returned by the autocomplete feature for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_AUTOCOMPLETE_MAX_ROWS = 1000;

    /// <summary>
    /// The default maximum number of rows allowed in charts for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_CHARTS_MAX_ROWS = 10;

    /// <summary>
    /// The default maximum number of rows that can be displayed in a list view for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_LISTVIEW_MAX_ROWS = 1000;

    /// <summary>
    /// The default maximum number of rows that can be displayed in a transfer view  for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_TRANSFERVIEW_MAX_ROWS = 1000;

    /// <summary>
    /// The default maximum number of rows displayed in a tree view for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_TREEVIEW_MAX_ROWS = 100;

    /// <summary>
    /// The default maximum number of source rows allowed in a pivot grid for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_PIVOTGRID_MAX_ROWS = 1000;

    /// <summary>
    /// The default maximum number of rows displayed in a gantt chart for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_GANTT_MAX_ROWS = 100;

    /// <summary>
    /// The default maximum number of rows rendered in a report for unlicensed users.
    /// </summary>
    public const int DEFAULT_UNLICENSED_LIMIT_REPORTING_MAX_ROWS = 10;

    private const string PIVOTGRID_MAX_ROWS_LICENSE_PROPERTY = "PIVOTGRID_MAX_ROWS";

    private const string GANTT_MAX_ROWS_LICENSE_PROPERTY = "GANTT_MAX_ROWS";

    private const string REPORTING_MAX_ROWS_LICENSE_PROPERTY = "REPORTING_MAX_ROWS";

    private const string TRANSFERVIEW_MAX_ROWS_LICENSE_PROPERTY = "TRANSFERVIEW_MAX_ROWS";

    private const string TRANSFERLIST_MAX_ROWS_LICENSE_PROPERTY = "TRANSFERLIST_MAX_ROWS";

    private static readonly Assembly CurrentAssembly = typeof( BlazoriseLicenseProvider ).Assembly;

    private readonly BlazoriseOptions options;

    private readonly IJSRuntime jsRuntime;

    private readonly IVersionProvider versionProvider;

    private static readonly string PublicKey = "MIGJAoGBAKp0j2x3tjZdwyrL9RD291u2ZQtpq86ggwx1aofZ8Bm3z0RjEaqInKZZQP1eGwlV8u6XOjfYMp2gxUWWziN5t+QikN77GvZcf28EFSvhgIjpXoHzhrDzIAZmJOLOkLft4/XEe3CI0tMVtqmjf5jQbGqY5M/ApqjF1LmDnTWuyFI5AgMBAAE=";

    private int? limitsDataGridMaxRows;

    private int? limitsAutocompleteMaxRows;

    private int? limitsChartsMaxRows;

    private int? limitsListViewMaxRows;

    private int? limitsTreeViewMaxRows;

    private int? limitsPivotGridMaxRows;

    private int? limitsGanttMaxRows;

    private int? limitsReportingMaxRows;

    private int? limitsTransferListMaxRows;

    #endregion

    #region Constructors

    /// <summary>
    /// A default <see cref="BlazoriseLicenseProvider"/> constructor.
    /// </summary>
    /// <param name="options"></param>
    /// <param name="jsRuntime"></param>
    /// <param name="versionProvider"></param>
    public BlazoriseLicenseProvider( BlazoriseOptions options, IJSRuntime jsRuntime, IVersionProvider versionProvider )
    {
        this.options = options;
        this.jsRuntime = jsRuntime;
        this.versionProvider = versionProvider;

        if ( string.IsNullOrWhiteSpace( options.ProductToken ) )
        {
            Result = BlazoriseLicenseResult.Unlicensed;
            Initialization = Task.CompletedTask;
            return;
        }

        Initialization = Task.Run( InitializeAsync );
    }

    #endregion

    #region Methods

    private async Task InitializeAsync()
    {
        try
        {
            if ( IsWebAssembly )
            {
                var wasmLicenseVerifier = LicenseVerifier.Create().WithWebAssemblyRsaPublicKey( jsRuntime, versionProvider, options, PublicKey );
                var license = await wasmLicenseVerifier.Load( options.ProductToken, true );

                ApplyLicense( license, wasmLicenseVerifier.Verify( license, new Assembly[] { CurrentAssembly } ) );
            }
            else
            {
                var licenseVerifier = LicenseVerifier.Create().WithRsaPublicKey( PublicKey );
                var license = await licenseVerifier.Load( options.ProductToken, true );

                ApplyLicense( license, licenseVerifier.Verify( license, new Assembly[] { CurrentAssembly } ) );
            }
        }
        catch
        {
            License = null;
            ProjectName = null;
            Result = BlazoriseLicenseResult.Unlicensed;
            PrintResult = BlazoriseLicensePrintResult.InvalidProductToken;
        }
    }

    /// <summary>
    /// Applies a token only after signature and date verification, and checks Indie project restrictions.
    /// </summary>
    internal void ApplyLicense( License license, bool verified )
    {
        License = null;
        ProjectName = null;
        Result = BlazoriseLicenseResult.Unlicensed;

        limitsDataGridMaxRows = null;
        limitsAutocompleteMaxRows = null;
        limitsChartsMaxRows = null;
        limitsListViewMaxRows = null;
        limitsTreeViewMaxRows = null;
        limitsPivotGridMaxRows = null;
        limitsGanttMaxRows = null;
        limitsReportingMaxRows = null;
        limitsTransferListMaxRows = null;

        if ( !verified || license is null )
        {
            PrintResult = ResolveBlazoriseLicensePrintResult( license );
            return;
        }

        var isIndie = license.Properties.TryGetValue( Constants.Properties.LICENSE_TYPE, out var licenseType )
            && Enum.TryParse<BlazoriseLicenseType>( licenseType, true, out var parsedLicenseType )
            && parsedLicenseType == BlazoriseLicenseType.Indie;

        if ( isIndie )
        {
            license.Properties.TryGetValue( BlazoriseProjectLicenseValidator.ProjectNameProperty, out var projectName );
            license.Properties.TryGetValue( BlazoriseProjectLicenseValidator.ApplicationAssembliesProperty, out var applicationAssemblies );

            ProjectName = projectName;

            if ( !BlazoriseProjectLicenseValidator.IsValid( projectName, applicationAssemblies, options.ProductAssembly ) )
            {
                PrintResult = BlazoriseLicensePrintResult.InvalidProject;
                return;
            }
        }

        License = license;
        Result = ResolveBlazoriseLicenseResult( license );
        PrintResult = ResolveBlazoriseLicensePrintResult( license );
    }

    /// <summary>
    /// Resolves the print result of the license validation by checking the license type and whether it is expired by checking against the actual internal resolved License Result state.
    /// </summary>
    /// <param name="license"></param>
    /// <returns></returns>
    private BlazoriseLicensePrintResult ResolveBlazoriseLicensePrintResult( License license )
    {
        var licenseResult = ResolveBlazoriseLicenseResult( license );

        if ( licenseResult == BlazoriseLicenseResult.Unlicensed )
        {
            return BlazoriseLicensePrintResult.InvalidProductToken;
        }

        if ( licenseResult == BlazoriseLicenseResult.Community )
        {
            return Result == BlazoriseLicenseResult.Community ? BlazoriseLicensePrintResult.Community : BlazoriseLicensePrintResult.CommunityExpired;
        }

        if ( licenseResult == BlazoriseLicenseResult.Licensed )
        {
            return Result == BlazoriseLicenseResult.Licensed ? BlazoriseLicensePrintResult.Licensed : BlazoriseLicensePrintResult.LicensedExpired;
        }

        if ( licenseResult == BlazoriseLicenseResult.Trial )
        {
            return Result == BlazoriseLicenseResult.Trial ? BlazoriseLicensePrintResult.Trial : BlazoriseLicensePrintResult.TrialExpired;
        }

        return BlazoriseLicensePrintResult.None;
    }

    private static BlazoriseLicenseResult ResolveBlazoriseLicenseResult( License license )
    {
        if ( license is null )
        {
            return BlazoriseLicenseResult.Unlicensed;
        }

        if ( license.Properties.TryGetValue( Constants.Properties.LICENSE_TYPE, out var licenseType ) && Enum.TryParse<BlazoriseLicenseType>( licenseType, true, out var licenseTypeAsEnum ) )
        {
            switch ( licenseTypeAsEnum )
            {
                case BlazoriseLicenseType.Community:
                    return BlazoriseLicenseResult.Community;
                case BlazoriseLicenseType.Regular:
                case BlazoriseLicenseType.Indie:
                    return BlazoriseLicenseResult.Licensed;
                case BlazoriseLicenseType.Trial:
                    return BlazoriseLicenseResult.Trial;
                default:
                    break;
            }
        }

        return BlazoriseLicenseResult.Licensed;
    }

    internal int? GetDataGridRowsLimit()
    {
        if ( limitsDataGridMaxRows.HasValue )
        {
            return limitsDataGridMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( License.Properties.TryGetValue( Constants.Properties.DATAGRID_MAX_ROWS, out var rowsLimitString ) && int.TryParse( rowsLimitString, out var rowsLimit ) )
            {
                limitsDataGridMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsDataGridMaxRows = 10000;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsDataGridMaxRows = DEFAULT_UNLICENSED_LIMIT_DATAGRID_MAX_ROWS;
        }

        return limitsDataGridMaxRows;
    }

    internal int? GetAutocompleteRowsLimit()
    {
        if ( limitsAutocompleteMaxRows.HasValue )
        {
            return limitsAutocompleteMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( License.Properties.TryGetValue( Constants.Properties.AUTOCOMPLETE_MAX_ROWS, out var rowsLimitString ) && int.TryParse( rowsLimitString, out var rowsLimit ) )
            {
                limitsAutocompleteMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsAutocompleteMaxRows = 10000;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsAutocompleteMaxRows = DEFAULT_UNLICENSED_LIMIT_AUTOCOMPLETE_MAX_ROWS;
        }

        return limitsAutocompleteMaxRows;
    }

    internal int? GetChartsRowsLimit()
    {
        if ( limitsChartsMaxRows.HasValue )
        {
            return limitsChartsMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( License.Properties.TryGetValue( Constants.Properties.CHARTS_MAX_ROWS, out var rowsLimitString ) && int.TryParse( rowsLimitString, out var rowsLimit ) )
            {
                limitsChartsMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsChartsMaxRows = 100;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsChartsMaxRows = DEFAULT_UNLICENSED_LIMIT_CHARTS_MAX_ROWS;
        }

        return limitsChartsMaxRows;
    }

    internal int? GetListViewRowsLimit()
    {
        if ( limitsListViewMaxRows.HasValue )
        {
            return limitsListViewMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( License.Properties.TryGetValue( Constants.Properties.LISTVIEW_MAX_ROWS, out var rowsLimitString ) && int.TryParse( rowsLimitString, out var rowsLimit ) )
            {
                limitsListViewMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsListViewMaxRows = 100000;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsListViewMaxRows = DEFAULT_UNLICENSED_LIMIT_LISTVIEW_MAX_ROWS;
        }

        return limitsListViewMaxRows;
    }

    internal int? GetTreeViewRowsLimit()
    {
        if ( limitsTreeViewMaxRows.HasValue )
        {
            return limitsTreeViewMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( License.Properties.TryGetValue( Constants.Properties.TREEVIEW_MAX_ROWS, out var rowsLimitString ) && int.TryParse( rowsLimitString, out var rowsLimit ) )
            {
                limitsTreeViewMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsTreeViewMaxRows = 1000;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsTreeViewMaxRows = DEFAULT_UNLICENSED_LIMIT_TREEVIEW_MAX_ROWS;
        }

        return limitsTreeViewMaxRows;
    }

    internal int? GetPivotGridRowsLimit()
    {
        if ( limitsPivotGridMaxRows.HasValue )
        {
            return limitsPivotGridMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( License.Properties.TryGetValue( PIVOTGRID_MAX_ROWS_LICENSE_PROPERTY, out var rowsLimitString ) && int.TryParse( rowsLimitString, out var rowsLimit ) )
            {
                limitsPivotGridMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsPivotGridMaxRows = 10000;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsPivotGridMaxRows = DEFAULT_UNLICENSED_LIMIT_PIVOTGRID_MAX_ROWS;
        }

        return limitsPivotGridMaxRows;
    }

    internal int? GetGanttRowsLimit()
    {
        if ( limitsGanttMaxRows.HasValue )
        {
            return limitsGanttMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( License.Properties.TryGetValue( GANTT_MAX_ROWS_LICENSE_PROPERTY, out var rowsLimitString ) && int.TryParse( rowsLimitString, out var rowsLimit ) )
            {
                limitsGanttMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsGanttMaxRows = 1000;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsGanttMaxRows = DEFAULT_UNLICENSED_LIMIT_GANTT_MAX_ROWS;
        }

        return limitsGanttMaxRows;
    }

    internal int? GetReportingRowsLimit()
    {
        if ( limitsReportingMaxRows.HasValue )
        {
            return limitsReportingMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( License.Properties.TryGetValue( REPORTING_MAX_ROWS_LICENSE_PROPERTY, out var rowsLimitString ) && int.TryParse( rowsLimitString, out var rowsLimit ) )
            {
                limitsReportingMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsReportingMaxRows = 100;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsReportingMaxRows = DEFAULT_UNLICENSED_LIMIT_REPORTING_MAX_ROWS;
        }

        return limitsReportingMaxRows;
    }

    internal int? GetTransferListRowsLimit()
    {
        if ( limitsTransferListMaxRows.HasValue )
        {
            return limitsTransferListMaxRows;
        }

        if ( Result == BlazoriseLicenseResult.Initializing )
        {
            return null;
        }

        if ( License is not null )
        {
            if ( TryGetRowsLimit( TRANSFERVIEW_MAX_ROWS_LICENSE_PROPERTY, TRANSFERLIST_MAX_ROWS_LICENSE_PROPERTY, out var rowsLimit ) )
            {
                limitsTransferListMaxRows = rowsLimit;
            }
        }
        else if ( Result == BlazoriseLicenseResult.Community )
        {
            limitsTransferListMaxRows = 10000;
        }
        else if ( Result == BlazoriseLicenseResult.Unlicensed )
        {
            limitsTransferListMaxRows = DEFAULT_UNLICENSED_LIMIT_TRANSFERVIEW_MAX_ROWS;
        }

        return limitsTransferListMaxRows;
    }

    private bool TryGetRowsLimit( string primaryPropertyName, string fallbackPropertyName, out int rowsLimit )
    {
        if ( License.Properties.TryGetValue( primaryPropertyName, out var rowsLimitString ) && int.TryParse( rowsLimitString, out rowsLimit ) )
        {
            return true;
        }

        if ( License.Properties.TryGetValue( fallbackPropertyName, out rowsLimitString ) && int.TryParse( rowsLimitString, out rowsLimit ) )
        {
            return true;
        }

        rowsLimit = default;
        return false;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the license.
    /// </summary>
    internal License License { get; private set; }

    /// <summary>
    /// Gets the result of the license validation.
    /// </summary>
    internal BlazoriseLicenseResult Result { get; private set; } = BlazoriseLicenseResult.Initializing;

    /// <summary>
    /// Gets the print result of the license validation.
    /// </summary>
    internal BlazoriseLicensePrintResult PrintResult { get; private set; } = BlazoriseLicensePrintResult.None;

    /// <summary>
    /// Gets the project name from an authenticated Indie token, including one rejected for an assembly mismatch.
    /// </summary>
    internal string ProjectName { get; private set; }

    /// <summary>
    /// Gets the completion of token verification for this provider.
    /// </summary>
    internal Task Initialization { get; }

    /// <summary>
    /// Indicates if the current app is running in WebAssembly mode.
    /// </summary>
    private bool IsWebAssembly => jsRuntime is IJSInProcessRuntime;

    #endregion
}