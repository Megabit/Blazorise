#region Using directives
using System.Collections.Generic;
#endregion

namespace Blazorise.Providers;

/// <summary>
/// Used only when user wants to use extensions(Chart, Sidebar, etc) without CSS frameworks!!
/// </summary>
class EmptyClassProvider : IClassProvider
{
    #region TextInput

    public string TextInput( bool plaintext ) => null;

    public string TextInputAppearance( InputAppearanceOptions appearance ) => null;

    public string TextInputSize( Size size ) => null;

    public string TextInputColor( Color color ) => null;

    public string TextInputValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region MemoInput

    public string MemoInput( bool plaintext ) => null;

    public string MemoInputAppearance( InputAppearanceOptions appearance ) => null;

    public string MemoInputSize( Size size ) => null;

    public string MemoInputColor( Color color ) => null;

    public string MemoInputValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region Select

    public string Select() => null;

    public string SelectAppearance( InputAppearanceOptions appearance ) => null;

    public string SelectMultiple( bool multiple ) => null;

    public string SelectSize( Size size ) => null;

    public string SelectValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region NumericInput

    public string NumericInput( bool plaintext ) => null;

    public string NumericInputAppearance( InputAppearanceOptions appearance ) => null;

    public string NumericInputSize( Size size ) => null;

    public string NumericInputColor( Color color ) => null;

    public string NumericInputValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region DateInput

    public string DateInput( bool plaintext ) => null;

    public string DateInputAppearance( InputAppearanceOptions appearance ) => null;

    public string DateInputSize( Size size ) => null;

    public string DateInputColor( Color color ) => null;

    public string DateInputValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region TimeInput

    public string TimeInput( bool plaintext ) => null;

    public string TimeInputAppearance( InputAppearanceOptions appearance ) => null;

    public string TimeInputSize( Size size ) => null;

    public string TimeInputColor( Color color ) => null;

    public string TimeInputValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region ColorInput

    public string ColorInput() => null;

    public string ColorInputAppearance( InputAppearanceOptions appearance ) => null;

    public string ColorInputSize( Size size ) => null;

    #endregion

    #region DatePicker

    public string DatePicker( bool plaintext ) => null;

    public string DatePickerAppearance( InputAppearanceOptions appearance ) => null;

    public string DatePickerSize( Size size ) => null;

    public string DatePickerColor( Color color ) => null;

    public string DatePickerValidation( ValidationStatus validationStatus ) => null;

    public string DatePickerContainer( bool inline, bool open ) => null;

    public string DatePickerCalendar( bool inline, bool staticPicker ) => null;

    public string DatePickerCalendarBackdrop() => null;

    public string DatePickerCalendarHeader() => null;

    public string DatePickerCalendarNavigation() => null;

    public string DatePickerCalendarTitle() => null;

    public string DatePickerCalendarGrid() => null;

    public string DatePickerCalendarWeekdays() => null;

    public string DatePickerCalendarWeekday() => null;

    public string DatePickerCalendarWeek() => null;

    public string DatePickerCalendarWeekNumber() => null;

    public string DatePickerCalendarDay( bool outside, bool today, bool selected, bool rangeStart, bool inRange, bool rangeEnd, bool disabled, bool focused ) => null;

    public string DatePickerCalendarMonths() => null;

    public string DatePickerCalendarMonth( bool selected, bool disabled, bool focused ) => null;

    public string DatePickerCalendarTime() => null;

    public string DatePickerCalendarTimeInput() => null;

    public string DatePickerCalendarTimeControl() => null;

    public string DatePickerCalendarTimeButtons() => null;

    public string DatePickerCalendarTimeButton() => null;

    public string DatePickerCalendarActions() => null;

    public string DatePickerCalendarButton() => null;

    #endregion

    #region TimePicker

    public string TimePickerButtons() => null;

    public string TimePickerButton() => null;

    public string TimePicker( bool plaintext ) => null;

    public string TimePickerAppearance( InputAppearanceOptions appearance ) => null;

    public string TimePickerSize( Size size ) => null;

    public string TimePickerColor( Color color ) => null;

    public string TimePickerValidation( ValidationStatus validationStatus ) => null;

    public string TimePickerContainer( bool inline, bool open ) => null;

    public string TimePickerMenu( bool inline, bool staticPicker ) => null;

    public string TimePickerBackdrop() => null;

    public string TimePickerControls() => null;

    public string TimePickerControl( bool focused ) => null;

    public string TimePickerInput() => null;

    public string TimePickerSeparator() => null;

    public string TimePickerMeridiem( bool postMeridiem, bool focused ) => null;

    #endregion

    #region ColorPicker

    public string ColorPicker() => null;

    public string ColorPickerAppearance( InputAppearanceOptions appearance ) => null;

    public string ColorPickerPreview() => null;

    public string ColorPickerSwatch() => null;

    public string ColorPickerSize( Size size ) => null;

    public string ColorPickerContainer( bool inline ) => null;

    public string ColorPickerMenu( bool inline ) => null;

    public string ColorPickerSurface() => null;

    public string ColorPickerMarker() => null;

    public string ColorPickerSlider() => null;

    #endregion

    #region NumericPicker

    public string NumericPicker( bool plaintext ) => null;

    public string NumericPickerAppearance( InputAppearanceOptions appearance ) => null;

    public string NumericPickerSize( Size size ) => null;

    public string NumericPickerColor( Color color ) => null;

    public string NumericPickerValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region InputMask

    public string InputMask( bool plaintext ) => null;

