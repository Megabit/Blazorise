#region Using directives
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Blazorise.Extensions;
using Blazorise.Pdf;
using Blazorise.Reporting.Internal;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Reporting;

/// <summary>
/// Provides a declarative report designer and viewer for band-based report definitions.
/// </summary>
public partial class Report : BaseComponent, IReportCommandExecutor
{
    #region Members

    private _ReportDesigner designer;

    private ComponentParameterInfo<bool> paramEditable;

    #endregion

    #region Methods

    /// <inheritdoc />
    public override Task SetParametersAsync( ParameterView parameters )
    {
        parameters.TryGetParameter( Editable, out paramEditable );

        return base.SetParametersAsync( parameters );
    }

    /// <inheritdoc />
    public Task ExecuteCommand( ReportCommand command )
        => designer?.ExecuteCommand( command ) ?? Task.CompletedTask;

    /// <inheritdoc />
    public bool CanExecuteCommand( ReportCommand command )
        => designer?.CanExecuteCommand( command ) ?? false;

    /// <inheritdoc />
    public bool IsCommandActive( ReportCommand command )
        => designer?.IsCommandActive( command ) ?? false;

    /// <summary>
    /// Gets the current interactive report designer state.
    /// </summary>
    public Task<ReportState> GetState()
        => designer?.GetState() ?? Task.FromResult<ReportState>( null );

    /// <summary>
    /// Gets a copy of the current persistent report definition.
    /// </summary>
    public Task<ReportDefinition> GetDefinition()
        => designer?.GetDefinition() ?? Task.FromResult( ReportContext.CloneDefinition( Definition ) );

    /// <summary>
    /// Creates a PDF document definition from the current report state.
    /// </summary>
    public Task<PdfDocumentDefinition> GetPdfDocument( CancellationToken cancellationToken = default )
        => designer?.GetPdfDocument( cancellationToken ) ?? Task.FromResult<PdfDocumentDefinition>( null );

    /// <summary>
    /// Loads a persistent report definition.
    /// </summary>
    public Task LoadDefinition( ReportDefinition definition )
        => designer?.LoadDefinition( definition ) ?? Task.CompletedTask;

    /// <summary>
    /// Loads an interactive report designer state.
    /// </summary>
    public Task LoadState( ReportState state )
        => designer?.LoadState( state ) ?? Task.CompletedTask;

    /// <inheritdoc />
    protected override void BuildClasses( ClassBuilder builder )
    {
        builder.Append( "b-report" );

        base.BuildClasses( builder );
    }

    #endregion

    #region Properties

    /// <summary>
    /// Persisted report definition copied into the designer working state.
    /// </summary>
    [Parameter] public ReportDefinition Definition { get; set; }

    /// <summary>
    /// Raised with a snapshot of the updated report definition.
    /// </summary>
    [Parameter] public EventCallback<ReportDefinition> DefinitionChanged { get; set; }

    /// <summary>
    /// Handles requests to save the current report definition.
    /// </summary>
    [Parameter] public Func<ReportDefinition, Task> SaveRequested { get; set; }

    /// <summary>
    /// Handles requests to load a report definition.
    /// </summary>
    [Parameter] public Func<Task<ReportDefinition>> LoadRequested { get; set; }

    /// <summary>
    /// Default data source object or enumerable used when no explicit <see cref="ReportDataSource"/> is declared.
    /// </summary>
    /// <remarks>
    /// In trimmed apps, preserve public fields and properties referenced by report paths on each model type,
    /// including nested types and inherited interfaces. Preserve collection interfaces used to discover child rows.
    /// </remarks>
    [Parameter] public object Data { get; set; }

    /// <summary>
    /// Defines whether the report can be edited using the interactive designer.
    /// </summary>
    [Parameter] public bool Editable { get; set; }

    /// <summary>
    /// Shows the report toolbar above the designer or viewer surface.
    /// </summary>
    [Parameter] public bool ShowToolbar { get; set; } = true;

