<p align="center">
  <img src="Assets/Icons/Product/logo-128.png" alt="SteelsFab logo" width="96">
</p>

<h1 align="center">SteelsFab</h1>

<p align="center">CAD, CAM, pipe development and cutting simulation for sheet metal and pipe work.</p>

<p align="center">
  <a href="https://github.com/Hakanbaban53/SteelsFab/releases/latest">Download</a> ·
  <a href="README.tr.md">Türkçe</a>
</p>

![Parts nested on a sheet in the CAM workspace](docs/images/nesting.png)

![A pipe connection in 3D with its flat development](docs/images/pipe.png)

## Features

- **CAD:** draw and edit 2D parts, open DXF drawings, and check them for open contours.
- **CAM:** nest parts on sheets automatically or by hand, create toolpaths with leads, microjoints, common cuts and bevels, and export the cutting program.
- **Pipe:** start from a template such as an elbow, Y connection or branch, see it in 3D, and send its flat development to CAD or export it as DXF.
- **Simulation:** play back a cutting program before it reaches the machine.
- **Languages:** English, Turkish, German, Spanish, Portuguese, Polish, Hungarian, Russian and Arabic.

## Download

Get the package for your system from the [latest release](https://github.com/Hakanbaban53/SteelsFab/releases/latest).

| System | Architecture | Package |
| --- | --- | --- |
| Windows | x64, ARM64 | `.exe` setup or `.msi` |
| macOS | Apple Silicon, Intel | `.pkg` |
| Debian, Ubuntu | x64, ARM64 | `.deb` |
| Fedora, openSUSE | x64, ARM64 | `.rpm` |
| Arch Linux | x64, ARM64 | `.pkg.tar.zst` |
| Android | ARM64 | `.apk` |

SteelsFab looks for new versions when it starts. You can change this in the **Updates** window.

## File formats

| Use | Formats |
| --- | --- |
| Drawings and pipe developments | `.dxf` |
| Nesting jobs | `.nest` |
| Cutting programs | `.cam`, `.nc` (AJAN G-code), `.gcode` (XY preview) |
| Simulator | `.mpg`, `.nc`, `.cam`, `.gcode` |

The `.gcode` preview contains XY motion only. It has no machine-specific cutting, ignition or height commands.

## Build

You need the .NET 11 SDK version given in `global.json`.

```sh
dotnet build SteelsFab.sln -c Release -warnaserror
dotnet run --project Desktop/SteelsFab.Desktop.csproj -c Release --no-build
```

Run the tests:

```sh
dotnet test --project Tests/SteelsFab.Tests.csproj -c Release
```

Publish a native build. Replace `linux-x64` with `linux-arm64`, `win-x64`, `win-arm64`, `osx-x64` or `osx-arm64`, and run the command on the same operating system as the target:

```sh
dotnet publish Desktop/SteelsFab.Desktop.csproj -c Release -r linux-x64 --self-contained -p:PublishAot=true
```

The output is in `Desktop/bin/Release/net11.0/<target>/publish/`. Native AOT also needs the [C++ build tools for your system](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites).