    public string InputMaskAppearance( InputAppearanceOptions appearance ) => null;

    public string InputMaskSize( Size size ) => null;

    public string InputMaskColor( Color color ) => null;

    public string InputMaskValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region Check

    public string Check() => null;

    public string CheckSize( Size size ) => null;

    public string CheckInline( bool inline ) => null;

    public string CheckCursor( Cursor cursor ) => null;

    public string CheckValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region RadioGroup

    public string RadioGroup( bool buttons, Orientation orientation ) => null;

    public string RadioGroupSize( bool buttons, Orientation orientation, Size size ) => null;

    public string RadioGroupValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region Radio

    public string Radio( bool button ) => null;

    public string RadioSize( bool button, Size size ) => null;

    public string RadioInline( bool inline ) => null;

    public string RadioCursor( Cursor cursor ) => null;

    public string RadioValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region Switch

    public string Switch() => null;

    public string SwitchColor( Color color ) => null;

    public string SwitchSize( Size size ) => null;

    public string SwitchChecked( bool @checked ) => null;

    public string SwitchCursor( Cursor cursor ) => null;

    public string SwitchValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region FileInput

    public string FileInput() => null;

    public string FileInputAppearance( InputAppearanceOptions appearance ) => null;

    public string FileInputSize( Size size ) => null;

    public string FileInputValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region Slider

    public string Slider() => null;

    public string SliderColor( Color color ) => null;

    public string SliderValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region RangeSlider

    public string RangeSlider() => null;

    public string RangeSliderTrack() => null;

    public string RangeSliderRange() => null;

    public string RangeSliderInput() => null;

    public string RangeSliderStart() => null;

    public string RangeSliderEnd() => null;

    public string RangeSliderTooltip() => null;

    public string RangeSliderValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region Resizer

    public string Resizer() => null;

    public string ResizerOrientation( Orientation orientation ) => null;

    public string ResizerPlacement( Placement placement ) => null;

    public string ResizerGutter( bool showGutter ) => null;

    public string ResizerDisabled( bool disabled ) => null;

    public string ResizerFocused( bool focused ) => null;

    public string ResizerResizing( bool resizing ) => null;

    public string ResizerTargetResizing( bool resizing ) => null;

    #endregion

    #region Rating

    public string Rating() => null;

    public string RatingDisabled( bool disabled ) => null;

    public string RatingReadonly( bool @readonly ) => null;

    public string RatingItem() => null;

    public string RatingItemColor( Color color ) => null;

    public string RatingItemSelected( bool selected ) => null;

    public string RatingItemHovered( bool hover ) => null;

    #endregion

    #region Label

    public string LabelType( LabelType labelType ) => null;

    public string LabelCursor( Cursor cursor ) => null;

    #endregion

    #region Help

    public string Help() => null;

    #endregion

    #region Validation

    public string ValidationSuccess() => null;

    public string ValidationSuccessTooltip() => null;

    public string ValidationWarning() => null;

    public string ValidationWarningTooltip() => null;

    public string ValidationError() => null;

    public string ValidationErrorTooltip() => null;

    public string ValidationNone() => null;

    public string ValidationSummary() => null;

    public string ValidationSummaryError() => null;

    #endregion

    #region Fields

    public string Fields() => null;

    public string FieldsBody() => null;

    public string FieldsColumn() => null;

    #endregion

    #region FieldSet

    public string FieldSet() => null;

    public string FieldSetHorizontal( bool horizontal ) => null;

    public string FieldSetValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region Field

    public string Field() => null;

    public string FieldHorizontal( bool horizontal ) => null;

    public string FieldColumn() => null;

    public string FieldSize( Size size ) => null;

    public string FieldJustifyContent( JustifyContent justifyContent ) => null;

    public string FieldValidation( ValidationStatus validationStatus ) => null;

    #endregion

    #region FieldLabel

    public string FieldLabel( bool horizontal ) => null;

    public string FieldLabelRequiredIndicator( bool requiredIndicator ) => null;

    public string FieldLabelScreenreader( Screenreader screenreader ) => null;

    #endregion

    #region Legend

    public string Legend( bool horizontal ) => null;

    public string LegendRequiredIndicator( bool requiredIndicator ) => null;

    public string LegendScreenreader( Screenreader screenreader ) => null;

    #endregion

    #region FieldBody

    public string FieldBody() => null;

    #endregion

    #region FieldHelp

    public string FieldHelp() => null;

    #endregion

    #region FocusTrap

    public string FocusTrap() => null;

    #endregion

    #region OnScreenKeyboard

    public string OnScreenKeyboard() => null;

    public string OnScreenKeyboardPlacement( OnScreenKeyboardPlacement placement ) => null;

    public string OnScreenKeyboardRow() => null;

    public string OnScreenKeyboardKey() => null;

    #endregion

    #region Control

    public string ControlCheck( ControlRole role ) => null;

    public string ControlRadio( ControlRole role ) => null;

    public string ControlSwitch( ControlRole role ) => null;

    public string ControlFile( ControlRole role ) => null;

    public string ControlText( ControlRole role ) => null;

    public string ControlInline( ControlRole role, bool inline ) => null;

    #endregion

    #region Addons

    public string Addons() => null;

    public string AddonsSize( Size size ) => null;

    public string AddonsHasButton( bool hasButton ) => null;

    public string AddonsValidation( ValidationStatus validationStatus ) => null;

    public string Addon( AddonType addonType ) => null;

    public string AddonSize( Size size ) => null;

    public string AddonLabel() => null;

    #endregion

    #region Inline

