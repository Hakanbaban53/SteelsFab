# Original machine-output preservation fixtures

## Provenance and contract

Captured by **executing unchanged product sources at
`dfefc97cb75e3e534d0c1db3fd2d64757cd2456b`**, not by copying the older,
normalized `Fixtures/Export` expectations and not by running the replacement
serializer. Environment: Debian 12 Linux x64, .NET SDK 11.0.101, runtime
11.0.1, Release, product version 0.1.4.

`MachineOutputPreservationTests` fixes the input culture, application mode,
profile defaults, material IDs (17/41/51), sheet (500 x 300), replication (1),
stock-sheet state, part IDs (`PART00`, `PART01`), unique IDs (`UID000`,
`UID001`), common-cut group, microjoint length (5), zero kerf, and manual-lead
mode before invoking the real commands. Pipe-zero-lead mode is explicitly on
(the product's `CopyOld` helper does not copy this flag), so the manual leads
match the original cold-profile behavior regardless of prior tests.
It restores the prior configuration.
These fixtures include straight contours, circular contours and holes,
45-degree top bevels, common cut, microjoint, and line/circle marking.

Machine files are **raw bytes** from the original file writer, or the exact
UTF-8 bytes of `ExportGCodeCommand.BuildProgram` (the string used by the real
atomic file writer). No newline, version, sheet, part-ID, number, or whitespace
normalization is performed. `.nc` and `.cam` contain the same AJAN program;
`.gcode` is the XY preview where that format supports the toolpath.
The fixture-local `.gitattributes` disables checkout newline conversion.
Changing a product version in the header intentionally changes the bytes and
requires a reviewed new baseline rather than silently stripping the version.
For 0.1.5 only the header line of the 20 regenerated `.mpg` and `.essi` files
changed. `.shapes.mpg` and `.versioned.mpg` are inputs and keep 0.1.4.

| Suffix | Original product entrypoint |
| --- | --- |
| `.mpg` | `ExportEssiCommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended` |
| `.shapes.mpg` | `GenerateESSICommand`, since removed because no screen reached it. Kept as simulator input |
| `.versioned.mpg` | `GenerateESSICommand`, since removed. Kept as simulator and importer input |
| `.essi` | `ExportEssiCommand.GenerateEssiCodeAsPerV6OrV7` (grouped ESSI content) |
| `.nc`, `.cam` | `ExportGCodeCommand.BuildProgram(preview: false, inches: false)` |
| `.gcode` | `ExportGCodeCommand.BuildProgram(preview: true, inches: false)` |
| `.reopened.*` | Open the original `.versioned.mpg` with `ESSIImportExport.Open`, reset deterministic input IDs, regenerate toolpaths, then use the same exporters |
| `*.semantics.txt` | Original `SimulationDocument` parsing of `.mpg`/`.nc`/`.cam`/`.gcode`: header, contour IDs/modes, every move's coordinates/arc center/direction/bevel/feed/line, plus simulator sheet/home/motions/operations |

The `.reopened` expectations are separately captured original behavior, not an
assertion that the original importer is lossless. The import test exercises the
internal temporary CCA-save side effect, checks the files exist with payload,
and then regenerates ESSI and G-code from the imported canvas. There is no
protobuf API in the test.

## Original limitations, deliberately not disguised as programs

* AJAN and XY-preview generation both refuse common-cut and microjoint lead
  types. Tests assert the original `InvalidDataException` messages separately.
  There are **no** `.nc`, `.cam`, or `.gcode` fixtures containing exception text
  for those cases.
* XY preview refuses marking (`MarkingShapeLeadPoint`) and the original bevel
  (`BevelLeadPoint`); AJAN `.nc`/`.cam` generation succeeds for both.
* `ESSIImportExport.Open` returns false for these original common-cut and
  microjoint versioned programs: the contours are open/gapped and cannot be
  reconstructed as closed parts. The test asserts that inherited result;
  there are no imaginary regenerated fixtures for these scenarios.
* These fixtures deliberately pin the original cold-profile zero-manual-lead
  flag. While investigating profile isolation, original nonzero-manual-lead
  straight/marking versioned exports also failed to reopen. That separate
  importer limitation is not fixed or presented as a successful round trip.
* The original bevel MPG import reconstructs the offset contours but does not
  retain the original bevel machining metadata. The original regenerated AJAN
  output therefore differs from the direct bevel export and its XY preview is
  accepted. Separate `.reopened` fixtures preserve exactly this old behavior.
* Original `ESSIImportExport.Open` does write temporary CCA payloads. However,
  attempting to reopen those particular files using either
  `CCAImportExport.Open` or `OpenDrawing` returned an empty list at dfefc97c;
  the fallback log reports NRBF `SerializationException: Invalid value: 80`.
  This suite does **not** claim to verify a successful CCA-read round trip.
  It verifies MPG open, internal CCA writing, and subsequent machine output.
* `.essi` is a descriptive fixture suffix for grouped ESSI bytes, not a
  simulator-supported extension. Simulator parsing is tested with the actual
  supported `.mpg`, `.nc`, `.cam`, and `.gcode` extensions.
* Original writers emit platform-native line endings. The raw generation and
  import tests explicitly skip Windows, rather than normalize CRLF into LF.
  Simulator fixtures are parsed on every OS; native UI, Windows/macOS export
  bytes, inches, laser mode, multischeet exports, and physical cutting are not
  verified here. Floating-point semantic snapshots were recorded on Linux x64.

## Reproduce without touching the current branch

From a checkout containing the new test:

```sh
git worktree add --detach /tmp/steelsfab-original dfefc97cb75e3e534d0c1db3fd2d64757cd2456b
cp Tests/MachineOutputPreservationTests.cs /tmp/steelsfab-original/Tests/
mkdir -p /tmp/steelsfab-original/Tests/Fixtures/MachineOutput
cp Tests/Fixtures/MachineOutput/capture-original.sh /tmp/steelsfab-original/Tests/Fixtures/MachineOutput/
cd /tmp/steelsfab-original
bash Tests/Fixtures/MachineOutput/capture-original.sh
```

The script refuses another HEAD or modified product sources, runs capture in
three ordered fresh processes, then validates the permanent assertions with
recording disabled and generates `SHA256SUMS`. It needs the SDK in `global.json`
and the repository's native Linux build dependencies. To prove deterministic
recapture, preserve `SHA256SUMS`, run the script again, and compare the manifests.

Normal validation (no environment variable):

```sh
dotnet build Tests/SteelsFab.Tests.csproj -c Release -warnaserror
dotnet test --project Tests/SteelsFab.Tests.csproj -c Release --no-build --filter-class '*MachineOutputPreservationTests'
(cd Tests/Fixtures/MachineOutput && sha256sum --check SHA256SUMS)
```
