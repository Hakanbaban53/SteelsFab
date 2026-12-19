#!/usr/bin/env python3
"""Merge one update manifest from each desktop package job."""

from __future__ import annotations

import argparse
import base64
import hashlib
import json
import os
from pathlib import Path
import re

from release_signing import configured_private_key, sign_bytes


def merge(
    manifest_files: list[Path],
    version: str,
    private_key_base64: str | None = None,
    require_signature: bool = False,
    assets_directory: Path | None = None,
) -> dict[str, object]:
    if not manifest_files:
        raise ValueError("no update manifests were supplied")
    entries: dict[str, dict[str, object]] = {}
    for file in manifest_files:
        manifest = json.loads(file.read_text(encoding="utf-8"))
        required = {"schemaVersion", "version", "product", "target", "asset", "size", "sha256"}
        if not required.issubset(manifest) or manifest["schemaVersion"] != 1:
            raise ValueError(f"invalid update manifest: {file}")
        if manifest["version"] != version or manifest["product"] != "SteelsCAM" or not isinstance(manifest["asset"], str):
            raise ValueError(f"manifest version or product mismatch: {file}")
        if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9._-]{0,159}", manifest["asset"]):
            raise ValueError(f"invalid release asset name: {file}")
        target = manifest["target"]
        if not isinstance(target, str) or not re.fullmatch(
            r"(?:windows|macos)-(?:x64|arm64)|windows-(?:x64|arm64)-msi|"
            r"linux-(?:x64|arm64)(?:-(?:deb|rpm|pacman))?|android-arm64", target
        ) or target in entries:
            raise ValueError(f"duplicate update target: {target}")
        target_suffix = {
            "windows-x64": ".exe", "windows-arm64": ".exe",
            "windows-x64-msi": ".msi", "windows-arm64-msi": ".msi",
            "linux-x64": ".deb", "linux-arm64": ".deb",
            "linux-x64-deb": ".deb", "linux-arm64-deb": ".deb",
            "linux-x64-rpm": ".rpm", "linux-arm64-rpm": ".rpm",
            "linux-x64-pacman": ".pkg.tar.zst", "linux-arm64-pacman": ".pkg.tar.zst",
            "macos-x64": ".pkg", "macos-arm64": ".pkg",
            "android-arm64": ".apk",
        }[target]
        if not manifest["asset"].lower().endswith(target_suffix):
            raise ValueError(f"release asset type does not match target: {file}")
        if not isinstance(manifest["size"], int) or manifest["size"] <= 0 or not re.fullmatch(r"[0-9a-f]{64}", manifest["sha256"]):
            raise ValueError(f"invalid release asset metadata: {file}")
        if require_signature and not manifest.get("signature"):
            raise ValueError(f"missing payload signature: {file}")
        if assets_directory is not None:
            asset = assets_directory / str(manifest["asset"])
            if not asset.is_file():
                raise ValueError(f"release asset is missing: {manifest['asset']}")
            digest = hashlib.sha256(asset.read_bytes()).hexdigest()
            if asset.stat().st_size != manifest["size"] or digest != manifest["sha256"]:
                raise ValueError(f"release asset does not match its manifest: {manifest['asset']}")
        signed_manifest = {key: manifest[key] for key in sorted(manifest)}
        manifest_bytes = json.dumps(signed_manifest, separators=(",", ":"), ensure_ascii=False).encode("utf-8")
        private_key_base64 = configured_private_key(private_key_base64)
        if not private_key_base64:
            if require_signature:
                raise ValueError("release signing key is required")
            metadata_signature = ""
        else:
            metadata_signature = sign_bytes(manifest_bytes, private_key_base64)
        entries[target] = {
            "manifest": base64.b64encode(manifest_bytes).decode("ascii"),
            "signature": metadata_signature,
        }
    return {"schemaVersion": 1, "version": version, "entries": entries}


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--version", required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--private-key-base64", default=os.environ.get("STEELSCAM_UPDATE_PRIVATE_KEY_BASE64"))
    parser.add_argument("--require-signature", action="store_true")
    parser.add_argument("--assets-directory", type=Path)
    parser.add_argument("manifests", type=Path, nargs="+")
    args = parser.parse_args()
    try:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(
            json.dumps(
                merge(
                    args.manifests,
                    args.version,
                    args.private_key_base64,
                    args.require_signature,
                    args.assets_directory,
                ),
                indent=2,
            )
            + "\n",
            encoding="utf-8",
        )
    except (OSError, ValueError, json.JSONDecodeError) as error:
        parser.error(str(error))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