    public string Inline() => "form-inline";

    #endregion

    #region Button

    public string Button( bool outline ) => null;

    public string ButtonColor( Color color, bool outline ) => null;

    public string ButtonSize( Size size, bool outline ) => null;

    public string ButtonBlock( bool outline, bool block ) => null;

    public string ButtonActive( bool outline, bool active ) => null;

    public string ButtonDisabled( bool outline, bool disabled ) => null;

    public string ButtonLoading( bool outline, bool loading ) => null;

    public string ButtonStretchedLink( bool stretched ) => null;

    public string ButtonGhost( bool ghost, Color color ) => null;

    #endregion

    #region Buttons

    public string Buttons( ButtonsRole role, Orientation orientation ) => null;

    public string ButtonsSize( Size size ) => null;

    #endregion

    #region CloseButton

    public string CloseButton() => null;

    #endregion

    #region Dropdown

    public string Dropdown( bool isDropdownSubmenu ) => null;

    public string DropdownDisabled( bool disabled ) => null;

    public string DropdownGroup( bool group ) => null;

    public string DropdownObserverShow() => null;

    public string DropdownShow( bool show ) => null;

    public string DropdownRight( bool rightAligned ) => null;

    public string DropdownItem() => null;

    public string DropdownItemActive( bool active ) => null;

    public string DropdownItemDisabled( bool disabled ) => null;

    public string DropdownDivider() => null;

    public string DropdownHeader() => null;

    public string DropdownMenu() => null;

    public string DropdownMenuPositionStrategy( DropdownPositionStrategy dropdownPositionStrategy ) => null;

    public string DropdownFixedHeaderVisible( bool visible ) => null;

    public string DropdownMenuSelector() => null;

    public string DropdownMenuScrollable( bool scrollable ) => null;

    public string DropdownMenuVisible( bool visible ) => null;

    public string DropdownMenuEnd( bool endAligned ) => null;

    public string DropdownToggle( bool isDropdownSubmenu, bool outline ) => null;

    public string DropdownToggleSelector( bool isDropdownSubmenu ) => null;

    public string DropdownToggleColor( Color color, bool outline ) => null;

    public string DropdownToggleSize( Size size, bool outline ) => null;

    public string DropdownToggleSplit( bool split ) => null;

    public string DropdownToggleIcon( bool visible ) => null;

    public string DropdownToggleGhost( bool ghost, Color color ) => null;

    public string DropdownDirection( Direction direction ) => null;

    #endregion

    #region ContextMenu

    public string ContextMenu() => null;

    public string ContextMenuToggle() => null;

    public string ContextMenuBody() => null;

    public string ContextMenuBodyVisible( bool visible ) => null;

    public string ContextMenuBodyPositionStrategy( DropdownPositionStrategy dropdownPositionStrategy ) => null;

    public string ContextMenuItem() => null;

    public string ContextMenuItemActive( bool active ) => null;

    public string ContextMenuItemDisabled( bool disabled ) => null;

    public string ContextMenuItemContent() => null;

    public string ContextMenuItemCheck() => null;

    public string ContextMenuItemShortcut() => null;

    public string ContextMenuDivider() => null;

    public string ContextMenuHeader() => null;

    public string ContextMenuGroup() => null;

    public string ContextMenuToolbar() => null;

    public string ContextMenuToolbarItem() => null;

    public string ContextMenuToolbarItemActive( bool active ) => null;

    public string ContextMenuToolbarItemDisabled( bool disabled ) => null;

    public string ContextMenuToolbarItemEndAligned( bool endAligned ) => null;

    public string ContextMenuSubmenu() => null;

    public string ContextMenuSubmenuTrigger() => null;

    public string ContextMenuSubmenuTriggerDisabled( bool disabled ) => null;

    public string ContextMenuSubmenuBody() => null;

    #endregion

    #region PropertyGrid

    public string PropertyGrid() => null;

    public string PropertyGridViewport() => null;

    public string PropertyGridToolbar() => null;

    public string PropertyGridToolbarButton() => null;

    public string PropertyGridToolbarSearch() => null;

    public string PropertyGridEmpty() => null;

    public string PropertyGridHelp() => null;

    public string PropertyGridHelpTitle() => null;

    public string PropertyGridHelpDescription() => null;

    public string PropertyGridGroup() => null;

    public string PropertyGridGroupHeader() => null;

    public string PropertyGridGroupToggle() => null;

    public string PropertyGridGroupBody() => null;

    public string PropertyGridItem() => null;

    public string PropertyGridItemSelected( bool selected ) => null;

    public string PropertyGridItemMultiline( bool multiline ) => null;

    public string PropertyGridItemLabel() => null;

    public string PropertyGridItemBody() => null;

    #endregion

    #region Tabs

    public string Tabs( bool pills ) => null;

    public string TabsCards( bool cards ) => null;

    public string TabsFullWidth( bool fullWidth ) => null;

    public string TabsJustified( bool justified ) => null;

    public string TabsVertical( bool vertical ) => null;

    public string TabItem( TabPosition tabPosition ) => null;

    public string TabItemActive( bool active ) => null;

    public string TabItemDisabled( bool disabled ) => null;

    public string TabLink( TabPosition tabPosition ) => null;

    public string TabLinkActive( bool active ) => null;

    public string TabLinkDisabled( bool disabled ) => null;

    public string TabsContent() => null;

    public string TabPanel() => null;

    public string TabPanelActive( bool active ) => null;

    #endregion

    #region Steps

    public string Steps() => null;

    public string StepsPosition( StepPosition stepPosition ) => null;

