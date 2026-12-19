#region Using directives
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Blazorise.Extensions;
using Blazorise.Localization;
using Blazorise.Modules;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
#endregion

namespace Blazorise;

/// <summary>
/// Input component with support for single of multi file upload.
/// </summary>
public partial class FileInput : BaseInputComponent<IFileEntry[], FileInputClasses, FileInputStyles>, IFileInput,
    IFileEntryOwner,
    IFileEntryNotifier,
    IAsyncDisposable
{
    #region Members

    private bool multiple;
    private bool directory;

    // taken from https://github.com/aspnet/AspNetCore/issues/11159
    private DotNetObjectReference<FileInputAdapter> dotNetObjectRef;

    #endregion

    #region Constructors

    /// <summary>
    /// Default <see cref="FileInput"/> constructor.
    /// </summary>
    public FileInput()
    {
        WrapperClassBuilder = new( BuildWrapperClasses, builder => builder.Append( Classes?.Wrapper ) );
        WrapperStyleBuilder = new( BuildWrapperStyles, builder => builder.Append( Styles?.Wrapper ) );
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets the internal progress state for the current item being processed.
    /// </summary>
    /// <returns></returns>
    internal (double Progress, long ProgressProgress, long ProgressTotal) GetCurrentProgress()
        => (Progress, ProgressProgress, ProgressTotal);

    /// <summary>
    /// Builds the class names for the wrapper element.
    /// </summary>
    /// <param name="builder">Class builder used to append the class names.</param>
    protected virtual void BuildWrapperClasses( ClassBuilder builder )
    {
        AppendWrapperUtilities( builder );
    }

    /// <summary>
    /// Builds the styles for the wrapper element.
    /// </summary>
    /// <param name="builder">Style builder used to append the styles.</param>
    protected virtual void BuildWrapperStyles( StyleBuilder builder )
    {
        AppendWrapperUtilities( builder );
    }

    /// <inheritdoc/>
    protected internal override void DirtyClasses()
    {
        WrapperClassBuilder.Dirty();

        base.DirtyClasses();
    }

    /// <inheritdoc/>
    protected internal override void DirtyStyles()
    {
        WrapperStyleBuilder.Dirty();

        base.DirtyStyles();
    }

    /// <inheritdoc/>
    public override async Task SetParametersAsync( ParameterView parameters )
    {
        if ( parameters.IsParameterChanged( Appearance ) )
        {
            DirtyClasses();
        }

        await base.SetParametersAsync( parameters );

        if ( ParentValidation is not null )
        {
            await InitializeValidation();
        }
    }

    /// <inheritdoc/>
    protected override void OnInitialized()
    {
        LocalizerService.LocalizationChanged += OnLocalizationChanged;

        base.OnInitialized();
    }

    /// <summary>
    /// Handles the localization changed event.
    /// </summary>
    /// <param name="sender">Object that raised the event.</param>
    /// <param name="eventArgs">Data about the localization event.</param>
    private async void OnLocalizationChanged( object sender, EventArgs eventArgs )
    {
        await InvokeAsync( StateHasChanged );
    }

    /// <inheritdoc/>
    protected override void BuildClasses( ClassBuilder builder )
    {
        builder.Append( ClassProvider.FileInput() );
        builder.Append( ClassProvider.FileInputValidation( ValidationStatus ) );
        builder.Append( ClassProvider.FileInputAppearance( EffectiveAppearance ) );

        base.BuildClasses( builder );
    }

    /// <inheritdoc/>
    protected override async Task OnFirstAfterRenderAsync()
    {
        dotNetObjectRef ??= CreateDotNetObjectRef( new FileInputAdapter( this ) );

        await JSFileInputModule.Initialize( dotNetObjectRef, ElementRef, ElementId );

        await base.OnFirstAfterRenderAsync();
    }

    /// <inheritdoc/>
    protected override async ValueTask DisposeAsync( bool disposing )
    {
        if ( disposing )
        {
            foreach ( var file in Files?.OfType<FileEntry>() ?? Enumerable.Empty<FileEntry>() )
            {
                file.HasBrowserFileData = false;
            }
        }

        if ( disposing && Rendered )
        {
            await JSFileInputModule.SafeDestroy( ElementRef, ElementId );

            DisposeDotNetObjectRef( dotNetObjectRef );
            dotNetObjectRef = null;

            LocalizerService.LocalizationChanged -= OnLocalizationChanged;
        }

        await base.DisposeAsync( disposing );
    }

    /// <summary>
    /// Notifies the component that file input value has changed.
    /// </summary>
    /// <param name="files">List of changed file(s).</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task NotifyChange( FileEntry[] files )
    {
        // Unlike in other Edit components we cannot just call CurrentValueHandler since
        // we're dealing with complex types instead of a simple string as en element value.
        //
        // Because of that we're going to skip CurrentValueHandler and implement all the
        // update logic here.

        var updatedFiles = Value?.Where( x => files.Any( file => file.Id == x.Id ) ).ToList() ?? new();

        foreach ( var file in Value?.OfType<FileEntry>() ?? Enumerable.Empty<FileEntry>() )
        {
            file.HasBrowserFileData = files.Any( entry => entry.Id == file.Id );
        }

        foreach ( var file in files )
        {
            if ( !updatedFiles.Any( x => x.Id == file.Id ) )
            {
                // So that method invocations on the file can be dispatched back here
                file.Owner = (IFileEntryOwner)(object)this;
                file.HasBrowserFileData = true;

                if ( MaxFileSize < file.Size )
                    file.Status = FileEntryStatus.ExceedsMaximumSize;

                updatedFiles.Add( file );
            }
        }

        Value = updatedFiles.ToArray();

        // send the value to the validation for processing
        if ( ParentValidation is not null )
            await ParentValidation.NotifyInputChanged<IFileEntry[]>( files );

        await Changed.InvokeAsync( new( files ) );

        await InvokeAsync( StateHasChanged );
    }

    /// <inheritdoc/>
    protected override Task OnInternalValueChanged( IFileEntry[] value )
    {
        throw new NotImplementedException( $"{nameof( OnInternalValueChanged )} in {nameof( FileInput )} should never be called." );
    }

    /// <inheritdoc/>
    protected override Task<ParseValue<IFileEntry[]>> ParseValueFromStringAsync( string value )
    {
        throw new NotImplementedException( $"{nameof( ParseValueFromStringAsync )} in {nameof( FileInput )} should never be called." );
    }

    /// <inheritdoc/>
    public Task UpdateFileStartedAsync( IFileEntry fileEntry )
    {
        ProgressProgress = 0;
        ProgressTotal = fileEntry.Size;
        Progress = 0;

        fileEntry.Status = FileEntryStatus.Uploading;
        return Started.InvokeAsync( new( fileEntry ) );
    }

    /// <inheritdoc/>
    public async Task UpdateFileEndedAsync( IFileEntry fileEntry, bool success, FileInvalidReason fileInvalidReason )
    {
        if ( success )
            fileEntry.Status = FileEntryStatus.Uploaded;
        else
            fileEntry.Status = FileEntryStatus.Error;

        var ownsBrowserFile = fileEntry is FileEntry entry && ReferenceEquals( entry.Owner, this );

        if ( AutoReset && ( fileEntry is not FileEntry || ownsBrowserFile ) )
        {
            await InvokeAsync( () => Reset().AsTask() );
        }

        await InvokeAsync( () => Ended.InvokeAsync( new( fileEntry, success, fileInvalidReason ) ) );
    }

    /// <inheritdoc/>
    public Task UpdateFileWrittenAsync( IFileEntry fileEntry, long position, byte[] data )
    {
        if ( DisableProgressReport )
            return Task.CompletedTask;

        return InvokeAsync( () => Written.InvokeAsync( new( fileEntry, position, data ) ) );
    }

    /// <inheritdoc/>
    public Task UpdateFileProgressAsync( IFileEntry fileEntry, long progressProgress )
    {
        if ( DisableProgressReport )
            return Task.CompletedTask;

        ProgressProgress += progressProgress;

        var progress = ProgressTotal == 0 ? 1d : Math.Round( (double)ProgressProgress / ProgressTotal, 3 );

        if ( Math.Abs( progress - Progress ) > double.Epsilon )
        {
            Progress = progress;

            return InvokeAsync( () => Progressed.InvokeAsync( new( fileEntry, Progress ) ) );
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task WriteToStreamAsync( IFileEntry fileEntry, Stream stream, CancellationToken cancellationToken = default )
    {
        return new RemoteFileEntryStreamReader( JSFileModule, ElementRef, fileEntry, this, MaxChunkSize, MaxFileSize )
            .WriteToStreamAsync( stream, cancellationToken );
    }

    /// <inheritdoc/>
    public Stream OpenReadStream( IFileEntry fileEntry, CancellationToken cancellationToken = default )
    {
        return new RemoteFileEntryStream( JSFileModule, ElementRef, fileEntry, this, MaxFileSize, cancellationToken );
    }

    /// <inheritdoc/>
    public async Task RemoveFileEntry( IFileEntry fileEntry, CancellationToken cancellationToken = default )
    {
        await JSFileModule.RemoveFileEntry( ElementRef, fileEntry.Id );

        if ( fileEntry is FileEntry entry )
        {
            entry.HasBrowserFileData = false;
        }
    }

    /// <summary>
    /// Removes browser selections without raising a second change event in the owning picker.
    /// </summary>
    internal async Task RemoveFiles( IFileEntry[] files )
    {
        var removedFiles = ( Files ?? Array.Empty<IFileEntry>() )
            .Where( file => files.Any( entry => ReferenceEquals( entry, file ) ) )
            .ToArray();

        if ( removedFiles.Length == 0 )
        {
            return;
        }

        Value = Files.Where( file => !removedFiles.Any( entry => ReferenceEquals( entry, file ) ) ).ToArray();

        foreach ( var file in removedFiles.OfType<FileEntry>() )
        {
            file.HasBrowserFileData = false;
        }

        if ( Value.Length == 0 )
        {
            ProgressProgress = 0;
            ProgressTotal = 0;
            Progress = 0;
        }

        await JSFileInputModule.RemoveFiles( ElementRef, ElementId, removedFiles.Select( file => file.Id ).ToArray() );

        if ( ParentValidation is not null )
        {
            await ParentValidation.NotifyInputChanged<IFileEntry[]>( Value );
        }

        await InvokeAsync( StateHasChanged );
    }

    /// <summary>
    /// Manually resets the input file value.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask Reset()
    {
        ProgressProgress = 0;
        ProgressTotal = 0;
        Progress = 0;
        return JSFileInputModule.Reset( ElementRef, ElementId );
    }

    /// <summary>
    /// Removes a file from the current file selection.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask RemoveFile( int fileId )
    {
        return JSFileInputModule.RemoveFile( ElementRef, ElementId, fileId );
    }

    /// <summary>
    /// Show a browser picker for the file input.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task ShowPicker()
    {
        return JSUtilitiesModule.ShowPicker( ElementRef, ElementId ).AsTask();
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the currently added files.
    /// </summary>
    public IFileEntry[] Files => Value;

    /// <inheritdoc/>
    protected override bool ShouldAutoGenerateId => true;

    /// <summary>
    /// Gets the class builder for the wrapper element.
    /// </summary>
    protected ClassBuilder WrapperClassBuilder { get; private set; }

    /// <summary>
    /// Gets the style builder for the wrapper element.
    /// </summary>
    protected StyleBuilder WrapperStyleBuilder { get; private set; }

    /// <summary>
    /// Gets the class names for the wrapper element.
    /// </summary>
    protected string WrapperClassNames => WrapperClassBuilder.Class;

    /// <summary>
    /// Gets the styles for the wrapper element.
    /// </summary>
    protected string WrapperStyleNames => WrapperStyleBuilder.Styles;

    /// <summary>
    /// Number of processed bytes in current file.
    /// </summary>
    protected long ProgressProgress;

    /// <summary>
    /// Total number of bytes in currently processed file.
    /// </summary>
    protected long ProgressTotal;

    /// <summary>
    /// Percentage of the current file-read status.
    /// </summary>
    protected double Progress;

    /// <summary>
    /// Gets or sets the <see cref="IJSFileInputModule"/> instance.
    /// </summary>
    [Inject] public IJSFileInputModule JSFileInputModule { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="IJSFileModule"/> instance.
    /// </summary>
    [Inject] public IJSFileModule JSFileModule { get; set; }

    /// <summary>
    /// Gets or sets the DI registered <see cref="ITextLocalizerService"/>.
    /// </summary>
    [Inject] protected ITextLocalizerService LocalizerService { get; set; }

    /// <summary>
    /// Gets or sets the DI registered <see cref="ITextLocalizer{FileInput}"/>.
    /// </summary>
    [Inject] protected ITextLocalizer<FileInput> Localizer { get; set; }

    /// <summary>
    /// Gets the localized browse button text.
    /// </summary>
    protected string BrowseButtonString
    {
        get
        {
            var uploadTypeString = Directory ? "folder" : "file";

            var localizationString = Multiple
                ? $"Choose {uploadTypeString}s"
                : $"Choose {uploadTypeString}";

            if ( BrowseButtonLocalizer is not null )
                return BrowseButtonLocalizer.Invoke( localizationString );

            return Localizer[localizationString];
        }
    }

    /// <summary>
    /// Gets the list is selected filename
    /// </summary>
    protected IEnumerable<string> SelectedFileNames => Value?.Select( x => x.Name ) ?? Enumerable.Empty<string>();

    /// <summary>
    /// Gets the selected filenames or the localized empty selection text.
    /// </summary>
    protected string SelectionTextString
        => Files is { Length: > 0 }
            ? string.Join( ", ", SelectedFileNames )
            : Placeholder ?? Localizer["No file selected"];

    /// <summary>
    /// Gets the input appearance after applying the theme defaults.
    /// </summary>
    protected InputAppearanceOptions EffectiveAppearance => InputAppearanceOptions.ResolveAppearance( Appearance, ThemeOptions?.InputOptions?.Appearance );

    /// <summary>
    /// Overrides the theme's input border, surface, or shape. Use <see cref="InputAppearance.Default"/> to restore provider defaults.
    /// </summary>
    [Parameter] public IFluentInputAppearance Appearance { get; set; }

    /// <summary>
    /// Enables the multiple file selection.
    /// </summary>
    [Parameter]
    public bool Multiple
    {
        get => multiple;
        set
        {
            if ( multiple == value )
                return;

            multiple = value;

            DirtyClasses();
        }
    }

    /// <summary>
    /// Determines whether file picker should upload directories.
    /// </summary>
    [Parameter]
    public bool Directory
    {
        get => directory;
        set
        {
            if ( directory == value )
                return;

            directory = value;

            DirtyClasses();
        }
    }

    /// <summary>
    /// Sets the placeholder for the empty file input.
    /// </summary>
    [Parameter] public string Placeholder { get; set; }

    /// <summary>
    /// Specifies the types of files that the input accepts. See <see href="https://www.w3schools.com/tags/att_input_accept.asp">w3schools.com</see>.
    /// </summary>
    [Parameter] public string Filter { get; set; }

    /// <summary>
    /// Specifies the max chunk size when uploading the file.
    /// Take note that if you're using <see cref="OpenReadStream(IFileEntry, CancellationToken)"/> you're provided with a stream and should configure the chunk size when handling with the stream.
    /// </summary>
    /// <remarks>
    /// See <see href="https://docs.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/call-dotnet-from-javascript?view=aspnetcore-6.0#stream-from-javascript-to-net">docs.microsoft.com</see>.
    /// </remarks>
    [Parameter] public int MaxChunkSize { get; set; } = 20 * 1024;

    /// <summary>
    /// Maximum file size in bytes, checked before starting upload (note: never trust client, always check file
    /// size at server-side). Defaults to <see cref="long.MaxValue"/>.
    /// </summary>
    [Parameter] public long MaxFileSize { get; set; } = long.MaxValue;

    /// <summary>
    /// Specifies the Segment Fetch Timeout when uploading the file.
    /// </summary>
    [Parameter] public TimeSpan SegmentFetchTimeout { get; set; } = TimeSpan.FromMinutes( 1 );

    /// <summary>
    /// Occurs every time the selected file has changed, including when the reset operation is executed.
    /// </summary>
    [Parameter] public EventCallback<FileChangedEventArgs> Changed { get; set; }

    /// <summary>
    /// Notifies when an individual file upload has started.
    /// </summary>
    [Parameter] public EventCallback<FileStartedEventArgs> Started { get; set; }

    /// <summary>
    /// Notifies when an individual file upload has ended.
    /// </summary>
    [Parameter] public EventCallback<FileEndedEventArgs> Ended { get; set; }

    /// <summary>
    /// Occurs every time the part of file has being written to the destination stream.
    /// </summary>
    [Parameter] public EventCallback<FileWrittenEventArgs> Written { get; set; }

    /// <summary>
    /// Notifies the progress of file being written to the destination stream.
    /// </summary>
    [Parameter] public EventCallback<FileProgressedEventArgs> Progressed { get; set; }

    /// <summary>
    /// If true file input will be automatically reset after it has being uploaded.
    /// </summary>
    [Parameter] public bool AutoReset { get; set; } = true;

    /// <summary>
    /// Function used to handle custom localization that will override a default <see cref="ITextLocalizer"/>.
    /// </summary>
    [Parameter] public TextLocalizerHandler BrowseButtonLocalizer { get; set; }

    /// <summary>
    /// Determines whether report progress should be disabled. By enabling this setting, Progressed and Written callbacks won't be called. Internal file progress won't be tracked.
    /// <para>This setting can speed up file transfer considerably.</para>
    /// </summary>
    [Parameter] public bool DisableProgressReport { get; set; } = false;

    #endregion
}