    /// <summary>
    /// Shows page navigation above the report designer surface.
    /// </summary>
    [Parameter] public bool ShowPageTabs { get; set; } = true;

    /// <summary>
    /// Shows the status bar below the report designer or preview surface.
    /// </summary>
    [Parameter] public bool ShowStatusBar { get; set; } = true;

    /// <summary>
    /// Raised when status bar visibility changes.
    /// </summary>
    [Parameter] public EventCallback<bool> ShowStatusBarChanged { get; set; }

    /// <summary>
    /// Band presentation used when constructing a report from declarative content. Persisted definitions retain their configured value.
    /// </summary>
    [Parameter] public ReportBandMode BandMode { get; set; } = ReportBandMode.Classic;

    /// <summary>
    /// Raised when the designer band presentation changes.
    /// </summary>
    [Parameter] public EventCallback<ReportBandMode> BandModeChanged { get; set; }

    /// <summary>
    /// Defines how report elements participate in keyboard navigation when constructing a report from declarative content. Persisted definitions retain their configured value.
    /// </summary>
    [Parameter] public ReportElementNavigationMode ElementNavigationMode { get; set; } = ReportElementNavigationMode.ElementAndCell;

    /// <summary>
    /// Raised when the report element navigation mode changes.
    /// </summary>
    [Parameter] public EventCallback<ReportElementNavigationMode> ElementNavigationModeChanged { get; set; }

    /// <summary>
    /// Enables collapsing and expanding bands in the designer rail.
    /// </summary>
    [Parameter] public bool AllowBandCollapse { get; set; } = true;

    /// <summary>
    /// Shows data source names in band labels when available.
    /// </summary>
    [Parameter] public bool ShowBandDataSource { get; set; } = true;

    /// <summary>
    /// Defines collision warning visibility when constructing a report from declarative content. Persisted definitions retain their configured value.
    /// </summary>
    [Parameter] public bool ShowCollisionWarnings { get; set; } = true;

    /// <summary>
    /// Raised when collision warning visibility changes.
    /// </summary>
    [Parameter] public EventCallback<bool> ShowCollisionWarningsChanged { get; set; }

    /// <summary>
    /// Defines ruler visibility when constructing a report from declarative content. Persisted definitions retain their configured value.
    /// </summary>
    [Parameter] public bool ShowRulers { get; set; } = true;

    /// <summary>
    /// Raised when designer ruler visibility changes.
    /// </summary>
    [Parameter] public EventCallback<bool> ShowRulersChanged { get; set; }

    /// <summary>
    /// Defines fine ruler tick visibility when constructing a report from declarative content. Persisted definitions retain their configured value.
    /// </summary>
    [Parameter] public bool ShowFineRulerTicks { get; set; }

    /// <summary>
    /// Raised when fine-grained ruler tick visibility changes.
    /// </summary>
    [Parameter] public EventCallback<bool> ShowFineRulerTicksChanged { get; set; }

    /// <summary>
    /// Defines cursor guide visibility when constructing a report from declarative content. Persisted definitions retain their configured value.
    /// </summary>
    [Parameter] public bool ShowCursorGuides { get; set; }

    /// <summary>
    /// Raised when cursor guide visibility changes.
    /// </summary>
    [Parameter] public EventCallback<bool> ShowCursorGuidesChanged { get; set; }

    /// <summary>
    /// Enables image upload from Image element source properties.
    /// </summary>
    [Parameter] public bool UploadImage { get; set; } = true;

    /// <summary>
    /// A comma-separated list of image MIME types accepted by the image upload dialog.
    /// </summary>
    [Parameter] public string ImageAccept { get; set; } = "image/png, image/jpeg";

    /// <summary>
    /// Maximum image size in bytes.
    /// </summary>
    [Parameter] public long ImageMaxSize { get; set; } = 1024 * 1024 * 5;

