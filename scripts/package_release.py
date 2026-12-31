#!/usr/bin/env python3
"""Create an installable release package and its update metadata.

The release workflow calls this script after ``dotnet publish``.  It deliberately
knows only the supported desktop targets.  Android and portable targets are not
valid desktop package targets for SteelsFab.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tarfile
import tempfile

from release_signing import configured_private_key, sign_bytes


VERSION_RE = re.compile(r"^\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?$")
TARGETS = {
    "windows": {"x64": ".exe", "arm64": ".exe"},
    "linux": {"x64": "", "arm64": ""},
    "macos": {"x64": "", "arm64": ""},
}

PACKAGE_FORMATS = {"archive", "deb", "rpm", "pacman", "pkg", "msi"}
UPDATE_TARGETS = {
    "windows-x64", "windows-arm64", "windows-x64-msi", "windows-arm64-msi",
    "linux-x64", "linux-arm64", "linux-x64-deb", "linux-arm64-deb",
    "linux-x64-rpm", "linux-arm64-rpm", "linux-x64-pacman", "linux-arm64-pacman",
    "macos-x64", "macos-arm64",
}
UPDATE_SUFFIXES = {
    "windows-x64": ".exe", "windows-arm64": ".exe",
    "windows-x64-msi": ".msi", "windows-arm64-msi": ".msi",
    "linux-x64": ".deb", "linux-arm64": ".deb",
    "linux-x64-deb": ".deb", "linux-arm64-deb": ".deb",
    "linux-x64-rpm": ".rpm", "linux-arm64-rpm": ".rpm",
    "linux-x64-pacman": ".pkg.tar.zst", "linux-arm64-pacman": ".pkg.tar.zst",
    "macos-x64": ".pkg", "macos-arm64": ".pkg",
}


def validate_target(platform: str, arch: str) -> None:
    if platform not in TARGETS or arch not in TARGETS[platform]:
        raise ValueError(f"unsupported desktop target: {platform}-{arch}")


def validate_version(version: str) -> None:
    if not VERSION_RE.fullmatch(version):
        raise ValueError(f"invalid release version: {version}")


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def find_executable(publish_dir: Path, platform: str) -> Path:
    executable = publish_dir / ("SteelsFab.exe" if platform == "windows" else "SteelsFab")
    if not executable.is_file():
        raise FileNotFoundError(f"published desktop executable is missing: {executable}")
    simulator = publish_dir / ("Simulator/SteelsFabSimulator.exe" if platform == "windows" else "Simulator/SteelsFabSimulator")
    if not simulator.is_file():
        raise FileNotFoundError(f"published simulator is missing: {simulator}")
    return executable


def copy_publish_tree(publish_dir: Path, destination: Path) -> None:
    for source in sorted(publish_dir.rglob("*")):
        if source.is_dir() or source.suffix.lower() == ".pdb":
            continue
        relative = destination / source.relative_to(publish_dir)
        relative.parent.mkdir(parents=True, exist_ok=True)
        if source.is_symlink():
            relative.symlink_to(source.readlink())
        else:
            shutil.copy2(source, relative)


def make_archive(publish_dir: Path, output_dir: Path, version: str, platform: str, arch: str) -> Path:
    """Build a reproducible archive used by Linux and macOS installers."""
    archive = output_dir / f"SteelsFab-{version}-{platform}-{arch}.tar.gz"
    with tarfile.open(archive, "w:gz", format=tarfile.PAX_FORMAT) as stream:
        for source in sorted(publish_dir.rglob("*")):
            if source.is_dir() or source.suffix.lower() == ".pdb":
                continue
            relative = Path("SteelsFab") / source.relative_to(publish_dir)
            info = stream.gettarinfo(str(source), arcname=str(relative))
            info.mtime = 0
            if source.is_file():
                with source.open("rb") as payload:
                    stream.addfile(info, payload)
            else:
                stream.addfile(info)
    return archive


def write_linux_integration(root: Path) -> None:
    """Shared XDG registration for deb, rpm and pacman; never change user defaults."""
    assets = Path(__file__).resolve().parents[1] / "Assets" / "Icons" / "Product"
    files = {
        "applications/steelsfab.desktop":
            "[Desktop Entry]\nType=Application\nName=SteelsFab\n"
            "Exec=/opt/steelsfab/SteelsFab %f\nTerminal=false\n"
            "Icon=steelsfab\nMimeType=application/x-steelsfab-nest;\n"
            "Categories=Graphics;Engineering;\n",
        "mime/packages/steelsfab-nest.xml":
            '<?xml version="1.0" encoding="UTF-8"?>\n'
            '<mime-info xmlns="http://www.freedesktop.org/standards/shared-mime-info">'
            '<mime-type type="application/x-steelsfab-nest">'
            '<comment>SteelsFab NEST</comment><glob pattern="*.nest" case-sensitive="false"/>'
            '<icon name="application-x-steelsfab-nest"/></mime-type></mime-info>\n',
    }
    for relative, content in files.items():
        path = root / "usr/share" / relative
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(content, encoding="utf-8")
    for source, relative in (
        ("logo-128.png", "128x128/apps/steelsfab.png"),
        ("nest-document.png", "512x512/mimetypes/application-x-steelsfab-nest.png"),
        ("nest-document.svg", "scalable/mimetypes/application-x-steelsfab-nest.svg"),
    ):
        path = root / "usr/share/icons/hicolor" / relative
        path.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(assets / source, path)


def write_xdg_hook(path: Path) -> None:
    path.write_text(
        "#!/bin/sh\n"
        "if command -v update-mime-database >/dev/null 2>&1; then\n"
        "  update-mime-database /usr/share/mime || true\nfi\n"
        "if command -v update-desktop-database >/dev/null 2>&1; then\n"
        "  update-desktop-database /usr/share/applications || true\nfi\n"
        "if command -v gtk-update-icon-cache >/dev/null 2>&1; then\n"
        "  gtk-update-icon-cache -f -t /usr/share/icons/hicolor || true\nfi\n",
        encoding="utf-8",
    )
    path.chmod(0o755)


def make_deb(publish_dir: Path, output_dir: Path, version: str, arch: str) -> Path:
    architecture = {"x64": "amd64", "arm64": "arm64"}[arch]
    package = output_dir / f"SteelsFab-{version}-linux-{arch}.deb"
    with tempfile.TemporaryDirectory(prefix="steelsfab-deb-") as directory:
        root = Path(directory)
        (root / "DEBIAN").mkdir()
        (root / "opt" / "steelsfab").mkdir(parents=True)
        copy_publish_tree(publish_dir, root / "opt" / "steelsfab")
        write_linux_integration(root)
        write_xdg_hook(root / "DEBIAN/postinst")
        write_xdg_hook(root / "DEBIAN/postrm")
        (root / "DEBIAN" / "control").write_text(
            f"Package: steelsfab\nVersion: {version.replace('-', '~')}\nArchitecture: {architecture}\n"
            "Maintainer: Zarestia-Dev\nSection: graphics\nPriority: optional\n"
            "Description: SteelsFab CAD and CAM application\n",
            encoding="utf-8",
        )
        subprocess.run(
            ["dpkg-deb", "--build", "--root-owner-group", str(root), str(package)],
            check=True,
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
            text=True,
        )
    return package


def make_macos_pkg(publish_dir: Path, output_dir: Path, version: str, arch: str) -> Path:
    package = output_dir / f"SteelsFab-{version}-macos-{arch}.pkg"
    package_version = version.replace("-", ".")
    with tempfile.TemporaryDirectory(prefix="steelsfab-pkg-") as directory:
        root = Path(directory) / "Applications" / "SteelsFab.app" / "Contents" / "MacOS"
        root.mkdir(parents=True)
        copy_publish_tree(publish_dir, root)
        resources = root.parent / "Resources"
        resources.mkdir()
        shutil.copy2(Path(__file__).resolve().parents[1] / "Assets/Icons/Product/nest-document.icns",
                     resources / "nest-document.icns")
        (root.parent / "Info.plist").write_text(
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n"
            "<!DOCTYPE plist PUBLIC \"-//Apple//DTD PLIST 1.0//EN\" \"http://www.apple.com/DTDs/PropertyList-1.0.dtd\">\n"
            "<plist version=\"1.0\"><dict>"
            "<key>CFBundleIdentifier</key><string>com.zarestia.steelsfab</string>"
            "<key>CFBundleName</key><string>SteelsFab</string>"
            "<key>CFBundleDisplayName</key><string>SteelsFab</string>"
            f"<key>CFBundleShortVersionString</key><string>{version}</string>"
            f"<key>CFBundleVersion</key><string>{package_version}</string>"
            "<key>CFBundleExecutable</key><string>SteelsFab</string>"
            "<key>CFBundlePackageType</key><string>APPL</string>"
            "<key>CFBundleDocumentTypes</key><array><dict>"
            "<key>CFBundleTypeName</key><string>SteelsFab NEST</string>"
            "<key>CFBundleTypeRole</key><string>Editor</string>"
            "<key>LSHandlerRank</key><string>Owner</string>"
            "<key>CFBundleTypeIconFile</key><string>nest-document.icns</string>"
            "<key>LSItemContentTypes</key><array><string>com.steelsfab.nest</string></array>"
            "</dict></array>"
            "<key>UTExportedTypeDeclarations</key><array><dict>"
            "<key>UTTypeIdentifier</key><string>com.steelsfab.nest</string>"
            "<key>UTTypeDescription</key><string>SteelsFab NEST</string>"
            "<key>UTTypeConformsTo</key><array><string>public.data</string></array>"
            "<key>UTTypeIconFile</key><string>nest-document.icns</string>"
            "<key>UTTypeTagSpecification</key><dict>"
            "<key>public.filename-extension</key><array><string>nest</string></array>"
            "<key>public.mime-type</key><string>application/x-steelsfab-nest</string>"
            "</dict></dict></array>"
            "</dict></plist>\n",
            encoding="utf-8",
        )
        subprocess.run(
            ["pkgbuild", "--root", str(Path(directory)), "--identifier", "com.zarestia.steelsfab",
             "--version", package_version, "--install-location", "/", str(package)],
            check=True,
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
            text=True,
        )
    return package


def make_nfpm_package(
    publish_dir: Path, output_dir: Path, version: str, arch: str, package_format: str
) -> Path:
    if package_format not in {"rpm", "pacman"}:
        raise ValueError(f"unsupported nfpm package format: {package_format}")
    architecture = {"x64": "amd64", "arm64": "arm64"}[arch]
    nfpm_format = "archlinux" if package_format == "pacman" else "rpm"
    suffix = ".pkg.tar.zst" if package_format == "pacman" else ".rpm"
    package = output_dir / f"SteelsFab-{version}-linux-{arch}{suffix}"
    package_version = version.replace("-", ".") if package_format == "rpm" else version.replace("-", "")
    with tempfile.TemporaryDirectory(prefix="steelsfab-nfpm-") as directory:
        root = Path(directory)
        payload = root / "opt" / "steelsfab"
        payload.mkdir(parents=True)
        copy_publish_tree(publish_dir, payload)
        write_linux_integration(root)
        hook = root / "update-xdg"
        write_xdg_hook(hook)
        config = root / "nfpm.yaml"
        config.write_text(
            "name: steelsfab\n"
            f"arch: {architecture}\n"
            "platform: linux\n"
            f"version: {package_version}\n"
            "maintainer: Zarestia-Dev\n"
            "description: SteelsFab CAD and CAM application\n"
            "section: graphics\n"
            "priority: optional\n"
            "scripts:\n"
            f"  postinstall: {hook}\n"
            f"  postremove: {hook}\n"
            "contents:\n"
            f"  - src: {payload}\n"
            "    dst: /opt/steelsfab\n"
            "    type: tree\n"
            f"  - src: {root / 'usr/share'}\n"
            "    dst: /usr/share\n"
            "    type: tree\n",
            encoding="utf-8",
        )
        subprocess.run(
            ["nfpm", "package", "--packager", nfpm_format, "--config", str(config), "--target", str(package)],
            check=True,
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
            text=True,
        )
    return package


def make_msi(publish_dir: Path, output_dir: Path, version: str, arch: str) -> Path:
    package = output_dir / f"SteelsFab-{version}-windows-{arch}.msi"
    package_version = version.split("-", 1)[0]
    wix_arch = {"x64": "x64", "arm64": "arm64"}[arch]
    with tempfile.TemporaryDirectory(prefix="steelsfab-msi-") as directory:
        source = Path(directory) / "SteelsFab.wxs"
        source.write_text(
            '<Wix xmlns="http://wixtoolset.org/schemas/v4/wxs">\n'
            f'  <Package Name="SteelsFab" Manufacturer="Zarestia-Dev" Version="{package_version}" '
            'UpgradeCode="F08E0EBD-E476-41F6-83A8-4C4D0E6134FE" Scope="perUser">\n'
            '    <MajorUpgrade DowngradeErrorMessage="A newer version of SteelsFab is already installed." />\n'
            '    <MediaTemplate EmbedCab="yes" />\n'
            '    <Feature Id="Main" Title="SteelsFab" Level="1">\n'
            '      <ComponentGroupRef Id="ApplicationFiles" />\n'
            '    </Feature>\n'
            '  </Package>\n'
            '  <Fragment>\n'
            '    <StandardDirectory Id="LocalAppDataFolder">\n'
            '      <Directory Id="INSTALLFOLDER" Name="SteelsFab" />\n'
            '    </StandardDirectory>\n'
            '    <ComponentGroup Id="ApplicationFiles" Directory="INSTALLFOLDER">\n'
            '      <Component Id="NestAssociation" Guid="BFE990AB-61B7-4A93-84C5-339D41F025B6">\n'
            '        <RegistryValue Root="HKCU" Key="Software\\RegisteredApplications" Name="SteelsFab.Desktop" '
            'Type="string" Value="Software\\SteelsFab\\Desktop\\Capabilities" KeyPath="yes" />\n'
            '        <RegistryKey Root="HKCU" Key="Software\\SteelsFab\\Desktop\\Capabilities">\n'
            '          <RegistryValue Name="ApplicationName" Type="string" Value="SteelsFab" />\n'
            '          <RegistryKey Key="FileAssociations"><RegistryValue Name=".nest" Type="string" Value="SteelsFab.Desktop.NEST" /></RegistryKey>\n'
            '        </RegistryKey>\n'
            '        <RegistryKey Root="HKCU" Key="Software\\Classes\\.nest\\OpenWithProgids">\n'
            '          <RegistryValue Name="SteelsFab.Desktop.NEST" Type="string" Value="" />\n'
            '        </RegistryKey>\n'
            '        <RegistryKey Root="HKCU" Key="Software\\Classes\\SteelsFab.Desktop.NEST">\n'
            '          <RegistryValue Type="string" Value="SteelsFab NEST" />\n'
            '          <RegistryKey Key="DefaultIcon"><RegistryValue Type="string" Value="&quot;[INSTALLFOLDER]Images\\nest-document.ico&quot;,0" /></RegistryKey>\n'
            '          <RegistryKey Key="shell\\open\\command"><RegistryValue Type="string" Value="&quot;[INSTALLFOLDER]SteelsFab.exe&quot; &quot;%1&quot;" /></RegistryKey>\n'
            '        </RegistryKey>\n'
            '      </Component>\n'
            '      <Files Include="$(var.PayloadDir)\\**">\n'
            '        <Exclude Files="$(var.PayloadDir)\\**\\*.pdb" />\n'
            '      </Files>\n'
            '    </ComponentGroup>\n'
            '  </Fragment>\n'
            '</Wix>\n',
            encoding="utf-8",
        )
        subprocess.run(
            ["wix", "build", "-d", f"PayloadDir={publish_dir}", str(source), "-arch", wix_arch, "-pdbtype", "none", "-o", str(package)],
            check=True,
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
            text=True,
        )
    return package


def write_manifest(
    output_dir: Path,
    version: str,
    platform: str,
    arch: str,
    asset: Path,
    private_key_base64: str | None = None,
    target: str | None = None,
) -> Path:
    target = target or f"{platform}-{arch}"
    if target not in UPDATE_TARGETS:
        raise ValueError(f"unsupported update target: {target}")
    manifest = {
        "schemaVersion": 1,
        "version": version,
        "product": "SteelsFab",
        "target": target,
        "asset": asset.name,
        "size": asset.stat().st_size,
        "sha256": sha256(asset),
    }
    private_key_base64 = configured_private_key(private_key_base64)
    if private_key_base64:
        manifest["signatureAlgorithm"] = "rsa-sha256"
        manifest["signature"] = sign_bytes(asset.read_bytes(), private_key_base64)
    destination = output_dir / f"update-{target}.json"
    destination.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    return destination


def package(
    publish_dir: Path,
    output_dir: Path,
    version: str,
    platform: str,
    arch: str,
    private_key_base64: str | None = None,
    package_format: str = "archive",
    target: str | None = None,
) -> tuple[Path, Path]:
    validate_version(version)
    validate_target(platform, arch)
    if target is None:
        # rpm, pacman and MSI are a second kind of package on their system; the others are its default.
        suffix = f"-{package_format}" if package_format in {"rpm", "pacman", "msi"} else ""
        target = f"{platform}-{arch}{suffix}"
    if target not in UPDATE_TARGETS:
        raise ValueError(f"unsupported update target: {target}")
    publish_dir = publish_dir.resolve()
    output_dir.mkdir(parents=True, exist_ok=True)
    find_executable(publish_dir, platform)
    if package_format == "archive":
        artifact = make_archive(publish_dir, output_dir, version, platform, arch)
    elif package_format == "deb" and platform == "linux":
        artifact = make_deb(publish_dir, output_dir, version, arch)
    elif package_format == "pkg" and platform == "macos":
        artifact = make_macos_pkg(publish_dir, output_dir, version, arch)
    elif package_format in {"rpm", "pacman"} and platform == "linux":
        artifact = make_nfpm_package(publish_dir, output_dir, version, arch, package_format)
    elif package_format == "msi" and platform == "windows":
        artifact = make_msi(publish_dir, output_dir, version, arch)
    else:
        raise ValueError(f"unsupported package format {package_format} for {platform}")
    if package_format != "archive" and (
        not target.startswith(f"{platform}-{arch}")
        or not artifact.name.lower().endswith(UPDATE_SUFFIXES[target])
    ):
        raise ValueError(f"asset type does not match target: {target}")
    return artifact, write_manifest(output_dir, version, platform, arch, artifact, private_key_base64, target)


def parse_args(argv: list[str]) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--publish-dir", type=Path, required=True)
    parser.add_argument("--output-dir", type=Path, required=True)
    parser.add_argument("--version", required=True)
    parser.add_argument("--platform", choices=sorted(TARGETS), required=True)
    parser.add_argument("--arch", choices=("x64", "arm64"), required=True)
    parser.add_argument("--format", choices=sorted(PACKAGE_FORMATS), default="archive")
    parser.add_argument("--target")
    parser.add_argument("--private-key-base64", default=os.environ.get("STEELSFAB_UPDATE_PRIVATE_KEY_BASE64"))
    parser.add_argument("--require-signature", action="store_true")
    return parser.parse_args(argv)


def main(argv: list[str] | None = None) -> int:
    try:
        args = parse_args(argv or sys.argv[1:])
        archive, manifest = package(
            args.publish_dir,
            args.output_dir,
            args.version,
            args.platform,
            args.arch,
            args.private_key_base64,
            args.format,
            args.target,
        )
        if args.require_signature:
            metadata = json.loads(manifest.read_text(encoding="utf-8"))
            if "signature" not in metadata:
                raise ValueError("release signing key is required")
        print(f"created {archive}")
        print(f"created {manifest}")
        return 0
    except subprocess.CalledProcessError as error:
        print(f"package-release: command failed with exit code {error.returncode}: {error.cmd}", file=sys.stderr)
        if error.stdout:
            print(error.stdout.rstrip(), file=sys.stderr)
        if error.stderr:
            print(error.stderr.rstrip(), file=sys.stderr)
        return error.returncode or 1
    except (OSError, ValueError) as error:
        print(f"package-release: {error}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
