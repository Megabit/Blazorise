#region Using directives
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Blazorise.Extensions;
#endregion

namespace Blazorise.Bootstrap5.Providers;

public class Bootstrap5ClassProvider : ClassProvider
{
    #region TextInput

    public override string TextInput( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string TextInputAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string TextInputSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string TextInputColor( Color color ) => color?.IsCssValue == true ? "form-control-colored" : color.IsNotNullOrDefault() ? $"form-control-{ToColor( color )}" : null;

    public override string TextInputValidation( ValidationStatus validationStatus ) => ToValidationStatus( validationStatus );

    #endregion

    #region MemoInput

    public override string MemoInput( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string MemoInputAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string MemoInputSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string MemoInputColor( Color color ) => TextInputColor( color );

    public override string MemoInputValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region Select

    public override string Select() => "form-select";

    public override string SelectAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-select", appearance );

    public override string SelectMultiple( bool multiple ) => null;

    public override string SelectSize( Size size ) => size != Size.Default ? $"{Select()}-{ToSize( size )}" : null;

    public override string SelectValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region NumericInput

    public override string NumericInput( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string NumericInputAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string NumericInputSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string NumericInputColor( Color color ) => TextInputColor( color );

    public override string NumericInputValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region DateInput

    public override string DateInput( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string DateInputAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string DateInputSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string DateInputColor( Color color ) => TextInputColor( color );

    public override string DateInputValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region TimeInput

    public override string TimeInput( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string TimeInputAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string TimeInputSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string TimeInputColor( Color color ) => TextInputColor( color );

    public override string TimeInputValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region ColorInput

    public override string ColorInput() => "form-control form-control-color";

    public override string ColorInputAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string ColorInputSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    #endregion

    #region DatePicker

    public override string DatePicker( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string DatePickerAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string DatePickerSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string DatePickerColor( Color color ) => TextInputColor( color );

    public override string DatePickerValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    public override string DatePickerContainer( bool inline, bool open ) => $"datepicker dropdown{( inline ? " datepicker-inline" : null )}{( open ? " show" : null )}";

    public override string DatePickerCalendar( bool inline, bool staticPicker ) => $"datepicker-calendar dropdown-menu show{( inline ? " datepicker-calendar-inline" : staticPicker ? " datepicker-calendar-static" : " datepicker-calendar-floating" )}";

    public override string DatePickerCalendarBackdrop() => "datepicker-backdrop";

    public override string DatePickerCalendarHeader() => "datepicker-header";

    public override string DatePickerCalendarNavigation() => "datepicker-navigation";

    public override string DatePickerCalendarTitle() => "datepicker-title";

    public override string DatePickerCalendarGrid() => "datepicker-grid";

    public override string DatePickerCalendarWeekdays() => "datepicker-weekdays";

    public override string DatePickerCalendarWeekday() => "datepicker-weekday";

    public override string DatePickerCalendarWeek() => "datepicker-week";

    public override string DatePickerCalendarWeekNumber() => "datepicker-week-number";

    public override string DatePickerCalendarDay( bool outside, bool today, bool selected, bool rangeStart, bool inRange, bool rangeEnd, bool disabled, bool focused )
        => $"datepicker-day{( outside ? " datepicker-day-outside" : null )}{( today ? " datepicker-day-today" : null )}{( selected ? " datepicker-day-selected" : null )}{( rangeStart ? " datepicker-day-range-start" : null )}{( inRange ? " datepicker-day-in-range" : null )}{( rangeEnd ? " datepicker-day-range-end" : null )}{( disabled ? " datepicker-day-disabled" : null )}{( focused ? " datepicker-day-focused" : null )}";

    public override string DatePickerCalendarMonths() => "datepicker-months";

    public override string DatePickerCalendarMonth( bool selected, bool disabled, bool focused )
        => $"datepicker-month{( selected ? " datepicker-month-selected" : null )}{( disabled ? " datepicker-month-disabled" : null )}{( focused ? " datepicker-month-focused" : null )}";

    public override string DatePickerCalendarTime() => "datepicker-time";

    public override string DatePickerCalendarTimeInput() => "datepicker-time-input";

    public override string DatePickerCalendarTimeControl() => "datepicker-time-control";

    public override string DatePickerCalendarTimeButtons() => "datepicker-time-buttons";

    public override string DatePickerCalendarTimeButton() => "datepicker-time-button";

    public override string DatePickerCalendarActions() => "datepicker-actions";

    public override string DatePickerCalendarButton() => "datepicker-button";

    #endregion

    #region TimePicker

    public override string TimePickerButtons() => "timepicker-buttons";

    public override string TimePickerButton() => "timepicker-button";

    public override string TimePicker( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string TimePickerAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string TimePickerSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string TimePickerColor( Color color ) => TextInputColor( color );

    public override string TimePickerValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    public override string TimePickerContainer( bool inline, bool open )
        => $"timepicker dropdown{( inline ? " timepicker-inline" : null )}{( open ? " show" : null )}";

    public override string TimePickerMenu( bool inline, bool staticPicker )
        => $"timepicker-menu dropdown-menu show{( inline ? " timepicker-menu-inline" : null )}{( staticPicker ? " timepicker-menu-static" : " timepicker-menu-floating" )}";

    public override string TimePickerBackdrop() => "timepicker-backdrop";

    public override string TimePickerControls() => "timepicker-controls";

    public override string TimePickerControl( bool focused ) => $"timepicker-control{( focused ? " timepicker-control-focused" : null )}";

    public override string TimePickerInput() => "timepicker-input";

    public override string TimePickerSeparator() => "timepicker-separator";

    public override string TimePickerMeridiem( bool postMeridiem, bool focused )
        => $"timepicker-meridiem{( postMeridiem ? " timepicker-meridiem-pm" : null )}{( focused ? " timepicker-control-focused" : null )}";

    #endregion

    #region ColorPicker

    public override string ColorPicker() => "form-control form-control-color form-control-color-picker";

    public override string ColorPickerAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string ColorPickerPreview() => "form-control-color-preview";

    public override string ColorPickerSwatch() => "form-control-color-swatch";

    public override string ColorPickerSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string ColorPickerContainer( bool inline ) => inline ? "form-control-color-picker-container form-control-color-picker-container-inline" : "form-control-color-picker-container";

    public override string ColorPickerMenu( bool inline ) => inline ? "form-control-color-picker-menu form-control-color-picker-menu-inline" : "form-control-color-picker-menu";

    public override string ColorPickerSurface() => "form-control-color-picker-surface";

    public override string ColorPickerMarker() => "form-control-color-picker-marker";

    public override string ColorPickerSlider() => "form-control-color-picker-slider";


    #endregion

    #region NumericPicker

    public override string NumericPicker( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string NumericPickerAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string NumericPickerSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string NumericPickerColor( Color color ) => TextInputColor( color );

    public override string NumericPickerValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region InputMask

    public override string InputMask( bool plaintext ) => plaintext ? "form-control-plaintext" : "form-control";

    public override string InputMaskAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string InputMaskSize( Size size ) => size != Size.Default ? $"form-control-{ToSize( size )}" : null;

    public override string InputMaskColor( Color color ) => TextInputColor( color );

    public override string InputMaskValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region Check

    public override string Check() => "form-check-input";

    public override string CheckSize( Size size ) => size != Size.Default ? $"{Check()}-{ToSize( size )}" : null;

    public override string CheckInline( bool inline ) => inline ? "form-check-inline" : null;

    public override string CheckCursor( Cursor cursor ) => cursor != Cursor.Default ? $"{Check()}-{ToCursor( cursor )}" : null;

    public override string CheckValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region RadioGroup

    public override string RadioGroup( bool buttons, Orientation orientation ) => buttons
        ? orientation == Orientation.Horizontal ? "btn-group btn-group-toggle" : "btn-group-vertical btn-group-toggle"
        : null;

    public override string RadioGroupSize( bool buttons, Orientation orientation, Size size )
    {
        if ( size == Size.Default )
            return null;

        return buttons
            ? orientation == Orientation.Horizontal ? $"btn-group-{ToSize( size )}" : $"btn-group-vertical-{ToSize( size )}"
            : null;
    }

    public override string RadioGroupValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region Radio

    public override string Radio( bool button ) => button ? "btn-check" : "form-check-input";

    public override string RadioSize( bool button, Size size ) => size != Size.Default ? $"{Radio( button )}-{ToSize( size )}" : null;

    public override string RadioInline( bool inline ) => inline
        ? UseCustomInputStyles ? "custom-control-inline" : "form-check-inline"
        : null;

    public override string RadioCursor( Cursor cursor ) => cursor != Cursor.Default ? $"{( UseCustomInputStyles ? "custom-control-input" : "form-check-input" )}-{ToCursor( cursor )}" : null;

    public override string RadioValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region Switch

    public override string Switch() => "form-check-input";

    public override string SwitchColor( Color color ) => color?.IsCssValue == true ? "form-check-input-custom" : color.IsNotNullOrDefault() ? $"{Switch()}-{ToColor( color )}" : null;

    public override string SwitchSize( Size size ) => size != Size.Default ? $"form-check-input-{ToSize( size )}" : null;

    public override string SwitchChecked( bool @checked ) => null;

    public override string SwitchCursor( Cursor cursor ) => cursor != Cursor.Default ? $"{Switch()}-{ToCursor( cursor )}" : null;

    public override string SwitchValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region FileInput

    public override string FileInput() => "form-control";

    public override string FileInputAppearance( InputAppearanceOptions appearance ) => BuildInputAppearanceClasses( "form-control", appearance );

    public override string FileInputSize( Size size ) => size != Size.Default ? $"{FileInput()}-{ToSize( size )}" : null;

    public override string FileInputValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region Slider

    public override string Slider() => "form-range";

    public override string SliderColor( Color color ) => $"form-range-{ToColor( color )}";

    public override string SliderValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region RangeSlider

    public override string RangeSlider() => "range-slider";

    public override string RangeSliderTrack() => "range-slider-track";

    public override string RangeSliderRange() => "range-slider-range";

    public override string RangeSliderInput() => "form-range range-slider-input";

    public override string RangeSliderStart() => "range-slider-input-start";

    public override string RangeSliderEnd() => "range-slider-input-end";

    public override string RangeSliderTooltip() => "badge bg-light text-dark range-slider-tooltip";

    public override string RangeSliderValidation( ValidationStatus validationStatus ) => validationStatus != ValidationStatus.None ? ToValidationStatus( validationStatus ) : null;

    #endregion

    #region Resizer

    public override string Resizer() => "resizer";

    public override string ResizerOrientation( Orientation orientation ) => $"resizer-{orientation.ToString().ToLowerInvariant()}";

    public override string ResizerPlacement( Placement placement ) => $"resizer-{placement.ToString().ToLowerInvariant()}";

    public override string ResizerGutter( bool showGutter ) => showGutter ? "resizer-gutter" : null;

    public override string ResizerDisabled( bool disabled ) => disabled ? "resizer-disabled" : null;

    public override string ResizerFocused( bool focused ) => focused ? "resizer-focused" : null;

    public override string ResizerResizing( bool resizing ) => resizing ? "resizer-resizing" : null;

    public override string ResizerTargetResizing( bool resizing ) => resizing ? "resizer-target-resizing" : null;

    #endregion

    #region Rating

    public override string Rating() => "rating";

    public override string RatingDisabled( bool disabled ) => disabled ? "rating-disabled" : null;

    public override string RatingReadonly( bool @readonly ) => @readonly ? "rating-readonly" : null;

    public override string RatingItem() => "rating-item";

    public override string RatingItemColor( Color color ) => color?.IsCssValue == true ? "rating-item-custom" : color.IsNotNullOrDefault() ? $"rating-item-{ToColor( color )}" : null;

    public override string RatingItemSelected( bool selected ) => null;

    public override string RatingItemHovered( bool hover ) => hover ? "rating-item-hover" : null;

    #endregion

    #region Label

    public override string LabelType( LabelType labelType )
    {
        return labelType switch
        {
            Blazorise.LabelType.Check or Blazorise.LabelType.Radio or Blazorise.LabelType.Switch => "form-check-label",
            Blazorise.LabelType.File => "input-group-text",
            _ => "form-label",
        };
    }

    public override string LabelCursor( Cursor cursor ) => cursor != Cursor.Default ? $"form-check-label-{ToCursor( cursor )}" : null;

    #endregion

    #region Help

    public override string Help() => "form-text text-muted";

    #endregion

    #region Validation

    public override string ValidationSuccess() => "valid-feedback";

    public override string ValidationSuccessTooltip() => "valid-tooltip";

    public override string ValidationWarning() => "warning-feedback";

    public override string ValidationWarningTooltip() => "warning-tooltip";

    public override string ValidationError() => "invalid-feedback";

    public override string ValidationErrorTooltip() => "invalid-tooltip";

    public override string ValidationNone() => "form-text text-muted none-feedback";

    public override string ValidationSummary() => "text-danger";

    public override string ValidationSummaryError() => "text-danger";

    #endregion

    #region Fields

    public override string Fields() => "row";

    public override string FieldsBody() => null;

    public override string FieldsColumn() => "col";

    #endregion

    #region FieldSet

    public override string FieldSet() => "form-group";

    public override string FieldSetHorizontal( bool horizontal ) => horizontal ? "row" : null;

    public override string FieldSetValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region Field

    public override string Field() => "form-group";

    public override string FieldHorizontal( bool horizontal ) => horizontal ? "row" : null;

    public override string FieldColumn() => "col";

    public override string FieldSize( Size size ) => null;

    public override string FieldJustifyContent( JustifyContent justifyContent ) => ToJustifyContent( justifyContent );

    public override string FieldValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region FieldLabel

    public override string FieldLabel( bool horizontal ) => horizontal ? "col-form-label" : "form-label";

    public override string FieldLabelRequiredIndicator( bool requiredIndicator )
        => requiredIndicator
            ? "form-label-required"
            : null;

    public override string FieldLabelScreenreader( Screenreader screenreader ) => screenreader != Screenreader.Always ? ToScreenreader( screenreader ) : null;

    #endregion

    #region Legend

    public override string Legend( bool horizontal ) => horizontal ? "col-form-label" : "form-label";

    public override string LegendRequiredIndicator( bool requiredIndicator )
        => requiredIndicator
            ? "form-label-required"
            : null;

    public override string LegendScreenreader( Screenreader screenreader ) => screenreader != Screenreader.Always ? ToScreenreader( screenreader ) : null;

    #endregion

    #region FieldBody

    public override string FieldBody() => null;

    #endregion

    #region FieldHelp

    public override string FieldHelp() => "form-text text-muted";

    #endregion

    #region FocusTrap

    public override string FocusTrap() => "focus-trap";

    #endregion

    #region OnScreenKeyboard

    public override string OnScreenKeyboard() => "screen-keyboard";

    public override string OnScreenKeyboardPlacement( OnScreenKeyboardPlacement placement ) => $"screen-keyboard-{placement.ToString().ToLowerInvariant()}";

    public override string OnScreenKeyboardRow() => "screen-keyboard-row";

    public override string OnScreenKeyboardKey() => "screen-keyboard-key";

    #endregion

    #region Control

    public override string ControlCheck( ControlRole role ) => role == ControlRole.Check ? "form-check" : null;

    public override string ControlRadio( ControlRole role ) => role == ControlRole.Radio ? "form-check" : null;

    public override string ControlSwitch( ControlRole role ) => role == ControlRole.Switch ? "form-check form-switch" : null;

    public override string ControlFile( ControlRole role ) => role == ControlRole.File ? "input-group form-file" : null;

    public override string ControlText( ControlRole role ) => null;

    public override string ControlInline( ControlRole role, bool inline ) => ( role == ControlRole.Check || role == ControlRole.Radio || role == ControlRole.Switch ) && inline ? "form-check-inline" : null;

    #endregion

    #region Addons

    public override string Addons() => "input-group";

    public override string AddonsSize( Size size ) => size != Size.Default ? $"input-group-{ToSize( size )}" : null;

    public override string AddonsHasButton( bool hasButton ) => null;

    public override string AddonsValidation( ValidationStatus validationStatus ) => validationStatus switch
    {
        ValidationStatus.Success => "is-valid has-validation",
        ValidationStatus.Warning => "is-warning has-validation",
        ValidationStatus.Error => "is-invalid has-validation",
        _ => "has-validation",
    };

    public override string Addon( AddonType addonType ) => null;

    public override string AddonSize( Size size ) => null;

    public override string AddonLabel() => "input-group-text";

    #endregion

    #region Inline

    public override string Inline() => "form-inline";

    #endregion

    #region Button

    public override string Button( bool outline ) => "btn";

    public override string ButtonGhost( bool ghost, Color color )
    {
        if ( !ghost )
        {
            return null;
        }

        var colorName = color?.IsCssValue == true ? "custom" : color?.Name;

        return color.IsNullOrDefault() ? "btn-ghost" : $"btn-ghost btn-ghost-{colorName}";
    }

    public override string ButtonColor( Color color, bool outline ) => color?.IsCssValue == true
        ? outline ? "btn-outline-custom" : "btn-custom"
        : outline
        ? color.IsNotNullOrDefault() ? $"{Button( outline )}-outline-{ToColor( color )}" : $"{Button( outline )}-outline"
        : color.IsNotNullOrDefault() ? $"{Button( outline )}-{ToColor( color )}" : null;

    public override string ButtonSize( Size size, bool outline ) => size == Size.Default ? null : $"{Button( outline )}-{ToSize( size )}";

    public override string ButtonBlock( bool outline, bool block ) => block ? $"{Button( outline )}-block" : null;

    public override string ButtonActive( bool outline, bool active ) => active ? "active" : null;

    public override string ButtonDisabled( bool outline, bool disabled ) => disabled ? "disabled" : null;

    public override string ButtonLoading( bool outline, bool loading ) => null;

    public override string ButtonStretchedLink( bool stretched ) => stretched ? "stretched-link" : null;

    #endregion

    #region Buttons

    public override string Buttons( ButtonsRole role, Orientation orientation )
    {
        if ( role == ButtonsRole.Toolbar )
            return "btn-toolbar";

        if ( orientation == Orientation.Vertical )
            return "btn-group-vertical";

        return "btn-group";
    }

    public override string ButtonsSize( Size size ) => size != Size.Default ? $"btn-group-{ToSize( size )}" : null;

    #endregion

    #region CloseButton

    public override string CloseButton() => "btn-close";

    #endregion

    #region Dropdown

    public override string Dropdown( bool isDropdownSubmenu ) => "dropdown";

    public override string DropdownDisabled( bool disabled ) => disabled ? "dropdown-disabled" : null;

    public override string DropdownGroup( bool group ) => group ? "btn-group" : null;

    public override string DropdownObserverShow() => Show();

    public override string DropdownShow( bool show ) => show ? Show() : null;

    public override string DropdownRight( bool rightAligned ) => null;

    public override string DropdownItem() => "dropdown-item";

    public override string DropdownItemActive( bool active ) => active ? Active() : null;

    public override string DropdownItemDisabled( bool disabled ) => disabled ? Disabled() : null;

    public override string DropdownDivider() => "dropdown-divider";

    public override string DropdownHeader() => "dropdown-header";

    public override string DropdownMenu() => "dropdown-menu";

    public override string DropdownMenuPositionStrategy( DropdownPositionStrategy dropdownPositionStrategy )
        => $"dropdown-menu-position-strategy {( dropdownPositionStrategy == DropdownPositionStrategy.Fixed ? "dropdown-menu-position-strategy-fixed" : "dropdown-menu-position-strategy-absolute" )}";

    public override string DropdownFixedHeaderVisible( bool visible )
        => visible ? "dropdown-table-fixed-header-visible" : null;

    public override string DropdownMenuSelector() => "dropdown-menu";

    public override string DropdownMenuScrollable( bool scrollable ) => scrollable ? "dropdown-menu-scrollable" : null;

    public override string DropdownMenuVisible( bool visible ) => visible ? Show() : null;

    public override string DropdownMenuEnd( bool endAligned ) => endAligned ? "dropdown-menu-end" : null;

    public override string DropdownToggle( bool isDropdownSubmenu, bool outline ) => isDropdownSubmenu ? "dropdown-item dropdown-toggle" : "btn dropdown-toggle";

    public override string DropdownToggleSelector( bool isDropdownSubmenu ) => isDropdownSubmenu ? "dropdown-item dropdown-toggle" : "btn dropdown-toggle";

    public override string DropdownToggleColor( Color color, bool outline ) => color?.IsCssValue == true
        ? outline ? "btn-outline-custom" : "btn-custom"
        : outline
        ? color.IsNotNullOrDefault() ? $"btn-outline-{ToColor( color )}" : $"btn-outline"
        : color.IsNotNullOrDefault() ? $"btn-{ToColor( color )}" : null;

    public override string DropdownToggleSize( Size size, bool outline )
        => size != Size.Default ? $"btn-{ToSize( size )}" : null;

    public override string DropdownToggleSplit( bool split ) => split ? "dropdown-toggle-split" : null;

    public override string DropdownToggleIcon( bool visible ) => visible ? null : "dropdown-toggle-hidden";

    public override string DropdownDirection( Direction direction )
    {
        return direction switch
        {
            Direction.Up => "dropup",
            Direction.End => "dropend",
            Direction.Start => "dropstart",
            _ => null,
        };
    }

    #endregion

    #region ContextMenu

    public override string ContextMenu() => "dropdown context-menu";

    public override string ContextMenuToggle() => "context-menu-toggle";

    public override string ContextMenuBody() => $"{DropdownMenu()} context-menu-menu";

    public override string ContextMenuBodyVisible( bool visible ) => DropdownMenuVisible( visible );

    public override string ContextMenuBodyPositionStrategy( DropdownPositionStrategy dropdownPositionStrategy ) => DropdownMenuPositionStrategy( dropdownPositionStrategy );

    public override string ContextMenuItem() => $"{DropdownItem()} context-menu-item";

    public override string ContextMenuItemActive( bool active ) => DropdownItemActive( active );

    public override string ContextMenuItemDisabled( bool disabled ) => DropdownItemDisabled( disabled );

    public override string ContextMenuItemContent() => "context-menu-item-content";

    public override string ContextMenuItemCheck() => "context-menu-item-check";

    public override string ContextMenuItemShortcut() => "context-menu-item-shortcut";

    public override string ContextMenuDivider() => $"{DropdownDivider()} context-menu-divider";

    public override string ContextMenuHeader() => $"{DropdownHeader()} context-menu-header";

    public override string ContextMenuGroup() => "context-menu-group";

    public override string ContextMenuToolbar() => "context-menu-toolbar";

    public override string ContextMenuToolbarItem() => "context-menu-toolbar-item";

    public override string ContextMenuToolbarItemActive( bool active ) => active ? "active" : null;

    public override string ContextMenuToolbarItemDisabled( bool disabled ) => disabled ? "disabled" : null;

    public override string ContextMenuToolbarItemEndAligned( bool endAligned ) => endAligned ? "context-menu-toolbar-item-end-aligned" : null;

    public override string ContextMenuSubmenu() => "context-menu-submenu";

    public override string ContextMenuSubmenuTrigger() => "context-menu-submenu-trigger";

    public override string ContextMenuSubmenuTriggerDisabled( bool disabled ) => DropdownItemDisabled( disabled );

    public override string ContextMenuSubmenuBody() => "context-menu-submenu-menu";

    #endregion

    #region PropertyGrid

    public override string PropertyGrid() => "property-grid";

    public override string PropertyGridViewport() => "property-grid-viewport";

    public override string PropertyGridToolbar() => "property-grid-toolbar";

    public override string PropertyGridToolbarButton() => "property-grid-toolbar-button";

    public override string PropertyGridToolbarSearch() => "property-grid-toolbar-search";

    public override string PropertyGridEmpty() => "property-grid-empty";

    public override string PropertyGridHelp() => "property-grid-help";

    public override string PropertyGridHelpTitle() => "property-grid-help-title";

    public override string PropertyGridHelpDescription() => "property-grid-help-description";

    public override string PropertyGridGroup() => "property-grid-group";

    public override string PropertyGridGroupHeader() => "property-grid-group-header";

    public override string PropertyGridGroupToggle() => "property-grid-group-toggle";

    public override string PropertyGridGroupBody() => "property-grid-group-body";

    public override string PropertyGridItem() => "property-grid-item";

    public override string PropertyGridItemSelected( bool selected ) => selected ? "property-grid-item-selected" : null;

    public override string PropertyGridItemMultiline( bool multiline ) => multiline ? "property-grid-item-multiline" : null;

    public override string PropertyGridItemLabel() => "property-grid-item-label";

    public override string PropertyGridItemBody() => "property-grid-item-body";

    #endregion

    #region Tabs

    public override string Tabs( bool pills ) => pills ? "nav nav-pills" : "nav nav-tabs";

    public override string TabsCards( bool cards ) => cards ? "card-header-tabs" : null;

    public override string TabsFullWidth( bool fullWidth ) => fullWidth ? "nav-fill" : null;

    public override string TabsJustified( bool justified ) => justified ? "nav-justified" : null;

    public override string TabsVertical( bool vertical ) => vertical ? "flex-column" : null;

    public override string TabItem( TabPosition tabPosition ) => "nav-item";

    public override string TabItemActive( bool active ) => null;

    public override string TabItemDisabled( bool disabled ) => null;

    public override string TabLink( TabPosition tabPosition ) => "nav-link";

    public override string TabLinkActive( bool active ) => active ? $"{Active()} {Show()}" : null;

    public override string TabLinkDisabled( bool disabled ) => disabled ? "disabled" : null;

    public override string TabsContent() => "tab-content";

    public override string TabPanel() => "tab-pane";

    public override string TabPanelActive( bool active ) => active ? $"{Active()} {Show()}" : null;

    #endregion

    #region Steps

    public override string Steps() => "steps";

    public override string StepsPosition( StepPosition stepPosition ) => stepPosition switch
    {
        StepPosition.Start => "steps-vertical",
        StepPosition.End => "steps-vertical steps-end",
        _ => null,
    };

    public override string StepsLayout( StepPosition stepPosition, StepAlignment stepAlignment )
    {
        var positionClassNames = StepsPosition( stepPosition );

        if ( stepAlignment == StepAlignment.Default )
        {
            return positionClassNames;
        }

        var sb = new StringBuilder();

        if ( !string.IsNullOrEmpty( positionClassNames ) )
        {
            sb.Append( positionClassNames ).Append( ' ' );
        }

        sb.Append( "steps-layout steps-alignment-" ).Append( ToStepAlignment( stepAlignment ) );

        return sb.ToString();
    }

    public override string StepItem() => "step";

    public override string StepItemActive( bool active ) => active ? "step-active" : null;

    public override string StepItemCompleted( bool completed ) => completed ? "step-completed" : null;

    public override string StepItemColor( Color color ) => color?.IsCssValue == true ? "step-custom" : color.IsNotNullOrDefault() ? $"{StepItem()}-{ToColor( color )}" : null;

    public override string StepItemMarker() => "step-circle";

    public override string StepItemMarkerColor( Color color, bool active ) => null;

    public override string StepItemDescription() => "step-text";

    public override string StepsContent() => "steps-content";

    public override string StepPanel() => "step-panel";

    public override string StepPanelActive( bool active ) => active ? "active" : null;

    #endregion

    #region Carousel

    public override string Carousel() => "carousel slide";

    public override string CarouselSlides() => "carousel-inner";

    public override string CarouselSlide() => "carousel-item";

    public override string CarouselSlideActive( bool active ) => active ? Active() : null;

    public override string CarouselSlideIndex( int activeSlideIndex, int slideindex, int totalSlides ) => null;

    public override string CarouselSlideSlidingLeft( bool left ) => left ? "carousel-item-start" : null;

    public override string CarouselSlideSlidingRight( bool right ) => right ? "carousel-item-end" : null;

    public override string CarouselSlideSlidingPrev( bool previous ) => previous ? "carousel-item-prev" : null;

    public override string CarouselSlideSlidingNext( bool next ) => next ? "carousel-item-next" : null;

    public override string CarouselIndicators() => "carousel-indicators";

    public override string CarouselIndicator() => null;

    public override string CarouselIndicatorActive( bool active ) => active ? Active() : null;

    public override string CarouselFade( bool fade ) => fade ? "carousel-fade" : null;

    public override string CarouselCaption() => "carousel-caption";

    #endregion

    #region Jumbotron

    public override string Jumbotron() => "jumbotron";

    public override string JumbotronBackground( Background background ) => background.IsNotNullOrDefault() ? $"jumbotron-{ToBackground( background )}" : null;

    public override string JumbotronTitle( JumbotronTitleSize jumbotronTitleSize ) => $"display-{ToJumbotronTitleSize( jumbotronTitleSize )}";

    public override string JumbotronSubtitle() => "lead";

    #endregion

    #region Card

    public override string CardDeck() => "card-deck";

    public override string CardGroup() => "card-group";

    public override string Card() => "card";

    public override string CardWhiteText( bool whiteText ) => whiteText ? "text-white" : null;

    public override string CardActions() => "card-actions";

    public override string CardBody() => "card-body";

    public override string CardFooter() => "card-footer";

    public override string CardHeader() => "card-header";

    public override string CardImage() => "card-img-top";

    public override string CardTitle( bool insideHeader ) => "card-title";

    public override string CardTitleSize( bool insideHeader, HeadingSize? size ) => null;

    public override string CardSubtitle( bool insideHeader ) => "card-subtitle";

    public override string CardSubtitleSize( bool insideHeader, HeadingSize? size ) => null;

    public override string CardText() => "card-text";

    public override string CardLink() => "card-link";

    public override string CardLinkUnstyled( bool unstyled ) => unstyled ? "link-unstyled" : null;

    public override string CardLinkActive( bool active ) => LinkActive( active );

    #endregion

    #region ListGroup

    public override string ListGroup() => "list-group";

    public override string ListGroupFlush( bool flush ) => flush ? "list-group-flush" : null;

    public override string ListGroupScrollable( bool scrollable ) => scrollable ? "list-group-scrollable" : null;

    public override string ListGroupItem() => "list-group-item";

    public override string ListGroupItemSelectable( bool selectable ) => selectable ? "list-group-item-action" : null;

    public override string ListGroupItemActive( bool active ) => active ? Active() : null;

    public override string ListGroupItemDisabled( bool disabled ) => disabled ? Disabled() : null;

    public override string ListGroupItemColor( Color color, bool selectable, bool active ) => color?.IsCssValue == true ? "list-group-item-custom" : $"{ListGroupItem()}-{ToColor( color )}";

    #endregion

    #region Container

    public override string Container( Breakpoint breakpoint )
        => breakpoint != Breakpoint.None && breakpoint != Breakpoint.Mobile ? $"container-{ToBreakpoint( breakpoint )}" : "container";

    public override string ContainerFluid() => "container-fluid";

    #endregion

    #region Bar

    public override string Bar( BarMode mode ) => "navbar";

    public override string BarInitial( BarMode mode, bool initial ) => mode != Blazorise.BarMode.Horizontal && initial ? "navbar-initial" : null;

    public override string BarAlignment( BarMode mode, Alignment alignment ) => alignment != Alignment.Default ? $"justify-content-{ToAlignment( alignment )}" : null;

    public override string BarThemeContrast( BarMode mode, ThemeContrast themeContrast ) => themeContrast != ThemeContrast.None
        ? $"navbar-{ToThemeContrast( themeContrast )}"
        : null;

    public override string BarBreakpoint( BarMode mode, Breakpoint breakpoint ) => breakpoint != Breakpoint.None && breakpoint != Breakpoint.Mobile ? $"navbar-expand-{ToBreakpoint( breakpoint )}" : null;

    public override string BarMode( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "flex-column align-items-stretch flex-shrink-0";

    public override string BarItem( BarMode mode, bool hasDropdown ) => mode == Blazorise.BarMode.Horizontal
        ? hasDropdown
            ? "nav-item dropdown"
            : "nav-item"
        : "nav-item";

    public override string BarItemActive( BarMode mode, bool active ) => active ? Active() : null;

    public override string BarItemDisabled( BarMode mode, bool disabled ) => disabled ? Disabled() : null;

    public override string BarItemHasDropdown( BarMode mode, bool hasDropdown ) => null;

    public override string BarLink( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? "nav-link" : "nav-link d-flex align-items-center gap-2";

    public override string BarLinkDisabled( BarMode mode, bool disabled ) => disabled ? Disabled() : null;

    public override string BarIcon( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "pe-none";

    public override string BarBrand( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? "navbar-brand" : "navbar-brand d-flex align-items-center w-100 m-0";

    public override string BarBrandToggler( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "navbar-toggler ms-auto";

    public override string BarToggler( BarMode mode, BarTogglerMode togglerMode ) => mode == Blazorise.BarMode.Horizontal ? "navbar-toggler" :
        togglerMode == BarTogglerMode.Popout ? "navbar-toggler position-fixed" : "navbar-toggler";

    public override string BarTogglerCollapsed( BarMode mode, BarTogglerMode togglerMode, bool isShow ) => isShow || mode != Blazorise.BarMode.Horizontal ? null : "collapsed";

    public override string BarMenu( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? "collapse navbar-collapse" : "navbar-collapse d-flex flex-column align-items-stretch w-100 overflow-y-auto";

    public override string BarMenuShow( BarMode mode, bool show ) => show ? Show() : null;

    public override string BarStart( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? "navbar-nav me-auto" : "navbar-nav nav nav-pills flex-column w-100 mb-auto";

    public override string BarEnd( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? "navbar-nav ms-auto" : "navbar-nav nav nav-pills flex-column w-100 mt-auto";

    public override string BarDropdown( BarMode mode, bool isBarDropDownSubmenu ) => mode == Blazorise.BarMode.Horizontal && isBarDropDownSubmenu ? "dropend" : "dropdown";

    public override string BarDropdownShow( BarMode mode, bool show ) => show ? Show() : null;

    public override string BarDropdownToggle( BarMode mode, bool isBarDropDownSubmenu ) => mode == Blazorise.BarMode.Horizontal
        ? isBarDropDownSubmenu
            ? "dropdown-item dropdown-toggle"
            : "nav-link dropdown-toggle"
        : isBarDropDownSubmenu
            ? "dropdown-item dropdown-toggle d-flex align-items-center gap-2"
            : "nav-link dropdown-toggle d-flex align-items-center gap-2";

    public override string BarDropdownToggleDisabled( BarMode mode, bool isBarDropDownSubmenu, bool disabled )
        => disabled ? "disabled" : null;

    public override string BarDropdownToggleIcon( bool isToggleIconVisible ) => isToggleIconVisible ? null : "dropdown-toggle-no-caret";

    public override string BarDropdownToggleContent( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "d-flex align-items-center justify-content-between w-100 gap-2";

    public override string BarDropdownToggleContentText( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "d-flex align-items-center gap-2 flex-grow-1 text-truncate";

    public override string BarDropdownToggleContentIcon( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "ms-auto";

    public override string BarDropdownToggleIconContainer( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "position-relative d-inline-flex align-items-center justify-content-center";

    public override string BarDropdownToggleIconLayer( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "position-absolute top-0 start-0 w-100 h-100 d-inline-flex align-items-center justify-content-center pe-none";

    public override string BarDropdownToggleIconLayerVisible( BarMode mode, bool visible ) => visible && mode != Blazorise.BarMode.Horizontal ? "opacity-100" : null;

    public override string BarDropdownToggleIconLayerHiddenExpand( BarMode mode, bool hiddenExpand ) => hiddenExpand && mode != Blazorise.BarMode.Horizontal ? "opacity-0" : null;

    public override string BarDropdownToggleIconLayerHiddenCollapse( BarMode mode, bool hiddenCollapse ) => hiddenCollapse && mode != Blazorise.BarMode.Horizontal ? "opacity-0" : null;

    public override string BarDropdownItem( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? "dropdown-item" : "dropdown-item d-flex align-items-center gap-2";

    public override string BarDropdownItemDisabled( BarMode mode, bool disabled ) => disabled ? Disabled() : null;

    public override string BarTogglerIcon( BarMode mode ) => "navbar-toggler-icon";

    public override string BarDropdownDivider( BarMode mode ) => "dropdown-divider";

    public override string BarDropdownMenu( BarMode mode ) => "dropdown-menu";

    public override string BarDropdownMenuVisible( BarMode mode, bool visible ) => visible ? Show() : null;

    public override string BarDropdownMenuRight( BarMode mode, bool rightAligned ) => rightAligned ? "dropdown-menu-end" : null;

    public override string BarDropdownMenuContainer( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? null : "dropdown-menu-container";

    public override string BarDropdownMenuPositionStrategy( BarMode mode, DropdownPositionStrategy positionStrategy )
        => ToDropdownPositionStrategy( mode == Blazorise.BarMode.Horizontal ? DropdownPositionStrategy.Absolute : positionStrategy );

    public override string BarCollapsed( BarMode mode, bool visible ) => null;

    public override string BarLabel( BarMode mode ) => mode == Blazorise.BarMode.Horizontal ? "navbar-text" : "navbar-text px-3 mt-3 mb-1 small text-body-secondary text-uppercase fw-semibold";

    #endregion

    #region Accordion

    public override string Accordion() => "accordion";

    public override string AccordionToggle() => "accordion-button";

    public override string AccordionToggleCollapsed( bool collapsed ) => collapsed ? null : "collapsed";

    public override string AccordionItem() => "accordion-item";

    public override string AccordionItemActive( bool active ) => null;

    public override string AccordionHeader() => "accordion-header";

    public override string AccordionBody() => "accordion-collapse collapse";

    public override string AccordionBodyActive( bool active ) => active ? Show() : null;

    public override string AccordionBodyContent( bool firstInAccordion, bool lastInAccordion ) => "accordion-body";

    #endregion

    #region Collapse

    public override string Collapse() => "card";

    public override string CollapseActive( bool active ) => null;

    public override string CollapseHeader() => "card-header";

    public override string CollapseBody() => "collapse";

    public override string CollapseBodyActive( bool active ) => active ? Show() : null;

    public override string CollapseBodyContent() => "card-body";

    #endregion

    #region Row

    public override string Row() => "row";

    public override string RowColumns( RowColumnsSize rowColumnsSize, RowColumnsDefinition rowColumnsDefinition )
    {
        if ( rowColumnsDefinition.Breakpoint != Breakpoint.None && rowColumnsDefinition.Breakpoint != Breakpoint.Mobile )
            return $"row-cols-{ToBreakpoint( rowColumnsDefinition.Breakpoint )}-{ToRowColumnsSize( rowColumnsSize )}";

        return $"row-cols-{ToRowColumnsSize( rowColumnsSize )}";
    }

    #endregion

    #region Column

    public override string Column( bool grid, bool hasSizes ) => hasSizes ? null : grid ? "g-col" : "col";

    public override string Column( bool grid, ColumnWidth columnWidth, Breakpoint breakpoint, bool offset )
    {
        var baseClass = offset
            ? grid ? "g-start" : "offset"
            : grid ? "g-col" : "col";

        if ( breakpoint != Blazorise.Breakpoint.None && breakpoint != Blazorise.Breakpoint.Mobile )
        {
            return $"{baseClass}-{ToBreakpoint( breakpoint )}-{ToColumnWidth( columnWidth )}";
        }

        return $"{baseClass}-{ToColumnWidth( columnWidth )}";
    }

    public override string Column( bool grid, IEnumerable<ColumnDefinition> columnDefinitions )
       => string.Join( ' ', columnDefinitions.Select( x => Column( grid, x.ColumnWidth, x.Breakpoint, x.Offset ) ) );

    #endregion

    #region Grid

    public override string Grid() => "grid";

    public override string GridRows( GridRowsSize gridRows, GridRowsDefinition gridRowsDefinition )
    {
        if ( gridRowsDefinition.Breakpoint != Breakpoint.None && gridRowsDefinition.Breakpoint != Breakpoint.Mobile )
            return $"g-rows-{ToBreakpoint( gridRowsDefinition.Breakpoint )}-{ToGridRowsSize( gridRows )}";

        return $"g-rows-{ToGridRowsSize( gridRows )}";
    }

    public override string GridColumns( GridColumnsSize gridColumns, GridColumnsDefinition gridColumnsDefinition )
    {
        if ( gridColumnsDefinition.Breakpoint != Breakpoint.None && gridColumnsDefinition.Breakpoint != Breakpoint.Mobile )
            return $"g-cols-{ToBreakpoint( gridColumnsDefinition.Breakpoint )}-{ToGridColumnsSize( gridColumns )}";

        return $"g-cols-{ToGridColumnsSize( gridColumns )}";
    }

    #endregion

    #region Display

    public override string Display( DisplayType displayType, DisplayDefinition displayDefinition )
    {
        var baseClass = displayDefinition.Breakpoint != Breakpoint.None && displayDefinition.Breakpoint != Blazorise.Breakpoint.Mobile
            ? $"d-{ToBreakpoint( displayDefinition.Breakpoint )}-{ToDisplayType( displayType )}"
            : $"d-{ToDisplayType( displayType )}";

        if ( displayDefinition.Direction != DisplayDirection.Default )
            return $"{baseClass} flex-{ToDisplayDirection( displayDefinition.Direction )}";

        return baseClass;
    }

    #endregion

    #region Alert

    public override string Alert() => "alert";

    public override string AlertColor( Color color ) => color?.IsCssValue == true
        ? "alert-custom"
        : color.IsNotNullOrDefault() ? $"{Alert()}-{ToColor( color )}" : null;

    public override string AlertDismisable( bool dismissable ) => dismissable ? "alert-dismissible" : null;

    public override string AlertFade( bool dismissable ) => dismissable ? Fade() : null;

    public override string AlertShow( bool dismissable, bool visible ) => dismissable && visible ? Show() : null;

    public override string AlertHasMessage( bool hasMessage ) => null;

    public override string AlertHasDescription( bool hasDescription ) => null;

    public override string AlertMessage() => null;

    public override string AlertDescription() => null;

    #endregion

    #region Modal

    public override string Modal() => "modal";

    public override string ModalFade( bool showing, bool hiding ) => showing
        ? "showing"
        : hiding
            ? "hiding"
            : null;

    public override string ModalVisible( bool visible ) => visible ? Show() : null;

    public override string ModalSize( ModalSize modalSize ) => null;

    public override string ModalCentered( bool centered ) => null;

    public override string ModalBackdrop() => "modal-backdrop";

    public override string ModalBackdropFade() => Fade();

    public override string ModalBackdropVisible( bool visible ) => visible ? Show() : null;

    public override string ModalContent( bool dialog ) => "modal-content";

    public override string ModalContentSize( ModalSize modalSize ) => null;

    public override string ModalContentCentered( bool centered ) => null;

    public override string ModalContentScrollable( bool scrollable ) => null;

    public override string ModalBody() => "modal-body";

    public override string ModalHeader() => "modal-header";

    public override string ModalFooter() => "modal-footer";

    public override string ModalTitle() => "modal-title";

    #endregion

    #region Offcanvas

    public override string Offcanvas() => "offcanvas";

    public override string OffcanvasSize( OffcanvasSize offcanvasSize ) => offcanvasSize == Blazorise.OffcanvasSize.Default
        ? null
        : $"offcanvas-size-{ToOffcanvasSize( offcanvasSize )}";

    public override string OffcanvasPlacement( Placement placement, bool visible )
    {
        return placement switch
        {
            Placement.Start => "offcanvas-start",
            Placement.End => "offcanvas-end",
            Placement.Top => "offcanvas-top",
            Placement.Bottom => "offcanvas-bottom",
            _ => "",
        };
    }

    public override string OffcanvasFade( bool showing, bool hiding ) => showing
        ? "showing"
        : hiding
            ? "hiding"
            : null;

    public override string OffcanvasVisible( bool visible ) => visible ? Show() : null;

    public override string OffcanvasHeader() => "offcanvas-header";

    public override string OffcanvasFooter() => "offcanvas-footer";

    public override string OffcanvasBody() => "offcanvas-body";

    public override string OffcanvasBackdrop() => "offcanvas-backdrop";

    public override string OffcanvasBackdropFade( bool showing, bool hiding ) => Fade();

    public override string OffcanvasBackdropVisible( bool visible ) => visible ? Show() : null;

    #endregion

    #region Toast

    public override string Toast() => "toast";

    public override string ToastAnimated( bool animated ) => animated ? "fade" : null;

    public override string ToastFade( bool visible, bool showing, bool hiding )
    {
        if ( showing || hiding )
            return "show showing";

        if ( visible )
            return "show";

        return "hide";
    }

    public override string ToastVisible( bool visible ) => null;

    public override string ToastHeader() => "toast-header";

    public override string ToastBody() => "toast-body";

    public override string Toaster() => "toast-container";

    public override string ToasterPlacement( ToasterPlacement placement ) => placement switch
    {
        Blazorise.ToasterPlacement.Top => "p-3 top-0 start-50 translate-middle-x",
        Blazorise.ToasterPlacement.TopStart => "p-3 top-0 start-0",
        Blazorise.ToasterPlacement.TopEnd => "p-3 top-0 end-0",
        Blazorise.ToasterPlacement.Bottom => "p-3 bottom-0 start-50 translate-middle-x",
        Blazorise.ToasterPlacement.BottomStart => "p-3 bottom-0 start-0",
        Blazorise.ToasterPlacement.BottomEnd => "p-3 bottom-0 end-0",
        _ => null,
    };

    public override string ToasterPlacementStrategy( ToasterPlacementStrategy placementStrategy ) => placementStrategy switch
    {
        Blazorise.ToasterPlacementStrategy.Fixed => "position-fixed",
        Blazorise.ToasterPlacementStrategy.Absolute => "position-absolute",
        _ => null,
    };

    #endregion

    #region Pagination

    public override string Pagination() => "pagination";

    public override string PaginationSize( Size size ) => size != Size.Default ? $"{Pagination()}-{ToSize( size )}" : null;

    public override string PaginationAlignment( Alignment alignment ) => alignment != Alignment.Default ? $"justify-content-{ToAlignment( alignment )}" : null;

    public override string PaginationBackgroundColor( Background background ) => background.IsNotNullOrDefault() ? $"bg-{ToBackground( background )}" : null;

    public override string PaginationItem() => "page-item";

    public override string PaginationItemActive( bool active ) => active ? Active() : null;

    public override string PaginationItemDisabled( bool disabled ) => disabled ? Disabled() : null;

    public override string PaginationLink() => "page-link";

    public override string PaginationLinkSize( Size size ) => null;

    public override string PaginationLinkActive( bool active ) => null;

    public override string PaginationLinkDisabled( bool disabled ) => null;

    #endregion

    #region Progress

    public override string Progress() => "progress";

    public override string ProgressSize( Size size ) => size != Size.Default ? $"progress-{ToSize( size )}" : null;

    public override string ProgressColor( Color color ) => null;

    public override string ProgressStriped( bool stripped ) => null;

    public override string ProgressAnimated( bool animated ) => null;

    public override string ProgressIndeterminate( bool indeterminate ) => indeterminate ? "progress-indeterminate" : null;

    public override string ProgressWidth( int width ) => null;

    public override string ProgressBar() => "progress-bar";

    public override string ProgressBarSize( Size size ) => null;

    public override string ProgressBarColor( Color color ) => color?.IsCssValue == true
        ? "progress-bar-custom"
        : color.IsNotNullOrDefault() ? $"bg-{ToColor( color )}" : null;

    public override string ProgressBarStriped( bool striped ) => striped ? "progress-bar-striped" : null;

    public override string ProgressBarAnimated( bool animated ) => animated ? "progress-bar-animated" : null;

    public override string ProgressBarIndeterminate( bool indeterminate ) => indeterminate ? "progress-bar-indeterminate" : null;

    public override string ProgressBarWidth( int width ) => null;

    #endregion

    #region PageProgress

    public override string PageProgress() => "b-page-progress";

    public override string PageProgressActive( bool visible ) => visible ? "b-page-progress-active" : null;

    public override string PageProgressIndicator() => "b-page-progress-indicator";

    public override string PageProgressIndicatorColor( Color color ) => color?.IsCssValue == true ? "page-progress-indicator-custom" : color.IsNotNullOrDefault() ? $"b-page-progress-indicator-{ToColor( color )}" : null;

    public override string PageProgressIndicatorIndeterminate( bool indeterminate ) => indeterminate ? "b-page-progress-indicator-indeterminate" : null;

    #endregion

    #region Chart

    public override string Chart() => null;

    #endregion

    #region Colors

    public override string BackgroundColor( Background background ) => $"bg-{ToBackground( background )}";

    #endregion

    #region Table

    public override string Table() => "table";

    public override string TableFullWidth( bool fullWidth ) => null;

    public override string TableStriped( bool striped ) => striped ? "table-striped" : null;

    public override string TableHoverable( bool hoverable ) => hoverable ? "table-hover" : null;

    public override string TableBordered( bool bordered ) => bordered ? "table-bordered" : null;

    public override string TableNarrow( bool narrow ) => narrow ? "table-sm" : null;

    public override string TableBorderless( bool borderless ) => borderless ? "table-borderless" : null;

    public override string TableHeader() => null;

    public override string TableHeaderThemeContrast( ThemeContrast themeContrast ) => themeContrast != ThemeContrast.None ? $"table-thead-theme table-{ToThemeContrast( themeContrast )}" : null;

    public override string TableHeaderCell() => null;

    public override string TableHeaderCellCursor( Cursor cursor ) => cursor != Cursor.Default ? $"cursor-{ToCursor( cursor )}" : null;

    public override string TableHeaderCellFixed( TableColumnFixedPosition fixedPosition )
    {
        return fixedPosition switch
        {
            TableColumnFixedPosition.Start => "table-header-cell-fixed-start",
            TableColumnFixedPosition.End => "table-header-cell-fixed-end",
            _ => null,
        };
    }

    public override string TableFooter() => null;

    public override string TableBody() => null;

    public override string TableRow( bool striped, bool hoverable ) => null;

    public override string TableRowColor( Color color ) => color?.IsCssValue == true ? "table-custom" : color.IsNotNullOrDefault() ? $"table-{ToColor( color )}" : null;

    public override string TableRowHoverCursor( Cursor cursor ) => cursor != Cursor.Default ? "table-row-selectable" : null;

    public override string TableRowIsSelected( bool selected ) => selected ? "selected" : null;

    public override string TableRowHeader() => null;

    public override string TableRowHeaderFixed( TableColumnFixedPosition fixedPosition )
    {
        return fixedPosition switch
        {
            TableColumnFixedPosition.Start => "table-row-header-fixed-start",
            TableColumnFixedPosition.End => "table-row-header-fixed-end",
            _ => null,
        };
    }

    public override string TableRowCell() => null;

    public override string TableRowCellColor( Color color ) => color?.IsCssValue == true ? "table-custom" : color.IsNotNullOrDefault() ? $"table-{ToColor( color )}" : null;

    public override string TableRowCellFixed( TableColumnFixedPosition fixedPosition )
    {
        return fixedPosition switch
        {
            TableColumnFixedPosition.Start => "table-row-cell-fixed-start",
            TableColumnFixedPosition.End => "table-row-cell-fixed-end",
            _ => null,
        };
    }

    public override string TableRowGroup( bool expanded ) => "table-group";

    public override string TableRowGroupCell() => "table-group-cell";

    public override string TableRowGroupIndentCell() => "table-group-indentcell";

    public override string TableResponsive( bool responsive ) => responsive ? "table-responsive" : null;

    public override string TableFixedHeader( bool fixedHeader ) => fixedHeader ? "table-fixed-header" : null;

    public override string TableFixedColumns( bool fixedColumns ) => fixedColumns ? "table-fixed-columns" : null;

    public override string TableResponsiveMode( TableResponsiveMode responsiveMode ) => responsiveMode == Blazorise.TableResponsiveMode.Mobile ? "table-mobile" : null;

    public override string TableCaption() => "table-caption";

    public override string TableCaptionSide( TableCaptionSide side ) => side != Blazorise.TableCaptionSide.Default ? $"table-caption-{ToTableCaptionSide( side )}" : null;

    #endregion

    #region Badge

    public override string Badge() => "badge";

    public override string BadgeColor( Color color, bool subtle )
        => color?.IsCssValue == true
            ? subtle ? "badge-custom-subtle" : "badge-custom"
            : color.IsNotNullOrDefault() ? $"text-bg-{ToColor( color )}{( subtle ? "-subtle" : string.Empty )}" : null;

    public override string BadgePill( bool pill ) => pill ? "rounded-pill" : null;

    public override string BadgeClose() => "badge-close";

    public override string BadgeCloseColor( Color color, bool subtle )
        => color?.IsCssValue == true ? null : color.IsNotNullOrDefault() ? $"text-bg-{ToColor( color )}{( subtle ? "-subtle" : string.Empty )}" : null;

    #endregion

    #region Media

    public override string Media() => "media";

    public override string MediaLeft() => "media-left";

    public override string MediaRight() => "media-right";

    public override string MediaBody() => "media-body";

    #endregion

    #region Text

    public override string TextColor( TextColor textColor ) => $"text-{ToTextColor( textColor )}";

    public override string TextAlignment( TextAlignment textAlignment ) => $"text-{ToTextAlignment( textAlignment )}";

    public override string TextTransform( TextTransform textTransform ) => $"text-{ToTextTransform( textTransform )}";

    public override string TextDecoration( TextDecoration textDecoration ) => $"text-decoration-{ToTextDecoration( textDecoration )}";

    public override string TextWeight( TextWeight textWeight ) => $"fw-{ToTextWeight( textWeight )}";

    public override string TextOverflow( TextOverflow textOverflow ) => $"text-{ToTextOverflow( textOverflow )}";

    public override string TextSize( TextSizeType textSizeType, TextSizeDefinition textSizeDefinition )
    {
        if ( textSizeType == TextSizeType.Default )
            return null;

        if ( textSizeDefinition.Breakpoint != Breakpoint.None && textSizeDefinition.Breakpoint != Breakpoint.Mobile )
            return $"fs-{ToBreakpoint( textSizeDefinition.Breakpoint )}-{ToTextSizeType( textSizeType )}";

        return $"fs-{ToTextSizeType( textSizeType )}";
    }

    public override string TextItalic( bool italic ) => italic ? "fst-italic" : null;

    #endregion

    #region Kbd

    public override string Kbd() => null;

    #endregion

    #region Code

    public override string Code() => null;

    #endregion

    #region Heading

    public override string HeadingSize( HeadingSize headingSize ) => $"h{ToHeadingSize( headingSize )}";

    #endregion

    #region DisplayHeading

    public override string DisplayHeadingSize( DisplayHeadingSize displayHeadingSize ) => $"display-{ToDisplayHeadingSize( displayHeadingSize )}";

    #endregion

    #region Lead

    public override string Lead() => "lead";

    #endregion

    #region Paragraph

    public override string Paragraph() => null;

    public override string ParagraphColor( TextColor textColor ) => $"text-{ToTextColor( textColor )}";

    #endregion

    #region Blockquote

    public override string Blockquote() => "blockquote";

    public override string BlockquoteFooter() => "blockquote-footer";

    #endregion

    #region Figure

    public override string Figure() => "figure";

    public override string FigureSize( FigureSize figureSize ) => figureSize != Blazorise.FigureSize.Default ? $"figure-is-{ToFigureSize( figureSize )}" : null;

    public override string FigureImage() => "figure-img img-fluid";

    public override string FigureImageRounded( bool rounded ) => rounded ? "rounded" : null;

    public override string FigureCaption() => "figure-caption";

    #endregion

    #region Image

    public override string Image() => null;

    public override string ImageFluid( bool fluid ) => fluid ? "img-fluid" : null;

    #endregion

    #region Breadcrumb

    public override string Breadcrumb() => "breadcrumb";

    public override string BreadcrumbItem() => "breadcrumb-item";

    public override string BreadcrumbItemActive( bool active ) => active ? Active() : null;

    public override string BreadcrumbLink() => null;

    #endregion

    #region Tooltip

    public override string Tooltip() => "tooltip-host";

    public override string TooltipContent() => "tooltip";

    public override string TooltipSurface() => "tooltip-inner";

    public override string TooltipArrow() => "tooltip-arrow";

    public override string TooltipPlacement( TooltipPlacement tooltipPlacement ) => $"tooltip-host-{ToTooltipPlacement( tooltipPlacement )}";

    public override string TooltipMultiline( bool multiline ) => multiline ? "tooltip-host-multiline" : null;

    public override string TooltipAlwaysActive( bool alwaysActive ) => alwaysActive ? "tooltip-host-active" : null;

    public override string TooltipFade( bool fade ) => fade ? "tooltip-host-fade" : null;

    public override string TooltipInline( bool inline ) => inline ? "tooltip-host-inline" : null;

    #endregion

    #region Skeleton

    public override string Skeleton() => null;

    public override string SkeletonAnimation( SkeletonAnimation animation ) => animation != Blazorise.SkeletonAnimation.Default ? $"placeholder-{ToSkeletonAnimation( animation )}" : null;

    public override string SkeletonItem() => "placeholder";

    #endregion

    #region Divider

    public override string Divider() => "divider";

    public override string DividerType( DividerType dividerType ) => $"{Divider()}-{ToDividerType( dividerType )}";

    #endregion

    #region Link

    public override string Link() => null;

    public override string LinkActive( bool active ) => active ? Active() : null;

    public override string LinkUnstyled( bool unstyled ) => unstyled ? "link-unstyled" : null;

    public override string LinkStretched( bool stretched ) => stretched ? "stretched-link" : null;

    public override string LinkDisabled( bool disabled ) => disabled ? "link-disabled" : null;

    #endregion

    #region States

    public override string Show() => "show";

    public override string Fade() => "fade";

    public override string Active() => "active";

    public override string Disabled() => "disabled";

    public override string Collapsed() => "collapsed";

    #endregion

    #region DockLayout

    public override string DockLayout() => "dock-layout";

    public override string DockSplit() => "dock-split";

    public override string DockSplitOrientation( Orientation orientation )
        => orientation == Blazorise.Orientation.Vertical ? "dock-split-vertical" : "dock-split-horizontal";

    public override string DockPane( DockPanePosition position, bool resizable, bool collapsed ) => "dock-pane";

    public override string DockPanePosition( DockPanePosition position )
        => position switch
        {
            Blazorise.DockPanePosition.Center => "dock-pane-center",
            Blazorise.DockPanePosition.Right => "dock-pane-end",
            Blazorise.DockPanePosition.Top => "dock-pane-top",
            Blazorise.DockPanePosition.Bottom => "dock-pane-bottom",
            _ => "dock-pane-start",
        };

    public override string DockPaneResizable( bool resizable ) => resizable ? "dock-pane-resizable" : null;

    public override string DockPaneCollapsed( bool collapsed ) => collapsed ? "dock-pane-collapsed" : null;

    public override string DockPaneAutoHide( bool autoHide ) => autoHide ? "dock-pane-autohide" : null;

    public override string DockPaneBordered() => "dock-pane-bordered";

    public override string DockPaneAutoHideRail( DockPanePosition position )
        => position switch
        {
            Blazorise.DockPanePosition.Right => "dock-auto-hide-rail dock-auto-hide-rail-end",
            Blazorise.DockPanePosition.Top => "dock-auto-hide-rail dock-auto-hide-rail-top",
            Blazorise.DockPanePosition.Bottom => "dock-auto-hide-rail dock-auto-hide-rail-bottom",
            _ => "dock-auto-hide-rail dock-auto-hide-rail-start",
        };

    public override string DockPaneAutoHideTab( DockPanePosition position )
        => position switch
        {
            Blazorise.DockPanePosition.Right => "dock-pane-autohide-tab dock-pane-autohide-tab-end",
            Blazorise.DockPanePosition.Top => "dock-pane-autohide-tab dock-pane-autohide-tab-top",
            Blazorise.DockPanePosition.Bottom => "dock-pane-autohide-tab dock-pane-autohide-tab-bottom",
            _ => "dock-pane-autohide-tab dock-pane-autohide-tab-start",
        };

    public override string DockPaneAutoHideFlyout( DockPanePosition position )
        => position switch
        {
            Blazorise.DockPanePosition.Right => "dock-auto-hide-flyout dock-auto-hide-flyout-end",
            Blazorise.DockPanePosition.Top => "dock-auto-hide-flyout dock-auto-hide-flyout-top",
            Blazorise.DockPanePosition.Bottom => "dock-auto-hide-flyout dock-auto-hide-flyout-bottom",
            _ => "dock-auto-hide-flyout dock-auto-hide-flyout-start",
        };

    public override string DockPaneHeader() => "dock-pane-header";

    public override string DockPaneHeaderContent() => "dock-pane-header-content";

    public override string DockPaneHeaderActions() => "dock-pane-header-actions";

    public override string DockPaneHeaderAction() => "dock-pane-header-action";

    public override string DockPaneBody() => "dock-pane-body";

    public override string DockPaneFooter() => "dock-pane-footer";

    public override string DockContent() => "dock-content";

    public override string DockPaneTabs() => "dock-pane-tabs";

    public override string DockPaneTabsPosition( DockPanePosition position )
        => null;

    public override string DockPaneTabPosition( DockPaneTabPosition position )
        => position == Blazorise.DockPaneTabPosition.Top ? "dock-pane-tabs-top" : null;

    public override string DockPaneTabsHost() => "dock-tabs-host";

    public override string DockPaneTab( bool active ) => active ? "dock-pane-tab active" : "dock-pane-tab";

    public override string DockPaneTabLabel() => "dock-pane-tab-label";

    public override string DockPaneTabClose() => "dock-pane-tab-close";

    public override string DockLayoutCompass() => "dock-compass";

    public override string DockLayoutCompassZone( DockZone zone, bool active )
    {
        string baseClass = zone switch
        {
            DockZone.Center => "dock-compass-zone dock-compass-zone-center",
            DockZone.Right => "dock-compass-zone dock-compass-zone-end",
            DockZone.Top => "dock-compass-zone dock-compass-zone-top",
            DockZone.Bottom => "dock-compass-zone dock-compass-zone-bottom",
            _ => "dock-compass-zone dock-compass-zone-start",
        };

        return active ? $"{baseClass} active" : baseClass;
    }

    public override string DockLayoutCompassZonePlacement( DockCompassZone zone )
        => zone switch
        {
            DockCompassZone.TopOuter => "dock-compass-zone-top-outer",
            DockCompassZone.TopInner => "dock-compass-zone-top-inner",
            DockCompassZone.LeftOuter => "dock-compass-zone-start-outer",
            DockCompassZone.LeftInner => "dock-compass-zone-start-inner",
            DockCompassZone.RightInner => "dock-compass-zone-end-inner",
            DockCompassZone.RightOuter => "dock-compass-zone-end-outer",
            DockCompassZone.BottomInner => "dock-compass-zone-bottom-inner",
            DockCompassZone.BottomOuter => "dock-compass-zone-bottom-outer",
            _ => "dock-compass-zone-center",
        };

    public override string DockLayoutCompassZoneIcon() => "dock-compass-zone-icon";

    public override string DockLayoutDragPreview() => "dock-drag-preview";

    public override string DockLayoutDropPreview() => "dock-drop-preview";

    public override string DockLayoutShellGuide( DockZone zone, bool active )
    {
        string baseClass = zone switch
        {
            DockZone.Right => "dock-shell-guide dock-shell-guide-end",
            DockZone.Top => "dock-shell-guide dock-shell-guide-top",
            DockZone.Bottom => "dock-shell-guide dock-shell-guide-bottom",
            _ => "dock-shell-guide dock-shell-guide-start",
        };

        return active ? $"{baseClass} active" : baseClass;
    }

    #endregion

    #region Spacing

    public override string Spacing( Spacing spacing, SpacingSize spacingSize, Side side, Breakpoint breakpoint )
    {
        if ( breakpoint != Blazorise.Breakpoint.None && breakpoint != Breakpoint.Mobile )
            return $"{ToSpacing( spacing )}{ToSide( side )}-{ToBreakpoint( breakpoint )}-{ToSpacingSize( spacingSize )}";

        return $"{ToSpacing( spacing )}{ToSide( side )}-{ToSpacingSize( spacingSize )}";
    }

    public override string Spacing( Spacing spacing, SpacingSize spacingSize, IEnumerable<(Side side, Breakpoint breakpoint)> rules ) => string.Join( " ", rules.Select( x => Spacing( spacing, spacingSize, x.side, x.breakpoint ) ) );

    #endregion

    #region Gap

    public override string Gap( GapSize gapSize, GapSide gapSide )
    {
        return gapSide switch
        {
            GapSide.X => $"column-gap-{ToGapSize( gapSize )}",
            GapSide.Y => $"row-gap-{ToGapSize( gapSize )}",
            _ => $"gap-{ToGapSize( gapSize )}",
        };
    }

    public override string Gap( GapSize gapSize, IEnumerable<GapSide> rules )
        => string.Join( " ", rules.Select( x => Gap( gapSize, x ) ) );

    #endregion

    #region Gutter

    public override string Gutter( GutterSize gutterSize, GutterSide gutterSide, Breakpoint breakpoint )
    {
        var sb = new StringBuilder( "g" );

        if ( gutterSide != GutterSide.None && gutterSide != GutterSide.All )
            sb.Append( ToGutterSide( gutterSide ) );

        if ( breakpoint != Breakpoint.None && breakpoint != Breakpoint.Mobile )
            sb.Append( '-' ).Append( ToBreakpoint( breakpoint ) );

        sb.Append( '-' ).Append( ToGutterSize( gutterSize ) );

        return sb.ToString();
    }

    public override string Gutter( GutterSize gutterSize, IEnumerable<(GutterSide, Breakpoint)> rules )
        => string.Join( " ", rules.Select( x => Gutter( gutterSize, x.Item1, x.Item2 ) ) );

    #endregion

    #region Borders

    public override string Border( BorderSize borderSize, BorderDefinition borderDefinition )
    {
        var sb = new StringBuilder( "border" );

        if ( borderDefinition.Side != BorderSide.All )
            sb.Append( '-' ).Append( ToBorderSide( borderDefinition.Side ) );

        if ( borderSize != BorderSize.Default )
            sb.Append( '-' ).Append( ToBorderSize( borderSize ) );

        if ( borderDefinition.Color != BorderColor.None )
        {
            sb.Append( " border-" ).Append( ToBorderColor( borderDefinition.Color ) );

            if ( borderDefinition.Subtle )
                sb.Append( "-subtle" );
        }

        return sb.ToString();
    }

    public override string Border( BorderSize borderSize, IEnumerable<BorderDefinition> rules )
        => string.Join( " ", rules.Select( x => Border( borderSize, x ) ) );

    #endregion

    #region Flex

    public override string Flex( FlexType flexType )
    {
        return flexType != FlexType.Default
            ? $"d-{ToFlexType( flexType )}"
            : null;
    }

    public override string Flex( FlexDefinition flexDefinition )
    {
        var sb = new StringBuilder();

        var breakpoint = flexDefinition.Breakpoint != Breakpoint.None && flexDefinition.Breakpoint != Breakpoint.Mobile
            ? $"{ToBreakpoint( flexDefinition.Breakpoint )}-"
            : null;

        if ( flexDefinition.Direction != FlexDirection.Default )
            sb.Append( "flex-" ).Append( breakpoint ).Append( ToDirection( flexDefinition.Direction ) );

        if ( flexDefinition.JustifyContent != FlexJustifyContent.Default )
            sb.Append( "justify-content-" ).Append( breakpoint ).Append( ToJustifyContent( flexDefinition.JustifyContent ) );

        if ( flexDefinition.AlignItems != FlexAlignItems.Default )
            sb.Append( "align-items-" ).Append( breakpoint ).Append( ToAlignItems( flexDefinition.AlignItems ) );

        if ( flexDefinition.AlignSelf != FlexAlignSelf.Default )
            sb.Append( "align-self-" ).Append( breakpoint ).Append( ToAlignSelf( flexDefinition.AlignSelf ) );

        if ( flexDefinition.AlignContent != FlexAlignContent.Default )
            sb.Append( "align-content-" ).Append( breakpoint ).Append( ToAlignContent( flexDefinition.AlignContent ) );

        if ( flexDefinition.GrowShrink != FlexGrowShrink.Default && flexDefinition.GrowShrinkSize != FlexGrowShrinkSize.Default )
            sb.Append( "flex-" ).Append( breakpoint ).Append( ToGrowShrink( flexDefinition.GrowShrink ) ).Append( "-" ).Append( ToGrowShrinkSize( flexDefinition.GrowShrinkSize ) );

        if ( flexDefinition.Basis && flexDefinition.BasisSize != FlexBasisSize.Default )
            sb.Append( "flex-basis-" ).Append( breakpoint ).Append( ToBasisSize( flexDefinition.BasisSize ) );

        if ( flexDefinition.Wrap != FlexWrap.Default )
            sb.Append( "flex-" ).Append( breakpoint ).Append( ToWrap( flexDefinition.Wrap ) );

        if ( flexDefinition.Order != FlexOrder.Default )
            sb.Append( "order-" ).Append( breakpoint ).Append( ToOrder( flexDefinition.Order ) );

        if ( flexDefinition.Fill )
            sb.Append( "flex-" ).Append( breakpoint ).Append( "fill" );

        return sb.ToString();
    }

    public override string Flex( FlexRule flexRule )
    {
        var sb = new StringBuilder();

        if ( flexRule.FlexType != FlexType.Default )
        {
            if ( flexRule.Breakpoint > Breakpoint.Mobile )
            {
                sb.Append( $"d-{ToBreakpoint( flexRule.Breakpoint )}-{ToFlexType( flexRule.FlexType )}" );
            }
            else
            {
                sb.Append( $"d-{ToFlexType( flexRule.FlexType )}" );
            }

            sb.Append( ' ' );
        }

        sb.Append( string.Join( ' ', flexRule.Definitions.Where( x => x.Condition ?? true ).Select( x => Flex( x ) ) ) );

        return sb.ToString();
    }

    #endregion

    #region Sizing

    public override string Sizing( SizingType sizingType, SizingSize sizingSize, SizingDefinition sizingDefinition )
    {
        var sb = new StringBuilder();

        if ( sizingDefinition.IsMin && sizingDefinition.IsViewport )
            sb.Append( "min-v" );
        else if ( sizingDefinition.IsMax )
            sb.Append( "m" );
        else if ( sizingDefinition.IsViewport )
            sb.Append( "v" );

        sb.Append( sizingType == SizingType.Width
            ? "w"
            : "h" );

        if ( sizingDefinition.Breakpoint != Breakpoint.None && sizingDefinition.Breakpoint != Breakpoint.Mobile )
            sb.Append( $"-{ToBreakpoint( sizingDefinition.Breakpoint )}" );

        sb.Append( $"-{ToSizingSize( sizingSize )}" );

        return sb.ToString();
    }

    public override string Sizing( SizingType sizingType, SizingSize sizingSize, IEnumerable<SizingDefinition> rules )
        => string.Join( " ", rules.Select( x => Sizing( sizingType, sizingSize, x ) ) );

    #endregion

    #region Visibility

    public override string Visibility( Visibility visibility )
    {
        return visibility switch
        {
            Blazorise.Visibility.Visible => "visible",
            Blazorise.Visibility.Invisible => "invisible",
            _ => null,
        };
    }

    #endregion

    #region VerticalAlignment

    public override string VerticalAlignment( VerticalAlignment verticalAlignment )
        => $"align-{ToVerticalAlignment( verticalAlignment )}";

    #endregion

    #region ZIndex

    public override string ZIndex( ZIndex zIndex ) => zIndex?.Name is { } name ? $"z-{name}" : null;

    #endregion

    #region Shadow

    public override string Shadow( Shadow shadow )
    {
        if ( shadow == Blazorise.Shadow.Default )
            return "shadow";

        return $"shadow-{ToShadow( shadow )}";
    }

    #endregion

    #region Overflow

    public override string Overflow( OverflowType overflowType, OverflowType secondOverflowType ) => secondOverflowType != OverflowType.Default
        ? $"overflow-x-{ToOverflowType( overflowType )} overflow-y-{ToOverflowType( secondOverflowType )}"
        : $"overflow-{ToOverflowType( overflowType )}";

    #endregion

    #region Position

    public override string Position( PositionType positionType, PositionEdgeType edgeType, int edgeOffset, PositionTranslateType translateType )
    {
        return $"{ToPositionEdgeType( edgeType )}-{edgeOffset}";
    }

    public override string Position( PositionType positionType, IEnumerable<(PositionEdgeType edgeType, int edgeOffset)> edges, PositionTranslateType translateType )
    {
        var sb = new StringBuilder( $"position-{ToPositionType( positionType )}" );

        if ( edges != null && edges.Count() > 0 )
            sb.Append( ' ' ).Append( string.Join( " ", edges.Select( x => Position( positionType, x.edgeType, x.edgeOffset, translateType ) ) ) );

        if ( translateType != PositionTranslateType.None )
            sb.Append( " translate-" ).Append( ToPositionTranslateType( translateType ) );

        return sb.ToString();
    }

    #endregion

    #region ObjectFit

    public override string ObjectFit( ObjectFitType objectFitType, ObjectFitDefinition objectFitDefinition )
    {
        if ( objectFitType == ObjectFitType.Default )
            return null;

        if ( objectFitDefinition.Breakpoint != Breakpoint.None && objectFitDefinition.Breakpoint != Breakpoint.Mobile )
            return $"object-fit-{ToBreakpoint( objectFitDefinition.Breakpoint )}-{ToObjectFitType( objectFitType )}";

        return $"object-fit-{ToObjectFitType( objectFitType )}";
    }

    #endregion

    #region Elements

    public override string UnorderedList() => "unordered-list";

    public override string UnorderedListUnstyled( bool unstyled ) => unstyled ? "list-unstyled" : null;

    public override string OrderedList() => "ordered-list";

    public override string OrderedListUnstyled( bool unstyled ) => unstyled ? "list-unstyled" : null;

    public override string OrderedListType( OrderedListType orderedListType ) => orderedListType != Blazorise.OrderedListType.Default ? $"ordered-list-{ToOrderedListType( orderedListType )}" : null;

    public override string DescriptionList() => null;

    public override string DescriptionListTerm() => null;

    public override string DescriptionListDefinition() => null;

    #endregion

    #region Enums

    public override string ToFloat( Float @float )
    {
        return @float switch
        {
            Blazorise.Float.Start => "start",
            Blazorise.Float.End => "end",
            _ => null,
        };
    }

    public override string ToBorderRadius( BorderRadius borderRadius )
    {
        return borderRadius switch
        {
            Blazorise.BorderRadius.Rounded => "rounded",
            Blazorise.BorderRadius.RoundedTop => "rounded-top",
            Blazorise.BorderRadius.RoundedEnd => "rounded-end",
            Blazorise.BorderRadius.RoundedBottom => "rounded-bottom",
            Blazorise.BorderRadius.RoundedStart => "rounded-start",
            Blazorise.BorderRadius.RoundedCircle => "rounded-circle",
            Blazorise.BorderRadius.RoundedPill => "rounded-pill",
            Blazorise.BorderRadius.RoundedZero => "rounded-0",
            _ => null,
        };
    }

    public override string ToTextAlignment( TextAlignment textAlignment )
    {
        return textAlignment switch
        {
            Blazorise.TextAlignment.Start => "start",
            Blazorise.TextAlignment.Center => "center",
            Blazorise.TextAlignment.End => "end",
            Blazorise.TextAlignment.Justified => "justify",
            _ => null,
        };
    }

    public override string ToPlacement( Placement placement )
    {
        return placement switch
        {
            Blazorise.Placement.Bottom => "bottom",
            Blazorise.Placement.Start => "start",
            Blazorise.Placement.End => "end",
            _ => "top",
        };
    }

    public override string ToBorderSide( BorderSide borderSide )
    {
        return borderSide switch
        {
            Blazorise.BorderSide.Bottom => "bottom",
            Blazorise.BorderSide.Start => "start",
            Blazorise.BorderSide.End => "end",
            _ => "top",
        };
    }

    public override string ToSide( Side side )
    {
        return side switch
        {
            Blazorise.Side.Top => "t",
            Blazorise.Side.Bottom => "b",
            Blazorise.Side.Start => "s",
            Blazorise.Side.End => "e",
            Blazorise.Side.X => "x",
            Blazorise.Side.Y => "y",
            _ => null,
        };
    }

    public override string ToPositionEdgeType( PositionEdgeType positionEdgeType )
    {
        return positionEdgeType switch
        {
            Blazorise.PositionEdgeType.Top => "top",
            Blazorise.PositionEdgeType.Start => "start",
            Blazorise.PositionEdgeType.Bottom => "bottom",
            Blazorise.PositionEdgeType.End => "end",
            _ => null,
        };
    }

    public override string ToScreenreader( Screenreader screenreader )
    {
        return screenreader switch
        {
            Blazorise.Screenreader.Only => "visually-hidden",
            Blazorise.Screenreader.OnlyFocusable => "visually-hidden-focusable",
            _ => null,
        };
    }

    public override string ToSkeletonAnimation( SkeletonAnimation animation )
    {
        return animation switch
        {
            Blazorise.SkeletonAnimation.Wave => "wave",
            Blazorise.SkeletonAnimation.Pulse => "glow",
            _ => null
        };
    }

    #endregion

    #region Properties

    public override bool UseCustomInputStyles { get; set; } = true;

    public override string Provider => "Bootstrap5";

    #endregion
}