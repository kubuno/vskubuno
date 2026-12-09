# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

## [Unreleased]

### Changed

- **The extension version is now 1.0.1.** The VSIX identity version had stayed at 1.0.0, so the VSIX installer
  refused the rebuilt package as "already installed"; the bump lets it replace the installed extension.
- **The extension now pins `Kubuno.Rust.Sdk` 1.1.2.** The `.rsproj` generator (`Generate Rust projects`) and the Web
  solution generator still emitted `Kubuno.Rust.Sdk/1.1.1`; both now reference 1.1.2, matching the SDK package already
  shipped under `tools\SdkFeed` and the project templates, so generated projects get the `CargoWorkspaceBuildArgs` fix.

### Fixed

- **`CargoWorkspaceBuildArgs` now passes several cargo arguments (Kubuno.Rust.Sdk 1.1.2).** The space-separated list was
  joined with `;`, which MSBuild escaped on its way to the workspace build, so cargo received one argument and
  `--exclude A --exclude B` failed. The list now stays space-separated and `KubunoCargoWorkspace.proj` splits it into
  one argument per word. The shipped SDK, the project templates, the samples and the extension's bundled feed
  package are on `Kubuno.Rust.Sdk/1.1.2`.

- **Solution alignment spec is now marked approved and implemented.** The status line of `docs/SOLUTION-ALIGNMENT.md` no longer says "proposal, pending owner approval": the owner decisions of 2026-10-13 are applied (core done, master solution regenerated 2026-12-08).

- **The desktop samples build from any checkout.** The five desktop samples (`foundations`, `printing`,
  `resources`, `ribbon`, `storage`) located the Kubuno desktop framework at a fixed drive path (`Z:\src\core\desktop`)
  in their `.rsproj` and `Cargo.toml`; they now find it in the `core` repository next to this one
  (`..\..\..\core\desktop`), so they build wherever the repositories are checked out side by side. Setting
  `KubunoDesktopSrc` still overrides it.

- **The Toolbox is no longer empty when editing a mobile view.** A `.kbview` / `.kbcontrol` of a `kubuno-mobile-*`
  crate, bridged to the web design surface, got no Toolbox controls: the surface renders with the shared web
  vocabulary, but the Toolbox read a registry *file*, and the bundled design host (used for mobile) exposed none -
  so it fell back to the language server's desktop registry, which is empty for a mobile crate. The bundled host now
  ships its host element registry as a file beside the page (`kbview-registry.web.json`), and a mobile view reads it,
  so its Toolbox fills with the same 71 shared controls the surface renders (grouped into the usual tabs). The
  Properties window and ⚡ events, which read the same registry, are populated too.
- **Dragging a Toolbox control onto a view edited on the web surface works again.** A Toolbox item only carried its
  markup as drag text when the designer's registry target was exactly `"web"`; a view edited on the WebView2 surface
  whose target is not `"web"` (a mobile Rust crate's view - the web compiler reads its `Cargo.toml`'s
  `kubuno-desktop-views` dependency as a desktop target) got no text, so the WebView2 page never detected the drag and
  refused it everywhere ("no-drop" cursor). Every Toolbox item now carries its markup as text regardless of target
  (harmless for the desktop native surface, which reads the private format), so a drag is detected and inserts the
  control.

### Added

- **A mobile Rust crate's views open in the web design surface.** The `.kbview` / `.kbcontrol` files of a
  `kubuno-mobile-*` crate (e.g. `kubuno-mobile-render`) now open in the shared Kubuno View Designer on the **web**
  WebView2 surface (its hover/selection, corner type tags, viewport toolbar) instead of the desktop Rust surface -
  a bridge until the mobile layer ships its own native (vello) design surface, which will speak the same stable-id
  design-surface protocol. A view is matched to this surface by its nearest `Cargo.toml` `[package]` name; genuine
  web-project views still win. The web design host renders it in bundled mode (host elements), which is all a
  primitive mobile view uses today. The bridge tells the design page it is editing for a phone (`?ff=mobile` on the
  bundled host URL), so the view opens as a device (phone frame, no responsive-width presets, neutral stage).

- **Kubuno Data (desktop) design note** (`docs/DATA-DESKTOP.md`). The design of record for the native desktop
  version of the Office module's Data (BI) sub-application: the web feature inventory with file:line references, the
  stored format and REST API (and why Data is server-coupled and does not use the Documents file-save method - the
  `.kbdrp` Drive file is a best-effort pointer, the database is the source of truth), the desktop architecture, the
  shared `kubuno-office-data-core` engine, the increments, the risks and the feature coverage table.
- **Platform layout of the core** ("Kubuno Web: Generate Solution", `docs/WEB.md` "Platform layout of the core"). The
  core moved to `common/` (the shared server crates' workspace), `server/` (`kubuno-core`, its own workspace), `web/` (the
  host app and the npm packages; `frontend/` until it moves), `desktop/` (Kubuno Desktop, the former kubuno/desktop
  repository: one workspace over `desktop/common`, `windows`, `linux`, `macos`) and `mobile/`. `Kubuno.Core.slnx` gets
  Common / Server / Web / Desktop (Common, Windows, Linux, macOS) / Mobile like a module's, with the `kubuno-core`
  server project on Kubuno.Web.Sdk 1.0.2, the desktop crates named `Kubuno.Desktop.*`, and a "Kubuno Desktop (Windows)"
  launch profile on `kubuno-desktop-shell`. One helper, `CoreRepository`, now tells a core checkout apart in either
  layout everywhere: the generator, the dev core (a module's F5 finds `kubuno-core.exe` in `core\server\target`, the
  host app in `web\dist`, the themes in `web\themes`), the remembered core repository, the version audit and the module
  template's `@kubuno/*` versions (`web/packages`, else `frontend/packages`). The version audit also reads a platform
  module's `server/Cargo.toml` and `web/package.json`.
- **Kubuno Desktop inside the core.** The Kubuno Desktop Application template finds the framework in a core checkout
  (`core/desktop/windows`, new token `$kubunodesktopcrates$`; `KUBUNO_DESKTOP_SRC` may name the core, its `desktop`
  folder or a former kubuno/desktop checkout), the framework crate list test reads
  `core/desktop/common/kubuno-desktop-views-meta/src/framework.rs`, and Go To Definition ranks the framework crates of
  `desktop/windows` and `desktop/common` like the former `src/crates`. "Generate Visual Studio Projects" on a workspace
  of the core points to "Kubuno Web: Generate Solution" (the core has one solution).
  The desktop samples (`samples/*-desktop`) build against a core checkout (`Z:\src\core\desktop\windows`,
  `<KubunoDesktopCrates>` in their `.rsproj`).

- **Platform layout of a module repository** ("Kubuno Web: Generate Solution", `docs/WEB.md` "Solutions"). A module
  moved to `common/`, `server/`, `web/`, `desktop/` (one Cargo workspace over `desktop/common`, `windows`, `linux`,
  `macos`) and `mobile/` gets `Kubuno.<Module>.slnx` with one folder per part, in order: **Common**, **Server**, **Web**,
  **Desktop** with **Desktop/Common**, **Desktop/Windows**, **Desktop/Linux**, **Desktop/macOS**, and **Mobile**
  (`mobile/README.md` as a solution item while it holds no project). Empty folders are omitted, vendored crates and build
  outputs are never listed, nothing outside the repository is referenced. The server builds after `web/`, the
  `.slnLaunch` starts `server/` + `web/` and gets a "<Module> desktop (Windows)" profile on the desktop startup program
  (`desktop/windows`). A repository partly moved gets the new folders, one still in the former layout keeps Server /
  Libraries / Frontend / Desktop unchanged.
- **Headless generation**: `KUBUNO_GEN_REPO=<repository>` runs the generator from `dotnet test` (dry run by default,
  `KUBUNO_GEN_WRITE=1` writes, `KUBUNO_GEN_FRESH=1` replaces the solution and its launch profiles).

- **Desktop folder in a module's solution** ("Kubuno Web: Generate Solution"). A module repository now holds its desktop
  apps under `desktop/windows` (later `desktop/linux`, `desktop/macos`), each a Cargo workspace of its own; the
  generator lists their packages in a **Desktop** folder after Server, Libraries and Frontend (`Kubuno.Chat.Desktop`,
  `Kubuno.Drive.Desktop` and its engine crates), with a plain Rust project (no web role, whole-workspace build when the
  workspace has several packages) and no build dependency on the server or the frontend.

- **`PanelBackground` theme colour** in the colour editor: the ground of the header's panels (the apps launcher, the
  account panel), `#E9EEF6` light / `#303134` dark, as on the web (`--color-panel-bg`) and the desktop runtime. The
  panels' frame no longer carries a fixed colour, so it follows the dark theme in the designer too.

- **IntelliSense for web views** (`docs/WEB-VIEWS.md` WV-7, `docs/INTELLISENSE.md`). A `.kbview` / `.kbcontrol` of a
  web project gets the views language server's web profile: element, attribute and value completion from the web
  registry, diagnostics of the web compiler (module isolation included), QuickInfo, Go To Definition into the
  TypeScript code-behind. In `On…="` the list offers the class's compatible methods headed by « <Nouveau gestionnaire
  d'événements> », which inserts the method and its type imports into the `.ts`; `{Binding ` lists the class's
  bindable members (`@bind accessor` fields, fields, getters). The Rust completions and Go To Definition into Rust
  stay out of web views.

### Changed

- **Web pages are designed on a white sheet** (`docs/WEB-VIEWS.md` section 18.5). In the designer of a web project, a
  `.kbview` (page, window, dialog) now shows on a white canvas whatever Visual Studio's theme, its boundary drawn as a
  light-grey dashed line at the chosen width; the Kubuno light / dark preview still switches the page itself. A
  `.kbcontrol` keeps the canvas in Visual Studio's colours, and the desktop designer is unchanged. Ships the design
  host of `@kubuno/host-runtime` 0.1.2.

- **Views open in the Kubuno View Designer by default, everywhere** (`docs/DESIGNER.md` section 11, "Opening,
  captions"). A double-click on a `.kbview` or `.kbcontrol` now opens the designer (Design | XML | Split) in a desktop
  project (`.rsproj`), in a web project (`.esproj`: the core frontend, a module's frontend), in Open Folder and for a
  file opened with File > Open - it used to open the plain text editor everywhere except a `.rsproj`. The text editor
  is still one click away: the designer's XML tab, F7, or Open With > Source Code (Text) Editor (still with the views'
  IntelliSense and colours). A per-user "Open With > Set as Default" is respected, with one exception made once: a
  per-user default naming the Source Code (Text) Editor, left by an older version or by tests, is removed at the first
  start of this version and reported in the Kubuno output pane. The "Use as default editor" designer option (off, and
  never wired) is removed.
- **The designer arranges the Toolbox and the Properties window like Windows Forms** (`docs/DESIGNER.md` section 11).
  The first time a designer opens, the Toolbox is shown, pinned (an auto-hidden Toolbox slid under the design
  surface) and docked on the left, and the Properties window docked below Solution Explorer on the right; windows
  already in place are not moved. After that your own arrangement is kept: a designer only brings back a window you
  closed. **Tools > Kubuno: Reset Designer Window Layout** docks both again.

- **Kubuno.Web.Sdk 1.0.2**: F5, "Package Module (.kbpkg)" and `KubunoDeployModule` work with both module layouts. The
  module's folder is the one holding `module.toml` (the server crate's own, or its parent for `server/`), the frontend
  built and deployed is `web/` (else `frontend/`), the migrations and `config.toml.example` come from `server/` (else
  the root); the deployed and packed module keeps `frontend/` and `migrations/` at its root. Generated projects and the
  module template name 1.0.2.

- **Title bar heights in the designer** (`docs/EVENTS.md` section 20). The Properties window lists the view's new
  `TitleBarStyle` (`Standard`, 32 pixels as in Windows 11, or `Tall`, the web's 64-pixel header), and the design
  surface draws the window with it: a view showing the header's menus (`ShowWaffle`, `ShowAccount`…, or a
  `HeaderActions`, `WaffleButton` or `AccountButton` in its title bar) is `Tall` by default, any other `Standard`
  (the default title bar used to be 50 pixels). Caption buttons and title-bar controls are drawn centred in both. The
  title bar's « Add a button » task sizes the new button for the bar's height (24, 30 or 36 pixels).

- **Project and solution names follow the Kubuno repositories** (`docs/RSPROJ.md` section 4.1, `docs/WEB.md`
  section 12). A Visual Studio project is now `Kubuno.<Product>.<Component>` for the crate
  `kubuno-<product>-<component>` (`Kubuno.Desktop.UI` builds `kubuno-desktop-ui`), its file is named after it, and a
  solution is its repository: `Kubuno.Core.slnx`, `Kubuno.Desktop.slnx`, `Kubuno.<Module>.slnx`. "Generate Visual
  Studio Projects" run in the desktop repository writes one `Kubuno.Desktop.slnx` at the repository root over both
  Cargo workspaces (`windows/`, `common/`), with the folders Applications, Framework, Shared controls, Common
  (multi-OS), Drive engine, Tools and Web. "Kubuno Web: Generate Solution" names the core's projects
  `Kubuno.Core.Server`, `Kubuno.Core.<Library>`, `Kubuno.Core.Frontend` and its npm packages `Kubuno.Web.UI`,
  `Kubuno.Web.Sdk`, `Kubuno.Web.Drive`... (folder "npm packages"; the npm names are unchanged), and a module's
  `Kubuno.<Module>.Server` / `Kubuno.<Module>.Web`. The "Kubuno Web Module" template creates projects with these names.
- **"Kubuno Core Web" is now "Kubuno Core"** and "Kubuno Core Desktop" **"Kubuno Desktop"**: the web commands are
  "Kubuno Web: ...", the launch profiles and debugger "Kubuno Core (server)", "Kubuno Core (server + Vite)" and
  "<Module> (Kubuno Core + browser)", the module template "Kubuno Web Module".
- **The desktop framework's new crate names** (`kubuno-desktop`, `kubuno-desktop-ui`, `kubuno-desktop-controls`,
  `kubuno-desktop-views*`, `kubuno-desktop-data*`, `kubuno-desktop-print`, `kubuno-desktop-resources*`, ...): the
  Kubuno Desktop Application template and the item templates use `kubuno-desktop` (`kubuno_desktop::prelude`,
  `#[kubuno_desktop::view]`), the samples too. The designer, the design surface build, the data sources, the code
  generation, the debugger visualizers and step filters, and the framework crate list accept the new names and still
  the former ones (a desktop checkout older than the rename). The tools keep their executable names
  (`kubuno-views-ls.exe`, `kubuno-data-tool.exe`, `kubuno-resources-tool.exe`).

### Added

- **The web UI in the Kubuno View Designer** (`docs/WEB-VIEWS.md` section 18, lots WV-9b and WV-10). A `.kbview` or
  `.kbcontrol` of a web project (the core's `WaffleMenu.kbcontrol` and `AccountMenu.kbcontrol`, a module's views)
  opens in the same Design | XML | Split designer as a desktop view, its surface drawn by WebView2 with the project's
  own components: the page is served by the project's dev server (`npm run dev`, the `/__kubuno_design__/` page of
  `@kubuno/views-compiler`), or, while it is not running, by a design host shipped with the extension (built-in
  elements, the project's controls as placeholders), with a bar offering to start the dev server. Selection follows
  between the surface, the XML and the Document Outline; the Properties window (F4) edits the markup with undo and
  redo; the Toolbox lists the web elements and the project's own controls, by drag-and-drop or double-click; a
  double-click on an element or the ⚡ Events tab creates a TypeScript handler in the code-behind and opens it; F7 /
  Shift+F7 switch between the view and its `.ts`. The page has a viewport toolbar (390, 768, 1280, 1440 pixels or fit,
  light or dark Kubuno theme, French, English or Arabic), design data (`d:` attributes and `<view>.design.json`) and
  a run mode.

- **More storage components and tools** (lot ST-2, `docs/STORAGE-COMPONENTS.md` §12). The « Stockage » tab gains
  `KeyValueStore` (small values of the app) and `FileStore` (its files, a cache with eviction or temporary files), and
  the data tab `LocalDatabase` (a SQLite file of the app). A `RegistryKey`'s `Path` has a Registry key picker (read-only
  browse of hives, keys and values, with the 32/64-bit view). The settings editor gets Undo/Redo (Ctrl+Z / Ctrl+Y) and a
  « Par compte » / « Per account » check box (`AccountScoped`). The designer shows a bound setting's declared default
  before the project is first built.
- **Storage components in the designer** (`docs/STORAGE-COMPONENTS.md`). A « Stockage » / « Storage » Toolbox tab with
  `Settings` (the app's typed settings), `SecretStore` (its secrets in the system's credential store) and
  `RegistryKey` (a Windows Registry key), present in every Kubuno desktop project; dropped on a view they go to the
  component tray, with their icons, their « Stockage » properties (back-end, hive and WOW64 view drop-downs) and their
  default events. Views bind them like `{Binding Theme, Source=settings, Mode=TwoWay}`: the language server completes
  the settings of the project's `.kbsettings` file, reports an unknown one, documents each (type, scope, default) and
  goes to its line, and warns when a Windows-only component is used by a project that also targets Linux or macOS.
- **The settings editor** (Windows Forms' Settings.settings): `.kbsettings` files open in a themed grid (Name, Type,
  Scope, Roaming, Value, Accepted Values, Previous Names, Description), with the schema version and the app id, the
  problems of the file in the status line and the rows' tooltips, and View Code; the XML stays the document. New item
  template « Kubuno Settings File ». `kubuno::settings!("settings.kbsettings")` turns the file into a typed class
  (`Settings::theme()`, `Settings::set_theme("Dark")`), shared with the views' `Settings` components.
- Sample `samples/storage-desktop`: settings bound in a view and read through the typed class, a secret, a Registry
  value; `--self-test` and `KUBUNO_SANDBOX_DIR` run it without touching the real profile.

- **The title bar as a web-like header, in the designer** (`docs/SHELL-CONTROLS.md` §5). A window's Properties
  (category *Title Bar*) now list `ShowSearch`, `ShowNotifications`, `ShowSettings`, `ShowHelp`, `ShowWaffle`,
  `ShowAccount` and `UnreadCount`, and the Events tab `SearchClicked`, `NotificationsClicked`, `SettingsClicked` and
  `HelpClicked`: switching one shows or hides the web header's search button, notifications bell, settings, help,
  app launcher or avatar before the window's caption buttons, live on the design surface (a hatched placeholder
  when the project does not use the Kubuno shell controls, with a warning saying which crate to add). Dragging a
  control from the Toolbox over the title bar shows its three drop zones (left, centre, right), and a smart tag at
  the window's top-right corner offers « Ajouter un bouton à la barre de titre » in each region and a switch per
  standard item. All of them are off by default, for every kind of window.

- **Window corners in the designer** (`docs/EVENTS.md` §19). `CornerRadius` is now a property of every window
  (the view's root), in the *Appearance* category with its default shown (8, Windows 11's radius; `0` for square
  corners), and of `FloatingWindow`. The design surface draws the window frame at the chosen radius and clips the
  view to it, live as the value changes; `CornerPreference` (in *Appearance* too) stays as the preset. The language
  server rejects a radius that is not a number of pixels, 0 or more, and offers the usual radii (8, 4, 0, 12, 16,
  24). Kubuno desktop windows are rounded by default at run time, square when maximised or snapped.
- **Namespace declarations in views, XAML style** (`docs/VIEWS-SPEC.md` §3). Every template (project, Add New Item,
  inherited views) and every sample now writes `xmlns="https://kubuno.com/views"` and
  `xmlns:x="https://kubuno.com/views/x"` on the root element (`xmlns:d="https://kubuno.com/views/design"` when the
  view uses design-time attributes), so the XML editor and any XML tool stop reporting `x:Name` as an undeclared
  prefix. They stay optional: a view without them means exactly the same. The language server notes an undeclared
  `x:`/`d:` prefix as an information (not an error) with the quick fix « Ajouter les déclarations d'espaces de noms
  manquantes », and completes `xmlns`, `xmlns:x`, `xmlns:d` and their URIs on the root element.
- **« <Nouveau gestionnaire d'événements> » in the completion list of an `On…="…"` attribute**, like XAML: it creates
  the handler in the code-behind (named after the element and the event), binds the event to it and shows the stub.