    /// <summary>
    /// Specifies the max chunk size when uploading the image.
    /// </summary>
    [Parameter] public int MaxUploadImageChunkSize { get; set; } = 20 * 1024;

    /// <summary>
    /// Specifies the segment fetch timeout when uploading the image.
    /// </summary>
    [Parameter] public TimeSpan ImageUploadSegmentFetchTimeout { get; set; } = TimeSpan.FromMinutes( 1 );

    /// <summary>
    /// Disables image upload progress callbacks.
    /// </summary>
    [Parameter] public bool DisableImageUploadProgressReport { get; set; }

    /// <summary>
    /// Raised when the selected image changes.
    /// </summary>
    [Parameter] public EventCallback<FileChangedEventArgs> ImageUploadChanged { get; set; }

    /// <summary>
    /// Raised when reading an image starts.
    /// </summary>
    [Parameter] public EventCallback<FileStartedEventArgs> ImageUploadStarted { get; set; }

    /// <summary>
    /// Raised when reading an image ends.
    /// </summary>
    [Parameter] public EventCallback<FileEndedEventArgs> ImageUploadEnded { get; set; }

    /// <summary>
    /// Raised when an image chunk is read.
    /// </summary>
    [Parameter] public EventCallback<FileWrittenEventArgs> ImageUploadWritten { get; set; }

    /// <summary>
    /// Raised when image read progress changes.
    /// </summary>
    [Parameter] public EventCallback<FileProgressedEventArgs> ImageUploadProgressed { get; set; }

    /// <summary>
    /// Raised when the image upload action is confirmed.
    /// </summary>
    [Parameter] public EventCallback<FileUploadEventArgs> ImageUpload { get; set; }

    /// <summary>
    /// Controls how declarative child content is used with persisted definitions.
    /// </summary>
    [Parameter] public ReportDefinitionMode? DefinitionMode { get; set; }

    /// <summary>
    /// Externally controlled design or preview mode.
    /// </summary>
    [Parameter] public ReportMode? Mode { get; set; }

    /// <summary>
    /// Raised when design or preview mode changes.
    /// </summary>
    [Parameter] public EventCallback<ReportMode> ModeChanged { get; set; }

    /// <summary>
    /// Externally controlled preview format. Must be either HTML or PDF.
    /// </summary>
    [Parameter] public ReportPreviewFormat? PreviewFormat { get; set; }

    /// <summary>
    /// Raised when the preview format changes.
    /// </summary>
    [Parameter] public EventCallback<ReportPreviewFormat> PreviewFormatChanged { get; set; }

    /// <summary>
    /// Preview formats available for this report. None disables preview.
    /// </summary>
    [Parameter] public ReportPreviewFormat? PreviewFormats { get; set; }

    /// <summary>
    /// Preview format selected when preview mode is first opened. Must be enabled in <see cref="PreviewFormats"/>.
    /// </summary>
    [Parameter] public ReportPreviewFormat? DefaultPreviewFormat { get; set; }

    /// <summary>
    /// Raised when the overall report PDF operation progress changes.
    /// </summary>
    [Parameter] public EventCallback<ReportProgress> PdfProgressed { get; set; }

    /// <summary>
    /// Raised when a report operation fails.
    /// </summary>
    [Parameter] public EventCallback<ReportOperationFailedEventArgs> OperationFailed { get; set; }

    /// <summary>
    /// Custom report element plugins available only to this report instance. The collection is read during initialization.
    /// </summary>
    [Parameter] public IEnumerable<IReportElementPlugin> ElementPlugins { get; set; }

    /// <summary>
    /// Custom localizers used by the report designer and viewer.
    /// </summary>
    [Parameter] public ReportLocalizers Localizers { get; set; }

    /// <summary>
    /// Declarative report content used as the initial report definition.
    /// </summary>
    [Parameter] public RenderFragment ChildContent { get; set; }

    #endregion
}