    public string StepsLayout( StepPosition stepPosition, StepAlignment stepAlignment ) => null;

    public string StepItem() => null;

    public string StepItemActive( bool active ) => null;

    public string StepItemCompleted( bool completed ) => null;

    public string StepItemColor( Color color ) => null;

    public string StepItemMarker() => null;

    public string StepItemMarkerColor( Color color, bool active ) => null;

    public string StepItemDescription() => null;

    public string StepsContent() => null;

    public string StepPanel() => null;

    public string StepPanelActive( bool active ) => null;

    #endregion

    #region Carousel

    public string Carousel() => null;

    public string CarouselSlides() => null;

    public string CarouselSlide() => null;

    public string CarouselSlideActive( bool active ) => null;

    public string CarouselSlideIndex( int activeSlideIndex, int slideindex, int totalSlides ) => null;

    public string CarouselSlideSlidingLeft( bool left ) => null;

    public string CarouselSlideSlidingRight( bool right ) => null;

    public string CarouselSlideSlidingPrev( bool previous ) => null;

    public string CarouselSlideSlidingNext( bool next ) => null;

    public string CarouselIndicators() => null;

    public string CarouselIndicator() => null;

    public string CarouselIndicatorActive( bool active ) => null;

    public string CarouselFade( bool fade ) => null;

    public string CarouselCaption() => null;

    #endregion

    #region Jumbotron

    public string Jumbotron() => null;

    public string JumbotronBackground( Background background ) => null;

    public string JumbotronTitle( JumbotronTitleSize jumbotronTitleSize ) => null;

    public string JumbotronSubtitle() => null;

    #endregion

    #region Card

    public string CardDeck() => null;

    public string CardGroup() => null;

    public string Card() => null;

    public string CardWhiteText( bool whiteText ) => null;

    public string CardActions() => null;

    public string CardBody() => null;

    public string CardFooter() => null;

    public string CardHeader() => null;

    public string CardImage() => null;

    public string CardTitle( bool insideHeader ) => null;

    public string CardTitleSize( bool insideHeader, HeadingSize? size ) => null;

    public string CardSubtitle( bool insideHeader ) => null;

    public string CardSubtitleSize( bool insideHeader, HeadingSize? size ) => null;

    public string CardText() => null;

    public string CardLink() => null;

    public string CardLinkUnstyled( bool unstyled ) => null;

    public string CardLinkActive( bool active ) => null;

    #endregion

    #region ListGroup

    public string ListGroup() => null;

    public string ListGroupFlush( bool flush ) => null;

    public string ListGroupScrollable( bool scrollable ) => null;

    public string ListGroupItem() => null;

    public string ListGroupItemSelectable( bool selectable ) => null;

    public string ListGroupItemActive( bool active ) => null;

    public string ListGroupItemDisabled( bool disabled ) => null;

    public string ListGroupItemColor( Color color, bool selectable, bool active ) => null;

    #endregion

    #region Layout

    public string Layout() => null;

    public string LayoutHasSider( bool hasSider ) => null;

    public string LayoutBody() => null;

    public string LayoutContent() => null;

    public string LayoutHeader() => null;

    public string LayoutHeaderFixed( bool @fixed ) => null;

    public string LayoutFooter() => null;

    public string LayoutFooterFixed( bool @fixed ) => null;

    public string LayoutSider() => null;

    public string LayoutSiderContent() => null;

    public string LayoutLoading() => null;

    public string LayoutRoot( bool root ) => null;

    #endregion

    #region DockLayout

    public string DockLayout() => null;

    public string DockSplit() => null;

    public string DockSplitOrientation( Orientation orientation ) => null;

    public string DockPane( DockPanePosition position, bool resizable, bool collapsed ) => null;

    public string DockPanePosition( DockPanePosition position ) => null;

    public string DockPaneResizable( bool resizable ) => null;

    public string DockPaneCollapsed( bool collapsed ) => null;

    public string DockPaneAutoHide( bool autoHide ) => null;

    public string DockPaneBordered() => null;

    public string DockPaneAutoHideRail( DockPanePosition position ) => null;

    public string DockPaneAutoHideTab( DockPanePosition position ) => null;

    public string DockPaneAutoHideFlyout( DockPanePosition position ) => null;

    public string DockPaneHeader() => null;

    public string DockPaneHeaderContent() => null;

    public string DockPaneHeaderActions() => null;

    public string DockPaneHeaderAction() => null;

    public string DockPaneBody() => null;

    public string DockPaneFooter() => null;

    public string DockContent() => null;

    public string DockPaneTabs() => null;

    public string DockPaneTabsPosition( DockPanePosition position ) => null;

    public string DockPaneTabPosition( DockPaneTabPosition position ) => null;

    public string DockPaneTabsHost() => null;

    public string DockPaneTab( bool active ) => null;

    public string DockPaneTabLabel() => null;

    public string DockPaneTabClose() => null;

    public string DockLayoutCompass() => null;

    public string DockLayoutCompassZone( DockZone zone, bool active ) => null;

    public string DockLayoutCompassZonePlacement( DockCompassZone zone ) => null;

    public string DockLayoutCompassZoneIcon() => null;

    public string DockLayoutDragPreview() => null;

    public string DockLayoutDropPreview() => null;

    public string DockLayoutShellGuide( DockZone zone, bool active ) => null;

    #endregion

    #region Container

    public string Container( Breakpoint breakpoint ) => null;

    public string ContainerFluid() => null;

    #endregion

    #region Bar

    public string Bar( BarMode mode ) => null;

