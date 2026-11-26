#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Extensions;
using Blazorise.Modules;
using Blazorise.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
#endregion

namespace Blazorise.RichTextEdit;

/// <summary>
/// JS module for the RichTextEdit component.
/// </summary>
public class JSRichTextEditModule : BaseJSModule,
    IJSDestroyableModule
{
    #region Members

    private readonly RichTextEditOptions options;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new RichTextEditJsInterop
    /// </summary>
    public JSRichTextEditModule( IJSRuntime jsRuntime, IVersionProvider versionProvider, BlazoriseOptions blazoriseOptions, RichTextEditOptions options )
        : base( jsRuntime, versionProvider, blazoriseOptions )
    {
        this.options = options;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    [SuppressMessage( "Usage", "BL0016", Justification = "Module initialization must propagate stylesheet loading failures to the pending module import." )]
    protected override async ValueTask OnModuleLoaded( IJSObjectReference jsObjectReference )
    {
        List<string> styles = [];

        if ( options.UseBubbleTheme )
            styles.Add( "quill.bubble" );

        if ( options.UseSnowTheme )
            styles.Add( "quill.snow" );

        if ( options.UseTables )
            styles.Add( "quill-table-better" );

        if ( options.UseResize )
            styles.Add( "quill-resize-module" );

        if ( styles.Count > 0 )
        {
            await jsObjectReference.InvokeVoidAsync( "loadStylesheets", styles, VersionProvider.Version );
        }
    }

    /// <summary>
    /// Initializes given editor
    /// </summary>
    /// <returns>the cleanup routine</returns>
    public virtual async ValueTask<IAsyncDisposable> Initialize( RichTextEdit richTextEdit )
    {
        var dotNetRef = DotNetObjectReference.Create( richTextEdit );

        await InvokeSafeVoidAsync( "initialize", dotNetRef, richTextEdit.ElementRef, richTextEdit.ElementId, new RichTextEditJSOptions
        {
            ReadOnly = richTextEdit.ReadOnly || richTextEdit.Disabled,
            Placeholder = richTextEdit.PlaceHolder,
            Theme = richTextEdit.Theme == RichTextEditTheme.Snow ? "snow" : "bubble",
            SubmitOnEnter = richTextEdit.SubmitOnEnter,
            ConfigureQuillJsMethod = richTextEdit.ConfigureQuillJsMethod,
            UseSanitizedPaste = richTextEdit.ShouldUseSanitizedPaste,
            SanitizedPasteOptions = richTextEdit.ShouldUseSanitizedPasteOptions,
            UseTables = richTextEdit.ShouldUseTables,
            UseResize = richTextEdit.ShouldUseResize,
            Version = VersionProvider.Version,
        } );

        return AsyncDisposable.Create( async () =>
        {
            await this.SafeDestroy( richTextEdit.EditorRef, richTextEdit.ElementId );

            dotNetRef.Dispose();
        } );
    }

    /// <summary>
    /// Releases Quill and its event handlers for an editor element.
    /// </summary>
    public ValueTask Destroy( ElementReference editorRef, string elementId )
        => InvokeSafeVoidAsync( "destroy", editorRef, elementId );

    /// <summary>
    /// Sets the editor content as html asynchronous.
    /// </summary>
    public ValueTask SetHtmlAsync( ElementReference editorRef, string html )
        => InvokeSafeVoidAsync( "setHtml", editorRef, html );

    /// <summary>
    /// Gets the editor content as html asynchronous.
    /// </summary>
    public ValueTask<string> GetHtmlAsync( ElementReference editorRef, RichTextEditHtmlOptions htmlOptions )
        => InvokeSafeAsync<string>( "getHtml", editorRef, htmlOptions );

    /// <summary>
    /// Sets the editor content as Quill delta json asynchronous.
    /// </summary>
    /// <seealso href="https://quilljs.com/docs/delta/"/>
    public ValueTask SetDeltaAsync( ElementReference editorRef, string deltaJson )
        => InvokeSafeVoidAsync( "setDelta", editorRef, deltaJson );

    /// <summary>
    /// Gets the editor content as Quill delta asynchronous.
    /// </summary>
    /// <seealso href="https://quilljs.com/docs/delta/"/>
    public ValueTask<string> GetDeltaAsync( ElementReference editorRef )
        => InvokeSafeAsync<string>( "getDelta", editorRef );

    /// <summary>
    /// Sets the editor plain text asynchronous.
    /// </summary>
    public ValueTask SetTextAsync( ElementReference editorRef, string text )
        => InvokeSafeVoidAsync( "setText", editorRef, text );

    /// <summary>
    /// Gets the editor plain text asynchronous.
    /// </summary>
    /// <seealso href="https://quilljs.com/docs/delta/"/>
    public ValueTask<string> GetTextAsync( ElementReference editorRef )
        => InvokeSafeAsync<string>( "getText", editorRef );

    /// <summary>
    /// Inserts text at the current selection.
    /// </summary>
    public ValueTask InsertTextAsync( ElementReference editorRef, string text )
        => InvokeSafeVoidAsync( "insertText", editorRef, text );

    /// <summary>
    /// Removes text at the current selection.
    /// </summary>
    public ValueTask BackspaceAsync( ElementReference editorRef )
        => InvokeSafeVoidAsync( "backspace", editorRef );

    /// <summary>
    /// Clears the editor content asynchronous.
    /// </summary>
    public ValueTask ClearAsync( ElementReference editorRef )
        => InvokeSafeVoidAsync( "clearContent", editorRef );

    /// <summary>
    /// Sets the editor readonly state 
    /// </summary>
    public ValueTask SetReadOnly( ElementReference editorRef, bool value )
        => InvokeSafeVoidAsync( "setReadOnly", editorRef, value );

    #endregion

    #region Properties

    /// <inheritdoc/>
    public override string ModuleFileName => $"./_content/Blazorise.RichTextEdit/richtextedit.js?v={VersionProvider.Version}";

    #endregion
}