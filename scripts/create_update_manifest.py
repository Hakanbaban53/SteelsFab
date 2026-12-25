#!/usr/bin/env python3
"""Write the checksum metadata consumed by the desktop update service."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
from pathlib import Path
import re

from release_signing import configured_private_key, sign_bytes


VERSION_RE = re.compile(r"^\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?$")
PLATFORMS = {"windows", "linux", "macos", "android"}
ARCHITECTURES = {"x64", "arm64"}


def target_suffix(target: str) -> str:
    suffixes = {
        "windows-x64": ".exe", "windows-arm64": ".exe",
        "windows-x64-msi": ".msi", "windows-arm64-msi": ".msi",
        "linux-x64": ".deb", "linux-arm64": ".deb",
        "linux-x64-deb": ".deb", "linux-arm64-deb": ".deb",
        "linux-x64-rpm": ".rpm", "linux-arm64-rpm": ".rpm",
        "linux-x64-pacman": ".pkg.tar.zst", "linux-arm64-pacman": ".pkg.tar.zst",
        "macos-x64": ".pkg", "macos-arm64": ".pkg", "android-arm64": ".apk",
    }
    if target not in suffixes:
        raise ValueError(f"unsupported update target: {target}")
    return suffixes[target]


def create_manifest(
    asset: Path,
    version: str,
    platform: str,
    arch: str,
    private_key_base64: str | None = None,
    target: str | None = None,
) -> dict[str, object]:
    if not VERSION_RE.fullmatch(version):
        raise ValueError(f"invalid release version: {version}")
    if platform not in PLATFORMS or arch not in ARCHITECTURES or (platform == "android" and arch != "arm64"):
        raise ValueError(f"unsupported desktop target: {platform}-{arch}")
    if not asset.is_file():
        raise FileNotFoundError(asset)
    target = target or f"{platform}-{arch}"
    if not target.startswith(f"{platform}-{arch}"):
        raise ValueError(f"update target does not match platform and architecture: {target}")
    suffix = target_suffix(target)
    if not asset.name.lower().endswith(suffix):
        raise ValueError(f"asset type does not match target: {target}")
    digest = hashlib.sha256()
    with asset.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    manifest = {
        "schemaVersion": 1,
        "version": version,
        "product": "SteelsFab",
        "target": target,
        "asset": asset.name,
        "size": asset.stat().st_size,
        "sha256": digest.hexdigest(),
    }
    private_key_base64 = configured_private_key(private_key_base64)
    if private_key_base64:
        manifest["signatureAlgorithm"] = "rsa-sha256"
        manifest["signature"] = sign_bytes(asset.read_bytes(), private_key_base64)
    return manifest


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--asset", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--version", required=True)
    parser.add_argument("--platform", required=True)
    parser.add_argument("--arch", required=True)
    parser.add_argument("--target")
    parser.add_argument("--private-key-base64", default=os.environ.get("STEELSFAB_UPDATE_PRIVATE_KEY_BASE64"))
    parser.add_argument("--require-signature", action="store_true")
    args = parser.parse_args()
    try:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        manifest = create_manifest(args.asset, args.version, args.platform, args.arch, args.private_key_base64, args.target)
        if args.require_signature and "signature" not in manifest:
            raise ValueError("release signing key is required")
        args.output.write_text(
            json.dumps(manifest, indent=2) + "\n",
            encoding="utf-8",
        )
    except (OSError, ValueError) as error:
        parser.error(str(error))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
