#region Using directives
using System.Collections.Generic;
using System.Linq;
#endregion

namespace Blazorise;
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
public abstract class ClassProvider : IClassProvider
{
    #region TextInput

    public abstract string TextInput( bool plaintext );

    public virtual string TextInputAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string TextInputSize( Size size );

    public abstract string TextInputColor( Color color );

    public abstract string TextInputValidation( ValidationStatus validationStatus );

    #endregion

    #region MemoInput

    public abstract string MemoInput( bool plaintext );

    public virtual string MemoInputAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string MemoInputSize( Size size );

    public virtual string MemoInputColor( Color color ) => TextInputColor( color );

    public abstract string MemoInputValidation( ValidationStatus validationStatus );

    #endregion

    #region Select

    public abstract string Select();

    public virtual string SelectAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string SelectMultiple( bool multiple );

    public abstract string SelectSize( Size size );

    public abstract string SelectValidation( ValidationStatus validationStatus );

    #endregion

    #region NumericInput

    public abstract string NumericInput( bool plaintext );

    public virtual string NumericInputAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string NumericInputSize( Size size );

    public abstract string NumericInputColor( Color color );

    public abstract string NumericInputValidation( ValidationStatus validationStatus );

    #endregion

    #region DateInput

    public abstract string DateInput( bool plaintext );

    public virtual string DateInputAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string DateInputSize( Size size );

    public abstract string DateInputColor( Color color );

    public abstract string DateInputValidation( ValidationStatus validationStatus );

    #endregion

    #region TimeInput

    public abstract string TimeInput( bool plaintext );

    public virtual string TimeInputAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string TimeInputSize( Size size );

    public abstract string TimeInputColor( Color color );

    public abstract string TimeInputValidation( ValidationStatus validationStatus );

    #endregion

    #region ColorInput

    public abstract string ColorInput();

    public virtual string ColorInputAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string ColorInputSize( Size size );

    #endregion

    #region DatePicker

    public abstract string DatePicker( bool plaintext );

    public virtual string DatePickerAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string DatePickerSize( Size size );

    public abstract string DatePickerColor( Color color );

    public abstract string DatePickerValidation( ValidationStatus validationStatus );

    public abstract string DatePickerContainer( bool inline, bool open );

    public abstract string DatePickerCalendar( bool inline, bool staticPicker );

    public abstract string DatePickerCalendarBackdrop();

    public abstract string DatePickerCalendarHeader();

    public abstract string DatePickerCalendarNavigation();

    public abstract string DatePickerCalendarTitle();

    public abstract string DatePickerCalendarGrid();

    public abstract string DatePickerCalendarWeekdays();

    public abstract string DatePickerCalendarWeekday();

    public abstract string DatePickerCalendarWeek();

    public abstract string DatePickerCalendarWeekNumber();

    public abstract string DatePickerCalendarDay( bool outside, bool today, bool selected, bool rangeStart, bool inRange, bool rangeEnd, bool disabled, bool focused );

    public abstract string DatePickerCalendarMonths();

    public abstract string DatePickerCalendarMonth( bool selected, bool disabled, bool focused );

    public abstract string DatePickerCalendarTime();

    public abstract string DatePickerCalendarTimeInput();

    public virtual string DatePickerCalendarTimeControl() => null;

    public virtual string DatePickerCalendarTimeButtons() => null;

    public virtual string DatePickerCalendarTimeButton() => null;

    public abstract string DatePickerCalendarActions();

    public abstract string DatePickerCalendarButton();

    #endregion

    #region TimePicker

    public virtual string TimePickerButtons() => null;

    public virtual string TimePickerButton() => null;

    public abstract string TimePicker( bool plaintext );

    public virtual string TimePickerAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string TimePickerSize( Size size );

    public abstract string TimePickerColor( Color color );

    public abstract string TimePickerValidation( ValidationStatus validationStatus );

    public abstract string TimePickerContainer( bool inline, bool open );

    public abstract string TimePickerMenu( bool inline, bool staticPicker );

    public abstract string TimePickerBackdrop();

    public abstract string TimePickerControls();

    public abstract string TimePickerControl( bool focused );

    public abstract string TimePickerInput();

    public abstract string TimePickerSeparator();

    public abstract string TimePickerMeridiem( bool postMeridiem, bool focused );

    #endregion

    #region ColorPicker

    public abstract string ColorPicker();

    public virtual string ColorPickerAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string ColorPickerPreview();

    public abstract string ColorPickerSwatch();

    public abstract string ColorPickerSize( Size size );

    public virtual string ColorPickerContainer( bool inline ) => null;

    public virtual string ColorPickerMenu( bool inline ) => null;

    public virtual string ColorPickerSurface() => null;

    public virtual string ColorPickerMarker() => null;

    public virtual string ColorPickerSlider() => null;

    #endregion

    #region NumericPicker

    public abstract string NumericPicker( bool plaintext );

    public virtual string NumericPickerAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string NumericPickerSize( Size size );

    public abstract string NumericPickerColor( Color color );

    public abstract string NumericPickerValidation( ValidationStatus validationStatus );

    #endregion

    #region InputMask

    public abstract string InputMask( bool plaintext );

    public virtual string InputMaskAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string InputMaskSize( Size size );

    public abstract string InputMaskColor( Color color );

    public abstract string InputMaskValidation( ValidationStatus validationStatus );

    #endregion

    #region Check

    public abstract string Check();

    public abstract string CheckSize( Size size );

    public abstract string CheckInline( bool inline );

    public abstract string CheckCursor( Cursor cursor );

    public abstract string CheckValidation( ValidationStatus validationStatus );

    #endregion

    #region RadioGroup

    public abstract string RadioGroup( bool buttons, Orientation orientation );

    public abstract string RadioGroupSize( bool buttons, Orientation orientation, Size size );

    public abstract string RadioGroupValidation( ValidationStatus validationStatus );

    #endregion

    #region Radio

    public abstract string Radio( bool button );

    public abstract string RadioSize( bool button, Size size );

    public abstract string RadioInline( bool inline );

    public abstract string RadioCursor( Cursor cursor );

    public abstract string RadioValidation( ValidationStatus validationStatus );

    #endregion

    #region Switch

    public abstract string Switch();

    public abstract string SwitchColor( Color color );

    public abstract string SwitchSize( Size size );

    public abstract string SwitchChecked( bool @checked );

    public abstract string SwitchCursor( Cursor cursor );

    public abstract string SwitchValidation( ValidationStatus validationStatus );

    #endregion

    #region FileInput

    public abstract string FileInput();

    public virtual string FileInputAppearance( InputAppearanceOptions appearance ) => null;

    public abstract string FileInputSize( Size size );

    public abstract string FileInputValidation( ValidationStatus validationStatus );

    #endregion

    #region Slider

    public abstract string Slider();

    public abstract string SliderColor( Color color );

    public abstract string SliderValidation( ValidationStatus validationStatus );

    #endregion

    #region RangeSlider

    public abstract string RangeSlider();

    public abstract string RangeSliderTrack();

    public abstract string RangeSliderRange();

    public abstract string RangeSliderInput();

    public abstract string RangeSliderStart();

    public abstract string RangeSliderEnd();

    public abstract string RangeSliderTooltip();

    public abstract string RangeSliderValidation( ValidationStatus validationStatus );

    #endregion

    #region Resizer

    public abstract string Resizer();

    public abstract string ResizerOrientation( Orientation orientation );

    public abstract string ResizerPlacement( Placement placement );

    public abstract string ResizerGutter( bool showGutter );

    public abstract string ResizerDisabled( bool disabled );

    public abstract string ResizerFocused( bool focused );

    public abstract string ResizerResizing( bool resizing );

    public abstract string ResizerTargetResizing( bool resizing );

    #endregion

    #region Rating

    public abstract string Rating();

    public abstract string RatingDisabled( bool disabled );

    public abstract string RatingReadonly( bool @readonly );

    public abstract string RatingItem();

    public abstract string RatingItemColor( Color color );

    public abstract string RatingItemSelected( bool selected );

    public abstract string RatingItemHovered( bool hover );

    #endregion

    #region Label

    public abstract string LabelType( LabelType labelType );

    public abstract string LabelCursor( Cursor cursor );

    #endregion

    #region Help

    public abstract string Help();

    #endregion

    #region Validation

    public abstract string ValidationSuccess();

    public abstract string ValidationSuccessTooltip();

    public abstract string ValidationWarning();

    public abstract string ValidationWarningTooltip();

    public abstract string ValidationError();

    public abstract string ValidationErrorTooltip();

    public abstract string ValidationNone();

    public abstract string ValidationSummary();

    public abstract string ValidationSummaryError();

    #endregion

    #region Fields

    public abstract string Fields();

    public abstract string FieldsBody();

    public abstract string FieldsColumn();

    #endregion

    #region FieldSet

    public abstract string FieldSet();

