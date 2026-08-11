# Project rules for Claude

## What this is

ControlTest is a Windows Forms executable that hosts a hand written LED user control, so that the
control can be looked at and clicked through. The LED itself is drawn completely by hand in
`Led.OnPaint` with `System.Drawing`, there is no third party control and no drawing library. The
repository is a demo, it is **not** published as a NuGet package and there is **no** installer: no
`GeneratePackageOnBuild`, no push script, no setup project, no publish batch. Consumers copy the
control into their own project.

One solution `src/ControlTest.sln` with exactly one project:

- `src/ControlTest/ControlTest.csproj`, `OutputType` `WinExe`, `UseWindowsForms`, target framework
  `net10.0-windows`, `ApplicationIcon` `LED.ico`.

Layout inside `src/ControlTest`:

- `LED.cs`: the control itself, class `Led`, derived from `UserControl` and decorated with
  `[Designer(typeof(LedDesigner))]`. Six properties that write a field and then call the private
  `Redraw`, `BooleanState` as a seventh that only maps a `bool` onto `State`, and `OnPaint`, which
  draws caption, body, border and the question mark of the unknown state. `Redraw` only picks the two
  gradient colors and calls `Invalidate`, all real painting happens in `OnPaint`. Keep new logic in
  that split.
- `LED.Designer.cs`: the designer half of the same class, `components` and `Dispose`.
- `LEDDesigner.cs`: `LedDesigner`, an `internal ControlDesigner` that only publishes the action
  list. `LEDActionList.cs`: `LedActionList`, the smart tag panel shown in the Visual Studio
  designer, which mirrors every property of the control.
- `LEDGradientColor.cs`: `LedGradientColor`, an `internal struct` with the two colors of the
  gradient, the only state the painting needs beyond the properties.
- `CaptionPosition.cs`, `EColor.cs`, `EShape.cs`, `EState.cs`: the four enumerations
  `ECaptionPosition`, `EColor`, `EShape` and `EState`.
- `Main.cs`, `Main.Designer.cs`, `Main.resx`: the host form. `Program.cs`: the entry point, which
  runs it.
- `GlobalUsings.cs`: all usings of the project.
- `LED.ico`: the application icon. `License.txt`: a copy of the license, copied to the output
  directory with `CopyToOutputDirectory=Always`.

Repository root: `README.md` (the only user documentation, four lines plus badges), `Changelog.md`,
`License.txt` (MIT), `.gitattributes` and `.gitignore`. The `.editorconfig` sits one level below in
`src`. There is no `Updating.md`, no `HowToUse.md`, no screenshots and no `.github` folder.

## Build

```powershell
dotnet build src/ControlTest.sln
```

- Single target framework `net10.0-windows`, no multi-targeting. `RuntimeIdentifiers` is `win-x64`,
  but nothing in the repository publishes, so the property only matters for a manual
  `dotnet publish`.
- All build properties live directly in `src/ControlTest/ControlTest.csproj`. There is **no**
  `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- The only package reference is `GitVersion.MsBuild`. Versions come from it out of the git tags, for
  example `1.0.8-1` for the first commit after tag `1.0.7`. Never edit a version property or an
  assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/ControlTest.sln --source https://api.nuget.org/v3/index.json`.
- There are no tests. A behaviour change is verified by starting the executable and looking at the
  form, that is what the whole repository exists for. Never claim a run happened without running it.

## Code conventions

Follow the surrounding code, it is consistent in every hand written file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private fields included, no exceptions.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing `#pragma warning disable
  IDE0065` block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. The comment text in that block is German because Visual Studio
  generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- The two designer files are the documented exception: `LED.Designer.cs` and `Main.Designer.cs` use
  a block scoped namespace, no `this.` in the field declarations and the wording Visual Studio
  writes. Edit them the way the designer would, do not reformat them to match the rest.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **`EState` has hand picked values.** `StateUnknown = 99`, `StateOn = -1` and `StateOff` follows
  `StateOn`, so it is `0`. The values are not in the order the members are written, and a cast from
  an integer hits `StateOff` far more easily than the others. `OnPaint` draws a white `?` for
  `StateUnknown`, which is also the initial state of a fresh control.
- **Two names for one type family.** The files are called `LED*.cs` while the types they hold are
  called `Led*`, and `CaptionPosition.cs` holds `ECaptionPosition`. Do not rename either side, the
  file names are what the git history follows.
- **The enums used to be nested.** Until version 1.0.2.0 they lived inside `Led`, so old designer
  code and old blog posts say `ControlTest.Led.EColor` where the code now says `ControlTest.EColor`.
- **`WFO1000` is suppressed around every public property of `Led`.** The Windows Forms analyzer wants
  a `DesignerSerializationVisibility` or a `DefaultValue` on properties a designer serializes. The
  pragma pairs sit directly around the property signatures and their comment text is German. That is
  deliberate, the properties are serialized by the designer as they are.
- **`Led.Font` hides `Control.Font`.** The property is declared `public new Font Font`, because the
  control needs its own font that triggers `Redraw` instead of the base class layout. Anything that
  reads the font through a `Control` reference gets the base property, not this one.
- **`lock (this)` in the `State` setter.** Only that one setter locks, the other six do not. It is
  there because a state is typically written from a worker thread, it does not make the control
  thread safe.
- **The caption sits opposite the LED.** `ECaptionPosition.Left` moves the LED body to the right
  edge and draws the text on the left, `Right` does the mirror image. The value names the position of
  the caption, not of the LED.
- **`Caption` is drawn only for `Left` and `Right`.** There is no default branch in that switch, so a
  new enumeration value would silently paint no caption at all.
- **The duplicated `License.txt`.** One copy lives in the repository root, an identical one in
  `src/ControlTest` next to the code, and only the second is copied to the output directory. Keep
  them in sync if the license ever changes.
- **German UI text.** The designer action list heading is `"LED Eigenschaften:"`. The one place with
  German user facing text, and it belongs to the Visual Studio designer, not to the running program.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build and a Snyk
  report that are both configured outside of this repository. There is no pipeline file here.
- **`src/ControlTest.sln.DotSettings`** is tracked and holds nothing but a ReSharper user dictionary
  (`Eigenschaften`, `H_00E4mmer`). Leave it alone.
- **`.gitattributes` is the stock Visual Studio template** with every rule commented out except
  `* text=auto`. A binary file added to the repository needs its own rule, otherwise git decides by
  heuristic whether to normalize its line endings.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-11)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.7`, `1.0.6`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
