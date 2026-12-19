#region Using directives
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise.Modules;

/// <summary>
/// Contracts for the various utilites JS module.
/// </summary>
public interface IJSUtilitiesModule : IBaseJSModule
{
    /// <summary>
    /// Applies the application's reduced-motion policy to the browser document.
    /// </summary>
    /// <param name="reducedMotion">The configured reduced-motion mode.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask InitializeAccessibility( ReducedMotionMode reducedMotion );

    /// <summary>
    /// Adds a classname to the specified element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="classname">CSS classname to add.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask AddClass( ElementReference elementRef, string classname );

    /// <summary>
    /// Removes a classname from the specified element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="classname">CSS classname to remove.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask RemoveClass( ElementReference elementRef, string classname );

    /// <summary>
    /// Toggles a classname on the given element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="classname">CSS classname to toggle.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask ToggleClass( ElementReference elementRef, string classname );

    /// <summary>
    /// Adds a classname to the body element.
    /// </summary>
    /// <param name="classname">CSS classname to add.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask AddClassToBody( string classname );

    /// <summary>
    /// Removes a classname from the body element.
    /// </summary>
    /// <param name="classname"></param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask RemoveClassFromBody( string classname );

    /// <summary>
    /// Adds an attribute to the body element.
    /// </summary>
    /// <param name="attribute">A string specifying the name of the attribute whose value is to be set.</param>
    /// <param name="value">A string containing the value to assign to the attribute.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask AddAttributeToBody( string attribute, string value );

    /// <summary>
    /// Removes an attribute from the body element.
    /// </summary>
    /// <param name="attribute">A string specifying the name of the attribute to remove from the element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask RemoveAttributeFromBody( string attribute );

    /// <summary>
    /// Indicates if parent element has a specified classname.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="classname">CSS classname to check.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask<bool> ParentHasClass( ElementReference elementRef, string classname );

    /// <summary>
    /// Sets focus to the given element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="elementId">ID of the rendered element.</param>
    /// <param name="scrollToElement">If true, scrolls to the element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask Focus( ElementReference elementRef, string elementId, bool scrollToElement );

    /// <summary>
    /// Selects the given element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="elementId">ID of the rendered element.</param>
    /// <param name="focus">If true, it will focus to the element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask Select( ElementReference elementRef, string elementId, bool focus );

    /// <summary>
    /// Show a browser picker for the supplied input element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="elementId">ID of the rendered element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask ShowPicker( ElementReference elementRef, string elementId );

    /// <summary>
    /// Moves an anchored popup to the target element's parent so it remains visible when its original container closes.
    /// </summary>
    /// <param name="elementId">Identifier of the popup element.</param>
    /// <param name="targetId">Identifier of the anchor element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask ShowAnchoredElement( string elementId, string targetId );

    /// <summary>
    /// Restores a moved element to its original location, or removes it if its original container has been disposed.
    /// </summary>
    /// <param name="elementId">Identifier of the moved element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask RestoreElement( string elementId );

    /// <summary>
    /// Submits the closest parent form for the supplied element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask SubmitClosestForm( ElementReference elementRef );

    /// <summary>
    /// Dispatches a keyboard event from the supplied element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="eventName">Keyboard event name.</param>
    /// <param name="key">Keyboard key.</param>
    /// <param name="code">Keyboard code.</param>
    /// <param name="keyCode">Keyboard key code.</param>
    /// <returns>A task that represents the asynchronous operation. Returns true if the event was not cancelled.</returns>
    ValueTask<bool> DispatchKeyboardEvent( ElementReference elementRef, string eventName, string key, string code, int keyCode );

    /// <summary>
    /// Scrolls the view to the given anchor element.
    /// </summary>
    /// <param name="anchorTarget">Anchor element id.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask ScrollAnchorIntoView( string anchorTarget );

    /// <summary>
    /// Scrolls the view to the given element.
    /// </summary>
    /// <param name="elementId">ID of the rendered element.</param>
    /// <param name="smooth">True if the scroll animation should be smoothed.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask ScrollElementIntoView( string elementId, bool smooth = true );

    /// <summary>
    /// Scrolls the focused input into view when it is covered by the on-screen keyboard.
    /// </summary>
    /// <param name="elementId">ID of the focused input element.</param>
    /// <param name="keyboardElementId">ID of the rendered keyboard element.</param>
    /// <param name="margin">Viewport margin, in pixels, to keep between the input and keyboard.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask ScrollElementIntoViewForOnScreenKeyboard( string elementId, string keyboardElementId, int margin );

    /// <summary>
    /// Clears any scroll adjustment added by the on-screen keyboard.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask ClearOnScreenKeyboardScrollAdjustment();

    /// <summary>
    /// Sets the caret to the specified position.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="caret">Caret position.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask SetCaret( ElementReference elementRef, int caret );

    /// <summary>
    /// Gets the caret position.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask<int> GetCaret( ElementReference elementRef );

    /// <summary>
    /// Gets the selected text range.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask<TextSelection> GetSelection( ElementReference elementRef );

    /// <summary>
    /// Updates the input with the specified value.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="value">New element value.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask SetTextValue( ElementReference elementRef, object value );

    /// <summary>
    /// Apply the html property to the element.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="property">Property name.</param>
    /// <param name="value">Property value.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask SetProperty( ElementReference elementRef, string property, object value );

    /// <summary>
    /// Gets the element info.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="elementId">ID of the rendered element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask<DomElement> GetElementInfo( ElementReference elementRef, string elementId );

    /// <summary>
    /// Gets the User Agent name.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask<string> GetUserAgent();

    /// <summary>
    /// Copies the specified element's text or input value to the clipboard.
    /// </summary>
    /// <param name="elementRef">Reference to the rendered element.</param>
    /// <param name="elementId">ID of the rendered element.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask CopyToClipboard( ElementReference elementRef, string elementId );

    /// <summary>
    /// Writes a log message to the browser console.
    /// </summary>
    /// <param name="showBanner">If true, shows the Blazorise banner.</param>
    /// <param name="message">Message to write.</param>
    /// <param name="args">Optional parameters.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask Log( bool showBanner, string message, params string[] args );

    /// <summary>
    /// Writes a log message to the browser console.
    /// </summary>
    /// <param name="showBanner">If true, shows the full Blazorise banner.</param>
    /// <param name="showCompactBanner">If true, shows a compact Blazorise banner that can be expanded.</param>
    /// <param name="message">Message to write.</param>
    /// <param name="args">Optional parameters.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask Log( bool showBanner, bool showCompactBanner, string message, params string[] args )
        => Log( showBanner || showCompactBanner, message, args );

    /// <summary>
    /// Waits until the next browser animation frame.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    ValueTask WaitForAnimationFrame();

    /// <summary>
    /// Checks if the current system theme is in dark mode.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains true if the theme is in dark mode, otherwise false.</returns>
    ValueTask<bool> IsSystemDarkMode();
}