    public abstract string FieldSetHorizontal( bool horizontal );

    public abstract string FieldSetValidation( ValidationStatus validationStatus );

    #endregion

    #region Field

    public abstract string Field();

    public abstract string FieldHorizontal( bool horizontal );

    public abstract string FieldColumn();

    public abstract string FieldSize( Size size );

    public abstract string FieldJustifyContent( JustifyContent justifyContent );

    public abstract string FieldValidation( ValidationStatus validationStatus );

    #endregion

    #region FieldLabel

    public abstract string FieldLabel( bool horizontal );

    public abstract string FieldLabelRequiredIndicator( bool requiredIndicator );

    public abstract string FieldLabelScreenreader( Screenreader screenreader );

    #endregion

    #region Legend

    public abstract string Legend( bool horizontal );

    public abstract string LegendRequiredIndicator( bool requiredIndicator );

    public abstract string LegendScreenreader( Screenreader screenreader );

    #endregion

    #region FieldBody

    public abstract string FieldBody();

    #endregion

    #region FieldHelp

    public abstract string FieldHelp();

    #endregion

    #region FocusTrap

    public abstract string FocusTrap();

    #endregion

    #region OnScreenKeyboard

    public abstract string OnScreenKeyboard();

    public abstract string OnScreenKeyboardPlacement( OnScreenKeyboardPlacement placement );

    public abstract string OnScreenKeyboardRow();

    public abstract string OnScreenKeyboardKey();

    #endregion

    #region Control

    public abstract string ControlCheck( ControlRole role );

    public abstract string ControlRadio( ControlRole role );

    public abstract string ControlSwitch( ControlRole role );

    public abstract string ControlFile( ControlRole role );

    public abstract string ControlText( ControlRole role );

    public abstract string ControlInline( ControlRole role, bool inline );

    #endregion

    #region Addons

    public abstract string Addons();

    public abstract string AddonsSize( Size size );

    public abstract string AddonsHasButton( bool hasButton );

    public virtual string AddonsValidation( ValidationStatus validationStatus ) => null;

    public abstract string Addon( AddonType addonType );

    public abstract string AddonSize( Size size );

    public abstract string AddonLabel();

    #endregion

    #region Inline

    public abstract string Inline();

    #endregion

    #region Button

    public abstract string Button( bool outline );

    public virtual string ButtonGhost( bool ghost, Color color ) => null;

    public abstract string ButtonColor( Color color, bool outline );

    public abstract string ButtonSize( Size size, bool outline );

    public abstract string ButtonBlock( bool outline, bool block );

    public abstract string ButtonActive( bool outline, bool active );

    public abstract string ButtonDisabled( bool outline, bool disabled );

    public abstract string ButtonLoading( bool outline, bool loading );

    public abstract string ButtonStretchedLink( bool stretched );

    #endregion

    #region Buttons

    public abstract string Buttons( ButtonsRole role, Orientation orientation );

    public abstract string ButtonsSize( Size size );

    #endregion

    #region CloseButton

    public abstract string CloseButton();

    #endregion

    #region Dropdown

    public abstract string Dropdown( bool isDropdownSubmenu );

    public abstract string DropdownDisabled( bool disabled );

    public abstract string DropdownGroup( bool group );

    public abstract string DropdownObserverShow();

    public abstract string DropdownShow( bool show );

    public abstract string DropdownRight( bool rightAligned );

    public abstract string DropdownItem();

    public abstract string DropdownItemActive( bool active );

    public abstract string DropdownItemDisabled( bool disabled );

    public abstract string DropdownDivider();

    public abstract string DropdownHeader();

    public abstract string DropdownMenu();

    public abstract string DropdownMenuPositionStrategy( DropdownPositionStrategy dropdownPositionStrategy );

    public abstract string DropdownFixedHeaderVisible( bool visible );

    public abstract string DropdownMenuSelector();

    public abstract string DropdownMenuScrollable( bool scrollable );

    public abstract string DropdownMenuVisible( bool visible );

    public abstract string DropdownMenuEnd( bool endAligned );

    public abstract string DropdownToggle( bool isDropdownSubmenu, bool outline );

    public virtual string DropdownToggleGhost( bool ghost, Color color ) => ButtonGhost( ghost, color );

    public abstract string DropdownToggleSelector( bool isDropdownSubmenu );

    public abstract string DropdownToggleColor( Color color, bool outline );

    public abstract string DropdownToggleSize( Size size, bool outline );

    public abstract string DropdownToggleSplit( bool split );

    public abstract string DropdownToggleIcon( bool visible );

    public abstract string DropdownDirection( Direction direction );

    #endregion

    #region ContextMenu

    public virtual string ContextMenu() => null;

    public virtual string ContextMenuToggle() => null;

    public virtual string ContextMenuBody() => null;

    public virtual string ContextMenuBodyVisible( bool visible ) => null;

    public virtual string ContextMenuBodyPositionStrategy( DropdownPositionStrategy dropdownPositionStrategy ) => null;

    public virtual string ContextMenuItem() => null;

    public virtual string ContextMenuItemActive( bool active ) => null;

    public virtual string ContextMenuItemDisabled( bool disabled ) => null;

    public virtual string ContextMenuItemContent() => null;

    public virtual string ContextMenuItemCheck() => null;

    public virtual string ContextMenuItemShortcut() => null;

    public virtual string ContextMenuDivider() => null;

    public virtual string ContextMenuHeader() => null;

    public virtual string ContextMenuGroup() => null;

    public virtual string ContextMenuToolbar() => null;

    public virtual string ContextMenuToolbarItem() => null;

    public virtual string ContextMenuToolbarItemActive( bool active ) => null;

    public virtual string ContextMenuToolbarItemDisabled( bool disabled ) => null;

    public virtual string ContextMenuToolbarItemEndAligned( bool endAligned ) => null;

    public virtual string ContextMenuSubmenu() => null;

    public virtual string ContextMenuSubmenuTrigger() => null;

    public virtual string ContextMenuSubmenuTriggerDisabled( bool disabled ) => null;

    public virtual string ContextMenuSubmenuBody() => null;

    #endregion

    #region PropertyGrid

    public virtual string PropertyGrid() => null;

    public virtual string PropertyGridViewport() => null;

    public virtual string PropertyGridToolbar() => null;

    public virtual string PropertyGridToolbarButton() => null;

    public virtual string PropertyGridToolbarSearch() => null;

    public virtual string PropertyGridEmpty() => null;

    public virtual string PropertyGridHelp() => null;

    public virtual string PropertyGridHelpTitle() => null;

    public virtual string PropertyGridHelpDescription() => null;

    public virtual string PropertyGridGroup() => null;

    public virtual string PropertyGridGroupHeader() => null;

    public virtual string PropertyGridGroupToggle() => null;

    public virtual string PropertyGridGroupBody() => null;

    public virtual string PropertyGridItem() => null;

    public virtual string PropertyGridItemSelected( bool selected ) => null;

    public virtual string PropertyGridItemMultiline( bool multiline ) => null;

    public virtual string PropertyGridItemLabel() => null;

    public virtual string PropertyGridItemBody() => null;

    #endregion

    #region Tabs

    public abstract string Tabs( bool pills );

    public abstract string TabsCards( bool cards );

    public abstract string TabsFullWidth( bool fullWidth );

    public abstract string TabsJustified( bool justified );

    public abstract string TabsVertical( bool vertical );

    public abstract string TabItem( TabPosition tabPosition );

    public abstract string TabItemActive( bool active );

    public abstract string TabItemDisabled( bool disabled );

    public abstract string TabLink( TabPosition tabPosition );

    public abstract string TabLinkActive( bool active );

    public abstract string TabLinkDisabled( bool disabled );

    public abstract string TabsContent();

    public abstract string TabPanel();

    public abstract string TabPanelActive( bool active );

    #endregion

    #region Steps

    public abstract string Steps();

    public virtual string StepsPosition( StepPosition stepPosition ) => null;

    public virtual string StepsLayout( StepPosition stepPosition, StepAlignment stepAlignment ) => StepsPosition( stepPosition );

    public abstract string StepItem();

    public abstract string StepItemActive( bool active );

    public abstract string StepItemCompleted( bool completed );

    public abstract string StepItemColor( Color color );

    public abstract string StepItemMarker();

    public abstract string StepItemMarkerColor( Color color, bool active );

    public abstract string StepItemDescription();

    public abstract string StepsContent();

    public abstract string StepPanel();

    public abstract string StepPanelActive( bool active );

    #endregion

    #region Carousel

    public abstract string Carousel();

    public abstract string CarouselSlides();

    public abstract string CarouselSlide();

    public abstract string CarouselSlideActive( bool active );

    public abstract string CarouselSlideIndex( int activeSlideIndex, int slideindex, int totalSlides );

    public abstract string CarouselSlideSlidingLeft( bool left );

    public abstract string CarouselSlideSlidingRight( bool right );