    public string BarInitial( BarMode mode, bool initial ) => null;

    public string BarAlignment( BarMode mode, Alignment alignment ) => null;

    public string BarThemeContrast( BarMode mode, ThemeContrast themeContrast ) => null;

    public string BarBreakpoint( BarMode mode, Breakpoint breakpoint ) => null;

    public string BarMode( BarMode mode ) => null;

    public string BarItem( BarMode mode, bool hasDropdown ) => null;

    public string BarItemActive( BarMode mode, bool active ) => null;

    public string BarItemDisabled( BarMode mode, bool disabled ) => null;

    public string BarItemHasDropdown( BarMode mode, bool hasDropdown ) => null;

    public string BarLink( BarMode mode ) => null;

    public string BarLinkDisabled( BarMode mode, bool disabled ) => null;

    public string BarIcon( BarMode mode ) => null;

    public string BarBrand( BarMode mode ) => null;

    public string BarBrandToggler( BarMode mode ) => null;

    public string BarToggler( BarMode mode, BarTogglerMode togglerMode ) => null;

    public string BarTogglerCollapsed( BarMode mode, BarTogglerMode togglerMode, bool isShow ) => null;

    public string BarMenu( BarMode mode ) => null;

    public string BarMenuShow( BarMode mode, bool show ) => null;

    public string BarStart( BarMode mode ) => null;

    public string BarEnd( BarMode mode ) => null;

    public string BarDropdown( BarMode mode, bool isBarDropDownSubmenu ) => null;

    public string BarDropdownShow( BarMode mode, bool show ) => null;

    public string BarDropdownToggle( BarMode mode, bool isBarDropDownSubmenu ) => null;

    public string BarDropdownToggleDisabled( BarMode mode, bool isBarDropDownSubmenu, bool disabled ) => null;

    public string BarDropdownToggleIcon( bool isToggleIconVisible ) => null;

    public string BarDropdownToggleContent( BarMode mode ) => null;

    public string BarDropdownToggleContentText( BarMode mode ) => null;

    public string BarDropdownToggleContentIcon( BarMode mode ) => null;

    public string BarDropdownToggleIconContainer( BarMode mode ) => null;

    public string BarDropdownToggleIconLayer( BarMode mode ) => null;

    public string BarDropdownToggleIconLayerVisible( BarMode mode, bool visible ) => null;

    public string BarDropdownToggleIconLayerHiddenExpand( BarMode mode, bool hiddenExpand ) => null;

    public string BarDropdownToggleIconLayerHiddenCollapse( BarMode mode, bool hiddenCollapse ) => null;

    public string BarDropdownItem( BarMode mode ) => null;

    public string BarDropdownItemDisabled( BarMode mode, bool disabled ) => null;

    public string BarDropdownDivider( BarMode mode ) => null;

    public string BarTogglerIcon( BarMode mode ) => null;

    public string BarDropdownMenu( BarMode mode ) => null;

    public string BarDropdownMenuVisible( BarMode mode, bool visible ) => null;

    public string BarDropdownMenuRight( BarMode mode, bool rightAligned ) => null;

    public string BarDropdownMenuContainer( BarMode mode ) => null;

    public string BarDropdownMenuPositionStrategy( BarMode mode, DropdownPositionStrategy positionStrategy ) => positionStrategy == DropdownPositionStrategy.Fixed ? "fixed" : "absolute";

    public string BarCollapsed( BarMode mode, bool visible ) => null;

    public string BarLabel( BarMode mode ) => null;

    #endregion

    #region Accordion

    public string Accordion() => null;

    public string AccordionToggle() => null;

    public string AccordionToggleCollapsed( bool collapsed ) => null;

    public string AccordionItem() => null;

    public string AccordionItemActive( bool active ) => null;

    public string AccordionHeader() => null;

    public string AccordionBody() => null;

    public string AccordionBodyActive( bool active ) => null;

    public string AccordionBodyContent( bool firstInAccordion, bool lastInAccordion ) => null;

    #endregion

    #region Collapse

    public string Collapse() => null;

    public string CollapseActive( bool active ) => null;

    public string CollapseHeader() => null;

    public string CollapseBody() => null;

    public string CollapseBodyActive( bool active ) => null;

    public string CollapseBodyContent() => null;

    #endregion

    #region Row

    public string Row() => null;

    public string RowColumns( RowColumnsSize rowColumnsSize, RowColumnsDefinition rowColumnsDefinition ) => null;

    #endregion

    #region Column

    public string Column( bool grid, bool hasSizes ) => null;

    public string Column( bool grid, ColumnWidth columnWidth, Breakpoint breakpoint, bool offset ) => null;

    public string Column( bool grid, IEnumerable<ColumnDefinition> columnDefinitions ) => null;

    #endregion

    #region Grid

    public string Grid() => null;

    public string GridRows( GridRowsSize gridRows, GridRowsDefinition gridRowsDefinition ) => null;

    public string GridColumns( GridColumnsSize gridColumns, GridColumnsDefinition gridColumnsDefinition ) => null;

    #endregion

    #region Display

    public string Display( DisplayType displayType, DisplayDefinition displayDefinition ) => null;

    public string Display( DisplayType displayType, IEnumerable<DisplayDefinition> displayDefinitions ) => null;

    #endregion

    #region Alert

    public string Alert() => null;

    public string AlertColor( Color color ) => null;

    public string AlertDismisable( bool dismissable ) => null;

    public string AlertFade( bool dismissable ) => null;

    public string AlertShow( bool dismissable, bool visible ) => null;

