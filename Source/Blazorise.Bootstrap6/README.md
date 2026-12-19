# Bootstrap 6 provider preview

Experimental, independent provider for Bootstrap **6.0.0-alpha.2**. It derives from core Blazorise providers and does not reference the Bootstrap 4 or 5 packages.

Register `AddBlazorise().AddBootstrap6Providers()` and load the pinned Bootstrap CSS, core Blazorise CSS, and `_content/Blazorise.Bootstrap6/blazorise.bootstrap6.css`, in that order. Register an icon provider separately. Bootstrap JavaScript plugins must not also manage Blazorise components.

## Source assets

The team generates provider CSS manually from `Styles/blazorise.bootstrap6.scss`. The existing `compilerconfig.json` maps this entry point to `wwwroot/blazorise.bootstrap6.css`, with minification configured in `compilerconfig.json.defaults`. Use a Dart Sass compiler that supports Sass modules. Neither .NET builds nor the demo generate CSS automatically. Do not publish the package before these assets exist.

Required Bootstrap Sass sources are vendored under `Styles/_vendors/bootstrap`, alongside their MIT license. The configuration and breakpoint modules are copied from [Bootstrap 6.0.0-alpha.2](https://cdn.jsdelivr.net/npm/bootstrap@6.0.0-alpha.2/scss/), with repository line-ending normalization and equivalent `@if` branches replacing the newer conditional syntax in `breakpoint-min` and `breakpoint-max` for compiler compatibility. Preserve these adaptations when updating the vendor files. Provider variables and mixins consume these local modules; no package installation is needed to resolve Sass imports. As with the Bootstrap 5 provider, this builds the Blazorise additions; load the pinned Bootstrap base CSS separately.

Update the vendored sources, demo CDN pin, documentation, and provider package description together when advancing Bootstrap.

## Compatibility decisions

| Area | Implementation |
| --- | --- |
| Registration | Separate package, component map, class/style/behavior/theme providers |
| Buttons and colors | Native btn-solid/btn-outline/btn-text and theme-* roles; explicit CSS colors remain supported |
| Forms | Native form-control, check, radio, switch markup; validation feedback outside input groups |
| Slider | Native range wrapper with fill derived from bound value and effective limits |
| Dropdown | Native menu classes with existing Blazorise keyboard, close, and positioning services |
| Modal and Offcanvas | Native dialog elements; shared visibility/events/cancellation; Escape default suppressed |
| Accordion and carousel | Shared Blazorise state and interop with provider-local styling adapters |
| Utilities | Colon breakpoint prefixes, 2xl mapping, native foreground/subtle names, translated spacing scale |
| Theme | Native semantic color roles and component tokens; explicit theme values override native defaults |
| Styles | Provider-local Sass modules and Bootstrap cascade layers; no imports from another provider |

Bootstrap 6 requires Chrome/Edge 138+, Firefox 147+, and Safari 26+. The default breakpoint widths are 576/768/1024/1280/1536px. Runtime breakpoint options cannot change compiled media/container query conditions; custom breakpoint builds must configure Bootstrap and provider Sass consistently.

Native modal dialogs use the browser top layer. Keep child menus/pickers inside the dialog subtree. `FocusTrap=false` uses `show()` instead of `showModal()`, preserving focus freedom; its decorative backdrop does not intercept outside clicks. Dismiss with Escape, a close button, or the component API. Native form `method=dialog` and direct external calls to `dialog.close()` bypass Blazorise state and are unsupported; use component methods.

## Release validation

Builds, CSS generation, and browser validation have not been executed as part of this change. No tests are added.

Before publishing: generate provider CSS; build the new provider and demo projects; review the shared demo pages in light/dark modes and RTL at the supported browser floor. Review native grid gutters and horizontal fields, binding, validation, forced colors, responsive spacing, dialog cancellation, nested menus, focus restoration, drawers, disposal, stacked dialogs and scrollbar compensation (including fixed headers and RTL), scrollable/fullscreen dialogs, and tooltip/picker interaction in each browser. An alpha upgrade requires repeating this review.

References: [release](https://blog.getbootstrap.com/2026/11/23/bootstrap-6-alpha-2/), [documentation index](https://getbootstrap.com/llms.txt), [full documentation](https://getbootstrap.com/llms-full.txt), [migration](https://getbootstrap.com/docs/6.0/guides/migration).