    public abstract string CarouselSlideSlidingPrev( bool previous );

    public abstract string CarouselSlideSlidingNext( bool next );

    public abstract string CarouselIndicators();

    public abstract string CarouselIndicator();

    public abstract string CarouselIndicatorActive( bool active );

    public abstract string CarouselFade( bool fade );

    public abstract string CarouselCaption();

    #endregion

    #region Jumbotron

    public abstract string Jumbotron();

    public abstract string JumbotronBackground( Background background );

    public abstract string JumbotronTitle( JumbotronTitleSize jumbotronTitleSize );

    public abstract string JumbotronSubtitle();

    #endregion

    #region Card

    public abstract string CardDeck();

    public abstract string CardGroup();

    public abstract string Card();

    public abstract string CardWhiteText( bool whiteText );

    public abstract string CardActions();

    public abstract string CardBody();

    public abstract string CardFooter();

    public abstract string CardHeader();

    public abstract string CardImage();

    public abstract string CardTitle( bool insideHeader );

    public abstract string CardTitleSize( bool insideHeader, HeadingSize? size );

    public abstract string CardSubtitle( bool insideHeader );

    public abstract string CardSubtitleSize( bool insideHeader, HeadingSize? size );

    public abstract string CardText();

    public abstract string CardLink();

    public abstract string CardLinkUnstyled( bool unstyled );

    public abstract string CardLinkActive( bool active );

    #endregion

    #region ListGroup

    public abstract string ListGroup();

    public abstract string ListGroupFlush( bool flush );

    public abstract string ListGroupScrollable( bool scrollable );

    public abstract string ListGroupItem();

    public abstract string ListGroupItemSelectable( bool selectable );

    public abstract string ListGroupItemActive( bool active );

    public abstract string ListGroupItemDisabled( bool disabled );

    public abstract string ListGroupItemColor( Color color, bool selectable, bool active );

    #endregion

    #region Layout

    public virtual string Layout() => "b-layout";

    public virtual string LayoutHasSider( bool hasSider ) => hasSider ? "b-layout-has-sider" : null;

    public virtual string LayoutContent() => "b-layout-content";

    public virtual string LayoutHeader() => "b-layout-header";

    public virtual string LayoutHeaderFixed( bool @fixed ) => @fixed ? "b-layout-header-fixed" : null;

    public virtual string LayoutFooter() => "b-layout-footer";

    public virtual string LayoutFooterFixed( bool @fixed ) => @fixed ? "b-layout-footer-fixed" : null;

    public virtual string LayoutSider() => "b-layout-sider";

    public virtual string LayoutSiderContent() => "b-layout-sider-content";

    public virtual string LayoutLoading() => "b-layout-loading";

    public virtual string LayoutRoot( bool root ) => root ? "b-layout-root" : null;

    #endregion

    #region DockLayout

    public virtual string DockLayout() => null;

    public virtual string DockSplit() => null;

    public virtual string DockSplitOrientation( Orientation orientation )
        => null;

    public virtual string DockPane( DockPanePosition position, bool resizable, bool collapsed ) => null;

    public virtual string DockPanePosition( DockPanePosition position )
        => null;

    public virtual string DockPaneResizable( bool resizable ) => null;

    public virtual string DockPaneCollapsed( bool collapsed ) => null;

    public virtual string DockPaneAutoHide( bool autoHide ) => null;

    public virtual string DockPaneBordered() => null;

    public virtual string DockPaneAutoHideRail( DockPanePosition position ) => null;

    public virtual string DockPaneAutoHideTab( DockPanePosition position ) => null;

    public virtual string DockPaneAutoHideFlyout( DockPanePosition position ) => null;

    public virtual string DockPaneHeader() => null;

    public virtual string DockPaneHeaderContent() => null;

    public virtual string DockPaneHeaderActions() => null;

    public virtual string DockPaneHeaderAction() => null;

    public virtual string DockPaneBody() => null;

    public virtual string DockPaneFooter() => null;

    public virtual string DockContent() => null;

    public virtual string DockPaneTabs() => null;

    public virtual string DockPaneTabsPosition( DockPanePosition position ) => null;

    public virtual string DockPaneTabPosition( DockPaneTabPosition position ) => null;

    public virtual string DockPaneTabsHost() => null;

    public virtual string DockPaneTab( bool active ) => null;

    public virtual string DockPaneTabLabel() => null;

    public virtual string DockPaneTabClose() => null;

    public virtual string DockLayoutCompass()
        => null;

    public virtual string DockLayoutCompassZone( DockZone zone, bool active )
        => null;

    public virtual string DockLayoutCompassZonePlacement( DockCompassZone zone )
        => null;

    public virtual string DockLayoutCompassZoneIcon()
        => null;

    public virtual string DockLayoutDragPreview()
        => null;

    public virtual string DockLayoutDropPreview()
        => null;

    public virtual string DockLayoutShellGuide( DockZone zone, bool active )
        => null;

    #endregion

    #region Container

    public abstract string Container( Breakpoint breakpoint );

    public abstract string ContainerFluid();

    #endregion

    #region Bar

    public abstract string Bar( BarMode mode );

    public abstract string BarInitial( BarMode mode, bool initial );

    public abstract string BarAlignment( BarMode mode, Alignment alignment );

    public abstract string BarThemeContrast( BarMode mode, ThemeContrast themeContrast );

    public abstract string BarBreakpoint( BarMode mode, Breakpoint breakpoint );

    public abstract string BarMode( BarMode mode );

    public abstract string BarItem( BarMode mode, bool hasDropdown );

    public abstract string BarItemActive( BarMode mode, bool active );

    public abstract string BarItemDisabled( BarMode mode, bool disabled );

    public abstract string BarItemHasDropdown( BarMode mode, bool hasDropdown );

    public abstract string BarLink( BarMode mode );

    public abstract string BarLinkDisabled( BarMode mode, bool disabled );

    public abstract string BarIcon( BarMode mode );

    public abstract string BarBrand( BarMode mode );

    public abstract string BarBrandToggler( BarMode mode );

    public abstract string BarToggler( BarMode mode, BarTogglerMode togglerMode );

    public abstract string BarTogglerCollapsed( BarMode mode, BarTogglerMode togglerMode, bool isShow );

    public abstract string BarMenu( BarMode mode );

    public abstract string BarMenuShow( BarMode mode, bool show );

    public abstract string BarStart( BarMode mode );

    public abstract string BarEnd( BarMode mode );

    public abstract string BarDropdown( BarMode mode, bool isBarDropDownSubmenu );

    public abstract string BarDropdownShow( BarMode mode, bool show );

    public abstract string BarDropdownToggle( BarMode mode, bool isBarDropDownSubmenu );

    public abstract string BarDropdownToggleDisabled( BarMode mode, bool isBarDropDownSubmenu, bool disabled );

    public abstract string BarDropdownToggleIcon( bool isToggleIconVisible );

    public virtual string BarDropdownToggleContent( BarMode mode ) => "b-bar-dropdown-toggle-content";

    public virtual string BarDropdownToggleContentText( BarMode mode ) => "b-bar-dropdown-toggle-content-text";

    public virtual string BarDropdownToggleContentIcon( BarMode mode ) => "b-bar-dropdown-toggle-content-icon";

    public abstract string BarDropdownToggleIconContainer( BarMode mode );

    public abstract string BarDropdownToggleIconLayer( BarMode mode );

    public abstract string BarDropdownToggleIconLayerVisible( BarMode mode, bool visible );

    public abstract string BarDropdownToggleIconLayerHiddenExpand( BarMode mode, bool hiddenExpand );

    public abstract string BarDropdownToggleIconLayerHiddenCollapse( BarMode mode, bool hiddenCollapse );

    public abstract string BarDropdownItem( BarMode mode );

    public abstract string BarDropdownItemDisabled( BarMode mode, bool disabled );

    public abstract string BarDropdownDivider( BarMode mode );

    public abstract string BarTogglerIcon( BarMode mode );

    public abstract string BarDropdownMenu( BarMode mode );

    public abstract string BarDropdownMenuVisible( BarMode mode, bool visible );

    public abstract string BarDropdownMenuRight( BarMode mode, bool rightAligned );

    public abstract string BarDropdownMenuContainer( BarMode mode );

    public virtual string BarDropdownMenuPositionStrategy( BarMode mode, DropdownPositionStrategy positionStrategy ) => ToDropdownPositionStrategy( positionStrategy );

    public abstract string BarCollapsed( BarMode mode, bool visible );

    public abstract string BarLabel( BarMode mode );

    #endregion

    #region Accordion

    public abstract string Accordion();

    public abstract string AccordionToggle();

    public abstract string AccordionToggleCollapsed( bool collapsed );

    public abstract string AccordionItem();

    public abstract string AccordionItemActive( bool active );

    public abstract string AccordionHeader();

    public abstract string AccordionBody();

    public abstract string AccordionBodyActive( bool active );