    public string AlertHasMessage( bool hasMessage ) => null;

    public string AlertHasDescription( bool hasDescription ) => null;

    public string AlertMessage() => null;

    public string AlertDescription() => null;

    #endregion

    #region Modal

    public string Modal() => null;

    public string ModalFade( bool showing, bool hiding ) => null;

    public string ModalVisible( bool visible ) => null;

    public string ModalSize( ModalSize modalSize ) => null;

    public string ModalCentered( bool centered ) => null;

    public string ModalBackdrop() => null;

    public string ModalBackdropFade() => null;

    public string ModalBackdropVisible( bool visible ) => null;

    public string ModalContent( bool dialog ) => null;

    public string ModalContentSize( ModalSize modalSize ) => null;

    public string ModalContentCentered( bool centered ) => null;

    public string ModalContentScrollable( bool scrollable ) => null;

    public string ModalBody() => null;

    public string ModalHeader() => null;

    public string ModalFooter() => null;

    public string ModalTitle() => null;

    #endregion

    #region Offcanvas

    public string Offcanvas() => null;

    public string OffcanvasSize( OffcanvasSize offcanvasSize ) => null;

    public string OffcanvasPlacement( Placement placement, bool visible ) => null;

    public string OffcanvasFade( bool showing, bool hiding ) => null;

    public string OffcanvasVisible( bool visible ) => null;

    public string OffcanvasHeader() => null;

    public string OffcanvasFooter() => null;

    public string OffcanvasBody() => null;

    public string OffcanvasBackdrop() => null;

    public string OffcanvasBackdropFade( bool showing, bool hiding ) => null;

    public string OffcanvasBackdropVisible( bool visible ) => null;

    #endregion

    #region Toast

    public string Toast() => null;

    public string ToastAnimated( bool animated ) => null;

    public string ToastFade( bool visible, bool showing, bool hiding ) => null;

    public string ToastVisible( bool visible ) => null;

    public string ToastHeader() => null;

    public string ToastBody() => null;

    public string Toaster() => null;

    public string ToasterPlacement( ToasterPlacement placement ) => null;

    public string ToasterPlacementStrategy( ToasterPlacementStrategy placementStrategy ) => null;

    #endregion

    #region Pagination

    public string Pagination() => null;

    public string PaginationSize( Size size ) => null;

    public string PaginationAlignment( Alignment alignment ) => null;

    public string PaginationBackgroundColor( Background background ) => null;

    public string PaginationItem() => null;

    public string PaginationItemActive( bool active ) => null;

    public string PaginationItemDisabled( bool disabled ) => null;

    public string PaginationLink() => null;

    public string PaginationLinkSize( Size size ) => null;

    public string PaginationLinkActive( bool active ) => null;

    public string PaginationLinkDisabled( bool disabled ) => null;

    #endregion

    #region Progress

    public string Progress() => null;

    public string ProgressSize( Size size ) => null;

    public string ProgressColor( Color color ) => null;

    public string ProgressStriped( bool stripped ) => null;

    public string ProgressAnimated( bool animated ) => null;

    public string ProgressIndeterminate( bool indeterminate ) => null;

    public string ProgressWidth( int width ) => null;

    public string ProgressBar() => null;

    public string ProgressBarSize( Size size ) => null;

    public string ProgressBarColor( Color color ) => null;

    public string ProgressBarStriped( bool striped ) => null;

    public string ProgressBarAnimated( bool animated ) => null;

    public string ProgressBarIndeterminate( bool indeterminate ) => null;

    public string ProgressBarWidth( int width ) => null;

    #endregion

    #region PageProgress

    public string PageProgress() => null;

    public string PageProgressActive( bool visible ) => null;

    public string PageProgressIndicator() => null;

    public string PageProgressIndicatorColor( Color color ) => null;

    public string PageProgressIndicatorIndeterminate( bool indeterminate ) => null;

    #endregion

    #region Chart

    public string Chart() => null;

    #endregion

    #region Colors

    public string BackgroundColor( Background background ) => null;

    #endregion

    #region Table

    public string Table() => null;

    public string TableFullWidth( bool fullWidth ) => null;

    public string TableStriped( bool striped ) => null;

    public string TableHoverable( bool hoverable ) => null;

    public string TableBordered( bool bordered ) => null;

    public string TableNarrow( bool narrow ) => null;

    public string TableBorderless( bool borderless ) => null;

    public string TableHeader() => null;

    public string TableHeaderThemeContrast( ThemeContrast themeContrast ) => null;

    public string TableHeaderCell() => null;

    public string TableHeaderCellCursor( Cursor cursor ) => null;

    public string TableHeaderCellFixed( TableColumnFixedPosition fixedPosition ) => null;

    public string TableFooter() => null;

    public string TableBody() => null;

    public string TableRow( bool striped, bool hoverable ) => null;

    public string TableRowColor( Color color ) => null;

    public string TableRowHoverCursor( Cursor cursor ) => null;

    public string TableRowIsSelected( bool selected ) => null;

    public string TableRowHeader() => null;

    public string TableRowHeaderFixed( TableColumnFixedPosition fixedPosition ) => null;

    public string TableRowCell() => null;

    public string TableRowCellColor( Color color ) => null;

    public string TableRowCellFixed( TableColumnFixedPosition fixedPosition ) => null;

    public string TableRowGroup( bool expanded ) => null;

    public string TableRowGroupCell() => null;

    public string TableRowGroupIndentCell() => null;

    public string TableResponsive( bool responsive ) => null;

    public string TableFixedHeader( bool fixedHeader ) => null;