- **A view opened outside the Kubuno editor says so.** When a `.kbview`/`.kbcontrol` opens in another editor (Visual
  Studio's XML editor, most often), an info bar and the Kubuno Output pane explain why (the Kubuno extension not
  registered in this Visual Studio instance, or another editor chosen), offer to reopen it with the Kubuno editor and
  copy the repair command (`devenv /updateconfiguration`, with the instance's `/rootsuffix`).

- **Menus in the view designer, Windows Forms style** (`docs/MENUS.md`). A selected menu bar, context menu (from the
  component tray), drop-down or split button shows its menu open on the design surface, every row selectable (F4,
  Delete, copy/paste, undo), its mnemonics underlined. « Tapez ici » slots take new items in place: type, Enter for
  the next one, Tab for a sub-menu, `-` for a separator, F2 to rename; the slot's « ▾ » adds a separator or a section
  title. Rows can be dragged to reorder them, into and out of sub-menus. A double-click on a row creates its `OnClick`
  handler. The smart tag inserts the standard items (Fichier, Édition, Outils, Aide, with icons, shortcuts and texts
  in the project's `.kbres`), opens the items editor, binds an item to a `Command` or makes a new command from it.
  `ShortcutKeys` gets the Windows Forms shortcut editor in the Properties window, and the Toolbox a « Menus et barres
  d'outils » tab with icons for the new elements.
- **Language server checks for menus**: a shortcut that does not parse or is used twice in the view, two items of one
  menu with the same access key, a `Command` or `ContextMenu` naming nothing; in French when Visual Studio is.

- **Desktop apps: a source layout by role** (`docs/DESKTOP-MIGRATION.md`, "Source layout"; `docs/VIEWS-SPEC.md` §1.1
  and §6.4). The shell, chat and documents crates are no longer a flat `src` folder: views, pages, a feature folder
  (the shell's administration console), controls, model, services, platform and resources each have their own
  folder, every view still next to its same-stem code-behind (nested in Solution Explorer, F7 unchanged). The
  convention is written down for the next apps (drive).
- **Add New Item in a source folder declares the module there**: a Kubuno view, user control, custom control or
  component added to a sub-folder of `src` is declared in the folder's `mod.rs` (or `<folder>.rs`) instead of being
  left undeclared; a folder that is not a module yet gets its `mod.rs`, declared by its parent up to the crate root.
  The new declaration takes the visibility of its siblings (`pub mod` in a library).

- **Web views design note: the compiler and the runtime as built** (`docs/WEB-VIEWS.md` §13 and §14, lots
  WV-2 and WV-3). The note now describes the `.kbview` web compiler (the Rust crate `kubuno-views-web`, its
  WebAssembly build in `@kubuno/views-compiler`, the Vite plugin, generated types, `kbview-tsc`, HMR) and the
  `@kubuno/views` runtime, the render plan format both share, where each piece lives across the repositories
  and how the core consumes the compiler (tagged git dependency), with what was verified and what remains.

- **The extension ships kubuno-resources-tool.exe** (docs/RESOURCES.md) in its `tools\` folder, next to the language server and the data tool: `import-locales`, `import-resx` and `check` can be run from a terminal without building the desktop workspace.

- **Kubuno Dev Assistant (« Assistant de développement Kubuno »), lot DA-1** (`docs/AI-ASSISTANT.md` §14): an AI pair
  programmer for building Kubuno, in its own tool window (View › Other Windows), docked with Solution Explorer, native
  and theme-following. Claude through the official Anthropic SDK in a separate process (`kubuno-dev-assistant.exe`,
  .NET 8) with streaming, tool use, prompt caching of the Kubuno rules, the model list from the Models API (Claude
  Opus 5.5 by default, Sonnet 5.5 one click away), effort, live token and cost display with a hard cost cap per session
  (5 $ by default), and Stop. `#fichier`, `#sélection` and `#élément` (the element selected in the view designer)
  attach context; `/vue` creates or changes a view through edits computed and validated by the `.kbview` language
  server, `/expliquer` explains an error or the selection. Proposed changes are reviewed hunk by hunk and applied to the
  editors as one undo unit (a single Ctrl+Z). Secrets are masked before anything leaves Visual Studio, « Voir la
  requête » shows exactly what is sent, conversations are kept masked in the solution's `.vs` folder only, the API key
  lives in the Windows Credential Manager (never shown again, never passed on a command line), and nothing is sent
  anywhere but to the chosen provider (no telemetry). An offline test provider replays recorded answers without a key.
- **Data bindings are first-class in the designer** (`docs/DESIGNER.md` §18): every bindable row of the Properties
  window now has a drop-down arrow in its value cell (categorised and alphabetical views alike) that opens a
  **binding picker** - the template's row, the view's data context (its `#[bind]` fields, a user control's
  properties, a hand-written `impl ViewModel`'s paths, with their Rust types), the data sources and their columns,
  the `.kbres` resources and the named data components, fitting members first, the others greyed - with the
  property's own values and editor one click away. A bound value shows a binding marker (amber with « ! » when the
  language server reports a problem), its design-time value and a short note of its problem
  (`{Binding Title} · Stockage · ⚠ chemin inconnu`); typing `{Binding …}` keeps working, with a check of the
  expression.
- **« Liaison de données » dialog** (WinForms' « Formatting and Advanced Binding », WPF's « Create Data Binding »):
  source and path, mode and update trigger, converter and its parameter, format and culture, value when null,
  fallback value, design-time value (`d:`), a live sample computed by the runtime's own formats and converters, and
  the resulting expression; « Supprimer la liaison (rétablir la valeur) » keeps the value the designer showed. Every
  change is written in place (unknown keys, the order and the aliases of the expression kept) as one undo unit.
- **Binding commands**: « Créer une liaison… », « Modifier la liaison… », « Supprimer la liaison (rétablir la valeur) »
  and « Aller à la définition » on a bindable row, as links of the picker (Visual Studio's Properties window does not show
  extension commands in its own context menu); F12 in the Properties window on a bound row opens the Rust member.
- **« (DataBindings) » lists every bound property** of the element (a custom control's too) with the picker, and
  shows how many are bound; « (Avancé) » opens « Liaison de données » for any property.
- **The collection editor binds members' properties** too (« ▾ » for the picker, « … » for the dialog).
- **Bindings in the XML editor**: completion of keys, paths (dotted paths and `Source=` members), sources, modes,
  update triggers and converters; hover with the member's type; F12 to the `#[bind]` field, the property, the arm of
  `fn get`, the row's field or the converter; warnings for an unknown key, mode, trigger, converter or path, a member
  whose type does not fit the property (with the converter that would), and a two-way binding of a read-only member;
  after a member was renamed in Rust, the unknown path suggests the new name with the quick fix « Mettre à jour les
  liaisons ».
- **Data Sources window**: a « Modèle de vue » node lists the active view's data context; dragging a member onto a
  control binds the control's default binding property (`Text`, `Checked`, `Value`, `ItemsSource`…), onto empty
  space it adds a label and a bound control. A column dropped onto a control of a view that already has its table's
  binding source binds it too.

- **The designer always shows a preview of the view** (`docs/DESIGNER.md` §17): a view with errors no longer
  shows « Waiting for a view that compiles… » on a blank page. Everything valid is rendered; an unknown element
  (a typo, a newer control, a project control not built yet) becomes a hatched placeholder with its name at its
  place, still selectable and movable, with its children inside; an invalid attribute value is ignored (default
  value) and its element gets a warning marker, whose tooltip gives the message and whose click selects the
  element and the attribute in the XML. While the XML is not well-formed (typing), the last valid preview stays,
  dimmed; a broken file opened first shows what could be read.
- **Error banner above the design surface**: what the preview shows of a view with errors, its diagnostics
  counted by severity (« 2 erreurs et 1 avertissement »), syntax errors first, three rows then « Afficher les N
  autres… » (remembered per document); a click selects the span in the XML pane (switching Design to Split).
  A control only the preview's runtime lacks is reported as a warning asking to build the project.
- **Diagnostics in Visual Studio's language**: the view language server and the design surface now get the UI
  language (`KUBUNO_UI_LANG`) and report their messages in French or English, in the Error List and the banner.
- **« Vouliez-vous écrire … ? »**: a misspelt element or attribute name gets a suggestion, and a XAML-style
  `Binding="Name"` suggests `Text="{Binding Name}"`, each with a quick fix.
- **The preview survives a crash of its process**: the last preview stays on screen while the surface restarts,
  and a surface that keeps crashing shows a bar with « Relancer ».

- **User controls are `.kbcontrol` files, with their own icon** (`docs/VIEWS-SPEC.md` §1.1, `docs/DESIGNER.md` §11):
  a user control's view (root `<UserControl>`) now uses the `.kbcontrol` extension, while forms, windows, dialogs,
  tool windows, MDI windows, splash screens and flyouts keep `.kbview`. Same format, same designer, same language
  server; Solution Explorer tells them apart (a new hinted 16 px user control icon, light, dark and high contrast, next
  to the form's window icon), in a `.rsproj` and in Open Folder. A `.kbcontrol` opens in the designer on a
  double-click, F7 / Shift+F7 pair it with its `.rs`, `Kubuno.Rust.Sdk` nests its code-behind and `.kbres` under it,
  marks it `SubType="Designer"` and counts it as a build input, and the inheritance picker lists it. The « User
  Control » and « Inherited User Control » item templates (and the project menu's « Contrôle utilisateur Kubuno »)
  now create a `.kbcontrol`; the foundations sample's `message_row` is one. A user control left in a `.kbview` (or a
  form saved as a `.kbcontrol`) gets a warning with the quick fix « Renommer en .kbcontrol » / « Renommer en
  .kbview », which renames the file and updates its code-behind's path and the views inheriting from it.

- **Docs: offline-first sync of the desktop apps** (`docs/DESKTOP-OFFLINE-SYNC.md`): the design study (a local
  SQLite database per account and app, synchronised through the Kubuno Delta Protocol v1, outbox of intents,
  conflict policies, token broker, SQLCipher) and its implementation status (§19): results of the SQLCipher spike
  (chosen build, measured overhead, build requirements), the four foundation crates of the desktop repository, the
  choices that differ from the design, the multi-OS verification, the shell integration steps and the open risks.
- **Web design surface spike (WebView2 in a document pane)** (`docs/WEB-VIEWS.md` §11, lot WV-9a): opening a
  `.kbwebspike` file (sample in `samples/web-design-spike`) shows a WebView2 design surface in the document well,
  rendering a few Kubuno web elements with the production web fonts (Plus Jakarta Sans, Outfit, DM Mono, shipped with
  their SIL OFL licences; pixel-identical to the live web app at 100 % and 175 %). Selection shows in the Properties
  window and property edits update the page; Visual Studio's shortcuts keep working while the page has the focus
  (Ctrl+S, Ctrl+Z/Ctrl+Y on the document's undo history, F4, F7, Ctrl+Shift+B, Del); Toolbox items drag onto the page
  with an insertion marker; the page follows Visual Studio's theme live; a missing WebView2 runtime shows an info bar.
  Uses Visual Studio's own WebView2 assemblies (nothing added to the VSIX) and a profile in
  `%LOCALAPPDATA%\Kubuno\webview2\<hive>`. A prototype for the web view designer, not a feature.

- **Shared `.kbview` specification for desktop and web views** (`docs/VIEWS-SPEC.md`, lot WV-0): the canonical
  element names (the desktop's) and their web components, the grammar (`x:` and `d:` attributes, attached
  properties, property elements, size-class suffixes), values and the theme-token styling rule with the web-only
  `Class` budget, layout (flow by default, `Panel Layout="Absolute"`, Compact/Medium/Expanded size classes),
  bindings and resources, typography (shared roles, the production web fonts in every web rendering including the
  designer, text metrics in parity checks), events and EventArgs, the TypeScript code-behind model, and the
  `kbview-registry.json` schema: the desktop `kubuno/registry` export plus the web block, validated against the real
  desktop export with a conformance test and an allowlist of reasoned differences.

- **User controls, end to end like Windows Forms** (`docs/GETTING-STARTED.md` §6, "User controls"):
  - **Kubuno Inherited Form** and **Kubuno Inherited User Control** item templates (Windows Forms' Inherited Form and
    Inherited User Control). An Inheritance Picker lists the project's forms or user controls. The new view names
    its base (`x:Inherits`) and lists the base controls it may change (those whose `Modifiers` is `Protected` or
    `Public`). Its code-behind holds the base form (`#[base] base: BaseForm`) or extends the base user control. In
    the designer, the base's private controls are drawn with a lock and cannot be selected;
  - a project control's Toolbox icon can be its own image (`#[toolbox(bitmap = "address_editor.png")]`, Windows
    Forms' `[ToolboxBitmap]`), drawn at 16 × 16 in the "<project> Composants" tab;
  - a user control added from the Toolbox (double-click or drag) gets the size it was designed at;
  - a colour property of a project control (`Option<ColorValue>`, `ColorValue`, `Color`) opens the colour editor, and
    a `Vec<String>` property opens the String Collection Editor (one item per line);
  - **"control out of date" info bar**: when a file declaring one of the project's controls (a user control's view,
    a control's Rust code, in the project or in a control library it depends on) is saved after the last build, the
    designer of the views using it says that they show its previous version, with **Générer** (« Les contrôles du
    projet ont changé depuis la dernière génération… »). The build refreshes the open designers without reopening them;
  - the User Control template shows a `Load` handler using `design_mode()` (sample data in the designer) and the
    `#[toolbox(bitmap)]` option.

- **Design build of a project with a library target**: when the package has a `src/lib.rs` next to its
  `src/main.rs` (the migrated Kubuno Chat keeps its views and its `MessageThread` control in its library), the
  designer compiles and links that library, so its controls render for real and appear in the project's
  « Composants » Toolbox tab; a program-only package is unchanged. The surface is also linked with the library search
  paths the graph's build scripts declare (`cargo:rustc-link-search`, e.g. `windows-targets`' import libraries), which a
  project depending on `winreg` or `windows-sys` 0.48 needed (`LNK1181 windows.0.48.5.lib`).

- **Kubuno Splash Screen** item template: a new splash screen is now an 800 × 500 view holding a `<SplashArtwork>` -
  Kubuno's procedural artwork (Kubuno, Drive, Chat or Documents) with the product name, version, a status line, a
  progress bar and the legal lines - which the designer draws exactly as the application will show it. Its code
  gets `show_at_startup()`, which shows the splash at once on its own thread, set up from the view
  (`kubuno::splash::from_kbview`), and fades it out into the main window.

- **Icons, chosen and drawn like in Windows Forms** (`docs/ICONS.md`): every icon property - a button's, a menu item's,
  a toolbar item's, a sidebar item's, a status label's, an empty state's, a docked panel's, the `<Icon>` element's
  `Name`, the ribbon's `SmallIcon`/`LargeIcon` and the window's own `Icon` - shows the icon itself in its Properties
  window row, and "…" opens an **icon picker**: the whole Kubuno icon set as a searchable gallery (by name or keyword,
  by set - Lucide, the Kubuno themed icons, the module logos - or recently used), the project's images with
  **Import…** (a file outside the view's folder is copied into its `resources` folder) and its resource files, a
  preview at 16, 20, 24 and 32 pixels on the light and the dark theme drawn by the runtime itself, and **No icon**.
  The choice is written as one undo unit: `Icon="Save"`, `Icon="resources/save.svg"` or `Icon="{Res Logo}"`.
- New **Icon** (« Icône ») category in the Properties window with `IconSize` (Small, Medium, Large, XLarge, or a
  size), `IconScaling`, `IconColor`, and for buttons `ImageAlign`, `TextImageRelation` and `IconSpacing`;
  `ImageAlign` and `TextAlign` open a 3 × 3 alignment grid like Windows Forms' alignment editor.
- In the `.kbview` editor, icon attributes complete the icon names, each with a picture of the icon, and an unknown
  icon name, an unsupported file type or a missing image file is underlined with a warning (and a suggestion,
  `save2` → `Save`).
- The collection editors (a menu's items, a toolbar's…) give icon members a "…" button that opens the icon picker.
- **Resource editor for `.kbres` files**, the equivalent of Visual Studio's `.resx` editor: double-clicking a
  `.kbres` file (in a `.rsproj` or in Open Folder) opens a grid for strings and other text resources (Name, Value,
  Comment and one column per culture, missing translations flagged and the neutral value shown as a hint) or a
  thumbnail view for images, icons, audio and files. Add existing files (or drop them on the editor), create new
  PNG/BMP/GIF/JPEG images, icons and text files, rename, comment, remove, switch an entry between linked and
  embedded, copy its `{Res key}` reference, and add cultures (`fr`, `fr-FR`…) whose `name.fr.kbres` files are saved
  with the neutral one. Undo/Redo, an invalid-XML banner with **View Code**, and XML colouring in the code view.
  The editor uses Visual Studio's own list, header, selection, button, combo box and check box styles in every
  theme (light, dark, the colour themes), and starts with the keyboard in the grid.
- **Resource files for Kubuno desktop applications** (`docs/RESOURCES.md`), the equivalent of `Resources.resx` and
  `Properties.Resources`: new **Kubuno Resource File** and **Kubuno Localized Resource File** item templates
  (`resources.kbres`, `resources.fr.kbres`); culture files and a view's own resource file nest under their file in
  Solution Explorer; **F12** on a generated accessor (`Resources::logo()`) opens its entry in the `.kbres` file.
- **Select Resource dialog** for image properties, like Windows Forms': a local image file next to the view (Import…
  copies an outside file) or an entry of one of the project's resource files (`{Res logo}`), with thumbnails, a
  preview, its details and Import… into the chosen resource file (creating `src/resources.kbres` when the project has
  none). The icon picker's project tab uses the same dialog.
- **Design-time language** in the designer's Design | XML | Split strip: preview a view with the `{Res …}` values and
  pictures of any culture of the project ("(Default)" shows the neutral ones), updated live when a resource file or a
  picture changes.
- In `.kbview` files, `{Res ` completes the project's resource keys (with value, translations, comment and picture),
  hover shows them, F12 goes to the entry, and an unknown key, an image property naming a non-image resource or a
  missing translation is reported.
- `samples/resources-desktop`: strings, images, a multi-size icon and a colour in English and French, switched live.
- **The ribbon in the designer** (`docs/RIBBON.md`): a new **Ruban** (Ribbon) Toolbox tab lists `Ribbon` and every
  element composing it - tabs, contextual tab groups, groups, control groups, boxes, the quick access toolbar, the
  Backstage and its tabs, buttons and separators, buttons, toggle and radio buttons, menu and split buttons, colour
  pickers, menu items, check boxes, combo boxes, text boxes, numeric fields, galleries with their categories and
  items, labels, separators - plus the non-visual `Command`, each with its own 16 px icon. Dropping a `Ribbon` on a
  form inserts a ribbon docked on top with a tab, a group and a button; each element arrives with what makes it
  usable. On the design surface a click selects a tab (which becomes the shown tab), a group or a control; the
  Properties window lists their properties (the container layout ones hidden) and events, with the `Command` picker.
- The designed window's title bar takes the colour of its ribbon on the design surface, as at run time (new view
  property `TitleBarFollowsRibbon`, on by default; an explicit `TitleBarBackground` wins).
- Ribbon designer tasks: the « + » glyphs of the ribbon, a tab and a group open an « Ajouter » menu of the element
  kinds they take; a smart tag on the selected ribbon element offers « Ajouter ▸ », « Modifier les éléments… »,
  « Créer une commande à partir de ce bouton » and « Choisir l'icône… » (also on the element's context menu). Each
  change is one undo unit.
- Polymorphic collection editor: a group's Items, a tab's Groups, a ribbon's Tabs and a menu's DropDownItems are one
  Properties row each; « Ajouter ▾ » offers every element kind the collection holds, each member edited with its own
  properties.
- A **Zoom** box next to Design | XML | Split (Fit, 50 % … 200 %), like the XAML designer's: « Fit » shows the whole
  designed window, caption buttons included, however wide it is.
- A ribbon control's smart tag (and context menu) also offers « Modifier le libellé… » and « Taille ▸ Large / Small ».
- The collection editor lists, for each member, the properties the Properties window shows for that element (its
  inherited ones included), grouped Appearance first.
- A tab's `ScalingPolicy` row: an editor of its ordered `Scale` steps (group picked from the tab's groups, size),
  written as `<RibbonTab.ScalingPolicy>`.
- `samples/ribbon-desktop`: the Accueil tab of Kubuno Documents as a `.kbview` ribbon (Presse-papiers, Police,
  Paragraphe, a Styles gallery, a contextual « Outils de tableau » tab, a Backstage and a quick access toolbar), its
  commands bound to the view and its events handled in code.
- **GradientField** in the `.kbview` designer: a Toolbox item with its own icon (two overlapping circles, the
  accent on the second) next to ColorField, the same default drop size, and override support for the new class.
- **Desktop migration foundations (lot F1, `docs/DESKTOP-MIGRATION.md`)** in the designer: Toolbox items with their
  own icons for **Repeater** (Data tab), **Sidebar**, **SidebarItem**, **SidebarSection**, **StatusBar** and
  **StatusLabel** (a new **Navigation** tab), **Avatar** and **PictureBox** (Display), **Popover** and
  **TableLayoutPanel** (Containers); the Properties window offers the project's user controls for a Repeater's
  `ItemTemplate`; the designer shows a Repeater's sample items; the `ListSelected`, `ControlFillHover` and
  `TitleBarBackground` colours in the colour editor; override support knows the new classes.
- `samples/foundations-desktop`: every F1 element in `.kbview` views (a Sidebar and a StatusBar around four pages, a
  Repeater of 10 000 messages shown by a user control next to a ListView of 10 000 rows, a wrapped Repeater of cards,
  Avatars, PictureBoxes, a Popover, menus with sub-menus, radio groups and items from a list, a TableLayoutPanel form
  with a paged DataTable, wrapping and filling Stacks) and a custom control declared in another crate of the
  application (`foundations-controls`, typed `Custom<ChipBar>` in the form's code).
- **The Kubuno desktop applications open, build, run and debug as a Visual Studio solution**
  (`docs/GETTING-STARTED.md`, "Working on the Kubuno desktop apps"; `docs/RSPROJ.md`, "Cargo workspaces"):
  *Generate Visual Studio Projects* on the `desktop/windows` workspace gives one project per crate and a
  `.slnx` with the shell, Chat, Documents and Drive ready for Set as Startup Project and F5, breakpoints
  included, and Test Explorer lists the workspace's tests.
- **Workspace builds for a Cargo workspace that shares a Rust dylib** (`Kubuno.Rust.Sdk` 1.1.0):
  `<CargoBuildScope>Workspace</CargoBuildScope>` builds the whole workspace once per build for all its projects,
  so the dylib and every program that loads it always match; each error and warning is listed once, under the
  project whose file it is, and a program that built can still be started when another crate has an error.
  `CargoWorkspaceRoot` and `CargoWorkspaceBuildArgs` are available too.
- *Generate Visual Studio Projects* creates a `.slnx` (Visual Studio 2026's format) when the workspace has no
  solution yet, merges into an existing `.sln` or `.slnx`, and lists the library crates under a *Libraries*
  folder of a `.slnx`.
- Test Explorer finds the tests of the projects of an open solution (it only did in Open Folder mode).

- Toolbox: a **Docking** tab ("Ancrage" in French) with **DockArea** (a work area surrounded by panels the user can
  dock, group as tabs, split, float, resize, close and reopen), **DockPanel** (one of its panels) and
  **WorkspaceShell** (an editor's frame: top bar, status bar, body), each with its own icon in the Toolbox and in
  Solution Explorer; override support knows their classes.
- **Every kind of Kubuno window in "Add > New Item"**: *Kubuno Form* (formerly *Kubuno View*), *Kubuno Dialog* (an
  action bar with OK and Cancel, `show_dialog`), *Kubuno Tool Window*, *Kubuno MDI Parent Form*, *Kubuno MDI Child
  Form*, *Kubuno Splash Screen* and *Kubuno Flyout*, each a `.kbview` and its code, next to *Kubuno User Control*.
- **The designer draws a form's window exactly as it runs**: the same painter as the running window (the web
  `FloatingWindow`'s band, icon, title and subtitle, caption buttons, square or rounded corners, border, resize grip),
  following the view's window properties live - `WindowKind`, `FormBorderStyle` (a tool window's slim band, no band
  for a borderless window), `TitleBarHeight`, `TitleBarBackground`/`Foreground`, `Subtitle`, `TitleAlignment`,
  `CaptionButtonStyle`, `CaptionButtons`, `HelpButton`, `ShowIcon`, `ExtendContentIntoTitleBar`, `CornerPreference`,
  `BorderColor`, `SizeGripStyle`.
- **Controls in the title bar, designed**: a control with `TitleBar.Region` is drawn, selected and moved in the
  window's band; dropping a Toolbox item on the band places it in the region under the pointer (left, centre, right).
  Buttons with `ActionBar.Region` are laid out in the window's action bar.
- Properties window: the new window properties, with a *Title Bar* category ("Barre de titre" in French), colour
  editors for the title bar, border, accent and transparency colours, and drop-downs for the enumerations.
- Toolbox: **FloatingWindow**, a window drawn inside a view (with its own icon).
- **Printing in Kubuno desktop applications (`docs/PRINTING.md`)**, the Windows Forms way:
  - A **Printing** Toolbox tab ("Impression" in French) in every Kubuno desktop project: `PrintDocument`,
    `PrintPreviewDialog`, `PrintDialog`, `PageSetupDialog` (component tray) and `PrintPreviewControl`, with their own
    16-pixel icons. Components of the Kubuno libraries (printing, data) now get tabs of their own by category, without
    "Choose Items…".
  - Properties window: the printing properties under *Printing*/*Impression* (document name, origin at margins,
    printer, landscape, paper, margins, copies, print to file); the dialogs' and the preview's `Document` is a
    drop-down of the view's documents. A double-click on a `PrintDocument` creates its `PrintPage` handler
    (`fn print_document1_print_page(&mut self, _sender: &Control, _e: &mut PrintPageEventArgs)`).
  - `.kbview` IntelliSense knows the printing components before the project is built (the language server now follows
    the `kubuno` crate's workspace dependencies), and the designer renders views holding them at once (the bundled
    surface links them).
  - A sample, `samples/printing-desktop`: a designed document with its handlers, the preview, Print and Page Setup
    dialogs, and a preview built in code; `--print-to <file.pdf>` prints to "Microsoft Print to PDF" without a dialog.
- **Database tooling for Kubuno desktop applications (`docs/DATA.md`, DATA-4 to DATA-8)**:
  - **Data Explorer** (View, next to Server Explorer): add PostgreSQL, SQLite, MySQL/MariaDB and SQL Server
    connections with a themed dialog (Test connection; the connection string is stored only in the Windows
    Credential Manager or the user secrets, never in a project), then browse schemas, tables, views, columns, keys,
    indexes and functions; *Show data*, a query window (F5 / Ctrl+Shift+E, results grids, messages, cancel) and
    *Generate script* (SELECT, INSERT, UPDATE, DELETE, CREATE). Options in Tools > Options > Kubuno > Data.
  - **Data Sources** window (Shift+Alt+D) and the **Add New Data Source** wizard: pick a connection, the name of its
    connection string in the application and the tables/views; the wizard writes `src/data/<name>.kbdata` (the typed
    source, yours to edit) and `src/data/<name>.rs` (your code, never rewritten), wires `mod data;`, the `kubuno`
    `data` feature and the user-secrets id, copies the connection string into the project's secret store and builds the
    offline SQLx cache in the background.
  - **Drag and drop from Data Sources onto a view**, as in Windows Forms: a table becomes an editable, formatted
    `DataTable` (or detail fields: a label and a bound control per column) with its `BindingSource` (filled when the
    window opens), `TableAdapter`, `DbConnection`, `ErrorProvider` and `BindingNavigator`, in one undoable edit, never
    on top of existing controls; in the designer a bound grid shows its column headers. The Data Explorer docks with
    the Toolbox and Data Sources with Solution Explorer.
  - **Migrations**: a *Database* submenu on Rust projects (Add Migration, Apply Migrations, Revert Last Migration,
    Update SQLx Cache) and a *Migrations* node in Solution Explorer showing each migration as applied, pending or
    changed, and whether the SQLx cache is up to date; a stale cache is also a build warning and an info bar.
  - **SQL in Rust strings**: the SQL of `query!`, `query_as!`, `sqlx::query(…)`, `DbCommand::with_text(…)` and the
    adapters' commands is coloured as SQL, completes tables and columns (aliases included) from the connection's
    schema, and gets a warning squiggle on an unknown table or column.
  - Rust projects now rebuild when a `.kbdata`, a migration or the `.sqlx` cache changes.
- **Kubuno desktop applications written like Windows Forms (`docs/PROGRAMMING-MODEL.md`)**:
  - A new *Kubuno Desktop Application* is three short files, like a Windows Forms project: `main.rs`
    (`kubuno::Application::run(MainView::new())`), `main_view.kbview` (the window's design) and `main_view.rs` (the
    `MainView` struct, with `new()` calling `initialize_component()` and a `main_view_load` handler). Its
    `Cargo.toml` has a single Kubuno dependency, `kubuno`.
  - `#[kubuno::view("main_view.kbview")]` turns a struct into the view's form: a field per named control
    (`self.status.set_text("Ready.")`, `self.hello.set_enabled(false)`), generated when the project builds (no
    generated file, the `.kbview` stays the only source), and event handlers that are plain methods
    (`fn hello_click(&mut self, sender: &Button, e: &MouseEventArgs)`). Mistakes are compile errors naming the view's
    line (an unknown control, a name that is not an identifier, a missing handler, a handler signature that does not
    fit).
  - Forms and controls can be created in code (`Form::new().text("Hello")`, `Button::new().text("OK").location(…)
    .anchor(Anchor::TOP | Anchor::RIGHT)`, `ok.click().subscribe(…)`, `form.controls().add(&ok)`) and mixed with a
    designed view; several windows (`form.show()`), modal dialogs owned by their window with a `DialogResult`
    (`form.show_dialog(self)`), and `MessageBox::show` in Kubuno's style.
  - The designer's double-click on a control of such a form creates its handler as a method named the Windows Forms
    way (`hello_click`, `main_view_load` for the view's own events); F7, the ⚡ tab, rename and the missing-handler
    warnings work on these methods.
  - *Kubuno View* (Add New Item) creates a form of the same shape, named after the item and declared in the crate;
    in a project created before this model it adds the `kubuno` dependency. The control item templates adapt their
    paths to a `kubuno`-only project.
- **C#-grade IntelliSense for Rust and `.kbview` (`docs/INTELLISENSE.md`, a feature matrix against C#)**:
  - **Completion like C#'s**: rust-analyzer's items with the same icons as QuickInfo and Solution Explorer, filter
    buttons (Structures, Traits, Methods and functions, Fields, Locals...), the "unimported crates and modules"
    expander, IntelliCode-like starred items at the top, bold matched characters, and a description beside the list
    with the colorized declaration, the import and the rustdoc. Snippets now work: argument placeholders
    (`push(value)`), postfix templates (`.if`, `.match`...) and Kubuno's snippets, with Tab / Shift+Tab between the
    fields; auto-import items add their `use`; Parameter Info opens after a completed call; a punctuation character
    (`(`, `<`, `.`, `;`...) commits the bare name, and the list closes as soon as a name is no longer being typed.
  - **Semantic colors like C#'s**: structs, enums, traits (as interfaces), type parameters, methods, locals,
    parameters, fields, constants, control keywords and doc comments use C#'s classifications, `u32`/`bool`/`self`
    are keywords, and Fonts and Colors gets "Rust - Macro", "Rust - Lifetime" (italic), "Rust - Mutable variable"
    (underlined) and "Rust - Unsafe operation" (bold). The TextMate colors shown before rust-analyzer is ready follow
    the same classifications.
  - **CodeLens**: "3 references | 1 implementation" above functions, types, traits and variants; a click opens Find
    All References or Go To Implementation (Tools > Options > Kubuno > Rust > CodeLens).
  - **Inline hints** (inferred types, parameter names, method chains), hidden until Alt+F1 is held like C#'s default
    (see "Changed"; Tools > Options > Kubuno > Rust > Inline hints).
  - **Go To All (Ctrl+T)** finds functions and methods too; Enter continues `///` and `//!` doc comments.
  - **`.kbview` ⇄ Rust**: completion of the compatible code-behind handlers in `OnClick="..."` and of the view
    model's paths in `{Binding ...}`; F12 on a control's tag opens its Rust type (a user control's own struct, else
    kubuno_ui's) and F12 on a binding path the `"Path" =>` arm of `fn get`; Find All References on a handler also
    lists the views using it; handler names and `{Binding ...}` are colored like XAML's.
  - `KUBUNO_VS_LOG=<file>` mirrors the Kubuno Output pane into a file (support, automated checks).

- **Debugging Rust like C# (`docs/DEBUGGING.md`)**:
  - **Panics break like exceptions**: a panic now stops the debugger on the line that panicked (`v[i]`, `x.unwrap()`,
    `panic!`), with an exception helper reading "Rust panic: *message*" - the message read from the panic payload by
    a new debugger engine component. The break is the new Exception Settings > C++ Exceptions > ` ?? ::st_panic`
    entry (the name Visual Studio gives Rust's `rust_panic`), checked by default and applied at every launch; uncheck
    it to let panics run.
  - **Readable values**: `Some("two")`, `Ok(42)`, `Err(...)` with their payload, `Mutex` values, `Box<dyn Trait>` as its
    concrete type, and the Kubuno types (`Value`, `Row`, `Sender`, `ElementRef`, `ElementProps`, `MouseEventArgs`,
    `Event`, `HandlerTable`, `Color`, `Rect`...) in Locals, Watch and DataTips, from a natvis the extension registers.
  - **Step Into over the standard library and the Kubuno framework**: F11 no longer enters `core`/`alloc`/`std`, the
    framework or the event-handler glue, but still stops in your closures and handlers; with Just My Code the Call
    Stack collapses them into `[External Code]`. Tools > Options > Kubuno > **Debugging** > "Treat the Kubuno
    framework as external code" (on by default) keeps the framework visible for people who work on Kubuno.
  - Design surfaces are built with debug information in the Debug configuration, so a custom control's code can be
    debugged by attaching to `kubuno-design-surface.exe`.
- **Paint debug command (EVT-8)**: a checkable Debug > Kubuno > Paint debug (Débogage > Kubuno > Débogage du
  rendu) command toggles the Kubuno runtime's paint-debug overlay (invalidated-region flashes, layout
  bounds/padding, frame time). The choice is persisted, exported as `KUBUNO_PAINT_DEBUG=all` to F5 / Ctrl+F5
  launches and newly opened designers (a value you set yourself is never overridden), and applied live to every
  running Kubuno window, including the designer's design surfaces, via the `Kubuno.PaintDebug` window message.
- **Painting with the `Graphics` API in custom controls (EVT-8)**: the *Contrôle personnalisé Kubuno* item template now
  draws its face with `e.graphics` (a linear gradient in a rounded rectangle, an inset outline dotted while focused,
  centred text with an ellipsis), shows `on_paint_background` and a commented `on_print`; the `onpaint` snippet uses the
  `Graphics` API; "Substituer des membres..." offers `on_print` (whose body calls `self.paint_layers(e)`) and the drag
  methods `on_drag_enter`/`on_drag_over`/`on_drag_drop`/`on_drag_leave`. The designer renders owner-drawn items and
  custom painting through the project's own runtime, like the running application.
- **Project properties like .NET for `.rsproj` projects (lot 11 of `docs/RSPROJ.md`)**: Properties on a Rust project
  now opens a searchable document tab like a .NET project's, with Application (General, Win32 resources,
  Dependencies), Build, Package, Code Analysis, Debug, Resources and Settings pages - each property with a title, a
  description, a help link to the Cargo/rustc documentation and a proper editor (drop-downs, check boxes, checklists,
  file and folder pickers, name/value lists, links), in French or English like Visual Studio:
  - *Application*: crate name (renaming it also updates `CargoPackage`), Rust edition, output type, library crate
    types, default binary, binary to build and debug, **Windows subsystem** (console / no console / no console in
    Release only - the `#![windows_subsystem]` line of `main.rs`), target platform with *Install other targets...*
    (a `rustup target` checklist), target OS, minimum Windows version, minimum supported Rust version, Kubuno desktop
    sources; *Dependencies*: a summary with links to the crate manager and the Reference Manager.
  - *Win32 resources*: an icon, an application manifest (DPI awareness, UAC level, long paths, visual styles, or a
    file of your own) and version information (file version, product, description, company, copyright) embedded in
    the executable by the SDK - no build script or crate dependency; empty fields come from `Cargo.toml`.
  - *Build*, per configuration: the `[profile.dev]` / `[profile.release]` settings (opt-level, debug info,
    incremental, LTO, codegen units, panic strategy, overflow checks, debug assertions, strip), features (default
    features, a checklist of the crate's features, all features), treat warnings as errors, cfg flags, rustc flags,
    target directory.
  - *Package*: version, authors, description, readme, links, license (common licenses to pick or any SPDX
    expression), keywords, crates.io categories, publish, include/exclude.
  - *Code Analysis*: run Clippy on build (its lints in the Error List), the Clippy lint groups, `unsafe_code` and
    `missing_docs` levels (`[lints]`), rustfmt settings (`rustfmt.toml`) and format on save per project.
  - *Debug*: arguments, working directory, environment variables and backtraces on panic, also in a launch-profile
    dialog.
  - Values are written to `Cargo.toml`, `rustfmt.toml` and `main.rs` **surgically**: only the edited line changes,
    comments and order are kept, fields inherited from the workspace show the inherited value, and each change is
    one undo step of the file. Invalid values are refused with a message under the field.
- **Kubuno: Dialog Gallery** (Tools menu, experimental instance only): opens every dialog of the extension with
  sample data, to check them in each Visual Studio theme.
- **Windows Forms-rich Properties window for every control of a view (EVT-7c of `docs/EVENTS.md`)**: each control
  now lists the properties it inherits, sorted into the Windows Forms categories (Accessibilité, Apparence,
  Comportement, Données, Design, Focus, Disposition, and Fenêtre for the view itself), each with a French or English
  description, and the running application really honours them:
  - *Apparence*: `BackColor`/`ForeColor` (theme colours by default, which follow light, dark and high contrast; free
    colours allowed), `Font`, `Cursor`, `RightToLeft`, `BackgroundImage`/`BackgroundImageLayout`, `BorderStyle`, and on
    buttons and labels `TextAlign`, `Image`, `ImageAlign`, `TextImageRelation`, `UseMnemonic` (`&Save` underlines the
    S while Alt is held and Alt+S clicks the button; on a label it moves to the next control).
  - *Comportement*: `Enabled`, `Visible`, `TabIndex`/`TabStop`, `ToolTip` (with a `<ToolTip>` component for the
    delays, like Windows Forms' extender), `ContextMenu` (a `<ContextMenu>` of `<MenuItem>`s opened by a right click),
    `AllowDrop` (files dropped on the control raise `OnDragDrop`), `UseWaitCursor`, and per control `ReadOnly`,
    `MaxLength`, `AcceptsTab`/`AcceptsReturn`, `PasswordChar`, `CharacterCasing`, `HideSelection`, `WordWrap`,
    `AutoCheck`, `ThreeState`/`CheckState`, `Sorted`, `Minimum`/`Maximum`/`SmallChange`/`LargeChange`, `Increment`,
    `DecimalPlaces`, `ThousandsSeparator`.
  - *Accessibilité*: `AccessibleName`, `AccessibleDescription`, `AccessibleRole` reach screen readers and UI
    Automation (Narrator, Accessibility Insights) through a real accessibility tree of the window.
  - *Disposition*: `Location` and `Size` as expandable rows (X/Y, Width/Height), `Margin`, `Padding`, `MinimumSize`,
    `MaximumSize`, `AutoSize`/`AutoSizeMode`, `AutoScroll`; *Design*: `Locked` (the designer no longer moves or
    resizes the control), `Modifiers`, `GenerateMember`; *Focus*: `CausesValidation`.
  - The view (the window): `Title`, `Icon`, `StartPosition`, `FormBorderStyle`, `ControlBox`/`MinimizeBox`/`MaximizeBox`,
    `ShowInTaskbar`, `TopMost`, `Opacity`, `WindowState`, `AcceptButton`/`CancelButton` (Enter/Escape), `KeyPreview`,
    `MinimumSize`/`MaximumSize`; the design surface draws the window frame accordingly.
- **Property editors like Windows Forms'**: a colour editor with the Kubuno theme colours first (each shown in its
  light and dark variants), then Custom, Web and System tabs and the contrast of the colour against its counterpart;
  the font dialog; an image picker listing the project's images (a file from elsewhere can be copied next to the view);
  a cursor list; a collection editor (items, columns, tabs...) and a string list editor; a binding editor listing the
  view model's fields. They follow the Visual Studio theme (dark, light, blue, high contrast).
- **Bold values, Reset and multi-selection** in the Properties window: a value that differs from its default is bold,
  Reset restores the default by removing the attribute, and several selected controls are edited together.
- **Contrast warnings**: a free colour whose text would not stand out enough from its background (WCAG AA) in the light
  or the dark theme is underlined in the `.kbview` with the measured ratio; the view still builds and runs.
- **IntelliSense for the inherited properties**: completion and hover in `.kbview` files now offer every inherited
  property (and the view's own on the root element), say which level it comes from, and note older names.
- **The Kubuno core and web modules in Visual Studio** (`docs/WEB.md`). **Tools > Kubuno Core Web: Generate Solution**
  turns the core or a module repository into a solution: one `.rsproj` per Cargo package, the frontend as a Visual
  Studio JavaScript project (`.esproj`, npm/Vite build, TypeScript IntelliSense, browser debugging through
  `launch.json`), a `.slnx` (`Kubuno.Core.Web.slnx`, `Kubuno.<Module>.slnx`) and shared multi-project launch profiles
  (`.slnLaunch`). **Generate Multi-Repository Solution...** puts the core and the chosen modules in one
  solution, with Visual Studio's Git tooling following every repository.
- **F5 on the core** starts a development core of this machine (`%LOCALAPPDATA%\Kubuno\dev-core`, configured by
  environment only, no file written) under the debugger; with the frontend project, Vite's dev server and Edge with
  the script debugger. **F5 on a module** builds the backend and the frontend, deploys them into the dev core (the
  Windows `deploy_local.sh`), starts the core, attaches the debugger to every module process the core starts and
  opens the browser on the module; the module's frontend project rebuilds its bundle into the running core on save.
- **Development database guard**: a core started from Visual Studio connects only to the database named by
  `KUBUNO_DEV_DATABASE_URL`, and refuses one whose name does not look like a development database (`kubuno_dev`,
  `kubuno_test`...) unless `KUBUNO_DEV_ALLOW_ANY_DATABASE=1` - the core migrates its database at startup. The
  password is never shown. `msbuild <project>.rsproj -t:KubunoCheckDevDatabase` gives the same verdict.
- **Frontends on the Linux server's checkouts build on Windows**: when `node_modules` was installed by Linux, it is
  left untouched and the Windows builds of its native packages (rolldown, lightningcss, Tailwind's oxide) come from a
  local overlay, with `.cmd` shims for its commands; Node.js comes from Visual Studio when none is installed.
- **Kubuno.Web.Sdk** 1.0.0, an additional MSBuild SDK shipped with the extension: the web roles of a `.rsproj`/`.esproj`,
  `SQLX_OFFLINE` for a package with a `.sqlx` cache, and the command-line targets `KubunoDeployModule` and
  `KubunoPackModule` (`dist\<id>-<version>-windows-x86_64.kbpkg`, with `SHA256SUMS`, like `build_kbpkg.sh`).
- **Tools > Kubuno Core Web: Package Module (.kbpkg)**, **Check Versions** (`_tools/check_versions.py`, or its built-in checks
  when Python is not installed), **Prepare npm Floors...** and **Prepare Shared Crate Tags...** (the edits of
  `bump_npm_floors.sh` and `bump_shared_crates.sh`, shown and confirmed first; nothing is committed, tagged or pushed).
- **The development database through an SSH tunnel** (`docs/WEB.md`, "The development database"). New page
  **Tools > Options > Kubuno > Remote Linux host** (host `192.168.1.220`, user, SSH port, private key
  `%USERPROFILE%\.ssh\id_ed25519_kubuno`, Kubuno-only known hosts file, tunnel mode and ports), kept in Visual
  Studio's settings, never in a repository. F5 / Ctrl+F5 of the Kubuno Core Web profiles opens the tunnel
  `localhost:55432` → the host's PostgreSQL with Windows' OpenSSH when `KUBUNO_DEV_DATABASE_URL` points at
  `localhost:55432`, reuses it at the next launches and closes it with Visual Studio; **Tools > Kubuno Core Web: Open
  Development Database Tunnel** opens it without starting a core. Never a password prompt and never a dialog: a
  failure cancels the launch with an info bar that names the fix (key not authorised, with a "Copy the public key"
  link; host unreachable; local port taken...). A host seen for the first time shows its key fingerprint with an
  **Accept** button; host key checking is never turned off, and a changed host key is refused. The development
  database guard is unchanged (`kubuno_dev` passes).
- **The dev core's log in the Output window**: F5 of a Kubuno Core Web profile follows the core's console (its tracing
  log and what its modules print) into a **"Kubuno Core Web (serveur)"** pane, colours removed and the database
  password masked.
- **Module F5, checked against a real development database**: the debugger now really attaches to the module process
  the core starts (it was refused with "operation not supported" while the core itself was being debugged); Stop
  Debugging no longer leaves the module running without its core; a module checked out outside `..\core` gets the
  host frontend of the last core launched; the "Kubuno Core Web Module" template's API route and page now go through
  the core like the real modules (`/api/v1/<id>/hello` with `@kubuno/sdk`'s client, signed in) - the page used to get
  a 404.

### Changed

- **Kubuno desktop programs are linked statically: no `kubuno_ui` DLL anywhere** (`docs/DESIGNER.md` §16, product
  decision of 2026-10-03: the apps ship from their own repositories on their own schedules, so no Rust DLL is
  shared; Kubuno Desktop is a service dependency, never a binary one). The designer's design build compiles the
  surface against the project's own `kubuno_ui`/`kubuno_views`/`kubuno_controls` rlibs and the project's crate into
  one self-contained `kubuno-design-surface.exe` (no DLL copy, no SHA-256 check; the graph's native library paths
  are passed to the link). The `surfaceInfo` handshake is version 2; a surface built against a `kubuno_ui` DLL (a
  desktop checkout older than 2026-10-03) is refused with a message asking to update it, and such a project shows
  the bundled preview with the reason. The VSIX ships `kubuno-views-ls.exe`, `kubuno-data-tool.exe`,
  `kubuno-resources-tool.exe` and `view_embed.exe` alone, and its build refuses a tool that still imports a Rust DLL.
  F5 and Test Explorer keep the PATH entries `cargo run`/`cargo test` add, for other Rust programs built with
  `-C prefer-dynamic`; Kubuno programs need none. Just My Code treats the framework as external code by function
  name only. Info bar and refusal texts no longer mention `kubuno_ui.dll`.
- **Kubuno Core Web F5 opens Google Chrome by default.** The dev core's page opens in Chrome, Microsoft Edge only when
  Chrome is not installed, then the default browser (`KubunoBrowser`: `chrome`, `edge`, `default`); generated and
  template `launch.json` files, and their `.vscode` copies, list the Chrome configuration first, so script debugging
  starts in Chrome. Their source map mapping names the URL the core really serves a module's bundle at
  (`/modules/<id>/`).
- **The view designer is shared by the Kubuno targets** (`docs/WEB-VIEWS.md` WV-8, `docs/ARCHITECTURE.md` "Layers
  (as built)"): the WinForms-like designer (Toolbox, Properties and its type descriptors, events ⚡, collection editors,
  smart tags, resource, icon and binding pickers, error banner, design-surface protocol), the `.kbview` language client
  and the `.kbres` resource editor moved from the desktop layer into a new views layer (`Kubuno.Views`,
  `Kubuno.Views.Logic`, tested by `Kubuno.Views.Tests`), which the desktop and web layers both build on - so the web
  views designer reuses it. The desktop layer keeps the Rust design surface (`view_embed.exe`, rendering with the
  project's own `kubuno_ui`), plugged into the designer through the new `IProtocolDesignSurfaceHost` interface, which the
  WebView2 surface will implement next. Nothing changes for the desktop designer, and settings, window layouts, key
  bindings, toolbox and project types are kept: every GUID, settings key and identifier is unchanged.
- **The extension's internal shared layer is renamed `Kubuno.Shared`** (formerly `Kubuno.Core`: assemblies, namespaces,
  projects, `src\Shared\`), so it is never confused with the products Kubuno Core Web (the server) and Kubuno Core
  Desktop. Every package, command, tool window and editor GUID, settings key (the remote Linux host page keeps its
  former classic key), unified settings id, CPS capability and template id is unchanged: existing settings, window
  layouts and projects keep working.

- **`Kubuno.Rust.Sdk` 1.1.1 and `Kubuno.Web.Sdk` 1.0.1** (rebuilt from the current sources): the task assembly packed in
  `Kubuno.Rust.Sdk` 1.1.0 predated the `Kubuno.Rust.Cargo` / `Kubuno.Rust.Launch` split and the fix of « Unknown Cargo
  build event », so a build through the SDK could fail with `Unknown Cargo build event` or reject
  `DiagnosticsAsItems`. NuGet caches an SDK by version, so the stale 1.1.0 package would have kept being served: the
  fixed tasks ship as 1.1.1 (and `Kubuno.Web.Sdk`, which bundles the same Cargo library and its own tasks, as 1.0.1).
  New projects, the project templates, the `.rsproj` generator (« Generate Rust projects »), the web solution generator,
  the samples, the documentation and the SDK feed bundled in the extension all use the new versions; the per-solution
  feeds (`.kubuno\sdk-feed`) of the existing solutions are regenerated and their projects point at 1.1.1 / 1.0.1.
- The designer's **Design / XML / Split** buttons use Visual Studio's command-bar colours (rest, hover, selected),
  in the dark and the light themes, instead of WPF's default grey buttons.

- The designer's **Design / XML / Split** buttons use Visual Studio's command-bar colours (rest, hover, selected),
  in the dark and the light themes, instead of WPF's default grey buttons.

- **Views specification: one type scale for both targets** (`docs/VIEWS-SPEC.md` §7.1): the desktop now uses the
  web's role sizes (Micro 10.5, Meta 11.5, Body 13.5, Heading 15.5, Title 21.5, page title 22.5), so a `Label Role`
  renders at the same physical size in the web and desktop previews; the table lists each role's token, size, desktop
  format and line box, and the components that keep a literal size outside the scale.
- **Kubuno Core Desktop and Kubuno Core Web are named apart in Visual Studio**: the desktop workspace solution is `Kubuno.Core.Desktop.slnx`, the web server solution `Kubuno.Core.Web.slnx`; the docs follow.

- The **"Kubuno Module"** project template is now **"Kubuno Core Web Module"**, laid out like today's modules: the
  backend `.rsproj` with Kubuno.Web.Sdk (`kubuno-<id>` package, shared crates by git tag, sqlx 0.9, the `KUBUNO_*`
  environment the core gives a module, migrations in the module's own schema), the frontend `.esproj` (Vite 8,
  React 19, TypeScript 6, Tailwind v4 in the `kubuno-module` layer, `@kubuno/*` at the published versions) added to
  the solution with the backend depending on it, `module.toml`, `build_kbpkg.sh`, an English README and CHANGELOG.
- **Kubuno Core Web and Kubuno Core Desktop are named apart**: "Generate Visual Studio Projects" names a new solution
  `Kubuno.Core.Web.slnx` for the web server's repository, `Kubuno.Core.Desktop.slnx` for the desktop workspace and
  `Kubuno.<Module>.slnx` for a module; the desktop templates are tagged "Kubuno Core Desktop" in Create a new project
  ("Kubuno Core Desktop Application") and Add New Item ("Kubuno Form (Kubuno Core Desktop)"...), the module template
  "Kubuno Core Web"; template IDs are unchanged. In Solution Explorer, the Kubuno Core Web server project and module
  backends get web icons.
- **Every part of Kubuno Core Web and of a module is a project** in its solution, grouped in Server / Libraries /
  Frontend / Packages folders: `@kubuno/ui`, `@kubuno/sdk` and `@kubuno/drive` are projects of their own in
  `Kubuno.Core.Web.slnx`, showing their real sources (in the host app's tree) and building their type tree and, for
  `@kubuno/ui`, the library into `obj\package` (the committed package files and `npm publish` stay with `build.sh` and
  the developer), before the host app. A module's Cargo workspace members (p2pnas), git submodules and extra npm
  packages become projects too. The generator never references a project of another repository and refuses a
  multi-repository solution in which a module reaches another module or the core's sources (module isolation).
- The vitest specs of the host app are no longer declared to Test Explorer: Visual Studio's JavaScript test adapter
  failed to load next to the Rust one (System.Text.Json conflict) and reported an error on every run.
- A **library crate's `.rsproj` can no longer be started** (Start and Start Without Debugging are disabled for it)
  instead of failing with a modal "the Rust executable ... does not exist" message; the web solutions make the
  program (`kubuno-core`, a module's backend) the startup project.

- **Kubuno programs never load a `kubuno_ui` library of another build** (`docs/DESIGNER.md`, section 16): every
  build of the Kubuno desktop library is now named `kubuno_ui-<hash>.dll` and each program imports its own, so the
  « Point d'entrée introuvable … kubuno_ui » dialog cannot happen any more and a missing library is reported under
  its own name. The extension follows: F5 and the debugger find the library and its symbols in the build's `deps`
  folder (verified with a breakpoint inside `kubuno_ui`), Just My Code treats `kubuno_ui-*.dll` as framework code,
  the designer copies into its preview folder the library build the preview imports (with its symbols) and checks
  that file, and the extension ships the builds its bundled `kubuno-views-ls.exe`, `kubuno-data-tool.exe` and
  fallback preview import. Previews built by an earlier version are rebuilt once. Programs of an older desktop
  checkout (plain `kubuno_ui.dll`) keep working.
- `Kubuno.Rust.Sdk` is now version 1.1.0 (new projects and the templates use it): an SDK is cached by version, so
  the changes above could not reach a machine that already had 1.0.0.
- A project that is a member of a larger Cargo workspace uses the workspace's target directory and `Cargo.lock`,
  always lets cargo decide whether it is up to date (its path dependencies can change too), and Clean removes only
  its own package's files instead of the whole workspace's.
- A Visual Studio instance started with a root suffix (an experimental instance) no longer redirects the Kubuno SDK
  source of your NuGet.Config to its own copy; it only adds the source when none works.

- **The extension is organised in layers, ready for Kubuno web modules and mobile apps** (`docs/ARCHITECTURE.md`,
  "Layers (as built)"): Kubuno.Core (shared Visual Studio infrastructure: themed dialogs, settings plumbing, the Kubuno
  Output pane, the MCP bridge, the layer contracts), Kubuno.Rust (rust-analyzer, Cargo, `.rsproj`, debugging, Test
  Explorer, templates), Kubuno.Desktop (the `.kbview` language server client, the view designer, the data and printing
  tooling), and the new Kubuno.Web and Kubuno.Mobile layers, registered but still empty. Nothing changes for users: it
  is still one VSIX with the same package, commands, tool windows, options pages, settings (saved values are kept),
  editor, templates and project type, and it still loads only for Rust work. Contributors: the assemblies are renamed
  (`Kubuno.VisualStudio.Core` became `Kubuno.Rust.Logic`, `Kubuno.VisualStudio.Designer` and `Kubuno.VisualStudio.Views`
  became `Kubuno.Desktop`, `Kubuno.Cargo`/`Kubuno.Launch`/`Kubuno.TestAdapter` became `Kubuno.Rust.*`,
  `Kubuno.Mcp`/`Kubuno.Mcp.Bridge` became `Kubuno.Core.Mcp*`...), as are the test projects, and a new test project,
  `Kubuno.Architecture.Tests`, fails when a layer references a layer above it or a sibling target.
- **F7 in the view designer opens the view's code** (`main_view.rs`), like Windows Forms opening `Form1.cs`; a view
  without a same-stem `.rs` file still shows its XML. Shift+F7 in the code goes back to the designer.
- **Inline hints follow C#'s defaults**: rust-analyzer's grey hints (`: FileWatcher`, `title:`, `opts:`...) are no longer
  always on. They appear only while Alt+F1 is held, like C#'s "display inline hints when pressing Alt+F1". Tools >
  Options > Kubuno > Rust > Inline hints now has per-kind switches like C#'s "Inline Parameter Name Hints" and "Inline Type
  Hints": parameter names (with "for literals" / "for everything else"), types (hide when the type is apparent, hide on
  variables holding a closure, closure parameter types), method chains, closure return types, elided lifetimes, binding
  modes and names after closing braces. A change applies to the open editors immediately, without restarting
  rust-analyzer. A stored choice of "Always" (the first release's default) moves to the new default once; any other
  stored choice is kept.
- **Options are native Visual Studio 2026 settings**: Tools > Options > Kubuno (Rust, Views, Designer, Debugging) no
  longer shows "These settings have not been migrated yet" with links to the legacy dialog. The pages are searchable,
  editable as JSON ("Modify user settings in JSON"), available in English and French, and take effect live where they can
  (inline hints, CodeLens). Values from earlier versions are copied over once. Visual Studio 2022 keeps the classic pages.

- The Rust standard library's natvis files are no longer copied into `Documents\Visual Studio 2022|18\Visualizers`
  (rustc already embeds them in every PDB); the copies earlier versions put there are removed.
- **The application log no longer shows every event**: a new *Kubuno Desktop Application* logs at the `info` level,
  also in Debug; set `KUBUNO_LOG=debug` (or call `host::diagnostics::set_max_level`) to see the per-event lines again.
  The template's window now takes its title, position, border and other window properties from the view.
- Text with `&`, quotes, `<` or line breaks is shown and edited as typed in the Properties window (`&Save`, not
  `&amp;Save`) and escaped when written to the `.kbview`; the collection editors escape it the same way.
- Older property names keep working and are shown as hints: `Align` → `TextAlign` (Label), `Min`/`Max` →
  `Minimum`/`Maximum`, `Step` → `SmallChange`/`Increment`, `LargeStep` → `LargeChange`.

- **Your own controls in the designer (EVT-7b of `docs/EVENTS.md`)**: custom controls (`#[derive(Component)]`, drawn
  by their own `on_paint`), user controls (a `.kbview` with `<UserControl x:Class="…">` and its code-behind) and
  non-visual components written in your project are usable as elements of its views. The views' IntelliSense knows
  them as soon as you save (completion, validation, hover, go to definition - no build needed); after a build, the
  designer renders them with your real code, the Toolbox shows a "*Project* Composants" tab with them, and the
  Properties window lists their properties with the categories and descriptions of your `#[category]` /
  `#[description]` attributes. "Choisir des éléments…" (designer context menu) adds controls from other crates.
- **Component tray** under the design surface for the view's non-visual components (`<Timer>`, your own components):
  select, double-click for the default event handler, Delete.
- **"Substituer des membres…"** (light bulb in a Rust control's `impl Control for …` or on its struct): pick the
  overridable members of the control's class chain in a checklist; each is inserted with its exact signature and a
  body calling the base behaviour. Snippets `onpaint`, `event`, `handler` and `prop` in Rust files.
- **Item templates** *Contrôle personnalisé Kubuno*, *Contrôle utilisateur Kubuno*, *Contrôle hérité Kubuno* (the base
  control is picked in a small dialog) and *Composant Kubuno*, in Add New Item and in the project's "Ajouter" menu: the
  file is named after the Rust module (`RoundButton` → `src
ound_button.rs`) and the module is declared in
  `main.rs`/`lib.rs` for you.

- **The Events tab (⚡) works like Windows Forms' for existing handlers**: the value cell of an event is now a
  dropdown of the code-behind's handlers that can take that event (a method whose sender and argument types fit,
  or one that takes none, or `&dyn EventArgs`, plus the entries of a `handlers!` table); picking one binds the
  event to it. Typing a new name for an event that already has a handler **renames the handler** - the `On...`
  attributes of every view of the folder that use it, the Rust method (or the table entry and its function) and
  its calls - with one undo step per file, through the open editors (unsaved changes included). Clearing the
  value removes the attribute, and also deletes the handler when it is still the empty stub the designer
  created and nothing else uses it.
- **Renaming a handler method in the Rust editor** (F2 / Ctrl+R, R) renames it in the `.kbview` files too, and in
  its `handlers!` string; **F2 on a handler name in a `.kbview`**'s XML renames the method as well.
- **"Handler not found" warnings in `.kbview` files**: an event naming a handler the code-behind does not have,
  or one that cannot take the event's arguments, is underlined and listed in the Error List, with the quick fixes
  *Create handler `x`* (adds the typed method to the code-behind) and *Use `closest_name`*; an older event name
  such as `OnToggled` gets *Use `OnCheckedChanged`*. The warnings update when the code-behind is saved.
- **"Convert to Typed Handlers"** in the design surface's context menu (right-click on the canvas background):
  the same conversion as the light-bulb action of the XML editor.

- **Hover tooltips (Quick Info) that look like C#'s**, for Rust and for `.kbview` files. Hovering a Rust
  symbol now shows Visual Studio's own symbol icon (method, struct, trait, field, constant, macro, module...,
  with the lock/heart overlay for private/`pub(crate)` items, the same as in Solution Explorer), the
  declaration on one colored line (`pub fn new(x: f64, y: f64) -> Self`, keywords, types, traits, generics,
  lifetimes and parameters in the C# editor colors), the containing path in grey below it
  (`kubuno_views::events::args::MouseEventArgs`), then the documentation as readable text: paragraphs,
  inline code in the code font, bullet lists, clickable links, code examples as colored monospace lines.
  Only the summary and the *Panics*/*Errors*/*Safety* sections are shown, long documentation ends with "…".
  Memory layout and generic substitutions (`K = String`) appear as small grey notes. Hovering a `.kbview`
  element shows its Kubuno control icon, its name and its description; an attribute shows
  `Text: String = ""`, `event OnClick(MouseEventArgs)` or `Variant: enum = "Primary"` with its valid values,
  and descriptions are in French when Visual Studio is in French. Errors under the mouse are still shown
  below, separated by a line, as for C#. Previously the tooltip showed rust-analyzer's raw markdown
  (code fences, `---` separators).

- **Typed event handlers, like a Windows Forms form's**: a new *Kubuno Desktop Application* (and a new
  *Kubuno View* item) now declares its handlers as methods of the view model, in an impl marked
  `#[kubuno_views::event_handlers]` - `fn on_hello_click(&mut self, sender: &Sender<Button>, e:
  &MouseEventArgs)` receives the button that was clicked and the click's arguments. Double-clicking a control on
  the design surface, or an event in the Properties window's Events tab, adds such a method with the right
  sender and argument types (`&mut KeyEventArgs` for KeyDown, `&CheckedChangedEventArgs` for a switch...), and
  the editor opens on it. Projects created earlier, with a `handlers!` table, keep building and working
  unchanged, and keep getting table-style handlers.
- **"Convert the handlers! table to typed handlers"**: a quick action (light bulb, Ctrl+.) in a `.kbview`'s XML
  editor rewrites its code-behind's `handlers!` table into typed methods and updates the `runtime.frame(...)`
  call, in one step.

- **The Properties window's Events tab (⚡) lists every Windows Forms event of a `.kbview` control, grouped
  by category**: Action, Mouse, Key, Focus, Behavior, Layout, Property Changed..., with the event's
  description (in French when Visual Studio is in French) in the description pane and Windows Forms names
  (Click, MouseDown, KeyPress, GotFocus, Validating, CheckedChanged...). The view's root element also lists
  Load, Shown, Activated and Deactivate. A handler written under an older event name (`OnToggled` on a
  switch, now CheckedChanged) shows in the new row and is edited in place, so existing views keep their
  spelling.
- **Double-clicking a control on the design surface creates its default event handler**, like the Windows
  Forms designer: Click for a button, CheckedChanged for a switch or a check box, TextChanged for a text
  field, SelectedValueChanged for a combo box, Load for the view itself (double-click its title bar or empty
  area)... If the control already has one, its code opens at it. The design surface's context menu *Create
  Handler* lists the default event first, then the control's own events.
- **A handler created by the designer now compiles**: the entry it adds to a `handlers!` table was refused
  by the macro until the fix in `kubuno-views` (desktop changelog); rebuild the project to pick it up.
- **The running application raises those events in the Windows Forms order** (from `kubuno-views`, see the
  desktop changelog): MouseDown, Click, MouseClick, MouseUp for a click, and so on.

- **The `.kbview` designer renders with the project's own `kubuno_ui.dll`**: once the project has been
  built, the designer's preview is compiled against the project's dependency graph and loads exactly the
  `kubuno_ui.dll` the application loads, so a change to the Kubuno controls or styles the project uses
  shows in the designer after the next build - no mismatch between what the designer draws and what the
  application draws. Until then (or when that preview cannot be prepared) the designer uses the preview
  runtime bundled with the extension and says so in a thin bar at the top of the design view ("Preview:
  bundled runtime - build the project to use its kubuno_ui.dll"), with a *Build* link. The switch is
  automatic, and after every later build of the project the preview restarts on the new runtime while
  keeping the selection. The preparation takes a couple of seconds after a build, runs in the
  background (it can be canceled from the bar) and reports its progress and errors in the *Kubuno*
  output pane. A preview whose loaded `kubuno_ui.dll` is not the one it was built against is refused
  with a clear message instead of running on mismatched code.

- **A "Dependencies" node like a .NET project's**: under a `.rsproj`, *Dependencies* (*Dépendances* in a
  French Visual Studio) now shows the resolved dependency graph in categories with the .NET project
  system's icons - *Procedural macros* (like *Analyzers*, including the ones a dependency brings in),
  *Toolchain* (like *Frameworks*: the Rust version, channel and target, with `std`/`core`/`alloc`/
  `proc_macro`/`test`), *Crates* (registry crates, like *Packages*), *Projects* (path dependencies) and
  *Git*. Every crate shows its resolved version and expands into its own dependencies; dev- and build-
  dependencies carry a `[dev]`/`[build]` badge; an unresolved dependency gets the yellow warning icon, a
  yanked version too, an outdated one an "update available" marker (checked against crates.io in the
  background); an optional dependency no feature enables is dimmed, as is one only used on another
  platform. Errors (a broken `Cargo.toml`, a failed resolution) appear as a node under *Dependencies*.
  The tree refreshes when `Cargo.toml` or `Cargo.lock` changes, never blocks Visual Studio, works
  offline and keeps expanded nodes expanded.
- **Context menus on the Dependencies tree**: *Add Project Reference...*, *Manage Crates...*, *Update
  Crates* (`cargo update`), *Remove Unused Dependencies...* (through cargo-machete, or cargo-udeps with an
  installed nightly toolchain; when neither is installed, a message says how to install them), *Scope to
  This* and *New Solution Explorer View*; on a dependency: *Open Documentation* (docs.rs, the toolchain's
  local documentation, or `cargo doc --open`), *Open Source Code*, *Update* (`cargo update -p`),
  *Remove* (`cargo remove`), *Copy Full Path*, *Open Folder in File Explorer* and *Properties*.
- **Properties window (F4) for a dependency**: name, requested and resolved version, latest version,
  source (registry, path, git URL and commit), path, activated and requested features, default
  features, optional, type (normal/dev/build), target (`cfg(...)`), license, repository, description -
  read-only, each with a description, like a .NET package reference. The toolchain node shows the Rust
  version, channel, target, commit, LLVM version and sysroot.
- **Reference Manager** (replaces the former "Project reference" checklist): Projects > Solution lists
  the other `.rsproj` projects, Browse > Recent the path dependencies outside the solution; search box,
  details pane, and *Browse...* to reference any crate folder. OK applies `cargo add --path` /
  `cargo remove`.
- **Crate manager**, the counterpart of NuGet's package manager (opened from the Dependencies node, a
  dependency, or *Add > Cargo dependency (crate)...*): *Browse* searches crates.io (download counts,
  descriptions, most downloaded crates first), *Installed* lists the project's registry crates (works
  offline), *Updates* the outdated ones (with *Update all*). The details pane offers the version,
  dependency type, default features and each feature as a checkbox, license, links, minimum Rust
  version, and *Install* / *Update* / *Uninstall* through `cargo add`/`cargo remove`, whose output goes
  to the "Kubuno" Output pane. It follows the Visual Studio theme and language.

- **Views work like Windows Forms forms**: the *Kubuno Desktop Application* project template and the
  *Kubuno View* item template now create an absolute surface - a `<Panel DesignWidth="800"
  DesignHeight="450">` root whose controls have their own `X`/`Y`/`Width`/`Height` and an `Anchor`
  (the Status field stretches with the window, anchored Top, Left, Right; the button stays top-right).
  `Anchor`/`Dock` are therefore usable on every control of a new view, as on a new WinForms form,
  instead of being greyed out under the former `Card` > `Stack` layout. The generated application opens
  its window with the view's design size as its client area and relays out the anchored controls on
  every resize. Existing views are not changed.
- **Toolbox drops into a Panel are placed like WinForms controls**: at the drop point (whole pixels),
  with a default size suited to the control (a button 100 x 36, a text field 200 x 36, ...) and
  `Anchor="Top, Left"`; a Toolbox double-click does the same.

### Fixed

- **The VSIX can no longer ship a half-built or out-of-date web design host.** A VSIX built while the design host was
  only half built (21 of its 55 files) and from an older element registry made the designer of web views report
  « unknown property » errors (`FontWeight`, `HtmlTag`, `AutoSize`) on views the build accepts. The build now reads
  the host's manifest (`design-host.json`) and fails when a listed file is missing, when the files it would package
  differ from the manifest, or when the host was built from another `kbview-registry.web.json` than the core
  checkout's (`/p:KubunoWebDesignHostRegistry`). The default host folder follows the core's move to `web/`.

- **Web designer: no false registry errors on module projects.** A module's views (drive) opened in the designer while
  its dev server was not running showed errors such as « `Label` has no property `HtmlTag` » although `kbview-tsc`
  compiled them clean: the design host bundled with the extension compiled with the element registry it was built
  with, older than the project's `@kubuno/ui`. The designer now hands the bundled host the project's own registry (the
  one `kbview-tsc` reads, re-sent when an `npm install` changes it), so both report the same errors.
- **Web designer: projects opened through a junction or link load their code-behind.** A solution opened through a
  junction, a symbolic link or a `subst` drive (`C:\kubuno-build` → `E:\kubuno-build`) showed its views without their
  code-behind (« code-behind not loaded »). « Démarrer le serveur de développement » now starts the dev server from the
  folder's real path, and the designer recognises a running dev server whichever spelling it was started from (a
  server started by hand from a link is reported in Output > Kubuno). Paths are compared by their real location and
  case on disk.
- **Web designer: module projects without `@kubuno/host-runtime`.** A module's dev server shows the design page from
  the `@kubuno/host-runtime` package; when the package is not installed, the designer keeps the bundled host and the
  bar says what to install (`npm install -D @kubuno/host-runtime`, then « Réessayer ») instead of showing a blank page.
  A dev server page that never starts falls back to the bundled host after 90 seconds, with the reason in the bar.

- **Control libraries named `kubuno-…` show in the Toolbox and the designer.** A project's path dependency whose name
  starts with `kubuno` (the shared `kubuno-shell-controls`, a third party's `kubuno-acme-widgets`) was taken for part
  of the framework: its controls were missing from the project's Toolbox tab and editing them did not mark the design
  surface out of date. Only the framework's own crates are skipped now, by an explicit list (`FrameworkCrates` in
  `Kubuno.Views.Logic`, identical to `FRAMEWORK_CRATES` of the Rust crate `kubuno-views-meta`, a test checks both;
  `docs/DESKTOP-MIGRATION.md`, "Shared control libraries").
- **Views are colored again, like XAML**: elements, attributes and their `x:`/`d:` prefixes, values, comments,
  handler names (as methods) and the `{Binding …}` / `{Res …}` markup extensions, in the designer's XML pane, the code
  view and any text editor, in the dark and light themes. Visual Studio dropped the whole views grammar over two
  malformed rules inherited from the XML grammar it is based on, its theme named classification types Visual Studio
  does not register (the XML editor's "XML Name"…), and the handler rule never applied.
- **No more red `x:` everywhere in a view's code**: a view shown by Visual Studio's XML editor (a Visual Studio
  instance whose configuration cache missed the Kubuno registrations) underlined every `x:Name` as an undeclared
  prefix (43 errors on the ribbon sample) and offered no Kubuno completion. The views now declare their namespaces,
  and such an instance is detected and explained (see Added).

- **A nested user control reads its own design data and images**: a user control placed by a view of another
  folder resolved its relative paths (`d:ItemsSource="design/rows.json"`, image files) against the folder of the
  view nesting it, so the designer showed generated rows instead of its sample data. They now resolve next to its
  own `.kbcontrol` (`kubuno-views`: `ClassRegistration::view_dir`, registered by the derive).

- **Kubuno Core Web F5: the dev core stays in its own folder.** Since the core chooses its directories per platform
  (`kubuno-paths`), a core started by F5 ran in Windows' *system* mode: it read `%ProgramData%\Kubuno\config.toml` (an
  installed Kubuno's configuration) and would have written its state, backups and module data there. F5 now gives it
  `KUBUNO_PATHS_MODE=user` and every `KUBUNO_PATHS_*` directory inside `%LOCALAPPDATA%\Kubuno\dev-core` (docs/WEB.md §6).
- **Stop Debugging no longer leaves modules running.** It ended the core and the debugged module, but every other
  module the core had started (another F5 deployment, a `.kbpkg` install) kept running without its core, holding its
  port. Every process started from the dev core's `modules` and `modules-store` folders is now stopped when the core
  ends, and before the next launch.
- **A web solution opened for the first time starts its program.** With no user options yet, Visual Studio picked a
  module's frontend `.esproj` as the startup project (its F5 starts no core); the core's or the module's backend is now
  made the startup project on that first opening - a later choice of the developer is kept.
- **A failed F5 of a Kubuno web project says why.** Launched among several startup projects (the "Kubuno Core Web +
  navigateur" profile), an exception of the launch only showed Visual Studio's generic "an extension threw" bar; the
  Kubuno Output pane now has the error and its stack.
- **TypeScript breakpoints of a module bind.** The module's source maps said `../src/entry.ts`, which the browser
  resolved against `/modules/<id>/entry.js` to `/modules/src/entry.ts` - one URL for every module - so a breakpoint in
  a module's TypeScript was never hit. F5 now deploys each source map with the absolute paths of the checkout's files.
- **The frontend's F5 starts a browser.** Visual Studio 18 ignores `LaunchJsonFolder` and only reads
  `.vscode\launch.json`, so F5 of a frontend project failed with "Unable to start the previously selected debugger".
  When a web solution opens, its frontends' committed `.kubuno\launch.json` is copied to the (git-ignored)
  `.vscode\launch.json` when that one does not exist.
- Rust test adapter: a failing test is no longer reported as Passed when the libtest output carries CR characters (CRLF captures or CRLF child output re-joined by the runner broke the failures-block parsing); line endings are normalized before parsing.
- Rust projects: a build whose packages run a build script no longer crashes MSBuild ("Unknown Cargo build event."): the `CargoBuild` task logs the build-script event as a low-importance message.
- **Identical files on every OS.** The repository now pins line endings to LF
  (`.gitattributes`), so a checkout on Windows no longer turns scripts,
  manifests or sources into CRLF, and what is built or packaged from it is the
  same whichever OS checks it out.

- **Add New Item on a project node** put a new control's files next to `Cargo.toml` and did not declare its module,
  so the control was not compiled and never reached the Toolbox. The module is now declared from the crate root
  with a `#[path]` (`#[path = "../address_editor.rs"] mod address_editor;`), wherever the file is.
- The designer of a **user control's own view** drew a window frame (title, caption buttons) around it; it is now a
  plain surface, like the Windows Forms UserControl designer.
- **Build skipped after editing a view**: `Kubuno.Rust.Sdk`'s up-to-date check only looked at `src/**/*.rs`, so
  saving only a `.kbview` (embedded by `#[kubuno::view]` and `#[derive(UserControl)]`), or a control added next to
  `Cargo.toml` (its `.rs`, `.kbview` or Toolbox image), left the build « à jour » with the previous version. They
  are now inputs of the build.
- A double-click on an event in a **user control's designer** wrote a free function `fn on_…(vm, value)`. It now
  writes a typed method in the user control's `#[event_handlers]` impl, named `<x:Name>_<event>`, as for a form.
- The Properties window of a user control declared next to `Cargo.toml` (Add New Item on the project node), of a user
  control from a library crate of the project, or of a user control extending another one, was empty or missed the
  base's properties.
- The designer of an inherited view opens at the size of the merged view, and the padlock of a locked base control no
  longer covers its text.
- **Design-time data**: `d:` attributes (`d:Text`, `d:Visible`, `d:ItemsSource` with a JSON array inline or in a file
  next to the view) apply in the designer only. Without `d:ItemsSource`, a Repeater's sample items follow the bound
  fields' names and types (initials, counts, booleans, colours, times, dates) instead of « Label 1 ». The designer
  opens in the language the application starts in (the Windows UI language, when the project has that `.kbres`),
  and « (Par défaut) » is still offered.
- The Toolbox could lose the Kubuno tabs' items after a live theme switch (the Toolbox reloads its items while it
  re-themes, and the designer's context may flicker off and on): the designer now checks, once the switch has
  settled, that its items are still there and reinstalls them otherwise.
- The design surface repainted four times a second while idle (possible flicker); it now paints only when something
  happens.
- Ribbon elements no longer show the irrelevant Location / Size rows (and the other properties the ribbon hides) in
  the Properties window, and the context menu of a ribbon element no longer offers the Layout submenus.
- The View Designer's canvas around the view kept its dark grey after switching Visual Studio to a light theme:
  it now follows the theme's designer background, live, like the Windows Forms designer's.
- A custom control declared in another crate of the application (a path dependency of the project, e.g. its
  control library) is listed in the Toolbox's "<Project> Composants" tab like the project's own controls,
  without going through *Choisir des éléments…*.
- **Light-blue boxes around every control in the View Designer**: *Debug › Kubuno › Paint debug*, a setting that
  is remembered, also reached the design surfaces, whose layout overlay framed each Label, TextField, grid and
  navigator. The overlay is now for running applications only; a design surface never inherits it, and controls
  look exactly as they do at run time.
- New designer option *Show design outlines* (Tools › Options › Kubuno › Designer › Design surface, on by
  default): a faint dashed outline around the containers that are otherwise invisible (a `Panel` or `Stack` with
  no surface, border or background), like Windows Forms' dotted border around a borderless `Panel`. Controls are
  never outlined.
- Designer edits keep the `.kbview`'s own line endings (CRLF or LF), so Visual Studio no longer finds mixed line
  endings after a drop into a CRLF view.
- The Error List pointed at wrong files for a crate of a larger Cargo workspace (paths were read from the crate's
  folder instead of the workspace's).
- F5 did not find the executable of a package whose only program has another name (Drive's `drive.exe`).
- Some build results were lost at the end of a build (the last lines of cargo's output were handled too late): an
  executable not found right after an up-to-date build, possibly a missing error.
- Test Explorer showed no tests for a crate that links a Rust dylib (`-C prefer-dynamic`): its test programs could
  not start without their DLLs on PATH. Unit tests of a `dylib` or proc-macro library were skipped, a crate that did
  not compile hid every other test, and a test program with hundreds of tests failed them all (Windows' command-line
  limit).
- Test Explorer on a workspace whose procedural macro tests use the workspace's dylib (the Kubuno desktop workspace)
  failed with an "output filename collision" on the DLL: such crates now build their tests apart.
- *Generate Visual Studio Projects* put the solution in a member's folder when that member's file was the active
  document.

- A typed data source is no longer reported missing in the Error List ("macro-error: cannot find the data source
  `shop.kbdata`") while the project builds: rust-analyzer expands `data_source!` without the calling file, and the
  macro now finds the file under `src` by its path (kubuno-data).
- **Rust completion**: the list now opens by itself on `Vec::` and `v.` even when they are typed fast (the characters used
  to reach the still-open identifier list as one update and no list was left); it keeps rust-analyzer's relevance
  tiers instead of re-sorting them alphabetically, stars only rust-analyzer's top-relevance items (`new` after `Vec::`,
  no longer `swap_remove` and `remove`), and lifts the constructors (`new`, `with_capacity`, `from`, `default`...) to
  the head of a `Type::` list like C#'s IntelliCode.
- **The `Kubuno.Rust.Sdk` NuGet feed no longer depends on the package having loaded.** Opening an existing `.rsproj`, or
  creating one from a template, as the first action on a fresh machine could fail to resolve the SDK (the package that
  registered the feed loads only after a project has loaded). A new solution, and every solution passed through
  "Generate Visual Studio projects", now carries its own copy of the SDK package (`.kubuno/sdk-feed`) and a
  `NuGet.Config` source for it; the template wizard also registers the bundled feed in the user's `NuGet.Config`.
  See `docs/RSPROJ.md`.
- The Toolbox and Solution Explorer have an icon for the `ToolTip`, `ContextMenu` and `MenuItem` components.
- `The_scanner_ignores_comments_and_strings` (override assistant) failed on a checkout with CRLF line endings: the test's
  source sample is now normalised.

- **Visual Studio no longer names Kubuno in its "improve Startup performance by disabling..." info bar**: the
  extension used to load on every start of Visual Studio (empty start window, C# solutions included) and to spend
  0.7 to 3 s on the UI thread there, loading the whole Toolbox among other things. It now loads only for Rust work
  - a solution containing a `.rsproj`, a Rust or `.kbview` editor, or an opened folder that is a Cargo workspace -
  and its load takes about 20 ms of UI-thread time. The rest (Output pane, MCP bridge, Toolbox cleanup, Open Folder
  launch targets) runs once the solution has finished loading, in the background or when Visual Studio is idle.
  The Kubuno.Rust.Sdk NuGet feed check no longer re-reads NuGet.Config when it has not changed, the Toolbox cleanup
  runs only when a previous session may have left Kubuno tabs behind, and the "Kubuno" pane reports the load time.
- The Kubuno Output pane is no longer flooded with rust-analyzer's "unhandled notification: NotificationReceived"
  errors (a Visual Studio-internal echo, harmless).
- **Dialogs look like Visual Studio's own in every theme**: the Rust targets, Reference Manager, Remove Unused
  Dependencies, "Ajouter" name, Override Members, Choose Toolbox Items, Design Size, inherited control and launch
  profile dialogs, and the crate manager, now use Visual Studio's themed dialog colors and controls (buttons, text
  boxes, lists with readable selection, check boxes), search boxes with placeholder text, and a dark title bar in
  dark themes - no more white windows or default WPF controls.
- **Empty Properties window after reopening a solution**: closing a solution and opening one (or the same one) again
  in the same Visual Studio session left the designer's Properties window, selection sync and Toolbox updates dead
  until Visual Studio was restarted (the designer talked to the restarted Kubuno views language server before it was
  initialized, which stopped it). The designer now waits for the new server, and asks Visual Studio to start it when
  nothing did.

- **Empty Kubuno tabs in the Toolbox for other documents**: with a code file or any other non-`.kbview`
  document active, the Toolbox showed the Kubuno tabs (*Display*, *Choice*, *Text*...) each with its
  "There are no usable controls in this group" text. The Kubuno tabs now only appear while a `.kbview`
  designer is the active document, like the Windows Forms tabs only appear for a Windows Forms
  designer; tabs shared with Windows Forms keep their own controls, and empty Kubuno tabs left by an
  earlier version are removed.
- **Cargo output could be lost**: the extension's process runner could return before the last lines
  of a command's output were read, so a large `cargo metadata` result sometimes came back empty
  ("Could not parse `cargo metadata` output").
- **Crisp Toolbox icons at high DPI**: the Kubuno components' Toolbox icons looked deformed and blurry at
  175 % (uneven circles, soft irregular lines, glyphs touching the cell edges). They are now drawn for the
  pixel grid - 1-pixel strokes on whole pixels, symmetric pixel circles, a 1-pixel margin - like the Windows
  Forms toolbox icons, which Visual Studio's scaling keeps sharp.
### Changed

- **A new Kubuno Desktop Application opens no console window**, in Debug too, like a Windows Forms
  application: the template's `main.rs` starts with `#![windows_subsystem = "windows"]` and logs with
  `tracing`. Under F5 the log lines (and any `println!`) appear in Visual Studio's Output window; without the
  debugger they go to `%LOCALAPPDATA%\Kubuno\logs\<app>.log`; a crash shows an error dialog. To get a console
  back, change that first line to `#![windows_subsystem = "console"]` (see *Console window* in
  GETTING-STARTED, which also gives the one-line change for existing projects). Console applications and
  Kubuno modules keep their console. If the application crashes, a Kubuno-styled window names it, shows the
  error with its details, and offers to open the log or copy the report before it closes.
- `tools/test-templates.ps1` checks the executable of each template: GUI subsystem (no console) for the
  desktop application, console for the console application.

- **Anchor/Dock in the Properties window show their default value like WinForms**: an absent `Anchor`
  reads `Top, Left` and an absent `Dock` `None`, in normal (non-bold) type; `Anchor` written as the
  default in any order is not bold either. A typed `Anchor` value is normalized (`right,bottom` →
  `Bottom, Right`) and an invalid one is refused with the grid's own message.
- `tools/test-templates.ps1 -Run` also checks that a new desktop application's window opens with the
  view's design size as its client area.

- **Multi-selection in the `.kbview` designer, like the Windows Forms designer**: a drag on the empty
  area of a container (or of the view, or of the canvas around it) draws a dashed selection rectangle
  that selects the children of that container it touches; Ctrl+click toggles an element, Shift+click adds
  it, Ctrl+A selects all its siblings; Esc cancels the rectangle. The primary selection (the last clicked)
  has white grab handles, the others filled ones. Dragging, arrow keys, Delete, Cut/Copy/Paste and
  Duplicate apply to the whole selection, and a resize on the primary's handles resizes every selected
  element by the same amount - each gesture is one undo unit. A right-click on a selected element keeps
  the selection.
- **Layout commands (Windows Forms' Layout toolbar and Format menu)**: Align (Lefts, Centers, Rights,
  Tops, Middles, Bottoms - relative to the primary selection), Make Same Size (width, height, both),
  Horizontal/Vertical Spacing (make equal, increase, decrease, remove), Center in View (horizontally,
  vertically), Bring to Front / Send to Back - Visual Studio's own commands, with its icons and names, in a
  new "Kubuno Layout" toolbar shown while a `.kbview` designer is active and in submenus of the surface's
  context menu, enabled only when meaningful (e.g. two movable elements in a Panel to align). Each is one
  undo unit.
- **The Properties window (F4) shows a multi-selection**: the common properties, a blank value where the
  elements differ, and an edit applies to every selected element as one undo unit. The XML view and the
  Document Outline follow the primary selection.

- **Resizable design canvas in the `.kbview` designer, like the Windows Forms designer**: the view is
  shown in a Kubuno window frame (its `Title` in the title bar) at its design size on a dark neutral
  canvas, with three resize handles (right edge, bottom edge, corner), a live relayout and a size tooltip
  while dragging, and scrollbars when it does not fit. Releasing writes the size in ONE undo unit - to
  the root's `Width`/`Height` when it has them, else to the design-time `DesignWidth`/`DesignHeight`
  (800×600 by default), together with the new place of the children its anchors moved. Clicking the
  canvas or the title bar selects the view; the Properties window then lists `DesignWidth`/`DesignHeight`
  under "Layout" ("Disposition").
- **Right-click context menus on the design surface**, native Visual Studio menus (`KubunoCommands.vsct`)
  in VS's language: on an element - View Code (F7), Create Handler › (the element's events), Cut, Copy,
  Paste, Duplicate, Delete, Select › (its containers), Bring to Front, Send to Back, Wrap In › (Stack,
  Panel, Card, GroupBox, ScrollArea - only those the registry allows), Remove Container, Properties; on
  the canvas - Paste, View Code, View Properties, Design Size... (a small dialog). Right-click selects
  first; Shift+F10 and the context-menu key open the selection's menu. Ctrl+C / Ctrl+X / Ctrl+V / Ctrl+D
  work directly on the surface. The clipboard holds the element's XML (a private format plus plain text,
  so XML copied from an editor pastes too); a paste renames colliding `x:Name`s, and a paste or wrap
  the registry forbids is refused with a status-bar message. Every action is one surgical edit through
  `kubuno-views-ls` (new `insertFragment`/`wrapElement`/`unwrapElement` operations) - one undo unit.
- **Dock and Anchor pickers in the Properties window (F4)**: the Windows Forms designer's own drop-down
  editors (the five Dock regions plus None; four Anchor bars around a centre box) edit the attributes
  (`Top, Left, Right`). Under a parent that does not lay out by Dock/Anchor (a `Stack`...), both rows
  stay listed but greyed, with a description saying they only apply inside a `Panel` (as WinForms keeps
  them for a control in a FlowLayoutPanel); the language server warns when they are set there.

- **Extended "Ajouter" project-node submenu for `.rsproj`, matching the WinForms project system's
  own shape** (right-click a `.rsproj` project node > "Ajouter"): **"Référence de projet..."** lists
  every other `.rsproj` in the solution with a checkbox (like Reference Manager), applying whatever
  changed with `cargo add --path`/`cargo remove` - never a hand-edited `Cargo.toml`; **"Vue
  Kubuno...", "Module Rust...", "Test d'intégration...", "Exemple...", "Binaire..."** each prompt for
  a name and add the corresponding item template (`.kbview`+code-behind, `src/*.rs`, `tests/*.rs`,
  `examples/*.rs`, `src/bin/*.rs`) via `ProjectItems.AddFromTemplate` against this extension's own
  installed template files; **"Dépendance Cargo (crate)..."** is a small VS-styled dialog (crate
  name, optional version/features, Normal/Dev/Build) that runs `cargo add`, with cargo's own
  output going to the "Kubuno" pane. All seven are scoped to `.rsproj` only via a
  `ProvideUIContextRule` (`ActiveProjectCapability:RustProjectSystem`) on the shared, shell-owned
  `IDG_VS_CTXT_PROJECT_ADD_REFERENCES`/`_FORMS`/`_MISC` groups the WinForms/C# project system itself
  injects into - not a competing top-level menu. The Dependencies node gained the same "Dépendance
  Cargo (crate)..." entry on its own context menu, plus "Supprimer" (`cargo remove`) on one crate
  node, both via `IVsUIShell.ShowContextMenu` (`Microsoft.Internal.VisualStudio.PlatformUI.
  IContextMenuPattern`) since neither node is a real `IVsHierarchy` item with a shell-registered
  menu. `CargoCommand` gained `Add`/`Remove` kinds (`Kubuno.Cargo`) - never hand-rewriting
  `Cargo.toml`, matching the platform `CLAUDE.md`'s own rule.
- Two more item templates ("Add New Item"): **Rust Example** (`examples/$name$.rs`) and **Rust
  Binary** (`src/bin/$name$.rs`), alongside the existing three.
- **`docs/GETTING-STARTED.md`**: a step-by-step guide for a developer installing the extension for
  the first time - prerequisites, installing the VSIX, creating a project from the four templates,
  the `.rsproj` build/F5/Test Explorer workflow, the `.kbview` designer, Open Folder mode and its
  limitations, the MCP bridge for Claude, and troubleshooting (first-run screens, the template
  cache needing a second Visual Studio start after install, a missing-DLL dialog meaning a PATH
  problem, SMB directory-cache races on a network drive, and more). Linked from `README.md`.
- **`tools/test-templates.ps1`, a pre-release check of the "Create a new project" templates**: creates
  each project template in a temporary folder the way Visual Studio does, builds it with `cargo build`
  (no warning allowed) and with MSBuild through its `.rsproj`, and with `-Run` starts the result.
- **`KUBUNO_DESKTOP_SRC`**: the environment variable naming your `github.com/kubuno/desktop` checkout;
  a new Kubuno Desktop Application points at it (default `Z:\src\desktop\windows`), and its build stops
  with a clear `KUBUNO0001` error when that folder is missing.
- **Tools > "Kubuno: Restart rust-analyzer"** ("Kubuno : Redémarrer rust-analyzer" in a French Visual
  Studio): restarts the Rust language server without closing the solution - a recovery tool when
  IntelliSense for Rust looks wrong. The open `.rs` files are sent to the new server again.

### Removed

- The WebView2 design surface spike (`.kbwebspike` files, WV-9a): replaced by the web views designer above.

- `KubunoUiLibrary` (the PE import reader that found a program's `kubuno_ui-<hash>.dll`), the design surface's DLL
  and `std-*.dll` copies, the `UiDll*` fields of `surface.json` (now version 4: older design folders are rebuilt),
  the DLL folders on the design surface's PATH, and the `kubuno_ui`/`std` DLL `Content` items of the VSIX.
- **The fallback "Kubuno Toolbox" and "Kubuno Properties" tool windows** and their Tools-menu
  commands. The `.kbview` designer fills Visual Studio's own Toolbox and Properties window
  (`docs/DESIGNER.md` §11), so the fallbacks were redundant - and the "Kubuno Toolbox" one could stay
  stuck on its "Open a .kbview file..." placeholder when restored from a saved window layout. Their
  tool-window GUIDs are no longer registered, so a layout saved with them open does not bring them
  back. The "Kubuno View Outline" window stays.

### Fixed

- **Rust errors no longer stay in the editor and the Error List after they are fixed.** While typing
  (for example `vm.set(` before its arguments), rust-analyzer reports errors such as `E0107 expected 2
  arguments, found 0` or `unmatched '}'`; once the code was complete again, the red squiggles and the
  Error List entries stayed until the file was closed, although `cargo check` was clean. rust-analyzer
  gives every diagnostics report the same identifier, and Visual Studio ignores an empty report whose
  identifier did not change, so the "no more errors" report was never applied. Each report now gets its
  own identifier, so fixed errors disappear as soon as rust-analyzer has re-checked the file.
- **Creating an event handler from the designer keeps the code-behind's formatting**: the new entry in the
  `handlers!` table is added on its own line with the same indentation as the existing entries, and the
  table's closing brace keeps its indentation (it used to lose it, with the new entry over-indented). A
  missing comma after the last existing entry is added, and a CRLF file stays CRLF. (Fix in
  `kubuno-views-ls`, desktop repository.)
- **A new Kubuno Desktop Application builds and runs with F5 out of the box**: it failed with
  `E0463 can't find crate for 'kubuno_ui'` when `CARGO_TARGET_DIR` was set machine-wide, because it
  then built into the same target directory as the Kubuno desktop apps, where each build overwrote the
  other's `kubuno_ui.dll`. The project now builds into a directory of its own
  (`$(CARGO_TARGET_DIR)\rsproj\<crate>`, or `<project>\target`). Existing projects: see
  `docs/GETTING-STARTED.md`, Troubleshooting.
- **A `.kbview` designer restored with the solution (on its Design tab) no longer loses its selection
  sync, Properties window and Toolbox wiring for good**: setup waited only 10 s for the XML view, which a
  pane that has not shown its XML/Split tab never creates; it now waits for it for the pane's life, and
  the context menus load the component registry on their own.
- **No custom icons in Solution Explorer after a normal VSIX install** (the `.rsproj` project node,
  `.rs`, `.kbview`, `Cargo.toml` and the `.kbview` element nodes all showed blank), while everything
  worked in the experimental instance. Root cause: the package registered one
  `[ProvideCodeBase]` per private assembly, and none of those assemblies is strong-named. When
  VSIXInstaller regenerates the hive's `devenv.exe.config`, each registration becomes a `<codeBase>`
  outside Visual Studio's application base for a `publicKeyToken=""` identity, which the .NET
  Framework refuses: every by-name `Assembly.Load` of it then fails with `FileLoadException`
  `0x80131041` ("private assembly located outside the appbase directory"), even while the same
  assembly is already loaded, and without raising `AssemblyResolve`. Visual Studio's image service
  loads the icons' XAML resources by assembly name, so every image-manifest moniker came out empty
  (the Toolbox icons, rendered directly with WPF, were unaffected); the same error also appeared in
  the MEF composition log for `Kubuno.Cargo`. The experimental instance hid it because MSBuild's
  development deployment never regenerates `devenv.exe.config`. The per-assembly code bases are
  replaced by a single `[ProvideBindingPath]` on the package, which writes nothing into
  `devenv.exe.config` and lets Visual Studio's own resolver load our assemblies from the extension
  folder.

- **The known pre-existing `NU1605` restore warning on `Kubuno.VisualStudio.csproj` is fixed**, not
  just documented: `Kubuno.Cargo.csproj`'s and `Kubuno.VisualStudio.csproj`'s own `System.Text.Json`
  `PackageReference` were pinned to `8.0.5`, below the `9.0.0` floor `Microsoft.VisualStudio.SDK`'s
  own net462 dependency closure already resolves to - a plain version-alignment fix, both pins (and
  the matching `Content` item path that ships `System.Text.Json.dll` inside the VSIX) now read
  `9.0.0`. A clean `Restore` and `Build` of the whole solution now report 0 warnings.
- **A clean build of the whole solution silently shipped a `Kubuno.VisualStudio.vsix` missing its
  entire MCP bridge** (`tools\kubuno-vs-mcp\` - no `kubuno-vs-mcp.exe`, no dependency DLLs), with 0
  build errors or warnings to say so. Root cause: `kubuno-vs-mcp.exe`'s own `Content` item was a
  plain top-level `<ItemGroup>` wildcard glob (`$(KubunoMcpOutputDir)**\*.*`) - those are evaluated
  once, at project EVALUATION time, before any target (including the `ReferenceOutputAssembly=false`
  `ProjectReference` to `Kubuno.Mcp.csproj` that builds it) has run; on a from-clean checkout nothing
  has built `kubuno-vs-mcp.exe` yet at that point, so the glob silently matched zero files - the
  pre-existing `KubunoCheckToolExes` exists-check never caught it either, since by the time THAT
  target ran (`BeforeTargets="Build"`), the exe already existed (built earlier, as a side effect of
  `ResolveProjectReferences`), so the check passed while the file glob's own timing was still wrong.
  Fixed by moving the glob into a new `KubunoAddMcpContent` target, `AfterTargets=
  "ResolveProjectReferences"` (deliberately not ALSO `BeforeTargets="Build"` - found live, comparing
  MSBuild diagnostic-verbosity target IDs, that combining the two instead pins a target right before
  the outer `Build` target's own near-empty body, which for this VSSDK project only starts after
  VSSDK's own `GetVsixSourceItems`/`CreateVsixContainer` - the steps that actually snapshot/package
  `@(Content)` - have already run, always too late no matter how the target is otherwise triggered),
  so the `Content` items are created dynamically once the exe is guaranteed to be on disk, ahead of
  `GetVsixSourceItems`. Verified live end to end: a genuinely clean `Restore` then `Build` of
  `Kubuno.VisualStudio.sln` (no manual pre-build of `Kubuno.Mcp.csproj`) now produces a VSIX whose
  `tools\kubuno-vs-mcp\` holds `kubuno-vs-mcp.exe` and its full dependency closure.

- **The `.kbview` designer now works like the Windows Forms designer, with Visual Studio's own tool
  windows** (docs/DESIGNER.md section 11):
  - **Toolbox**: while a `.kbview` designer is the active document, Visual Studio's Toolbox lists the
    Kubuno components in tabs per family ("Contrôles communs", "Affichage", "Choix", "Texte",
    "Conteneurs", "Données" - English names in an English Visual Studio), alphabetically, below the
    usual "Pointer" entry; they are hidden for every other document. Drag a component onto the design
    surface to insert it where it is dropped (on its own, indented line; one undo step; the new element
    is selected), or double-click it to add it to the selected container.
  - **New control icons**: one icon per Kubuno component, in the style of the Kubuno apps (Lucide
    glyphs, Kubuno blue accent, light/dark/high-contrast variants), in the Toolbox and on the `.kbview`
    element nodes of Solution Explorer. Rust symbols keep Visual Studio's own icons. In the Toolbox
    they are drawn with solid 1.5 px strokes on a transparent background, in the variant of the current
    theme, and follow theme changes.
  - **Properties window (F4)**: shows the selected element's properties, like a WinForms control's -
    `(Name)`, every component property and the layout attributes, grouped in categories, with
    descriptions, drop-downs for enum/boolean values, bold non-default values and "Reset"; `{Binding
    ...}` values are shown and edited as text. Editing a value rewrites just that attribute in the XML
    (one undo step) and the preview follows. The combo box at the top lists every element of the view
    (name and type) and selects the one you pick.
    Descriptions are short user-facing sentences, in French when Visual Studio runs in French (the
    component registry now exports `doc_fr`).
  - **Events tab (⚡)**: lists the element's events; double-click an event to create its handler
    (attribute + Rust stub in the code-behind `.rs`, which opens at the new function) or to go to an
    existing one; type a name to create a handler with that name.
  - **Opening like a form**: in a `.rsproj`, double-clicking a `.kbview` opens `main_view.kbview
    [Design]` (`[Conception]` in French); **F7** ("View Code") opens the XML in a code window and
    **Shift+F7** ("View Designer") returns to the designer, also from Solution Explorer's context menu
    and from the code-behind `.rs`. The Design/XML/Split tabs remain available in the designer.
  - **Ctrl+Z / Ctrl+Y** undo and redo designer changes while the design surface has the focus.
  The former "Kubuno Toolbox"/"Kubuno Properties" tool windows (Tools menu) remain available as
  fallbacks.
- `tools/generate-control-icons.ps1`: generates the control icons, their image manifest and review
  sheets (`C:\kubuno-build\icons-preview\`).

### Fixed

- **The designer restored with a solution (or opened before the Kubuno Views language server had
  started) had no selection sync, and could make kubuno-views-ls exit**: its first custom request was
  sent before the server's `initialize` answer. The designer now waits for the language server to be
  initialized.
- **Toolbox drops, Flow reorders and move/resize drags on the design surface were never applied**
  (their protocol lines were only logged as "unrecognised"): all design-surface messages are now
  dispatched by a single listener, and a move/resize is applied as one undo step.
- **Keys forwarded from the design surface never reached Visual Studio's accelerators** (the
  `IVsFilterKeys2` service was not obtained from the package's own service provider).

### Fixed

- **Double-clicking a `.kbview` element node in Solution Explorer (e.g. `hello (Button)`) put the
  design surface's selection on the wrong element** (its parent container) instead of the
  double-clicked one, even though the XML pane's caret landed correctly. Two independent timing
  races in DSG-8's selection sync, both confirmed live:
  - `VsTextViewSelectionAdapter` (the caret-move poller) seeded its "last known caret position"
    from the CURRENT caret position at construction time - but Solution Explorer's own navigation
    (`SymbolNavigator`) can move the caret before this adapter is even constructed (it is built at
    the end of an async chain: a laid-out XML view, a resolved language-server `JsonRpc`, a fetched
    component registry), so the very first poll tick saw "no change" and never raised the selection
    sync's `CaretMoved` event for that navigation at all. The poller now starts from an impossible
    sentinel position so its first tick always synchronizes to wherever the caret already is.
  - A `select` sent to the design surface (from a caret move or an Outline click) could reach it
    BEFORE the buffer edit it was computed against had been pushed as `setText`: `kubuno-views-ls`
    resolves an element id against its own always-current parse, but the design surface's own text
    only follows the same buffer through a 200ms-debounced push. `select` now flushes any pending
    debounced push first, so the two are never out of sync.
  Verified live (experimental instance, UI Automation): double-click/Enter on `hello (Button)` now
  shows the Button's own properties (Text/Variant/Size/Icon/Loading) in the Properties tool window,
  not the parent Stack's; double-click/Enter on a `.rs` symbol node still navigates to it correctly.
- **"Create a new project" crashed with "ce modèle a tenté de charger un assembly de composant"
  when instantiating any project template**: `Microsoft.VisualStudio.TemplateWizard.Wizard.
  CreateManagedInstance`'s own `Assembly.Load` does not resolve `Kubuno.VisualStudio.TemplateWizard`
  through the same `ProvideCodeBase` registry mechanism MEF/package loads use (confirmed correctly
  merged into the registry; still not found on this particular code path). `KubunoPackage.
  InitializeAsync` now preloads that assembly eagerly at package activation
  (`PreloadTemplateWizardAssembly`), so it is always already in the AppDomain's identity cache by
  the time any wizard can run.
- **"Open With... > Kubuno View Designer" silently fell back to the plain text editor**: the
  `[ProvideEditorLogicalView]` GUIDs registered for `KbviewEditorFactory` were mislabeled (the
  "Designer" and "TextView" comments pointed at the real `LOGVIEWID_TextView`/`LOGVIEWID_
  UserChooseView` values instead; the real `LOGVIEWID_Designer` was never registered at all).
  Verified live: a `.kbview` opened via the Designer logical view now renders the real split
  Design/XML/Split view instead of falling back to plain text.
- **`KubunoPackage` could fail to load with `Kubuno.Mcp.Bridge` unresolvable**: a latent gap (no
  `ProvideCodeBase` registration for that assembly, unlike its four siblings) that only surfaced
  once something forced eager resolution of it.
- **"Create a new project"/"Add New Item" never listed any Rust/Kubuno template**: every template
  declared `<ProjectType>Kubuno.Rust</ProjectType>`, but Visual Studio only shows a template whose
  `<ProjectType>` matches the `Language(VsTemplate)` of a registered project type (`Rust` for
  `.rsproj`). The templates now use `Rust` and have explicit template IDs. "Rust" now appears in the
  dialog's language filter, searching "rust" lists the three project templates, and a `.rsproj`'s
  *Add New Item* shows a "Rust" category with the three item templates (verified live). The
  `NewProjectTemplates`/`AddItemTemplates` registry keys added earlier were removed: they made
  the dialog show folder names without descriptions or tags.
- **F5 on a `.rsproj` reported "The Rust executable ... does not exist" after a successful build**
  when cargo's target directory comes from `build.target-dir` in a `.cargo/config.toml`. The launch
  now asks `cargo metadata` for the real target directory when the conventional path is missing.
- **Generated template files contained mojibake** (`Â§`, `â€”`) where the templates used non-ASCII
  characters; the template content is now ASCII-only.
- **`.rsproj` Property Pages showed three debug-related entries instead of one**: the standalone
  "Debug" page (`Sdk/Rules/debug.xaml`) is removed, and its command-arguments/working-directory/
  environment properties now live directly on the "Rust Debugger" flavor rule
  (`Sdk/Rules/rust_debugger.xaml`), so "Débogage"/"Debug" shows them under "Débogueur à lancer" /
  "Debugger to launch" like the JS and VSIX project systems do; the rule's `DisplayName` also
  drives the Start button's text, now "Local Rust Debugger".

### Changed

- **`docs/RSPROJ.md`'s lot 8 addendum corrected: Solution Explorer symbol expansion (`.rs`/
  `.kbview` element/item nodes under a file) is NOT confirmed working in Open Folder mode**, only
  in a `.rsproj`. Live-verified against `Z:\src\desktop\windows` opened directly as a folder: every
  `.rs`/`.kbview` file node reports no expand affordance at all (not "found the symbol query came
  back empty" - the tree-attachment itself never seems to run for an Open Folder file node), even
  though the plain file/folder tree and the (correctly absent, capability-gated) missing
  Dependencies node are both right. Root cause not yet isolated; tracked as a known limitation
  rather than shipped as an unverified fix - see that document's own "Open Folder, live-verified"
  note and `SymbolTreeProvider`'s updated doc comment for the detail.

### Added

- **"Kubuno Module" project template** (`docs/RSPROJ.md`'s lot 7 addendum): a backend module
  skeleton (Axum/Tokio, `/health` + `/internal/*` guarded by `X-Internal-Secret`, a
  `sqlx::migrate!`-driven Postgres schema, `module.toml`, `config.toml.example`, `build_kbpkg.sh`,
  `CHANGELOG.md`, `README.md`) following the Kubuno module conventions, mirroring a real module's
  layout trimmed to a minimal, buildable-on-this-machine skeleton - `cargo build`/`cargo clippy --
  -D warnings` verified clean. "Create a new project" now lists four Rust/Kubuno templates instead
  of three.
- **Crate-name sanitisation for every "Create a new project" Rust/Kubuno template**
  (`docs/RSPROJ.md`'s lot 7 addendum, "Crate-name casing, revisited again"): a new, separate
  `Kubuno.VisualStudio.TemplateWizard` assembly (net48, referencing only
  `Microsoft.VisualStudio.TemplateWizardInterface`/`EnvDTE`/`EnvDTE80`/`Microsoft.VisualStudio.
  Interop`) computes a Cargo-valid `$cratename$` from the project name (e.g. `My App 2` ->
  `my-app-2`, live-verified through the real dialog) and, for the Kubuno Module template, a
  matching `$moduleid$` for `module.toml`'s `id`/the Postgres schema name. Every project template's
  `Cargo.toml`/`.rsproj` now uses `$cratename$` in place of VS's raw `$safeprojectname$`.
- **Solution Explorer shows Rust projects like WinForms/WPF ones (`docs/RSPROJ.md`'s lot 8
  addendum)**:
  - a view's code-behind is nested under it: `main_view.rs` appears under `main_view.kbview` when
    both sit in the same folder with the same stem (the `Kubuno.Rust.Sdk` sets `DependentUpon`;
    opt out with `<EnableKbviewCodeBehindNesting>false</EnableKbviewCodeBehindNesting>`);
  - expanding a `.rs` file lists its items (structs, enums, traits, impl blocks, functions,
    methods, fields, constants, modules, macros), nested, with the Visual Studio symbol icons and
    the C#-style accessibility variants (`pub` = public, `pub(crate)` = internal, `pub(super)` =
    protected, private = lock); expanding a `.kbview` file lists its element tree with a
    control-like icon per element family. Double-click jumps to the item; for a view element it
    opens the Kubuno View Designer with that element selected. Symbols are computed only when a
    node is expanded and refresh when the file is saved;
  - a read-only **Dependencies** node under a `.rsproj` lists the crates declared in `Cargo.toml`,
    grouped as crates / dev-dependencies / build-dependencies;
  - new file icons: `.rs` (a source page with a Rust badge, like the C# file icon), `.kbview` (a
    form window, like the Windows Forms form icon) and `Cargo.toml` (Cargo's crate), with light,
    dark and high-contrast variants. `.rs`/`.kbview` get them in Open Folder too.
- **"Create a new project"/"Add New Item" templates (`docs/RSPROJ.md`'s lot 7 addendum)**: ships
  **Rust Console Application**, **Rust Library** and **Kubuno Desktop Application** (a
  `kubuno_ui`/`kubuno_controls`/`kubuno_views` window with a starter `main_view.kbview` view and
  same-stem `main_view.rs` code-behind) project templates, and **Kubuno View**, **Rust Module** and
  **Rust Integration Test** item templates, each instantiable and buildable (live-verified via
  `dte.Solution.AddFromTemplate` + the real Solution Build Manager - see the addendum for the
  registry registration this needed before the dialog would even discover them, not yet re-verified
  live in the dialog itself). Project/crate names use VS's own `$safeprojectname$` directly - see the
  lot 7 addendum for why an `IWizard`-based sanitiser and an automatic `cargo generate-lockfile` step
  were tried and reverted (a real,
  reproducible `KubunoPackage` load regression). New `ProjectTemplates/`, `ItemTemplates/`.
- **Open Folder / rust-analyzer coexistence pass (work package 6 of `docs/RSPROJ.md`) - verified,
  no code change needed for two of its three concerns**: a folder containing generated `.rsproj`/
  `.sln` still opens correctly in Open Folder mode (regression test added), and rust-analyzer still
  finds the right workspace root - and Go To Definition works - when a `.rsproj` solution is opened
  instead. The third concern (the `.kbview` Designer GUID bug above) was a real, fixed bug.
- **"Kubuno: Generate Visual Studio Projects" (work package 5 of `docs/RSPROJ.md`)**: from the
  Tools menu, or a right-click on a workspace-root `Cargo.toml` (Solution Explorer/Open Folder),
  creates one `.rsproj` per workspace member with a `[[bin]]` target plus a `.sln` listing them -
  idempotent (an existing `.rsproj` is never overwritten; an existing `.sln` is edited surgically,
  preserving solution folders/other projects/formatting). The `Kubuno.Rust.Sdk` package a generated
  project needs now ships inside the VSIX and self-registers as a local NuGet source on first load,
  so no manual SDK setup is required. New `Kubuno.VisualStudio.Core/ProjectGeneration/` (pure,
  unit-tested), `Commands/GenerateRustProjectsCommand.cs`, `Infrastructure/RustSdkFeedInstaller.cs`.
- **F5 / Ctrl+F5 on a `.rsproj` (work package 4 of `docs/RSPROJ.md`)**: set a Rust project as the
  startup project and F5 builds it (cargo, through the normal solution build) then starts
  `$(TargetPath)` under Visual Studio's native debugger - breakpoints bind, Rust locals show with
  the toolchain's natvis (e.g. `String` as `"Hello, Kubuno!"`); Ctrl+F5 runs it without the
  debugger. The executable's PATH gets the profile directory, its `deps` folder and the Rust
  standard library directory first, so `-C prefer-dynamic` builds (the Kubuno desktop apps with
  `kubuno_ui.dll` and `std-*.dll`) start without a missing-DLL error. The "Local Rust Debugger"
  entry on the "Debug" property page sets the command arguments, working directory (default: the
  `Cargo.toml` folder) and extra environment variables (one `NAME=value` per line), stored in the
  per-developer `.rsproj.user`.
- **`.rsproj` opens in Visual Studio as a real project (work package 3 of `docs/RSPROJ.md`)**:
  Rust/Cargo packages can sit in a `.sln` as CPS projects, registered like the JavaScript
  project system's `.esproj`. Solution Explorer shows the project (with its own Rust icon) and the
  crate folder's files (`target/`, `bin/`, `obj/` and dot-folders hidden); the Debug/Release
  dropdown maps to cargo's dev/release profiles; Build, Rebuild and Clean from the project context
  menu, Ctrl+Shift+B and solution builds run cargo, with rustc errors in the Error List
  (file/line/column/code); `.kbview` files open with their usual editor; a "Cargo" property page
  exposes the package/bin/manifest/target-dir/extra-args settings. New
  `src/Kubuno.VisualStudio.RustProjectSystem` (CPS exports) and `rsproj.pkgdef` (project type
  registration) ship in the VSIX.

### Changed

- **Kubuno.Rust.Sdk now builds on `Microsoft.Common.props`/`.targets`**, like
  `Microsoft.VisualStudio.JavaScript.SDK`: cargo is plugged into `CoreCompile`/`BeforeClean`/
  `Restore` instead of the SDK redefining Build/Rebuild/Clean, and the SDK now carries project
  configurations, capabilities, rule files (`Sdk/Rules/*.xaml`) and a default `None` item glob
  (all needed by Visual Studio; command-line builds behave as before).
- **A `.rsproj` now has the `x64` platform** instead of "Any CPU" (a Rust executable is native
  code; x64 maps to the `x86_64-pc-windows-msvc` host triple). Solutions listing a `.rsproj` should
  use `Debug|x64`/`Release|x64` (the sample solution does).

### Fixed

- **The `.rsproj` project node icon did not show in Solution Explorer**: Visual Studio could not
  load the assembly holding the image by name; the extension now registers code bases for it and
  for the assemblies the project system loads before the package itself.
- "Manage NuGet Packages..." on a `.rsproj`: verified that NuGet itself rejects the project (it
  declares none of the capabilities NuGet requires); the entry can only appear until the NuGet
  package has loaded, a Visual Studio behavior shared by every non-NuGet project type.

- **Rebuild/Clean of one configuration no longer deletes the other's build**: the SDK's clean step
  ran a bare `cargo clean` for Debug, which wipes the whole target directory (Release artifacts
  included, and other packages' with a shared `CARGO_TARGET_DIR`); it now runs
  `cargo clean --profile dev`.
- A nullable-analysis warning (CS8604) in `KubunoPackage`'s workspace-settings step.

### Added (work packages 1-2)

- **`.rsproj`: a real MSBuild project type for Cargo packages, work packages 1-2 of
  `docs/RSPROJ.md`** (`<Project Sdk="Kubuno.Rust.Sdk/1.0.0">` in a normal `.sln`, no CPS/VSIX code
  yet - see the README's new "Building Rust with MSBuild (`.rsproj`)" section):
  - **`sdk/Kubuno.Rust.Sdk/`** (work package 1): a pure MSBuild SDK (`Sdk/Sdk.props`,
    `Sdk/Sdk.targets`, no CPS dependency, packaged as a NuGet `MSBuildSdk` package like
    `Microsoft.VisualStudio.JavaScript.SDK`). Maps Build/Rebuild/Clean/Run/Test to cargo;
    `$(Configuration)` (Debug/Release, or any other name) to a cargo profile; `<CargoTargetDir>` to
    `CARGO_TARGET_DIR` (env var fallback, never overriding an explicit value); `<CargoManifestPath>`
    (honoured everywhere as `--manifest-path`) defaulting to the sibling `Cargo.toml`; and exposes
    `$(TargetPath)` as the built executable's path (authoritative once `CargoBuild` has run, a
    `Kubuno.Launch.ExecutableResolver`-matching path-convention fallback otherwise).
  - **`src/Kubuno.Cargo.MSBuild.Tasks/`** (work package 2): `CargoBuild`/`CargoTest`/`CargoFetch`
    MSBuild tasks, reusing `Kubuno.Cargo`'s existing `CargoCommand`/`CargoMessageParser`/
    `ProcessRunner` to run `cargo … --message-format=json-diagnostic-rendered-ansi` and turn each
    diagnostic into a `Log.LogError`/`LogWarning` call with file/line/column/code (a clickable
    Error List entry) plus the full rustc-rendered text as a plain message. Multi-targeted
    `net472`/`net10.0`, selected by `$(MSBuildRuntimeType)`, so the same package loads under both
    the classic, .NET Framework MSBuild.exe Visual Studio ships and `dotnet build`'s own MSBuild -
    getting this to load in process under `dotnet build` surfaced that this workspace's own mapped
    drive (`Z:`) cannot be the SDK's resolution source (confirmed live with a minimal repro:
    `MSB4061: Type must be a type provided by the runtime.`, the same class of loader-from-remote-
    source restriction already documented for MSTest), which is why the SDK is a real NuGet package
    rather than a bare path import.
  - `Kubuno.Cargo.Commands.CargoCommand`/`CargoCommandKind` gained a `Fetch` case (`cargo fetch`,
    the SDK's NuGet-free `Restore` target).
  - New `samples/hello-rust/hello-rust.rsproj` + `samples/hello-rust.sln` + `samples/NuGet.config`
    (a local feed for the SDK) verify the whole thing end to end: `msbuild
    samples\hello-rust\hello-rust.rsproj -t:Build -p:Configuration=Debug|Release` and `-t:Clean`,
    `dotnet build` on the same `.rsproj`, a no-op rebuild correctly skipping `CoreCompile`, and a
    deliberately introduced compile error surfacing as a clickable, correctly-positioned
    `src\main.rs(4,20): error E0425` Error List entry - all verified live from the command line
    (both MSBuild.exe and `dotnet build`).
  - New `tests/Kubuno.Cargo.MSBuild.Tasks.Tests` (7 cases) pins `CargoDiagnosticLogging`'s mapping
    from a parsed diagnostic to `Log.LogError`/`LogWarning`/`LogMessage`, against the same real
    captured `cargo build` fixtures `Kubuno.Cargo.Tests` already parses.
  - `Kubuno.Cargo.MSBuild.Tasks`, `Kubuno.Rust.Sdk` and their tests project are now part of
    `Kubuno.VisualStudio.sln`.
  - Not done yet (later `docs/RSPROJ.md` work packages, out of this change's scope): the CPS
    project factory/capabilities/file glob in the VSIX (work package 3), the Debug launch provider
    and Debug/Build rule pages (work package 4), the "Generate Visual Studio projects" command
    (work package 5), and the Open Folder/rust-analyzer coexistence pass (work package 6).

### Fixed

- **F5/Ctrl+F5 failed with a "std-*.dll est introuvable" dialog for every generated launch
  target.** `launch.vs.json`'s `"env"` was written as an array of `{ "name", "value" }` objects
  (the C++ Linux `environment` shape); VS's native debug engine silently ignores that shape for a
  `"type": "default"` configuration, so none of the PATH entries needed to find `kubuno_ui.dll`'s
  own `std-*.dll` dependency were ever applied. `LaunchVsJsonWriter` now emits `env` as a plain
  `{ "VAR": "value" }` object, and `RustLaunchTargetsGenerator` appends `${env.PATH}` (resolved by
  VS at launch time) instead of a literal snapshot of devenv's own PATH. Verified live: Ctrl+F5
  launches the shell with no dialog, and F5 stops at a breakpoint in `main` with a working Rust
  call stack.
- **No default "Select Startup Item" was ever pre-selected when the opened folder's own
  `Cargo.toml` is a virtual `[workspace]`-only manifest** (no `[package]` of its own - the common
  case for a multi-crate desktop app opened at its workspace root): `StartupItemSelector` only knew
  how to pick a default `[[bin]]` for a single, already-identified package. Added
  `SelectDefaultBinTargetForWorkspace` (workspace `default-members`, then a `shell/`-directory
  convention, then "the first bin") and wired it into `RustLaunchTargetsGenerator.GenerateAsync`
  for exactly this case. See "Known limitations" for the live-refresh gap this still has.
- **A vendored/reference non-Rust project tree (e.g. `tools/winforms-ref/`'s WinForms parity
  projects) made VS's own native project-file discovery take over the "Select Startup Item"
  dropdown entirely**, hiding every Cargo target. Added `NonRustProjectExclusionScanner` (pure
  logic, unit-tested) and `KubunoPackage.EnsureWorkspaceSettingsExcludeNonRustProjectsAsync`, which
  writes a `VSWorkspaceSettings.json` `ExcludedItems` list for the offending directories - only
  when that file does not already exist, never overriding a developer's own choices there.
- **The Kubuno Toolbox tool window showed a blank scroll area** (no visual sign of anything wrong)
  before a `.kbview` file was active/`kubuno-views-ls` had anything to report. It now shows a
  placeholder ("Open a .kbview file to see its components here."). Also hardened
  `DesignerToolWindowCommands.ShowToolWindow` (the one entry point in this VSIX with no try/catch
  around a tool-window's construction/`Show()`) to log a failure to the Kubuno pane instead of
  letting it escape as VS's generic "this might be caused by an extension" error info bar.
- **Stale `Z:\projects\kubuno\...` paths updated to `Z:\src\...`** in comments/docs (`CLAUDE.md`,
  `docs/MCP.md`, `docs/XML_VIEWS.md`, `src/Kubuno.VisualStudio.Views/INTEGRATION.md`,
  `tests/Kubuno.VisualStudio.Tests/App.config`, `spikes/HwndHostSpike/Program.cs`) and in
  `src/Kubuno.VisualStudio/Kubuno.VisualStudio.csproj`'s build-instruction comments/error messages,
  after the workspace moved from `~/projects/kubuno/` to `~/src/` (the csproj's actual
  `KubunoViewsLsExePath`/`KubunoViewsSurfaceExePath` defaults already pointed at the machine-local
  `C:\kubuno-build\...` and did not need changing).
- **"Open With... > Kubuno View Designer" no longer fails or crashes Visual Studio on a `.kbview`
  file that was not already open.** The designer created its text buffer and its embedded XML code
  window with `new VsTextBufferClass()`/`new VsCodeWindowClass()`, which fail inside Visual Studio
  with "class not registered" (`REGDB_E_CLASSNOTREG`); the error escaped the editor factory and, depending
  on how the open was requested, Visual Studio either fell back silently or crashed in `msenv.dll`.
  Both objects now come from the editor adapters service (`IVsEditorAdaptersFactoryService`), the
  editor factory never lets an exception escape into the shell (it is logged to the Kubuno output
  pane instead), and the Design half now waits for the document to finish loading before pushing its
  text and wiring the edit/selection pipeline (previously a newly opened document got no edit
  pipeline at all). See `src/Kubuno.VisualStudio.Designer/INTEGRATION.md` §10.
- **Clicking an element in the designer's Design half now selects it.** The surface dropped any
  click released before its next frame (see the desktop repo's `view_embed` fix); it no longer shows
  the spike's probe line and Save/Menu test buttons either (`spikes/HwndHostSpike` now passes
  `--debug-probe` to keep them for its own checks).

- **View menu commands moved to the Tools menu.** "Kubuno Toolbox"/"Kubuno Properties"/"Kubuno View
  Outline" were originally placed under View > Other Windows
  (`vsshlids.h`'s `IDG_VS_WNDO_OTRWNDWS1`); live testing found they never got a resolved canonical
  command name there and did not appear in the real menu (confirmed by direct visual check), unlike
  the pre-existing Tools > Kubuno: Debug Rust Test at Cursor command. Moved into that same,
  already-working `KubunoToolsMenuGroup` (Tools menu) instead - see
  `src/Kubuno.VisualStudio.Designer/INTEGRATION.md` §10 for the detail.

- The design surface's stdin could silently lose the FIRST protocol line ever sent to a
  freshly-launched process (typically `setText`, leaving the surface with no document loaded) -
  some `.NET` `StreamWriter` configurations emit a UTF-8 byte-order mark on a stream's very first
  write only, which the Rust side correctly (but unhelpfully) treated as an unrecognised line.
  Found and fixed during DSG-9's own visual check. `ProcessStartInfo.StandardInputEncoding` does
  not exist on .NET Framework 4.8 (only added in .NET Core 3.0+), so `RustDesignSurfaceHost
  .Protocol.cs`'s `SendLine` now writes UTF-8-without-BOM bytes directly to
  `Process.StandardInput.BaseStream` instead of going through `StreamWriter.WriteLine`;
  `RustDesignSurfaceHost.cs`'s own `ProcessStartInfo` now also sets `StandardOutputEncoding`
  explicitly (that property DOES exist on net48), symmetrically. New regression test pinning the
  encoding configuration (`RustDesignSurfaceHostDragDropTests.cs`).

- `RustDesignSurfaceHost.DragDrop.cs`'s own stdout listener was only ever wired from its
  `Notify*` (toolbox-drag) methods, so a pane whose first gesture was a mouse drag (not a toolbox
  drop) never attached it, and `EditRequestsReceived`/`DropTargetChanged` silently never fired
  (the line was logged as "unrecognised" by `RustDesignSurfaceHost.Protocol.cs`'s own, unrelated
  listener instead - easy to mistake for a parsing bug, but the parsing was never reached). Found
  during DSG-9's own visual check. Now ALSO wired via a static `EventManager.RegisterClassHandler`
  on `FrameworkElement.LoadedEvent` (subscribes to `ChildReady`, which fires once per start/restart
  with a live process), independent of any toolbox gesture ever happening.

- `kubuno_views::design::DesignController::press` now selects AND arms a Move/Resize/Reorder drag
  in the SAME press (a new `DRAG_THRESHOLD` gates when an armed session actually starts
  moving/reordering, so a plain click still just selects) - the previous two-press design (select,
  then a second press to arm) read, live, as "dragging an unselected element does nothing but
  select it".

### Added

- **DSG-9: move/resize drag, Flow reorder and toolbox drop** (`docs/DESIGNER.md` §10): the design
  surface protocol (`kubuno_views::protocol`, implemented in the `desktop` repo) gained a batched
  `editRequests {ops, gesture}` message so a move/resize drag's mouse-up applies as one undo unit,
  and a `dragEnter`/`dragOver`/`drop`/`dragLeave` quartet for a VS Toolbox drag translated by the
  host. New file `Kubuno.VisualStudio.Designer/DesignSurface/RustDesignSurfaceHost.DragDrop.cs` (a
  third `partial class` piece alongside the DSG-6-era `.cs`/`.Protocol.cs`, kept separate so it
  would not collide with concurrent DSG-8 work on those two files): `NotifyDragEnter`/
  `NotifyDragOver`/`NotifyDrop`/`NotifyDragLeave` (named to avoid shadowing `UIElement`'s own
  same-named routed events) send the new host→surface messages; a second, independent
  `Process.OutputDataReceived` listener (wired via a static `Loaded` class handler - see the
  "Fixed" entry above for why an instance field initializer/the `Notify*` methods alone were not
  enough) raises the new `EditRequestsReceived`/
  `DragDropEditRequested`/`DropTargetChanged` events for the shapes `RustDesignSurfaceHost
  .Protocol.cs`'s own listener does not already recognise. New
  `Kubuno.VisualStudio.Designer.Tests/DesignSurface/RustDesignSurfaceHostDragDropTests.cs`
  (`DesignSurfaceDragDropProtocol`'s encode/parse, no live process). Forwarding these events into
  `kubuno-views-ls`'s `kubuno/applyEdit`/an actual OLE drop effect is left for a later package,
  same as DSG-6's own `EditRequested` was.

- **DSG-8: bidirectional selection sync + Document Outline** (`Kubuno.VisualStudio.Designer`,
  `vskubuno/docs/DESIGNER.md` §6/§8/§9): new `Selection/` and `Outline/` folders.
  - `Selection.SelectionSyncService` keeps the design surface, the XML text view and the (optional)
    Document Outline showing the same selected element, whichever originated the change: a surface
    click (`IDesignSurfaceHost.SelectionChanged`) resolves the element's full range via
    `kubuno/rangeOfElement` and selects it in the XML view (whole element, caret at its start); a
    caret move in the XML view (polled every ~150 ms - the legacy `IVsTextView` this library already
    standardises on has no caret-changed event) resolves the element via `kubuno/elementAtOffset`
    and pushes `select {id}` to the surface; an Outline click does the same through the new
    `SelectFromOutlineAsync`. Each origin never gets echoed back to itself (a per-origin skip plus a
    synchronous re-entrancy guard). The Properties panel follows every selection change, fed from a
    new `Selection.ElementAttributeReader` - a pure, hand-rolled reader over the CURRENT buffer text
    (no LS round trip; `kubuno-views-ls` has no `kubuno/elementAttributes` method today, and reading
    the buffer directly keeps this on the selection-change hot path) using the same stable element-id
    scheme as `kubuno_views::ast::Element::stable_id`/`Document::resolve_id` - deliberately NOT
    `System.Xml.Linq` (checked against `kubuno-views`' own corpus: `x:Name`/`x:Class` are flat
    identifiers, not real XML-namespaced names resolved against a declared `xmlns:x`, which
    `XDocument` would reject).
  - New `Selection.IViewsSelectionLanguageServerClient` (real impl
    `Selection.Infrastructure.JsonRpcViewsSelectionLanguageServerClient`) calls
    `kubuno/elementAtOffset`/`kubuno/rangeOfElement`/the standard `textDocument/documentSymbol` over
    the same `JsonRpc` object `Handlers.Infrastructure.JsonRpcKubunoViewsLanguageServerClient`
    already uses for `kubuno/createHandler`.
  - New `Outline.OutlineViewModel`/`OutlineNodeViewModel`/`OutlineView` (a plain `TreeView`, no
    `.xaml`) and `Outline.DocumentSymbolTreeBuilder`, which maps a `textDocument/documentSymbol`
    response onto stable element ids purely from each node's ordinal position in the tree - no extra
    round trip, since `kubuno-views-ls`'s `symbols.rs` already walks `Element::children()` in the
    same order `stable_id` itself indexes by.
  - Every VS-dependent piece (`Selection.Infrastructure.VsTextViewSelectionAdapter` wrapping
    `IVsTextView`, `Selection.Infrastructure.DesignSurfaceSelectionTarget` wrapping
    `RustDesignSurfaceHost.Select`, the JsonRpc client above) sits behind a small, unit-testable
    interface (`ITextViewSelectionAdapter`, `IDesignSurfaceSelectionTarget`,
    `IViewsSelectionLanguageServerClient`); `SelectionSyncService`/`ElementAttributeReader`/
    `DocumentSymbolTreeBuilder`/`OutlineViewModel`/`StableElementId`/`SelectionResponseParser` are
    all covered by `tests/Kubuno.VisualStudio.Designer.Tests/Selection/` and `.../Outline/` with no
    live VS/JsonRpc/design-surface process needed. Wiring into the VSIX (constructing the service
    once a `.kbview` designer pane opens, resolving a real `ITextView`/`ComponentRegistry`/`JsonRpc`
    for it) is left to the integration step - see `Kubuno.VisualStudio.Designer/INTEGRATION.md`'s new
    "Selection sync & Outline" section.
  - Flagged (not fixed - out of this change's scope, `Properties/` gets no logic changes):
    `Registry.EventMeta.Name`/`Properties.EventRowViewModel.AttributeName` disagree with the real
    DSG-1 registry export (`events[].name` is already the full attribute name, e.g. `"OnClick"`, not
    a bare `"Click"` `"On" + Name` would need) - verified directly against
    `tests/Kubuno.VisualStudio.Designer.Tests/Fixtures/registry.sample.json`.

- **Wired `Kubuno.VisualStudio.Designer` into the VSIX**, following its own `INTEGRATION.md`:
  - Added the project and its tests to `Kubuno.VisualStudio.sln`, with a `ProjectReference` from
    `Kubuno.VisualStudio.csproj`.
  - Registered `KbviewEditorFactory` as a classic, package-registered `IVsEditorFactory`
    (`[ProvideEditorFactory]`/two `[ProvideEditorLogicalView]`/`[ProvideEditorExtension]` at
    priority `0x60`, below `languages.pkgdef`'s `0x64` for the plain text editor, plus the
    `RegisterEditorFactory` call `KubunoPackage.InitializeAsync` needs) and its Tools > Options
    page (`KbviewDesignerOptionsPage`); `.kbview` still opens in the plain text editor by
    double-click, with "Kubuno View Designer" available from "Open With…". Added the
    `Resources\VSPackage.resx` this attribute's display-name resource id needs (this VSIX had none
    before).
  - Hosted the Toolbox/Properties panels as VS tool windows (`ToolboxToolWindow`/
    `PropertiesToolWindow`, `[ProvideToolWindow]`, shown from new "View > Other Windows > Kubuno
    Toolbox/Properties" commands in `KubunoCommands.vsct`); the Toolbox refreshes itself from the
    live `kubuno/registry` RPC (`JsonRpcRegistryClient`) once shown.
  - Plugged `RustDesignSurfaceHost` into the Design pane through the `IDesignSurfaceHostFactory`
    seam (`DesignSurfaceHostFactoryHost.Current`, resolved via a new `KubunoViewsSurfaceLocator`
    pointing at `tools\surface\kubuno-views-surface.exe`, shipped with its own `kubuno_ui.dll` in
    that subfolder since it is built from a separate `CARGO_TARGET_DIR` than `kubuno-views-ls.exe`
    and a Rust dylib has no stable ABI to share across builds).
  - Added `IDesignSurfaceHost.SetDesignMode`/`EditRequested` (implemented by `RustDesignSurfaceHost`
    already, and as no-ops by `PlaceholderDesignSurfaceHost`) and a new
    `DesignSurfaceEditingCoordinator` (`Kubuno.VisualStudio.Designer`) that turns design mode on,
    forwards a Delete/nudge `EditRequested` to `kubuno-views-ls`'s `kubuno/applyEdit` and applies
    the result through `BufferEditApplier` (one `ITextEdit`, one undo unit), and pushes the XML
    pane's own buffer text back to the surface (`SetDocumentText`) on every `ITextBuffer.Changed`,
    debounced 200 ms. Wired into `DesignerSplitView`'s constructor/`Dispose`.

### Fixed

- **`dotnet test` on `tests\Kubuno.VisualStudio.Designer.Tests`** now works unconditionally, without
  a shell environment variable to remember: a new `.runsettings` (referenced from the csproj via
  `RunSettingsFilePath`) sets `COMPlus_LoadFromRemoteSources=1` for the test host process, working
  around .NET Framework's loader-from-remote-source restriction on this repository's mapped network
  drive (`Z:`) that otherwise fails `MSTest.TestAdapter.dll`'s own load for every test in this net48
  project (see `README.md`'s "Tests" section for the same issue, previously worked around by hand).
- **`DesignSurfaceProtocol.EncodeSetText`/`EncodeSetDesignMode`/`EncodeSelect`** now match
  `kubuno-views/src/protocol.rs`'s wire shape byte-for-byte for `.kbview` content (all angle
  brackets): `System.Text.Json`'s default encoder HTML-escapes `<`/`>`/`&` for browser-embedding
  safety, which `serde_json` on the Rust side does not do, so a `setText` line for real `.kbview`
  text previously came out as `<...>` instead of `<...>`. Fixed by serializing with
  `JavaScriptEncoder.UnsafeRelaxedJsonEscaping` (safe here: this JSON is only ever parsed back by
  `kubuno-views-surface.exe`'s own `serde_json` over a pipe, never rendered in a browser).

- **Design surface DSG-6 protocol** (`Kubuno.VisualStudio.Designer`): `RustDesignSurfaceHost` now
  speaks the DSG-6 line-delimited JSON protocol (`vskubuno/docs/DESIGNER.md` §9) with the design
  surface exe over its own stdin/stdout (`ProcessStartInfo.RedirectStandardInput`/
  `RedirectStandardOutput`, both now `true`) - implemented in a new sibling file,
  `RustDesignSurfaceHost.Protocol.cs` (the class is now `partial`, kept separate from its
  keyboard-forwarding code). `SetDocumentText` (`IDesignSurfaceHost`) now sends a `setText`
  message instead of writing a temp file, which this class no longer creates or cleans up; new
  `SetDesignMode`/`Select` methods send `setDesignMode`/`select`. A new `EditRequested` event
  (`EventHandler<DesignSurfaceEditRequestedEventArgs>`) is raised for a `SetAttribute`/
  `RemoveElement` edit request the surface reports (a nudge/resize or a Delete on the design
  surface), and `SelectionChanged` is now actually wired to the surface's own `selectionChanged`
  messages. A crash-restart resends the pane's last known text/design-mode/selection to the
  fresh process. The pure encode/parse half (`DesignSurfaceProtocol`) is unit-tested
  independently of any live process
  (`tests/Kubuno.VisualStudio.Designer.Tests/DesignSurface/RustDesignSurfaceHostProtocolTests.cs`),
  matching `kubuno-views/src/protocol.rs`'s wire shapes byte-for-byte. `Toolbox/`, `Properties/`
  and `Editing/` are untouched by this change.

- **Integrated `Kubuno.VisualStudio.Views`, `Kubuno.TestAdapter` and `Kubuno.Mcp`/`Kubuno.Mcp.Bridge`
  into the VSIX**, following each library's own `INTEGRATION.md`/`docs/MCP.md`:
  - `.kbview` files now get an `ILanguageClient` (hosting `kubuno-views-ls.exe`), TextMate coloring
    (`Grammars\Kbview\`, merged into `languages.pkgdef` under a distinct `KubunoViews` key so it
    never collides with the Rust grammar), and a Tools > Options > Kubuno > Views page.
  - Cargo tests now show up in Test Explorer for an Open Folder workspace: `Kubuno.TestAdapter` is
    registered as both a `Microsoft.VisualStudio.MefComponent` and a `UnitTestExtension`
    (`source.extension.vsixmanifest`), and a new `Workspace/CargoWorkspaceSource.cs` implements
    `ICargoWorkspaceSource` against the real Open Folder workspace (`IWorkspace4.GetFilesAsync` for
    manifest enumeration - `IFileFinder`/`GetFileFinder()` does not exist in the
    `Microsoft.VisualStudio.Workspace` 17.12.19 this VSIX pins, contrary to the integration doc's
    tentative guess; `IWorkspace.OnActiveWorkspaceChanged` + `IFileWatcherService.OnFileSystemChanged`
    for change notification).
  - The MCP bridge (`Kubuno.Mcp.Bridge`'s net48 leg, hosting a named pipe for `kubuno-vs-mcp.exe`)
    now starts at package load, fully asynchronously (`JoinableTaskFactory.RunAsync(...).FileAndForget(...)`,
    never blocking the UI thread) and never crashes package load on failure (every step logged to
    the "Kubuno" Output pane). Verified live end to end: `kubuno-vs-mcp.exe` run standalone
    connects through its discovery file/named pipe to a running experimental instance and a real
    `vs_solution_or_folder` tool call returns the actual open folder and detected Cargo workspace.
  - `kubuno-views-ls.exe` (built from the separate `desktop` repo, crate `kubuno-views-ls`) and
    `kubuno-vs-mcp.exe` (this repo's own `Kubuno.Mcp`, net8.0, framework-dependent) both ship under
    the VSIX's `tools\` folder, via two new `Kubuno.VisualStudio.csproj` MSBuild properties -
    `KubunoViewsLsExePath` (default `C:\kubuno-build\desktop-target\release\kubuno-views-ls.exe`,
    matching this workspace's documented `CARGO_TARGET_DIR` convention) and `KubunoMcpOutputDir`
    (default: `Kubuno.Mcp`'s own build output for the same `$(Configuration)`, built automatically
    as part of the solution via a `ReferenceOutputAssembly=false` `ProjectReference`) - each with a
    `BeforeTargets="Build"` `Error` if the exe is missing. `.github/workflows/build.yml` now checks
    out `kubuno/desktop`, builds `kubuno-views-ls` before the solution build, and passes
    `KubunoViewsLsExePath` accordingly.
  - `Kubuno.VisualStudio.Views`, `Kubuno.TestAdapter`, `Kubuno.Mcp`, `Kubuno.Mcp.Bridge` and their
    three test projects are now part of `Kubuno.VisualStudio.sln`, so CI's `dotnet test --no-build`
    loop (which just discovers every `tests\*.csproj`) covers them.
- **Open Folder now pre-selects a sensible "Select Startup Item" automatically**, the same way
  CMake Tools/Makefile Open Folder support does, so F5 works right after opening a Cargo folder
  instead of showing "Sélectionner un élément de démarrage…" until the developer picks one by
  hand. New `Kubuno.VisualStudio.Core.StartupItemSelector` (pure, unit-tested -
  `tests/Kubuno.VisualStudio.Tests/StartupItemSelectorTests.cs`, 7 cases) mirrors `cargo run`'s own
  fallback chain: the package's `default-run` (`Kubuno.Cargo.Metadata.CargoPackage.DefaultRun`, new
  field), then the only `[[bin]]`, then a bin named after the package, then the first bin.
  `Debugging/RustLaunchTargetsGenerator.GenerateAsync` calls it once per launch-target
  regeneration and, only when nothing has been selected yet (never overrides an existing choice,
  including one made in an earlier session), applies it two ways: the documented
  `Microsoft.VisualStudio.Workspace.Debug.IProjectConfigurationService.SetCurrentProject` API
  (found by reflecting over the real `Microsoft.VisualStudio.Workspace.dll` - no public sample of
  it exists for a plain `launch.vs.json`-only setup, so this is best-effort and its exact
  `ProjectTargetFileContext.FilePath` semantics for this scenario are unconfirmed), and a
  read-modify-write of `.vs\ProjectSettings.json`'s `CurrentProjectSetting` key - the actual
  on-disk state backing the toolbar dropdown for this scenario, confirmed live. Verified live:
  opening `samples\hello-rust` for the first time writes `CurrentProjectSetting: "hello-rust"`
  with no prior manual selection, and `Debug.Start` goes from "command unavailable" (no startup
  item) to recognizing a target.
- **`Kubuno.VisualStudio.Designer.Registry` now targets the real `kubuno/registry` export
  (work package DSG-1 lands).** `kubuno-views-ls` (in the separate `desktop` repo) now actually
  implements `kubuno/registry`, serializing the real component registry via a new
  `kubuno_views::registry::export` module; this repo's checked-in test fixture
  (`tests\Kubuno.VisualStudio.Designer.Tests\Fixtures\registry.sample.json`) is regenerated
  straight from that export (49 real components, not the 10 illustrative ones DSG-4 was built
  against), so both sides now share one truth instead of a fixture that could quietly drift.
  Two places where the note the C# side was first built against (`docs\DESIGNER.md` §5) and the
  real Rust schema disagreed, resolved by following the real schema (documented in
  `export.rs`'s own module doc on the Rust side):
  - `Registry\LayoutKind.cs` is widened to the real `kubuno_views::registry::LayoutKind`'s actual
    four variants (`Flow`, `DockAnchor`, `Split`, `Tabs`) - the original guess (`Anchor`, `Dock`,
    `Flow`, `Split`) predated that Rust enum and split into two variants an engine that, in the
    real implementation, decides Dock-vs-Anchor per *child*, not per container; it also missed
    `Tabs`.
  - `ComponentMeta.AllowedChildren` is a new field carrying `ChildrenModel::List`'s gated child
    names (e.g. `["TabItem"]` for `Tabs`) - not in the original sketch, added as its own array
    alongside `Children` (which stays the bare `"List"` string `JsonStringEnumConverter` needs)
    per the task's "children model incl. allowed child names" requirement.
  - `Registry\ComponentRegistryTests.cs`/`Toolbox\ToolboxViewModelTests.cs` are updated for the
    real component set (counts, family order/sizes, real property/event names such as Button's
    `OnClick` rather than the fixture's old fictional `Click`, and search terms that are no
    longer ambiguous or extinct - e.g. `"grid"`/`"DataGrid"` -> `"tree"`/`TreeView`, the real
    registry has no `DataGrid`). `dotnet test` passes (`Kubuno.VisualStudio.Designer.Tests`, and
    the rest of the solution unaffected - that project is not yet part of `Kubuno.VisualStudio
    .sln`, same as before this change).
- **`Kubuno.VisualStudio.Designer` (work packages DSG-4/DSG-5, still standalone - not yet wired into
  the VSIX, see its own `INTEGRATION.md`):**
  - **Toolbox + Properties/Events (DSG-4).** A new `Registry\*` namespace mirrors the
    `kubuno/registry` JSON shape `docs/DESIGNER.md` §5 specifies (`ComponentMeta`/`PropertyMeta`/
    `EventMeta`/`PropKind`/`ChildrenModel`, plus the two additive fields that section calls for,
    `Icon` and the new `LayoutKind` enum) with a `System.Text.Json`-based loader
    (`ComponentRegistry.FromJson`) - DSG-1 hasn't landed yet, so this is exercised against a
    checked-in, schema-faithful fixture (`tests\Kubuno.VisualStudio.Designer.Tests\Fixtures\
    registry.sample.json`), not real `kubuno-views-ls` output. `Toolbox\ToolboxViewModel`/
    `ToolboxView` group the registry by family with a live search filter; `Properties\
    PropertiesPanelViewModel`/`PropertiesPanelView` render a Properties tab (one editor per
    `PropKind` - checkbox for `Bool`, dropdown for `Enum`, a digits-only text box for `F32`, plain
    text box for `String`; a `{Binding Path[, Mode=TwoWay]}` value instead shows a small binding
    glyph, parsed by the new `Properties\BindingExpressionParser`; unset/default-equal values are
    shown greyed with a reset-to-default button) and an Events tab (handler name dropdown, plus a
    "Create handler" button/double-click-on-empty-row hook - `EventRowViewModel
    .CreateHandlerRequested` - for DSG-10 to wire up later). All WPF views are code-only (no .xaml,
    matching the rest of this repo) and themed via `Microsoft.VisualStudio.PlatformUI.
    EnvironmentColors` dynamic resource keys so they track the VS light/dark/high-contrast theme.
  - **Buffer-apply plumbing (DSG-5).** `Editing\LspPositionMapper`/`TextEditPlanner` are pure,
    VS-free range→offset mapping, edit ordering and overlap/conflict detection over the LSP-style
    `{range, newText}` shape `kubuno/applyEdit` will return (`Editing\TextEditDto`/`LspRange`/
    `LspPosition`); `Editing\BufferEditCore` version-checks a request's base version against the
    live buffer (rejecting a stale request rather than clobbering a concurrent edit) and applies
    every edit in a batch as ONE call to the narrow `IEditableTextBuffer` seam, so it lands as ONE
    `ITextEdit`/undo unit. `Editing\Infrastructure\BufferEditApplier` is the thin real
    `Microsoft.VisualStudio.Text.ITextBuffer` adapter; `Editing\Infrastructure\DesignerUndoScope`
    (real `ITextUndoHistory`) plus the pure `Editing\CompoundEditCoordinator` coalesce a gesture
    that needs more than one `kubuno/applyEdit` round trip (e.g. a `MoveChild` decomposed into a
    remove then a re-computed insert) into one user-visible undo transaction, rolling back the
    whole batch if any request in it fails its version check or conflicts. All of the pure logic is
    unit-tested (`tests\Kubuno.VisualStudio.Designer.Tests\Editing\`, incl. a regression test for a
    non-adjacent-overlap conflict a naive adjacent-pairs scan would miss); the two VS-dependent
    adapters need a live `ITextBuffer`/`ITextUndoHistory` and are left for a manual Ctrl+Z check in
    the experimental instance, same as this library's other VS-SDK-bound classes.
  - Added an explicit `System.Text.Json` `PackageReference` (pinned to the same version
    `Microsoft.VisualStudio.SDK` already resolves to, not lower) to `tests\
    Kubuno.VisualStudio.Designer.Tests.csproj`: that transitive dependency's runtime assets were
    being excluded from the test output directory (`Microsoft.VisualStudio.SDK`'s own
    `ExcludeAssets="runtime"` cascades to its whole dependency graph), which is fine inside
    `devenv.exe` but left the standalone `dotnet test` host unable to load the assembly at all.
- **`RustDesignSurfaceHost` (work package DSG-7, production): the real embedded design surface,
  turning the DSG-7 spike (`docs/DESIGNER.md` §7) into code that plugs into DSG-3's
  `IDesignSurfaceHost` seam.** New `Kubuno.VisualStudio.Designer.DesignSurface.RustDesignSurfaceHost`
  (an `HwndHost`) and `RustDesignSurfaceHostFactory`:
  - Embeds the design surface exe exactly as the spike proved out (a plain Win32 "Static" container
    child of WPF's own hosting window, the surface launched with `--parent <container>` and creating
    its own `WS_CHILD` inside it - no `SetParent` needed).
  - **Lifecycle**: a persistent Job Object (`JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE`) so the surface
    process cannot outlive its host even on a hard VS kill; `SetErrorMode(SEM_FAILCRITICALERRORS |
    SEM_NOOPENFILEERRORBOX)` so a missing runtime DLL fails with an exit code instead of the
    loader's modal dialog; restart-with-backoff on an unexpected exit (250 ms, doubling to a 30 s
    cap, reset after 10 s of stable uptime); a pre-launch check for `kubuno_ui.dll`/`std-*.dll`
    beside the exe, showing a clear message in the container itself (and retrying with the same
    backoff, so staging the runtime while the pane is open recovers automatically) instead of
    launching into a missing-DLL crash loop.
  - **Keyboard protocol**, both sides, verified live end to end (every `--selftest` check passes,
    including Ctrl+S) after several rounds of fixes to genuine bugs each interactive run caught:
    - The surface (`kubuno_controls::host`, additive in `kubuno-controls/src/host/mod.rs` - see the
      `desktop` repo's own changelog) forwards a key it did not consume as the SAME
      `WM_KEYDOWN`/`WM_SYSKEYDOWN` a real keystroke would have produced, preceded by a new
      `kubuno_controls::host::WM_KUBUNO_KEY_MODS` message carrying the modifiers held at that
      ORIGINAL, physical moment (`PostMessage` to the same destination from the same source thread is
      FIFO, so delivery order is guaranteed) - a Win32 keyboard message carries no modifiers at all,
      and by the time the forwarded key is finally processed (after a frame, a `PostMessage` round
      trip, this thread's own queue) the physical Ctrl/Shift/Alt keys may already be released again.
    - `RustDesignSurfaceHost.HandleUnhandledKey` remembers the captured modifiers and briefly forces
      this thread's key-state table to that snapshot (`GetKeyboardState`/`SetKeyboardState`,
      `AttachThreadInput` to the surface's own thread kept alongside as belt and braces) for the
      duration of one call, restoring the real table right after in a `finally` - never held for the
      surface's whole focused lifetime, so a hung surface cannot freeze this thread's own input.
    - **VS is the primary path, WPF only the fallback for when the host is not VS**: a new
      `VsFilterKeysBridge` (isolating every VS SDK type behind an `object`-only boundary - see its own
      doc for why: `Microsoft.VisualStudio.SDK`'s package reference is `ExcludeAssets="runtime"`
      throughout this repo, and simply DECLARING a VS interop type in `RustDesignSurfaceHost`'s own
      always-executed constructor/`WndProc` was enough to throw `FileNotFoundException` for
      `Microsoft.VisualStudio.Interop.dll` on first construction, standalone - a real, live-observed
      startup crash this isolation fixes) queries `SVsFilterKeys`/`IVsFilterKeys2` from an optional
      `IOleServiceProvider` and calls `TranslateAcceleratorEx` with the global keybinding scope.
    - **The WPF fallback** (this library's own tests, the updated spike - no VS to query) walks up
      from this element and directly executes the matching `InputBinding`'s command - deliberately
      NOT by synthesizing routed keyboard events. Two other approaches were tried first and both
      failed, live and reproducibly: `ComponentDispatcher.RaiseThreadMessage` never reached a
      `KeyBinding` at all (WPF only turns a message into a routed keyboard event through an
      `HwndSource`'s own `HwndKeyboardInputProvider` for THAT `HwndSource`'s window, and the
      embedding container is a plain child `HWND`, not an `HwndSource`); raising real, routed
      `PreviewKeyDown`/`KeyDown` through `InputManager.ProcessInput` needed an explicit
      `Keyboard.Focus(this)` first to route to the right element at all (confirmed with logging:
      focus and modifiers both correct, `KeyBinding` still silently did not fire) - and THAT call
      itself moves native Win32 focus from the surface's own child window onto the container, so the
      very next physical keystroke would go to WPF instead of the surface; restoring native focus
      afterwards (tried both synchronously and deferred to the next dispatcher pass) reliably stopped
      the same `KeyBinding` from firing again. Walking `InputBindings` directly and calling
      `ICommand.Execute` sidesteps all of it: it never touches focus, native or logical, so nothing
      needs restoring, and it is exactly what firing a VS-accelerator-shaped `KeyBinding` needs -
      confirmed live, twice, with every `--selftest` check green, including two new checks added for
      exactly this regression (native focus stays on the child after Ctrl+S, and the very next key
      still reaches it).
    - `tabOut`: a new `WM_APP`-based message (`kubuno_controls::host::WM_KUBUNO_TAB_OUT`/
      `notify_tab_out`) moves the WPF focus out with `MoveFocus`/`TraversalRequest`; `TabIntoCore`
      (WPF Tab INTO the surface) matches the spike's own override, exactly (missing from an early
      version of this class - a real regression an interactive `--selftest` run caught, since without
      it WPF has no way to hand the surface the focus on Tab).
  - `SetDocumentText` bridges DSG-3's "buffer is truth" rule onto the current exe (`view_embed.exe`,
    file-polling - DSG-6's own `kubuno-views-designer` process/`kubuno/setBuffer` IPC does not exist
    yet) via a private temp `.kbview` file, swappable for real IPC without touching anything else in
    this class.
  - `spikes/HwndHostSpike` now drives this production class instead of its own (removed) local
    `DesignSurfaceHost`, and its `--selftest` turned two former "INFO, not implemented" lines into
    real `PASS`/`FAIL` checks: Ctrl+S reaching the WPF `KeyBinding` while the surface has focus, and
    Tab exiting the surface once `view_embed.rs`'s own two-control demo focus ring (`save_btn`/
    `menu_btn` - added there for exactly this, since the compiled `.kbview` content's own focus ring
    is `kubuno-views/src/runtime.rs`'s, out of this task's scope) runs past its last control. Also
    fixed a race in the crash-restart check itself: it subscribed to the host's `ChildReady` event
    only AFTER a fixed post-kill wait, which the production restart-with-backoff (250 ms+relaunch, well
    under that wait) had usually already fired by - now subscribes before killing the surface.
  - `RustDesignSurfaceHost` gained a `SurfaceOutputLine` event (every line the surface process writes
    to its own stderr) and the spike now re-publishes it into its own `RustSaid`/`ClearRust` test
    helper with the ORIGINAL spike's "  rust| " prefix. Its absence was a real bug, not a forwarding
    regression: the surface's own `[embed]` trace lines were landing in the shared log file (via
    `KubunoViewsLogHost`, this class's own internal logging) but never reaching the spike's separate
    `_rustLines` list, so `RustSaid` always returned false and every keyboard check read as FAIL even
    when the log line right above it proved the key had, in fact, arrived.
  - `SelfTestAsync` acquires the foreground itself now (`TryAcquireForegroundAsync`:
    `AllowSetForegroundWindow` + an `AttachThreadInput`-brokered `SetForegroundWindow`, falling back to
    a synthetic Alt tap), and fails fast with one clear "environment: no foreground" line instead of
    cascading through every focus-dependent check when a non-interactive launch is denied it entirely.
  - The "Tab exits the surface" check now stops pressing Tab as soon as focus actually leaves the
    child instead of always pressing exactly 6 times: with only 3 WPF-level tab stops in this fixture
    (`_before`/`_after`/the host), continuing to press after tab-out already fired could cycle straight
    back into the host via `TabIntoCore` and read as a false FAIL.
  - Fixed a live crash: the spike's own log writes (UI thread, `SpikeWindow.Log`) and
    `RustDesignSurfaceHost`'s own logging of the surface's stderr (a .NET thread-pool thread, via
    `KubunoViewsLogHost`) each locked a SEPARATE `object` around their own `File.AppendAllText` call to
    the SAME log file - serialising each writer against itself but not against the other, so two
    genuinely concurrent appends could still race and throw `IOException` ("file in use"), unhandled,
    taking the whole process down mid-`--selftest`. Fixed with one shared lock (`SpikeLog`) every
    writer funnels through. `RustDesignSurfaceHost`'s own `ErrorDataReceived` handler also now catches
    around `KubunoViewsLogHost`/`SurfaceOutputLine` individually: a misbehaving logger or subscriber
    must never be able to crash the HOST process (VS, ultimately) from that thread-pool callback.
  - Not wired into the VSIX (`src/Kubuno.VisualStudio/*`, `Kubuno.VisualStudio.sln`) - see this
    library's `INTEGRATION.md` for the remaining steps.

- **`Handlers\HandlerCreationService` (work package DSG-10): double-click a control/event on the
  Events tab -> create its Rust handler.** Calls `kubuno-views-ls`'s new `kubuno/createHandler`
  (via `Handlers\IKubunoViewsLanguageServerClient`, the real implementation
  `Handlers\Infrastructure\JsonRpcKubunoViewsLanguageServerClient` wrapping the same
  `StreamJsonRpc.JsonRpc` `KubunoViewsLanguageClient.Rpc` already exposes) and applies the
  resulting edit through the existing `Editing\*` services - `BufferEditCore.TryApply`, called
  ONCE PER FILE in the response's `edit.changes` map (never `CompoundEditCoordinator`, which links
  several requests into one undo unit: the `.kbview` attribute edit and the code-behind `.rs` stub
  must stay two SEPARATE undo units), then opens the code-behind file at the new `fn` via
  `Handlers\IHandlerDocumentHost` (real implementation `Handlers\Infrastructure
  \VsHandlerDocumentHost`, bridging `IVsTextLines`/`ITextBuffer` the same way `INTEGRATION.md` §8
  point 1 already documents). When the event already names a handler, it instead just navigates to
  that handler's existing definition - no edit. `Handlers\CreateHandlerResponseParser` is the pure,
  `System.Text.Json`-based half that turns the RPC's JSON result into typed DTOs, decoupled from the
  transport (reuses DSG-2/DSG-5's own `Editing\TextEditDto`/`LspRange`/`LspPosition` for every
  file's edits - no second edit type). `Properties\EventRowViewModel`/`PropertiesPanelViewModel`
  gained the `DocumentUri`/`ElementId` a "create handler" request needs (the minimal `Properties\`
  change this package's own brief calls for); `Handlers\EventsTabHandlerCreationBridge` is the one
  line of wiring from `EventRowViewModel.CreateHandlerRequested` to the new service. Unit-tested
  with fakes (`tests\Kubuno.VisualStudio.Designer.Tests\Handlers\`, incl. a version-drift test for
  the apply-rejection path); the two real, VS/JsonRpc-dependent adapters are left for a manual
  check in the experimental instance, same as this library's other VS-SDK-bound classes. See
  `desktop` repo's own CHANGELOG for the `kubuno-views-ls` half (`kubuno/createHandler`).

### Changed

- `samples/hello-rust/src/main.rs` binds `greet(...)`'s result to a local `greeting: String` before
  printing it, instead of passing the call inline - gives the sample a concrete `String` local to
  breakpoint/inspect (used to verify natvis end to end for this task; also a generally more useful
  manual-testing fixture, matching `lib.rs`'s own stated purpose for this crate).

### Fixed

- **Test Explorer discovery/execution for a real Cargo.toml, live-verified end to end** (2 Rust
  tests discovered, both run and reported passed): `Kubuno.TestAdapter.dll`, loaded by VSTest's
  out-of-process discovery/execution host, failed with `FileNotFoundException: Could not load
  ... 'System.Text.Json'` (then, once that was shipped, `Microsoft.Bcl.AsyncInterfaces`) the
  moment it called into `Kubuno.Cargo` - unlike the in-proc VSSDK `AsyncPackage` AppDomain, that
  host does not probe an extension assembly's own directory for its dependencies, even though the
  files sit right next to it in the deployed VSIX (read the actual failure by dumping the "Tests"
  Output pane's `TextDocument` through `EnvDTE`, not by guessing). Fixed two ways: a new
  `Kubuno.TestAdapter/AssemblyResolution.cs` installs a normal `AppDomain.AssemblyResolve` handler
  (hooked from the static constructors of `KubunoTestDiscoverer`/`KubunoTestExecutor`/
  `KubunoTestContainerDiscoverer`) that resolves from the adapter's own directory - the standard
  pattern for VSTest adapters with a non-trivial dependency closure; and `Kubuno.VisualStudio.csproj`
  now also ships `Microsoft.Bcl.AsyncInterfaces.dll` and `System.ValueTuple.dll` as explicit
  `Content` items (found missing by diffing the deployed extension folder against
  `Kubuno.TestAdapter`'s own plain `dotnet build` output, which does copy its full transitive
  closure correctly).
- **`.kbview` language support now actually runs: `kubuno-views-ls.exe` starts, and diagnostics and
  completion work in Visual Studio** (verified live in the experimental instance on a scratch copy of
  `kubuno-views/examples/views/settings.kbview`: an unknown `<Bogus/>` element shows up in the Error
  List as ``unknown element `<Bogus>` `` and disappears on undo; `textDocument/completion` after `<`
  returns `Button`, `Switch`, `TextField`, `Card`...). Four separate defects stacked on top of each
  other, each confirmed with evidence rather than guessed:
  - **Root cause - `.kbview` was opened by VS's XML editor.** `.kbview` is an extension no editor
    registers, and since its content looks like XML, VS opened it in its XML editor (DTE
    `Document.Language` = `"XML"`, versus `"Plain Text"` for a `.rs` file): the buffer got the XML
    language service and content type, never `"kbview"`, so no `ILanguageClient` bound to `"kbview"`
    could ever be activated. `languages.pkgdef` now maps `.kbview` explicitly to VS's core text
    editor (`Editors\{8B382828-6202-11d1-8870-0000F87579D2}\Extensions`, `"kbview"=dword:0x64`); the
    buffer now gets the `"kbview"` content type from `Kubuno.VisualStudio.Views`' own MEF exports
    and the client activates.
  - **The runtime DLLs were not shipped.** `kubuno-views-ls.exe` imports `kubuno_ui.dll` and Rust's
    `std-<hash>.dll` (the desktop workspace links `kubuno-ui` as a dylib with `-C prefer-dynamic`),
    so the exe shipped alone in `tools\` died at load time with `STATUS_DLL_NOT_FOUND`
    (`0xC0000135`), which VS reported as a JSON-RPC `ConnectionLostException` during `initialize`.
    `Kubuno.VisualStudio.csproj` now ships both DLLs beside it: `kubuno_ui.dll` from the same cargo
    build as the exe (a Rust dylib has no stable ABI), `std-*.dll` from the toolchain
    (`KubunoRustStdDir`, default: the stable MSVC toolchain), with a build error if either is missing.
  - **VS never sent `didOpen`/`didChange`** because the server advertised the bare
    `textDocumentSync: 1` shorthand, which VS's LSP client treats as "no open/close notifications"
    (no diagnostics; `documentSymbol` answered `null` for a document the server was never told
    about). Fixed server-side in the `desktop` repo (`kubuno-views-ls` now advertises
    `{ openClose: true, change: Full }`).
  - **`kubuno-views-ls` never exited** after `exit` or when VS closed (a classic `lsp-server`
    deadlock: joining the I/O threads while still holding the connection's sender), leaving an
    orphan process that locked the extension's `tools\` folder. Also fixed in the `desktop` repo.
- **Removed the earlier `.kbview` workarounds that did not address the cause**: the duplicate
  `.kbview`/`"kbview"` content-type exports in `Kubuno.VisualStudio.dll` (`Kubuno.VisualStudio.Views.dll`'s
  own exports compose and work once the XML editor no longer claims the file) and the forwarding
  `LanguageService/KbviewLanguageClient.cs` wrapper - which had never actually been compiled (the
  old-style `Kubuno.VisualStudio.csproj` lists its `Compile` items explicitly and did not list it),
  which is why its diagnostic log line never appeared. Its absence from the stale MEF cache
  (`ComponentModelCache`, older than the deployed DLL) was consistent with that.

### Fixed (continued)

- **`Debugging/NatvisInstaller.cs` now installs into both `Documents\Visual Studio 2022\Visualizers`
  and `Documents\Visual Studio 18\Visualizers`**, idempotently, instead of gambling on a single
  folder name: which one VS 18 (2026) actually reads could not be settled live (`EnvDTE`
  automation of `Debug.Start`/`Debug.StartDebugTarget` proved too unreliable in this repo's
  scripted-testing setup - `E_FAIL`/hung `RPC_E_CALL_REJECTED` COM calls with no actionable detail
  - to drive an actual F5 session and read the Locals window), and installing into an unused
  folder is harmless while installing into only the wrong one silently breaks natvis for every
  VS 18 user. Current Microsoft Learn documentation still gives the 2022 folder name as the
  example even under the moniker range covering the latest/2026 version, so that one is kept
  installed too rather than replaced.

### Known limitations

- `Kubuno.VisualStudio.Designer` (work package DSG-3, standalone library, not yet wired into the
  VSIX - see its own `INTEGRATION.md`): C# skeleton of the `.kbview` designer editor. An
  `IVsEditorFactory` (`KbviewEditorFactory`) produces a split Design | XML `WindowPane`
  (`DesignerWindowPane`/`DesignerSplitView`) where the XML half embeds a real `IVsCodeWindow` on the
  same `IVsTextLines` buffer (`CodeWindowHost`), so LSP/colorization for `.kbview` files keep working
  unchanged, and the Design half is a placeholder WPF panel (`PlaceholderDesignSurfaceHost`) behind a
  swappable `IDesignSurfaceHost`/`IDesignSurfaceHostFactory` seam for DSG-7's real embedded render
  surface. Includes a Design/XML/Split orientation tab strip and a "Use as default editor" Tools >
  Options toggle, off by default (the plain XML/text editor stays the default editor for `.kbview`
  until the designer is more than a placeholder).
- Initial VSIX skeleton for "Kubuno for Visual Studio": classic VSSDK `AsyncPackage`, .NET
  Framework 4.8, targeting Visual Studio 17.x/18.x (Community/Professional/Enterprise, amd64;
  arm64 declared but unverified).
- `ILanguageClient` for the `rust` content type: launches rust-analyzer over stdio for `.rs`
  files. rust-analyzer is located via, in order: a Tools > Options > Kubuno > Rust path override,
  `rustup which rust-analyzer`, `%USERPROFILE%\.cargo\bin\rust-analyzer.exe`, then PATH. An info
  bar with the exact fix (`rustup component add rust-analyzer`) is shown when it cannot be found.
- The Cargo workspace root passed to rust-analyzer is the folder containing the nearest
  `Cargo.toml` above the active document, or the Open Folder workspace root as a fallback
  (`Kubuno.VisualStudio.Core.CargoWorkspaceLocator`).
- A "Kubuno" pane in the Output window logs rust-analyzer discovery decisions, start/stop, and
  errors; raw LSP traffic can optionally be added via the new "LSP trace" option (Off by default).
- TextMate grammar for Rust (vendored from Visual Studio Code's built-in Rust extension, MIT
  licensed) shipped in the VSIX and registered via `languages.pkgdef`, so `.rs` files are
  colorized even before rust-analyzer starts.
- "Format Document" works through LSP formatting (rust-analyzer delegates to rustfmt); an
  optional "Format on save" setting (off by default) runs it automatically before a `.rs` file is
  saved.
- Tools > Options > Kubuno > Rust page: rust-analyzer path override, format on save, LSP trace
  level.
- `Kubuno.Cargo`: VS-independent netstandard2.0 library providing a `cargo metadata` model and  reader, an Error-List-ready parser for `cargo build/check/test --message-format=json` (ANSI-stripped  rendered text, span paths resolved against the workspace root, primary-span locations), a fluent  `CargoCommand` builder with correct Windows argument quoting, and a mockable process runner that  streams output. Tested with xUnit against real captured Cargo output.- `Kubuno.Launch`: VS-independent netstandard2.0 library resolving how to launch and debug Rust  targets (bin, example and test executables honouring `CARGO_TARGET_DIR` and `--target <triple>`,  PATH for `-C prefer-dynamic` builds, toolchain sysroot and natvis discovery) and writing  `launch.vs.json` entries for Visual Studio's native debugger. Tested with MSTest, including a real  `rustc --print sysroot` check.- Design notes: `docs/ARCHITECTURE.md` (extension model and phases) and `docs/XML_VIEWS.md`  (declarative XML views for `kubuno_ui`: format, code-behind, binding, metadata registry, hot reload).
- `Kubuno.VisualStudio.Core`: rust-analyzer/Cargo-workspace discovery logic with no VS SDK
  dependency, covered by unit tests (`tests/Kubuno.VisualStudio.Tests`, runnable with
  `dotnet test`).
- `samples/hello-rust`: a minimal Cargo project (bin + lib + example + test) used to manually
  verify the extension in an experimental Visual Studio instance.
- **Cargo workspace in Open Folder mode (phase 1b)**: every `Cargo.toml` in an opened folder now
  exposes Build/Rebuild/Clean, both from its Solution Explorer/Folder View right-click menu and
  from the Build menu when it is the active context (`Microsoft.VisualStudio.Workspace`'s
  `IFileContextProvider`/`IFileContextActionProvider`, `Workspace/CargoBuildFileContext*.cs`).
  `cargo build`/`clean` runs through `Kubuno.Cargo` with
  `--message-format=json-diagnostic-rendered-ansi`. Diagnostics become clickable Error List
  entries (file/line/column, severity, code, project) via `IBuildMessageService`; the full
  rustc-rendered text (source snippet, carets, notes) is additionally written straight to the
  **Build** Output pane via `IVsOutputWindowPane.OutputStringThreadSafe`, verified live end to
  end - see the Fixed entry below for why it isn't sent through `IBuildMessageService` too.
- **Launch and debug (phase 1c)**: every bin and example target reported by `cargo metadata`
  now appears in the "Select Startup Item" dropdown, via a `.vs\launch.vs.json` regenerated on
  workspace open and after every successful build (`Debugging/RustLaunchTargetsGenerator.cs`,
  using `Kubuno.Launch`'s `LaunchDescriptionBuilder`/`LaunchVsJsonWriter`). Its `"type": "default"`
  configurations are handled entirely by Visual Studio's own native (PDB) debug engine, so
  breakpoints in `.rs` files bind and F5/Ctrl+F5 work with no further code from this extension -
  verified live (stopped at a breakpoint in `main()`, stepped with F10). The active toolchain's
  `.natvis` files are copied to the per-user Natvis directory
  (`%USERPROFILE%\Documents\Visual Studio 2022\Visualizers`, `Debugging/NatvisInstaller.cs`) on
  each regeneration, since rustc does not embed them in the debuggee's own PDB and a VSIX-shipped
  copy would go stale against whichever toolchain version is actually installed.
- **"Kubuno: Debug Rust Test at Cursor"** (Tools menu, `Debugging/DebugRustTestAtCursorCommand.cs`):
  finds the `#[test]` function enclosing (or following) the caret in the active `.rs` document
  (`Kubuno.VisualStudio.Core.RustTestLocator`, a brace/string/comment-aware scanner), builds its
  test binary with `cargo test --no-run --message-format=json`, and launches it under the native
  debugger with `<name> --exact --nocapture --test-threads=1`
  (`Debugging/NativeDebugLauncher.cs`, `IVsDebugger4.LaunchDebugTargets4`).
- `Kubuno.Cargo`, `Kubuno.Launch` and their test projects are now part of
  `Kubuno.VisualStudio.sln` and referenced from the VSIX; `Kubuno.Launch.RustToolchain` gained
  `GetHostTriple`/`ParseHostTriple` (parses `rustc -vV`'s `host:` line), needed to resolve the PATH
  entries phase 1c's generated launch configurations require.

### Fixed

- The VSIX did not ship `System.Text.Json` (used by `Kubuno.Cargo`) or its netstandard2.0
  polyfill closure (`System.Buffers`/`System.Memory`/`System.Numerics.Vectors`/
  `System.Runtime.CompilerServices.Unsafe`/`System.Threading.Tasks.Extensions`): referencing
  `Kubuno.Cargo`/`Kubuno.Launch` alone was not enough for VSSDK's VSIX packaging to include their
  transitive dependencies, verified by inspecting the built `.vsix`'s contents. Explicit `Content`
  items (`Kubuno.VisualStudio.csproj`) now include them.
- A build diagnostic's Error List entry had an empty "Project" column (`BuildMessage.ProjectFile`
  was never set) and never showed its full rustc-rendered text in the Build Output pane (only the
  short one-line message did, despite `BuildMessage.LogMessage` being set on the same,
  Error/Warning-typed message - verified live). Reporting the rendered text as a *second*, plain
  `BuildMessage` for the same diagnostic (so the Build pane would get it independently of the
  Error List entry) was tried first and **reproducibly crashed devenv itself** (native access
  violation in `msenv.dll`, a few seconds into any build with a reported diagnostic, confirmed
  three times live and confirmed absent with a single `BuildMessage` per diagnostic) - root cause
  not isolated further. The fix that shipped instead: `ProjectFile` is now set on the one
  `BuildMessage` already sent per diagnostic, and the rendered text is written directly to the
  Build pane via `IVsOutputWindowPane.OutputStringThreadSafe` (bypassing `IBuildMessageService`
  for that part entirely) - verified live, stable across two consecutive builds with a
  diagnostic, each monitored for 30s.

### Known limitations (phase 1b/1c)

- No automatic "build before F5": Visual Studio's Open Folder `"type": "default"` launch
  configuration (what `launch.vs.json` generates) has no documented pre-launch build hook, unlike
  VS Code's `preLaunchTask`. Run Build (or Rebuild) explicitly first, the same workflow VS's own
  CMake/Makefile Open Folder support expects.
- "Debug Rust test at cursor" resolves the file's own workspace/package root and manifest by
  walking up for the nearest `Cargo.toml`; it does not yet support disambiguating two test
  functions of the same qualified name defined via `#[path]` tricks or multiple `#[test_case]`-style
  macros in one function.
- Natvis coverage is limited to the standard library's own `.natvis` files shipped by rustup
  (`liballoc`/`libcore`/`libstd`/`intrinsic`); it was verified live that this visualizes `std`
  types (not independently re-verified after reverting to install-to-per-user-directory, since no
  `String`/`Vec`/... local was in scope at the breakpoint tested - see the phase 1c report), not
  crate-specific types, which would need their own `.natvis` files (out of scope here).