    public abstract string AccordionBodyContent( bool firstInAccordion, bool lastInAccordion );

    #endregion

    #region Collapse

    public abstract string Collapse();

    public abstract string CollapseActive( bool active );

    public abstract string CollapseHeader();

    public abstract string CollapseBody();

    public abstract string CollapseBodyActive( bool active );

    public abstract string CollapseBodyContent();

    #endregion

    #region Row

    public abstract string Row();

    public abstract string RowColumns( RowColumnsSize rowColumnsSize, RowColumnsDefinition rowColumnsDefinition );

    #endregion

    #region Column

    public abstract string Column( bool grid, bool hasSizes );

    public abstract string Column( bool grid, ColumnWidth columnWidth, Breakpoint breakpoint, bool offset );

    public abstract string Column( bool grid, IEnumerable<ColumnDefinition> columnDefinitions );

    #endregion

    #region Grid

    public abstract string Grid();

    public abstract string GridRows( GridRowsSize gridRows, GridRowsDefinition gridRowsDefinition );

    public abstract string GridColumns( GridColumnsSize gridColumns, GridColumnsDefinition gridColumnsDefinition );

    #endregion

    #region Display

    public abstract string Display( DisplayType displayType, DisplayDefinition displayDefinition );

    public virtual string Display( DisplayType displayType, IEnumerable<DisplayDefinition> displayDefinitions )
        => string.Join( " ", displayDefinitions.Select( displayDefinition => Display( displayType, displayDefinition ) ) );

    #endregion

    #region Alert

    public abstract string Alert();

    public abstract string AlertColor( Color color );

    public abstract string AlertDismisable( bool dismissable );

    public abstract string AlertFade( bool dismissable );

    public abstract string AlertShow( bool dismissable, bool visible );

    public abstract string AlertHasMessage( bool hasMessage );

    public abstract string AlertHasDescription( bool hasDescription );

    public abstract string AlertMessage();

    public abstract string AlertDescription();

    #endregion

    #region Modal

    public abstract string Modal();

    public abstract string ModalFade( bool showing, bool hiding );

    public abstract string ModalVisible( bool visible );

    public abstract string ModalSize( ModalSize modalSize );

    public abstract string ModalCentered( bool centered );

    public abstract string ModalBackdrop();

    public abstract string ModalBackdropFade();

    public abstract string ModalBackdropVisible( bool visible );

    public abstract string ModalContent( bool dialog );

    public abstract string ModalContentSize( ModalSize modalSize );

    public abstract string ModalContentCentered( bool centered );

    public abstract string ModalContentScrollable( bool scrollable );

    public abstract string ModalBody();

    public abstract string ModalHeader();

    public abstract string ModalFooter();

    public abstract string ModalTitle();

    #endregion

    #region Offcanvas

    public abstract string Offcanvas();

    public abstract string OffcanvasSize( OffcanvasSize offcanvasSize );

    public abstract string OffcanvasPlacement( Placement placement, bool visible );

    public abstract string OffcanvasFade( bool showing, bool hiding );

    public abstract string OffcanvasVisible( bool visible );

    public abstract string OffcanvasHeader();

    public abstract string OffcanvasFooter();

    public abstract string OffcanvasBody();

    public abstract string OffcanvasBackdrop();

    public abstract string OffcanvasBackdropFade( bool showing, bool hiding );

    public abstract string OffcanvasBackdropVisible( bool visible );

    #endregion

    #region Toast

    public abstract string Toast();

    public abstract string ToastAnimated( bool animated );

    public abstract string ToastFade( bool visible, bool showing, bool hiding );

    public abstract string ToastVisible( bool visible );

    public abstract string ToastHeader();

    public abstract string ToastBody();

    public abstract string Toaster();

    public abstract string ToasterPlacement( ToasterPlacement placement );

    public abstract string ToasterPlacementStrategy( ToasterPlacementStrategy placementStrategy );

    #endregion

    #region Pagination

    public abstract string Pagination();

    public abstract string PaginationSize( Size size );

    public abstract string PaginationAlignment( Alignment alignment );

    public abstract string PaginationBackgroundColor( Background background );

    public abstract string PaginationItem();

    public abstract string PaginationItemActive( bool active );

    public abstract string PaginationItemDisabled( bool disabled );

    public abstract string PaginationLink();

    public abstract string PaginationLinkSize( Size size );

    public abstract string PaginationLinkActive( bool active );

    public abstract string PaginationLinkDisabled( bool disabled );

    #endregion

    #region Progress

    public abstract string Progress();

    public abstract string ProgressSize( Size size );

    public abstract string ProgressColor( Color color );

    public abstract string ProgressStriped( bool stripped );

    public abstract string ProgressAnimated( bool animated );

    public abstract string ProgressIndeterminate( bool indeterminate );

    public abstract string ProgressWidth( int width );

    public abstract string ProgressBar();

    public abstract string ProgressBarSize( Size size );

    public abstract string ProgressBarColor( Color color );

    public abstract string ProgressBarStriped( bool striped );

    public abstract string ProgressBarAnimated( bool animated );

    public abstract string ProgressBarIndeterminate( bool indeterminate );

    public abstract string ProgressBarWidth( int width );

    #endregion

    #region PageProgress

    public abstract string PageProgress();

    public abstract string PageProgressActive( bool visible );

    public abstract string PageProgressIndicator();

    public abstract string PageProgressIndicatorColor( Color color );

    public abstract string PageProgressIndicatorIndeterminate( bool indeterminate );

    #endregion

    #region Chart

    public abstract string Chart();

    #endregion

    #region Colors

    public abstract string BackgroundColor( Background background );

    #endregion

    #region Table

    public abstract string Table();

    public abstract string TableFullWidth( bool fullWidth );

    public abstract string TableStriped( bool striped );

    public abstract string TableHoverable( bool hoverable );

    public abstract string TableBordered( bool bordered );

    public abstract string TableNarrow( bool narrow );

    public abstract string TableBorderless( bool borderless );

    public abstract string TableHeader();

    public abstract string TableHeaderThemeContrast( ThemeContrast themeContrast );

    public abstract string TableHeaderCell();

    public abstract string TableHeaderCellCursor( Cursor cursor );

    public abstract string TableHeaderCellFixed( TableColumnFixedPosition fixedPosition );

    public abstract string TableFooter();

    public abstract string TableBody();

    public abstract string TableRow( bool striped, bool hoverable );

    public abstract string TableRowColor( Color color );

    public abstract string TableRowHoverCursor( Cursor cursor );

    public abstract string TableRowIsSelected( bool selected );

    public abstract string TableRowHeader();

    public abstract string TableRowHeaderFixed( TableColumnFixedPosition fixedPosition );

    public abstract string TableRowCell();

    public abstract string TableRowCellColor( Color color );

    public abstract string TableRowCellFixed( TableColumnFixedPosition fixedPosition );

    public abstract string TableRowGroup( bool expanded );

    public abstract string TableRowGroupCell();

    public abstract string TableRowGroupIndentCell();

    public abstract string TableResponsive( bool responsive );

    public abstract string TableFixedHeader( bool fixedHeader );

    public abstract string TableFixedColumns( bool fixedColumns );

    public abstract string TableResponsiveMode( TableResponsiveMode responsiveMode );

    public abstract string TableCaption();

    public abstract string TableCaptionSide( TableCaptionSide side );

    #endregion

    #region Badge

    public abstract string Badge();

    public abstract string BadgeColor( Color color, bool subtle );

    public abstract string BadgePill( bool pill );

    public abstract string BadgeClose();

    public abstract string BadgeCloseColor( Color color, bool subtle );

    #endregion

    #region Media

    public abstract string Media();

    public abstract string MediaLeft();

    public abstract string MediaRight();

    public abstract string MediaBody();

    #endregion

    #region Text

    public abstract string TextColor( TextColor textColor );

    public abstract string TextAlignment( TextAlignment textAlignment );

    public abstract string TextTransform( TextTransform textTransform );

    public abstract string TextDecoration( TextDecoration textDecoration );

    public abstract string TextWeight( TextWeight textWeight );

    public abstract string TextOverflow( TextOverflow textOverflow );

    public abstract string TextSize( TextSizeType textSizeType, TextSizeDefinition textSizeDefinition );

    public abstract string TextItalic( bool italic );

    #endregion

    #region Kbd

    public abstract string Kbd();

    #endregion

    #region Code

    public abstract string Code();

    #endregion

    #region Heading

    public abstract string HeadingSize( HeadingSize headingSize );

    #endregion

    #region DisplayHeading

    public abstract string DisplayHeadingSize( DisplayHeadingSize displayHeadingSize );

    #endregion

    #region Lead

    public abstract string Lead();

    #endregion

    #region Paragraph

    public abstract string Paragraph();

    public abstract string ParagraphColor( TextColor textColor );

    #endregion

    #region Blockquote

    public abstract string Blockquote();