    public string TableFixedColumns( bool fixedColumns ) => null;

    public string TableResponsiveMode( TableResponsiveMode responsiveMode ) => null;

    public string TableCaption() => null;

    public string TableCaptionSide( TableCaptionSide side ) => null;

    #endregion

    #region Badge

    public string Badge() => null;

    public string BadgeColor( Color color, bool subtle ) => null;

    public string BadgePill( bool pill ) => null;

    public string BadgeClose() => null;

    public string BadgeCloseColor( Color color, bool subtle ) => null;

    #endregion

    #region Media

    public string Media() => null;

    public string MediaLeft() => null;

    public string MediaRight() => null;

    public string MediaBody() => null;

    #endregion

    #region Text

    public string TextColor( TextColor textColor ) => null;

    public string TextAlignment( TextAlignment textAlignment ) => null;

    public string TextTransform( TextTransform textTransform ) => null;

    public string TextDecoration( TextDecoration textDecoration ) => null;

    public string TextWeight( TextWeight textWeight ) => null;

    public string TextOverflow( TextOverflow textOverflow ) => null;

    public string TextSize( TextSizeType textSizeType, TextSizeDefinition textSizeDefinition ) => null;

    public string TextItalic( bool italic ) => null;

    #endregion

    #region Kbd

    public string Kbd() => null;

    #endregion

    #region Code

    public string Code() => null;

    #endregion

    #region Heading

    public string HeadingSize( HeadingSize headingSize ) => null;

    #endregion

    #region DisplayHeading

    public string DisplayHeadingSize( DisplayHeadingSize displayHeadingSize ) => null;

    #endregion

    #region Lead

    public string Lead() => null;

    #endregion

    #region Paragraph

    public string Paragraph() => null;

    public string ParagraphColor( TextColor textColor ) => null;

    #endregion

    #region Blockquote

    public string Blockquote() => null;

    public string BlockquoteFooter() => null;

    #endregion

    #region Figure

    public string Figure() => null;

    public string FigureSize( FigureSize figureSize ) => null;

    public string FigureImage() => null;

    public string FigureImageRounded( bool rounded ) => null;

    public string FigureCaption() => null;

    #endregion

    #region Image

    public string Image() => null;

    public string ImageFluid( bool fluid ) => null;

    #endregion

    #region Breadcrumb

    public string Breadcrumb() => null;

    public string BreadcrumbItem() => null;

    public string BreadcrumbItemActive( bool active ) => null;

    public string BreadcrumbLink() => null;

    #endregion

    #region Tooltip

    public string Tooltip() => null;

    public string TooltipContent() => null;

    public string TooltipSurface() => null;

    public string TooltipArrow() => null;

    public string TooltipPlacement( TooltipPlacement tooltipPlacement ) => null;

    public string TooltipMultiline( bool multiline ) => null;

    public string TooltipAlwaysActive( bool alwaysActive ) => null;

    public string TooltipFade( bool fade ) => null;

    public string TooltipInline( bool inline ) => null;

    #endregion

    #region Skeleton

    public string Skeleton() => null;

    public string SkeletonAnimation( SkeletonAnimation animation ) => null;

    public string SkeletonItem() => null;

    #endregion

    #region Divider

    public string Divider() => null;

    public string DividerType( DividerType dividerType ) => null;

    #endregion

    #region Link

    public string Link() => null;

    public string LinkActive( bool active ) => null;

    public string LinkUnstyled( bool unstyled ) => null;

    public string LinkStretched( bool stretched ) => null;

    public string LinkDisabled( bool disabled ) => null;

    #endregion

    #region States

    public string Show() => null;

    public string Fade() => null;

    public string Active() => null;

    public string Disabled() => null;

    public string Collapsed() => null;

    #endregion

    #region Spacing

    public string Spacing( Spacing spacing, SpacingSize spacingSize, Side side, Breakpoint breakpoint ) => null;

    public string Spacing( Spacing spacing, SpacingSize spacingSize, IEnumerable<(Side side, Breakpoint breakpoint)> rules ) => null;

    #endregion

    #region Gap

    public string Gap( GapSize gapSize, GapSide gapSide ) => null;

    public string Gap( GapSize gapSize, IEnumerable<GapSide> rules ) => null;

    #endregion

    #region Gutter

    public string Gutter( GutterSize gutterSize, GutterSide gutterSide, Breakpoint breakpoint ) => null;

    public string Gutter( GutterSize gutterSize, IEnumerable<(GutterSide, Breakpoint)> rules ) => null;

    #endregion

    #region Borders

    public string Border( BorderSize borderSize, BorderDefinition borderDefinition ) => null;

    public string Border( BorderSize borderSize, IEnumerable<BorderDefinition> rules ) => null;

    public string BorderRadius( BorderRadius borderRadius ) => null;

    #endregion

    #region Flex

    public string Flex( FlexType flexType ) => null;

    public string Flex( FlexDefinition flexDefinition ) => null;

    public string Flex( FlexRule flexRule ) => null;

    #endregion

    #region Sizing

    public string Sizing( SizingType sizingType, SizingSize sizingSize, SizingDefinition sizingDefinition ) => null;

    public string Sizing( SizingType sizingType, SizingSize sizingSize, IEnumerable<SizingDefinition> rules ) => null;

    #endregion

    #region Float

    public string Float( Float @float ) => null;

    public string Clearfix() => null;

    #endregion

    #region Visibility

    public string Visibility( Visibility visibility ) => null;

    #endregion

    #region VerticalAlignment

