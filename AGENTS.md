# AGENTS.md

## Project

Steel's CAM is a desktop application for CAD drawing, CAM nesting and toolpaths, pipe developments, and cut simulation. Build the projects in this repository with the SDK in `global.json`.

- `Desktop/` owns the application entry point and main workspace. `CadCam/`, `Pipe/`, `Printing/`, and `Simulator/` own their respective features.
- Within `CadCam/`, put drawing and editing tools in `CAD/`. Put nesting, toolpaths, and machining tools in `CAM/`. Keep shared geometry, rendering, drawing formats, and undo/redo in `Shared/`.
- `Data/` owns material data and profile persistence. `Localization/` owns the shared strings. `Assets/` owns shared branding, command icons, and visual resources.

## Code and UI

- Make focused changes in the owning project. Reuse the existing geometry, file readers, writers, commands, and shared resources. Keep platform UI and rendering code outside file formats and geometry calculations.
- Prefer Avalonia APIs for portable UI capabilities, including drawing and imaging. Use platform APIs when an Avalonia equivalent is unavailable or cannot preserve the required behavior. Keep existing cross-platform geometry primitives in shared geometry and file contracts.
- Translate each existing WPF window or control and its handlers from the owning source. Keep the same layout, groups, labels, command results, keyboard and pointer interactions, and file compatibility. Do not create replacement shells, screens, panels, or dialogs from scratch in Avalonia folders. Compare the translated view with the original WPF view using the same input, theme, and window size.
- Remove superseded WPF screens, code, assets, and dependencies after their Avalonia replacements are verified. The completed migration must build and run through Avalonia on Windows, Linux, and macOS.
- Put user-visible strings in the existing localization resources. Reuse shared colors and icons. Keep inputs and actions reachable at the minimum supported window size.
- Use a stable package version. If a newer version removes a required API, document the specific API and the compatible version. Test package upgrades against the features and files that use them.
- In changed C# files, remove unused `using` directives (`IDE0005`) and simplify qualified names (`IDE0002`) when they still resolve to the same symbols. Keep imports used by any supported target framework or conditional compilation branch. To apply these fixes in bulk, use `dotnet format style SteelsCAM.sln --diagnostics IDE0002 IDE0005 --severity hidden --include <changed-files>` and inspect the diff.
- Inspect the diff before handing off. Keep unrelated refactors, formatting changes, generated files, and binaries out of the change.

## Localization

- When adding, changing, renaming, or removing user-visible text, update `Localization/Strings.resx` and every supported `Localization/Strings.<culture>.resx` together. Apply this to labels, tooltips, shortcuts, status messages, errors, and accessibility text.
- Check changed keys in every language for missing, blank, duplicate, or garbled entries. Preserve format placeholders, format specifiers, shortcut keys, and intentional line breaks. Check the rendered text for clipping at the minimum supported size and include a right-to-left language when text or layout changes affect it.

## Running the application

On Windows, Linux, and macOS, build the solution from the repository root and run `dotnet run --project Desktop/SteelsCAM.Desktop.csproj -c Release --no-build`. Before a manual session, set `STEELSCAM_PROFILE_ROOT` to an absolute temporary directory. Printing on Linux and macOS uses the system CUPS service.

Run the standalone simulator with `dotnet run --project Simulator/SteelsCAM.Simulator.csproj -c Release`. It opens an MPG file picker. To load a job directly, append `-- <path-to-job.mpg>`.

## Tests

- Add or update regression tests for changes in geometry, validation, parsing, serialization, profile storage, or command state. Cover representative valid input and the failure or boundary case affected by the change.
- Keep small format fixtures close to their tests. For compatibility changes, read files produced by the existing application and verify their content as well as a save-and-reopen round trip.
- Direct profile and output writes to per-test temporary directories. For a manual run, set `STEELSCAM_PROFILE_ROOT` to an absolute temporary directory before launching the application.
- For UI changes, open the actual window and exercise the affected action in light and dark themes. Check keyboard focus, resizing, and the result in the workspace. Record the platform and any path you could only verify by building.

## Local and CI checks

```shell
dotnet build SteelsCAM.sln -c Release -warnaserror
dotnet build Tests/SteelsCAM.Tests.csproj -c Release -warnaserror
dotnet test --project Tests/SteelsCAM.Tests.csproj -c Release
git diff --check
```

## Cross-platform CI

The GitHub Actions workflow uses the SDK from `global.json`. The Windows, Linux, and macOS runners build the full solution, run the existing test suite, and verify that Avalonia opens a DXF with an isolated profile. The Linux startup check uses Xvfb. Run source builds unless the task explicitly requests release packaging.

## Screen rendering

- CAD, CAM, and Pipe developments draw through Avalonia and Skia. The active Avalonia graphics backend controls 2D acceleration. Printing, exports, and Pipe catalog thumbnails keep their existing renderers.
- Interactive CAM previews, Pipe models, and both simulator camera modes use the shared OpenGL renderer in `CadCam/Shared/Graphics/Scene3D`. Avalonia owns the context and presentation surface. Silk.NET.OpenGLES 2.23.0 (MIT) supplies the common GL entry points through Avalonia, including instancing, vector uniforms, and multisampled renderbuffers. The embedded GLSL files are in `CadCam/Shared/Graphics/Scene3D/Shaders`.
- Display settings store the shared 3D preference in `rendering3d.mode` under the application profile. Restart the desktop app and simulator after changing it. Automatic selects hardware OpenGL where available. GPU explicitly attempts the compatible GL path. CPU mode, software GL providers, and unavailable GL contexts use the existing CPU rasterizers. First-frame and fallback diagnostics are in `Temp/Logs/rendering3d-*.log` under the same profile.
- Focus an interactive 3D view and press F12 to toggle its draw counter. The counter reports completed scene draws per second for the active renderer.
- The renderer targets OpenGL 3.3 Core and OpenGL ES 3.0. Windows can supply ANGLE. The desktop Linux entry point uses Avalonia X11, including XWayland, and validates the context it receives. macOS tries OpenGL, Metal, then software in Automatic and GPU modes. Metal supplies accelerated 2D and uses the 3D CPU fallback. Apple deprecated OpenGL in macOS 10.14. [Avalonia Metal interoperability](https://github.com/AvaloniaUI/Avalonia/issues/21133) and [Apple OpenGL support](https://developer.apple.com/library/archive/documentation/GraphicsImaging/Conceptual/OpenGL-MacProgGuide/opengl_intro/opengl_intro.html).
- The GL renderer resolves its entry points from the Avalonia context, including GLES through EGL. The Android host in `Tests/AndroidGraphics` verifies the shared renderer on an emulator or device. Build it with the Android workload and run `verify.sh` on a dedicated test device for EGL recreation, foreground and background transitions, rotation, density, and restart checks. The desktop solution builds without the Android workload.