    public abstract string BlockquoteFooter();

    #endregion

    #region Figure

    public abstract string Figure();

    public abstract string FigureSize( FigureSize figureSize );

    public abstract string FigureImage();

    public abstract string FigureImageRounded( bool rounded );

    public abstract string FigureCaption();

    #endregion

    #region Image

    public abstract string Image();

    public abstract string ImageFluid( bool fluid );

    #endregion

    #region Breadcrumb

    public abstract string Breadcrumb();

    public abstract string BreadcrumbItem();

    public abstract string BreadcrumbItemActive( bool active );

    public abstract string BreadcrumbLink();

    #endregion

    #region Tooltip

    public abstract string Tooltip();

    public abstract string TooltipContent();

    public abstract string TooltipSurface();

    public abstract string TooltipArrow();

    public abstract string TooltipPlacement( TooltipPlacement tooltipPlacement );

    public abstract string TooltipMultiline( bool multiline );

    public abstract string TooltipAlwaysActive( bool alwaysActive );

    public abstract string TooltipFade( bool fade );

    public abstract string TooltipInline( bool inline );

    #endregion

    #region Skeleton

    public abstract string Skeleton();

    public abstract string SkeletonAnimation( SkeletonAnimation animation );

    public abstract string SkeletonItem();

    #endregion

    #region Divider

    public abstract string Divider();

    public abstract string DividerType( DividerType dividerType );

    #endregion

    #region Link

    public abstract string Link();

    public abstract string LinkActive( bool active );

    public abstract string LinkUnstyled( bool unstyled );

    public abstract string LinkStretched( bool stretched );

    public abstract string LinkDisabled( bool disabled );

    #endregion

    #region States

    public abstract string Show();

    public abstract string Fade();

    public abstract string Active();

    public abstract string Disabled();

    public abstract string Collapsed();

    #endregion

    #region Spacing

    public abstract string Spacing( Spacing spacing, SpacingSize spacingSize, Side side, Breakpoint breakpoint );

    public abstract string Spacing( Spacing spacing, SpacingSize spacingSize, IEnumerable<(Side side, Breakpoint breakpoint)> rules );

    #endregion

    #region Gap

    public abstract string Gap( GapSize gapSize, GapSide gapSide );

    public abstract string Gap( GapSize gapSize, IEnumerable<GapSide> rules );

    #endregion

    #region Gutter

    public abstract string Gutter( GutterSize gutterSize, GutterSide gutterSide, Breakpoint breakpoint );

    public abstract string Gutter( GutterSize gutterSize, IEnumerable<(GutterSide, Breakpoint)> rules );

    #endregion

    #region Borders

    public abstract string Border( BorderSize borderSize, BorderDefinition borderDefinition );

    public abstract string Border( BorderSize borderSize, IEnumerable<BorderDefinition> rules );

    public virtual string BorderRadius( BorderRadius borderRadius )
        => ToBorderRadius( borderRadius );

    #endregion

    #region Flex

    public abstract string Flex( FlexType flexType );

    public abstract string Flex( FlexDefinition flexDefinition );

    public abstract string Flex( FlexRule flexRule );

    #endregion

    #region Sizing

    public abstract string Sizing( SizingType sizingType, SizingSize sizingSize, SizingDefinition sizingDefinition );

    public abstract string Sizing( SizingType sizingType, SizingSize sizingSize, IEnumerable<SizingDefinition> rules );

    #endregion

    #region Float

    public virtual string Float( Float @float ) => $"float-{ToFloat( @float )}";

    public virtual string Clearfix() => "clearfix";

    #endregion

    #region Visibility

    public abstract string Visibility( Visibility visibility );

    #endregion

    #region VerticalAlignment

    public abstract string VerticalAlignment( VerticalAlignment verticalAlignment );

    #endregion

    #region ZIndex

    public virtual string ZIndex( ZIndex zIndex ) => null;

    #endregion

    #region Shadow

    public abstract string Shadow( Shadow shadow );

    #endregion

    #region Overflow

    public abstract string Overflow( OverflowType overflowType, OverflowType secondOverflowType );

    #endregion

    #region Position

    public abstract string Position( PositionType positionType, PositionEdgeType edgeType, int edgeOffset, PositionTranslateType translateType );

    public abstract string Position( PositionType positionType, IEnumerable<(PositionEdgeType edgeType, int edgeOffset)> edges, PositionTranslateType translateType );

    #endregion

    #region ObjectFit

    public abstract string ObjectFit( ObjectFitType objectFitType, ObjectFitDefinition objectFitDefinition );

    #endregion

    #region Custom

    public virtual string Casing( CharacterCasing characterCasing ) => $"b-character-casing-{ToCharacterCasing( characterCasing )}";

    #endregion

    #region Elements

    public abstract string UnorderedList();

    public abstract string UnorderedListUnstyled( bool unstyled );

    public abstract string OrderedList();

    public abstract string OrderedListUnstyled( bool unstyled );

    public abstract string OrderedListType( OrderedListType orderedListType );

    public abstract string DescriptionList();

    public abstract string DescriptionListTerm();

    public abstract string DescriptionListDefinition();

    #endregion

    #region Class merging

    public virtual string MergeClasses( string classNames ) => classNames;

    #endregion

    #region Helpers

    protected static string BuildInputAppearanceClasses( string prefix, InputAppearanceOptions appearance )
    {
        if ( appearance == default )
        {
            return null;
        }

        var border = appearance.Border switch
        {
            InputBorder.Outlined => $"{prefix}-outlined",
            InputBorder.Underlined => $"{prefix}-underlined",
            InputBorder.Borderless => $"{prefix}-borderless",
            _ => null,
        };

        var surface = appearance.Surface switch
        {
            InputSurface.Filled => $"{prefix}-filled",
            InputSurface.Transparent => $"{prefix}-transparent",
            _ => null,
        };

        var shape = appearance.Shape switch
        {
            InputShape.Square => $"{prefix}-square",
            InputShape.Rounded => $"{prefix}-rounded",
            InputShape.Pill => $"{prefix}-pill",
            _ => null,
        };

        return string.Join( ' ', new[] { border, surface, shape }.Where( x => x is not null ) );
    }

    #endregion

    #region Enums

    public virtual string ToSize( Size size )
    {
        return size switch
        {
            Blazorise.Size.ExtraSmall => "xs",
            Blazorise.Size.Small => "sm",
            Blazorise.Size.Medium => "md",
            Blazorise.Size.Large => "lg",
            Blazorise.Size.ExtraLarge => "xl",
            _ => null,
        };
    }

    public virtual string ToBreakpoint( Breakpoint breakpoint )
    {
        return breakpoint switch
        {
            Blazorise.Breakpoint.Mobile or Blazorise.Breakpoint.ExtraSmall => "xs",
            Blazorise.Breakpoint.Tablet or Blazorise.Breakpoint.Small => "sm",
            Blazorise.Breakpoint.Desktop or Blazorise.Breakpoint.Medium => "md",
            Blazorise.Breakpoint.Widescreen or Blazorise.Breakpoint.Large => "lg",
            Blazorise.Breakpoint.FullHD or Blazorise.Breakpoint.ExtraLarge => "xl",
            Blazorise.Breakpoint.QuadHD or Blazorise.Breakpoint.ExtraExtraLarge => "xxl",
            _ => null,
        };
    }

    public virtual string ToColor( Color color )
    {
        return color?.Name;
    }

    public virtual string ToBackground( Background background )
    {
        return background?.Name;
    }

    public virtual string ToTextColor( TextColor textColor )
    {
        return textColor?.Name;
    }

    public virtual string ToThemeContrast( ThemeContrast themeContrast )
    {
        return themeContrast switch
        {
            Blazorise.ThemeContrast.Light => "light",
            Blazorise.ThemeContrast.Dark => "dark",
            _ => null,
        };
    }

    public virtual string ToFloat( Float @float )
    {
        return @float switch
        {
            Blazorise.Float.Start => "left",
            Blazorise.Float.End => "right",
            _ => null,
        };
    }

    public virtual string ToBorderRadius( BorderRadius borderRadius )
    {
        return borderRadius switch
        {
            Blazorise.BorderRadius.Rounded => "rounded",
            Blazorise.BorderRadius.RoundedTop => "rounded-top",
            Blazorise.BorderRadius.RoundedEnd => "rounded-right",
            Blazorise.BorderRadius.RoundedBottom => "rounded-bottom",
            Blazorise.BorderRadius.RoundedStart => "rounded-left",
            Blazorise.BorderRadius.RoundedCircle => "rounded-circle",
            Blazorise.BorderRadius.RoundedPill => "rounded-pill",
            Blazorise.BorderRadius.RoundedZero => "rounded-0",
            _ => null,
        };
    }

    public virtual string ToSpacing( Spacing spacing )
    {
        return spacing switch
        {
            Blazorise.Spacing.Margin => "m",
            Blazorise.Spacing.Padding => "p",
            _ => null,
        };
    }