    public string VerticalAlignment( VerticalAlignment verticalAlignment ) => null;

    #endregion

    #region ZIndex

    public string ZIndex( ZIndex zIndex ) => null;

    #endregion

    #region Shadow

    public string Shadow( Shadow shadow ) => null;

    #endregion

    #region Overflow

    public string Overflow( OverflowType overflowType, OverflowType secondOverflowType ) => null;

    #endregion

    #region Position

    public string Position( PositionType positionType, PositionEdgeType edgeType, int edgeOffset, PositionTranslateType translateType ) => null;

    public string Position( PositionType positionType, IEnumerable<(PositionEdgeType edgeType, int edgeOffset)> edges, PositionTranslateType translateType ) => null;

    #endregion

    #region ObjectFit

    public string ObjectFit( ObjectFitType objectFitType, ObjectFitDefinition objectFitDefinition ) => null;

    #endregion

    #region Custom

    public string Casing( CharacterCasing characterCasing ) => null;

    #endregion

    #region Elements

    public string UnorderedList() => null;

    public string UnorderedListUnstyled( bool unstyled ) => null;

    public string OrderedList() => null;

    public string OrderedListUnstyled( bool unstyled ) => null;

    public string OrderedListType( OrderedListType orderedListType ) => null;

    public string DescriptionList() => null;

    public string DescriptionListTerm() => null;

    public string DescriptionListDefinition() => null;

    #endregion

    #region Enums

    public string ToSize( Size size ) => null;

    public string ToBreakpoint( Breakpoint breakpoint ) => null;

    public string ToColor( Color color ) => null;

    public string ToBackground( Background background ) => null;

    public string ToTextColor( TextColor textColor ) => null;

    public string ToThemeContrast( ThemeContrast themeContrast ) => null;

    public string ToFloat( Float @float ) => null;

    public string ToBorderRadius( BorderRadius borderRadius ) => null;

    public string ToSpacing( Spacing spacing ) => null;

    public string ToSide( Side side ) => null;

    public string ToAlignment( Alignment alignment ) => null;

    public string ToTextAlignment( TextAlignment textAlignment ) => null;

    public string ToTextTransform( TextTransform textTransform ) => null;

    public string ToTextWeight( TextWeight textWeight ) => null;

    public string ToTextOverflow( TextOverflow textOverflow ) => null;

    public string ToTextSizeType( TextSizeType textSizeType ) => null;

    public string ToColumnWidth( ColumnWidth columnWidth ) => null;

    public string ToDisplayType( DisplayType displayType ) => null;

    public string ToDisplayDirection( DisplayDirection displayDirection ) => null;

    public string ToModalSize( ModalSize modalSize ) => null;

    public string ToSpacingSize( SpacingSize spacingSize ) => null;

    public string ToGapSize( GapSize gapSize ) => null;

    public string ToGutterSize( GutterSize gutterSize ) => null;

    public string ToJustifyContent( JustifyContent justifyContent ) => null;

    public string ToJustifyContent( FlexJustifyContent justifyContent ) => null;

    public string ToScreenreader( Screenreader screenreader ) => null;

    public string ToHeadingSize( HeadingSize headingSize ) => null;

    public string ToDisplayHeadingSize( DisplayHeadingSize displayHeadingSize ) => null;

    public string ToJumbotronTitleSize( JumbotronTitleSize jumbotronTitleSize ) => null;

    public string ToPlacement( Placement placement ) => null;

    public string ToTooltipPlacement( TooltipPlacement tooltipPlacement ) => null;

    public string ToFigureSize( FigureSize figureSize ) => null;

    public string ToCharacterCasing( CharacterCasing characterCasing ) => null;

    public string ToBarMode( BarMode mode ) => null;

    public string ToBarCollapsedMode( BarCollapseMode collapseMode ) => null;

    public string ToDirection( FlexDirection direction ) => null;

    public string ToAlignItems( FlexAlignItems alignItems ) => null;

    public string ToAlignSelf( FlexAlignSelf alignSelf ) => null;

    public string ToAlignContent( FlexAlignContent alignContent ) => null;

    public string ToGrowShrink( FlexGrowShrink growShrink ) => null;

    public string ToGrowShrinkSize( FlexGrowShrinkSize growShrinkSize ) => null;

    public string ToWrap( FlexWrap wrap ) => null;

    public string ToOrder( FlexOrder order ) => null;

    public string ToSizingType( SizingType sizingType ) => null;

    public string ToSizingSize( SizingSize sizingSize ) => null;

    public string ToVerticalAlignment( VerticalAlignment verticalAlignment ) => null;

    public string ToShadow( Shadow shadow ) => null;

    public string ToOrderedListType( OrderedListType orderedListType ) => null;

    public string ToPositionType( PositionType positionType ) => null;

    public string ToPositionEdgeType( PositionEdgeType positionEdgeType ) => null;

    public string ToPositionTranslateType( PositionTranslateType positionTranslateType ) => null;

    public string ToTableColumnFixedPosition( TableColumnFixedPosition tableColumnFixedPosition ) => null;

    public string ToObjectFitType( ObjectFitType objectFitType ) => null;

    public string ToSkeletonAnimation( SkeletonAnimation animation ) => null;

    public string ToTableCaptionSide( TableCaptionSide side ) => null;

    #endregion

    #region Extensions

    #region Autocomplete

    public string AutocompleteItemFocus( bool focus ) => null;

    #endregion

    #endregion

    #region Properties

    public bool UseCustomInputStyles { get; set; } = false;

    public string Provider => "EmptyClassProvider";

    #endregion
}