    public virtual string ToSide( Side side )
    {
        return side switch
        {
            Blazorise.Side.Top => "t",
            Blazorise.Side.Bottom => "b",
            Blazorise.Side.Start => "l",
            Blazorise.Side.End => "r",
            Blazorise.Side.X => "x",
            Blazorise.Side.Y => "y",
            _ => null,
        };
    }

    public virtual string ToGapSide( GapSide gapSide )
    {
        return gapSide switch
        {
            Blazorise.GapSide.X => "x",
            Blazorise.GapSide.Y => "y",
            _ => null,
        };
    }

    public virtual string ToGutterSide( GutterSide gutterSide )
    {
        return gutterSide switch
        {
            Blazorise.GutterSide.X => "x",
            Blazorise.GutterSide.Y => "y",
            _ => null,
        };
    }

    public virtual string ToAlignment( Alignment alignment )
    {
        return alignment switch
        {
            Blazorise.Alignment.Start => "start",
            Blazorise.Alignment.Center => "center",
            Blazorise.Alignment.End => "end",
            _ => null,
        };
    }

    public virtual string ToTextAlignment( TextAlignment textAlignment )
    {
        return textAlignment switch
        {
            Blazorise.TextAlignment.Start => "left",
            Blazorise.TextAlignment.Center => "center",
            Blazorise.TextAlignment.End => "right",
            Blazorise.TextAlignment.Justified => "justify",
            _ => null,
        };
    }

    public virtual string ToTextTransform( TextTransform textTransform )
    {
        return textTransform switch
        {
            Blazorise.TextTransform.Lowercase => "lowercase",
            Blazorise.TextTransform.Uppercase => "uppercase",
            Blazorise.TextTransform.Capitalize => "capitalize",
            _ => null,
        };
    }

    public virtual string ToTextDecoration( TextDecoration textDecoration )
    {
        return textDecoration switch
        {
            Blazorise.TextDecoration.None => "none",
            Blazorise.TextDecoration.Underline => "underline",
            Blazorise.TextDecoration.Overline => "overline",
            Blazorise.TextDecoration.LineThrough => "line-through",
            Blazorise.TextDecoration.Inherit => "inherit",
            _ => null,
        };
    }

    public virtual string ToTextWeight( TextWeight textWeight )
    {
        return textWeight switch
        {
            Blazorise.TextWeight.Normal => "normal",
            Blazorise.TextWeight.SemiBold => "semibold",
            Blazorise.TextWeight.Bold => "bold",
            Blazorise.TextWeight.Light => "light",
            _ => null,
        };
    }

    public virtual string ToTextOverflow( TextOverflow textOverflow )
    {
        return textOverflow switch
        {
            Blazorise.TextOverflow.Wrap => "wrap",
            Blazorise.TextOverflow.NoWrap => "nowrap",
            Blazorise.TextOverflow.Truncate => "truncate",
            _ => null,
        };
    }

    public virtual string ToTextSizeType( TextSizeType textSizeType )
    {
        return textSizeType switch
        {
            Blazorise.TextSizeType.ExtraSmall => "xs",
            Blazorise.TextSizeType.Small => "sm",
            Blazorise.TextSizeType.Medium => "md",
            Blazorise.TextSizeType.Large => "lg",
            Blazorise.TextSizeType.ExtraLarge => "xl",
            Blazorise.TextSizeType.Heading1 => "1",
            Blazorise.TextSizeType.Heading2 => "2",
            Blazorise.TextSizeType.Heading3 => "3",
            Blazorise.TextSizeType.Heading4 => "4",
            Blazorise.TextSizeType.Heading5 => "5",
            Blazorise.TextSizeType.Heading6 => "6",
            _ => null,
        };
    }

    public virtual string ToColumnWidth( ColumnWidth columnWidth )
    {
        return columnWidth switch
        {
            Blazorise.ColumnWidth.Is1 => "1",
            Blazorise.ColumnWidth.Is2 => "2",
            Blazorise.ColumnWidth.Is3 or Blazorise.ColumnWidth.Quarter => "3",
            Blazorise.ColumnWidth.Is4 or Blazorise.ColumnWidth.Third => "4",
            Blazorise.ColumnWidth.Is5 => "5",
            Blazorise.ColumnWidth.Is6 or Blazorise.ColumnWidth.Half => "6",
            Blazorise.ColumnWidth.Is7 => "7",
            Blazorise.ColumnWidth.Is8 => "8",
            Blazorise.ColumnWidth.Is9 => "9",
            Blazorise.ColumnWidth.Is10 => "10",
            Blazorise.ColumnWidth.Is11 => "11",
            Blazorise.ColumnWidth.Is12 or Blazorise.ColumnWidth.Full => "12",
            Blazorise.ColumnWidth.Auto => "auto",
            _ => null,
        };
    }

    public virtual string ToRowColumnsSize( RowColumnsSize rowColumnsSize )
    {
        return rowColumnsSize switch
        {
            Blazorise.RowColumnsSize.Are1 => "1",
            Blazorise.RowColumnsSize.Are2 => "2",
            Blazorise.RowColumnsSize.Are3 => "3",
            Blazorise.RowColumnsSize.Are4 => "4",
            Blazorise.RowColumnsSize.Are5 => "5",
            Blazorise.RowColumnsSize.Are6 => "6",
            _ => null,
        };
    }

    public virtual string ToGridRowsSize( GridRowsSize gridRowsSize )
    {
        return gridRowsSize switch
        {
            Blazorise.GridRowsSize.Are1 => "1",
            Blazorise.GridRowsSize.Are2 => "2",
            Blazorise.GridRowsSize.Are3 => "3",
            Blazorise.GridRowsSize.Are4 => "4",
            Blazorise.GridRowsSize.Are5 => "5",
            Blazorise.GridRowsSize.Are6 => "6",
            _ => null,
        };
    }

    public virtual string ToGridColumnsSize( GridColumnsSize gridColumnsSize )
    {
        return gridColumnsSize switch
        {
            Blazorise.GridColumnsSize.Are1 => "1",
            Blazorise.GridColumnsSize.Are2 => "2",
            Blazorise.GridColumnsSize.Are3 => "3",
            Blazorise.GridColumnsSize.Are4 => "4",
            Blazorise.GridColumnsSize.Are5 => "5",
            Blazorise.GridColumnsSize.Are6 => "6",
            Blazorise.GridColumnsSize.Are7 => "7",
            Blazorise.GridColumnsSize.Are8 => "8",
            Blazorise.GridColumnsSize.Are9 => "9",
            Blazorise.GridColumnsSize.Are10 => "10",
            Blazorise.GridColumnsSize.Are11 => "11",
            Blazorise.GridColumnsSize.Are12 => "12",
            _ => null,
        };
    }

    public virtual string ToFlexType( FlexType flexType )
    {
        return flexType switch
        {
            Blazorise.FlexType.Flex => "flex",
            Blazorise.FlexType.InlineFlex => "inline-flex",
            _ => null,
        };
    }

    public virtual string ToDisplayType( DisplayType displayType )
    {
        return displayType switch
        {
            Blazorise.DisplayType.None => "none",
            Blazorise.DisplayType.Block => "block",
            Blazorise.DisplayType.Inline => "inline",
            Blazorise.DisplayType.InlineBlock => "inline-block",
            Blazorise.DisplayType.Flex => "flex",
            Blazorise.DisplayType.InlineFlex => "inline-flex",
            Blazorise.DisplayType.Table => "table",
            Blazorise.DisplayType.TableRow => "table-row",
            Blazorise.DisplayType.TableCell => "table-cell",
            _ => null,
        };
    }

    public virtual string ToDisplayDirection( DisplayDirection displayDirection )
    {
        return displayDirection switch
        {
            DisplayDirection.Row => "row",
            DisplayDirection.Column => "column",
            DisplayDirection.ReverseRow => "row-reverse",
            DisplayDirection.ReverseColumn => "column-reverse",
            _ => null,
        };
    }

    public virtual string ToModalSize( ModalSize modalSize )
    {
        return modalSize switch
        {
            Blazorise.ModalSize.Small => "sm",
            Blazorise.ModalSize.Large => "lg",
            Blazorise.ModalSize.ExtraLarge => "xl",
            _ => null,
        };
    }

    public virtual string ToOffcanvasSize( OffcanvasSize offcanvasSize )
    {
        return offcanvasSize switch
        {
            Blazorise.OffcanvasSize.Small => "sm",
            Blazorise.OffcanvasSize.Large => "lg",
            Blazorise.OffcanvasSize.ExtraLarge => "xl",
            Blazorise.OffcanvasSize.Fullscreen => "fullscreen",
            _ => null,
        };
    }

    public virtual string ToSpacingSize( SpacingSize spacingSize )
    {
        return spacingSize switch
        {
            Blazorise.SpacingSize.Is0 => "0",
            Blazorise.SpacingSize.Is1 => "1",
            Blazorise.SpacingSize.Is2 => "2",
            Blazorise.SpacingSize.Is3 => "3",
            Blazorise.SpacingSize.Is4 => "4",
            Blazorise.SpacingSize.Is5 => "5",
            Blazorise.SpacingSize.IsAuto => "auto",
            _ => null,
        };
    }

    public virtual string ToGapSize( GapSize gapSize )
    {
        return gapSize switch
        {
            Blazorise.GapSize.Is0 => "0",
            Blazorise.GapSize.Is1 => "1",
            Blazorise.GapSize.Is2 => "2",
            Blazorise.GapSize.Is3 => "3",
            Blazorise.GapSize.Is4 => "4",
            Blazorise.GapSize.Is5 => "5",
            _ => null,
        };
    }

    public virtual string ToGutterSize( GutterSize gutterSize )
    {
        return gutterSize switch
        {
            Blazorise.GutterSize.Is0 => "0",
            Blazorise.GutterSize.Is1 => "1",
            Blazorise.GutterSize.Is2 => "2",
            Blazorise.GutterSize.Is3 => "3",
            Blazorise.GutterSize.Is4 => "4",
            Blazorise.GutterSize.Is5 => "5",
            _ => null,
        };
    }

    public virtual string ToScreenreader( Screenreader screenreader )
    {
        return screenreader switch
        {
            Blazorise.Screenreader.Only => "sr-only",
            Blazorise.Screenreader.OnlyFocusable => "sr-only-focusable",
            _ => null,
        };
    }

    public virtual string ToHeadingSize( HeadingSize headingSize )
    {
        return headingSize switch
        {
            Blazorise.HeadingSize.Is1 => "1",
            Blazorise.HeadingSize.Is2 => "2",
            Blazorise.HeadingSize.Is3 => "3",
            Blazorise.HeadingSize.Is4 => "4",
            Blazorise.HeadingSize.Is5 => "5",
            Blazorise.HeadingSize.Is6 => "6",
            _ => null,
        };
    }

    public virtual string ToDisplayHeadingSize( DisplayHeadingSize displayHeadingSize )
    {
        return displayHeadingSize switch
        {
            Blazorise.DisplayHeadingSize.Is1 => "1",
            Blazorise.DisplayHeadingSize.Is2 => "2",
            Blazorise.DisplayHeadingSize.Is3 => "3",
            Blazorise.DisplayHeadingSize.Is4 => "4",
            _ => null,
        };
    }

    public virtual string ToJumbotronTitleSize( JumbotronTitleSize jumbotronTitleSize )
    {
        return jumbotronTitleSize switch
        {
            Blazorise.JumbotronTitleSize.Is1 => "1",
            Blazorise.JumbotronTitleSize.Is2 => "2",
            Blazorise.JumbotronTitleSize.Is3 => "3",
            Blazorise.JumbotronTitleSize.Is4 => "4",
            _ => null,
        };
    }

    public virtual string ToPlacement( Placement placement )
    {
        return placement switch
        {
            Blazorise.Placement.Bottom => "bottom",
            Blazorise.Placement.Start => "left",
            Blazorise.Placement.End => "right",
            _ => "top",
        };
    }

    public virtual string ToTooltipPlacement( TooltipPlacement tooltipPlacement )
    {
        return tooltipPlacement switch
        {
            Blazorise.TooltipPlacement.Bottom => "bottom",
            Blazorise.TooltipPlacement.BottomStart => "bottom-start",
            Blazorise.TooltipPlacement.BottomEnd => "bottom-end",
            Blazorise.TooltipPlacement.Left => "left",
            Blazorise.TooltipPlacement.LeftStart => "left-start",
            Blazorise.TooltipPlacement.LeftEnd => "left-end",
            Blazorise.TooltipPlacement.Right => "right",
            Blazorise.TooltipPlacement.RightStart => "right-start",
            Blazorise.TooltipPlacement.RightEnd => "right-end",
            Blazorise.TooltipPlacement.TopStart => "top-start",
            Blazorise.TooltipPlacement.TopEnd => "top-end",
            _ => "top",
        };
    }

    public virtual string ToValidationStatus( ValidationStatus validationStatus )
    {
        return validationStatus switch
        {
            Blazorise.ValidationStatus.Success => "is-valid",
            Blazorise.ValidationStatus.Warning => "is-warning",
            Blazorise.ValidationStatus.Error => "is-invalid",
            _ => null,
        };
    }

    public virtual string ToCursor( Cursor cursor )
    {
        return cursor switch
        {
            Blazorise.Cursor.Pointer => "pointer",
            _ => null,
        };
    }

    public virtual string ToFigureSize( FigureSize figureSize )
    {
        return figureSize switch
        {
            Blazorise.FigureSize.Is16x16 => "16x16",
            Blazorise.FigureSize.Is24x24 => "24x24",
            Blazorise.FigureSize.Is32x32 => "32x32",
            Blazorise.FigureSize.Is48x48 => "48x48",
            Blazorise.FigureSize.Is64x64 => "64x64",
            Blazorise.FigureSize.Is96x96 => "96x96",
            Blazorise.FigureSize.Is128x128 => "128x128",
            Blazorise.FigureSize.Is256x256 => "256x256",
            Blazorise.FigureSize.Is512x512 => "512x512",
            _ => null,
        };
    }

    public virtual string ToCharacterCasing( CharacterCasing characterCasing )
    {
        return characterCasing switch
        {
            CharacterCasing.Upper => "upper",
            CharacterCasing.Lower => "lower",
            CharacterCasing.Title => "title",
            _ => null,
        };
    }

    public virtual string ToDividerType( DividerType dividerType )
    {
        return dividerType switch
        {
            Blazorise.DividerType.Dashed => "dashed",
            Blazorise.DividerType.Dotted => "dotted",
            Blazorise.DividerType.TextContent => "text",
            _ => "solid",
        };
    }

    public virtual string ToBarMode( BarMode mode )
    {
        return mode switch
        {
            Blazorise.BarMode.Horizontal => "horizontal",
            Blazorise.BarMode.VerticalPopout => "vertical-popout",
            Blazorise.BarMode.VerticalInline => "vertical-inline",
            Blazorise.BarMode.VerticalSmall => "vertical-small",
            _ => null,
        };
    }

    public virtual string ToBarCollapsedMode( BarCollapseMode collapseMode )
    {
        return collapseMode switch
        {
            BarCollapseMode.Hide => "hide",
            BarCollapseMode.Small => "small",
            _ => null,
        };
    }

    public virtual string ToBorderSide( BorderSide borderSide )
    {
        return borderSide switch
        {
            Blazorise.BorderSide.Bottom => "bottom",
            Blazorise.BorderSide.Start => "left",
            Blazorise.BorderSide.End => "right",
            _ => "top",
        };
    }

    public virtual string ToBorderSize( BorderSize borderSize )
    {
        return borderSize switch
        {
            Blazorise.BorderSize.Is5 => "5",
            Blazorise.BorderSize.Is4 => "4",
            Blazorise.BorderSize.Is3 => "3",
            Blazorise.BorderSize.Is2 => "2",
            Blazorise.BorderSize.Is1 => "1",
            Blazorise.BorderSize.Is0 => "0",
            _ => "0",
        };
    }

    public virtual string ToBorderColor( BorderColor borderColor )
    {
        return borderColor.Name;
    }

    public virtual string ToDirection( FlexDirection direction )
    {
        return direction switch
        {
            Blazorise.FlexDirection.Row => "row",
            Blazorise.FlexDirection.ReverseRow => "row-reverse",
            Blazorise.FlexDirection.Column => "column",
            Blazorise.FlexDirection.ReverseColumn => "column-reverse",
            _ => null,
        };
    }

    public virtual string ToJustifyContent( JustifyContent justifyContent )
    {
        return justifyContent switch
        {
            Blazorise.JustifyContent.Start => "justify-content-start",
            Blazorise.JustifyContent.End => "justify-content-end",
            Blazorise.JustifyContent.Center => "justify-content-center",
            Blazorise.JustifyContent.Between => "justify-content-between",
            Blazorise.JustifyContent.Around => "justify-content-around",
            _ => null,
        };
    }

    public virtual string ToJustifyContent( FlexJustifyContent justifyContent )
    {
        return justifyContent switch
        {
            Blazorise.FlexJustifyContent.Start => "start",
            Blazorise.FlexJustifyContent.End => "end",
            Blazorise.FlexJustifyContent.Center => "center",
            Blazorise.FlexJustifyContent.Between => "between",
            Blazorise.FlexJustifyContent.Around => "around",
            _ => null,
        };
    }

    public virtual string ToAlignItems( FlexAlignItems alignItems )
    {
        return alignItems switch
        {
            Blazorise.FlexAlignItems.Start => "start",
            Blazorise.FlexAlignItems.End => "end",
            Blazorise.FlexAlignItems.Center => "center",
            Blazorise.FlexAlignItems.Baseline => "baseline",
            Blazorise.FlexAlignItems.Stretch => "stretch",
            _ => null,
        };
    }

    public virtual string ToAlignSelf( FlexAlignSelf alignSelf )
    {
        return alignSelf switch
        {
            Blazorise.FlexAlignSelf.Auto => "auto",
            Blazorise.FlexAlignSelf.Start => "start",
            Blazorise.FlexAlignSelf.End => "end",
            Blazorise.FlexAlignSelf.Center => "center",
            Blazorise.FlexAlignSelf.Baseline => "baseline",
            Blazorise.FlexAlignSelf.Stretch => "stretch",
            _ => null,
        };
    }

    public virtual string ToAlignContent( FlexAlignContent alignContent )
    {
        return alignContent switch
        {
            Blazorise.FlexAlignContent.Start => "start",
            Blazorise.FlexAlignContent.End => "end",
            Blazorise.FlexAlignContent.Center => "center",
            Blazorise.FlexAlignContent.Between => "between",
            Blazorise.FlexAlignContent.Around => "around",
            Blazorise.FlexAlignContent.Stretch => "stretch",
            _ => null,
        };
    }

    public virtual string ToGrowShrink( FlexGrowShrink growShrink )
    {
        return growShrink switch
        {
            Blazorise.FlexGrowShrink.Grow => "grow",
            Blazorise.FlexGrowShrink.Shrink => "shrink",
            _ => null,
        };
    }

    public virtual string ToGrowShrinkSize( FlexGrowShrinkSize growShrinkSize )
    {
        return growShrinkSize switch
        {
            Blazorise.FlexGrowShrinkSize.Is0 => "0",
            Blazorise.FlexGrowShrinkSize.Is1 => "1",
            _ => null,
        };
    }

    public virtual string ToBasisSize( FlexBasisSize basisSize )
    {
        return basisSize switch
        {
            Blazorise.FlexBasisSize.Is0 => "0",
            Blazorise.FlexBasisSize.Auto => "auto",
            Blazorise.FlexBasisSize.Full => "full",
            _ => null,
        };
    }

    public virtual string ToWrap( FlexWrap wrap )
    {
        return wrap switch
        {
            Blazorise.FlexWrap.Wrap => "wrap",
            Blazorise.FlexWrap.ReverseWrap => "wrap-reverse",
            Blazorise.FlexWrap.NoWrap => "nowrap",
            _ => null,
        };
    }

    public virtual string ToOrder( FlexOrder order )
    {
        return order switch
        {
            Blazorise.FlexOrder.Is0 => "0",
            Blazorise.FlexOrder.Is1 => "1",
            Blazorise.FlexOrder.Is2 => "2",
            Blazorise.FlexOrder.Is3 => "3",
            Blazorise.FlexOrder.Is4 => "4",
            Blazorise.FlexOrder.Is5 => "5",
            Blazorise.FlexOrder.Is6 => "6",
            Blazorise.FlexOrder.Is7 => "7",
            Blazorise.FlexOrder.Is8 => "8",
            Blazorise.FlexOrder.Is9 => "9",
            Blazorise.FlexOrder.Is10 => "10",
            Blazorise.FlexOrder.Is11 => "11",
            Blazorise.FlexOrder.Is12 => "12",
            _ => null,
        };
    }

    public virtual string ToSizingType( SizingType sizingType )
    {
        return sizingType switch
        {
            Blazorise.SizingType.Width => "w",
            Blazorise.SizingType.Height => "h",
            _ => null,
        };
    }

    public virtual string ToSizingSize( SizingSize sizingSize )
    {
        return sizingSize switch
        {
            Blazorise.SizingSize.Is25 => "25",
            Blazorise.SizingSize.Is33 => "33",
            Blazorise.SizingSize.Is50 => "50",
            Blazorise.SizingSize.Is66 => "66",
            Blazorise.SizingSize.Is75 => "75",
            Blazorise.SizingSize.Is100 => "100",
            Blazorise.SizingSize.Auto => "auto",
            _ => null,
        };
    }

    public virtual string ToVerticalAlignment( VerticalAlignment verticalAlignment )
    {
        return verticalAlignment switch
        {
            Blazorise.VerticalAlignment.Baseline => "baseline",
            Blazorise.VerticalAlignment.Top => "top",
            Blazorise.VerticalAlignment.Middle => "middle",
            Blazorise.VerticalAlignment.Bottom => "bottom",
            Blazorise.VerticalAlignment.TextTop => "text-top",
            Blazorise.VerticalAlignment.TextBottom => "text-bottom",
            _ => null,
        };
    }

    public virtual string ToShadow( Shadow shadow )
    {
        return shadow switch
        {
            Blazorise.Shadow.Remove => "none",
            Blazorise.Shadow.Small => "sm",
            Blazorise.Shadow.Large => "lg",
            _ => null,
        };
    }

    public virtual string ToOrderedListType( OrderedListType orderedListType )
    {
        return orderedListType switch
        {
            Blazorise.OrderedListType.LowerAlpha => "lower-alpha",
            Blazorise.OrderedListType.LowerRoman => "lower-roman",
            Blazorise.OrderedListType.UpperAlpha => "upper-alpha",
            Blazorise.OrderedListType.UpperRoman => "upper-roman",
            _ => null,
        };
    }

    public virtual string ToOverflowType( OverflowType overflowType )
    {
        return overflowType switch
        {
            Blazorise.OverflowType.Visible => "visible",
            Blazorise.OverflowType.Hidden => "hidden",
            Blazorise.OverflowType.Scroll => "scroll",
            Blazorise.OverflowType.Auto => "auto",
            _ => null,
        };
    }

    public virtual string ToPositionType( PositionType positionType )
    {
        return positionType switch
        {
            Blazorise.PositionType.Static => "static",
            Blazorise.PositionType.Relative => "relative",
            Blazorise.PositionType.Absolute => "absolute",
            Blazorise.PositionType.Fixed => "fixed",
            Blazorise.PositionType.Sticky => "sticky",
            _ => null,
        };
    }

    public virtual string ToPositionEdgeType( PositionEdgeType positionEdgeType )
    {
        return positionEdgeType switch
        {
            Blazorise.PositionEdgeType.Top => "top",
            Blazorise.PositionEdgeType.Start => "left",
            Blazorise.PositionEdgeType.Bottom => "bottom",
            Blazorise.PositionEdgeType.End => "right",
            _ => null,
        };
    }

    public virtual string ToPositionTranslateType( PositionTranslateType positionTranslateType )
    {
        return positionTranslateType switch
        {
            Blazorise.PositionTranslateType.Middle => "middle",
            Blazorise.PositionTranslateType.MiddleX => "middle-x",
            Blazorise.PositionTranslateType.MiddleY => "middle-y",
            _ => null,
        };
    }

    public virtual string ToTableColumnFixedPosition( TableColumnFixedPosition tableColumnFixedPosition )
    {
        return tableColumnFixedPosition switch
        {
            TableColumnFixedPosition.Start => "start",
            TableColumnFixedPosition.End => "end",
            _ => null,
        };
    }

    public virtual string ToObjectFitType( ObjectFitType objectFitType )
    {
        return objectFitType switch
        {
            ObjectFitType.None => "none",
            ObjectFitType.Contain => "contain",
            ObjectFitType.Cover => "cover",
            ObjectFitType.Fill => "fill",
            ObjectFitType.Scale => "scale",
            _ => null,
        };
    }

    public virtual string ToSkeletonAnimation( SkeletonAnimation animation )
    {
        return animation switch
        {
            Blazorise.SkeletonAnimation.Wave => "wave",
            Blazorise.SkeletonAnimation.Pulse => "pulse",
            _ => null
        };
    }

    public virtual string ToTableCaptionSide( TableCaptionSide side )
    {
        return side switch
        {
            Blazorise.TableCaptionSide.Top => "top",
            Blazorise.TableCaptionSide.Bottom => "bottom",
            _ => null
        };
    }

    protected static string ToDropdownPositionStrategy( DropdownPositionStrategy positionStrategy )
        => positionStrategy == DropdownPositionStrategy.Fixed ? "fixed" : "absolute";

    protected static string ToStepAlignment( StepAlignment stepAlignment ) => stepAlignment switch
    {
        StepAlignment.Start => "start",
        StepAlignment.Center => "center",
        StepAlignment.End => "end",
        StepAlignment.SpaceBetween => "space-between",
        StepAlignment.Justified => "justified",
        _ => null,
    };

    #endregion

    #region Extensions

    #region Autocomplete

    public virtual string AutocompleteItemFocus( bool focus ) => focus ? "focus" : null;

    #endregion

    #endregion

    #region Properties

    public abstract bool UseCustomInputStyles { get; set; }

    public abstract string Provider { get; }

    #endregion
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member