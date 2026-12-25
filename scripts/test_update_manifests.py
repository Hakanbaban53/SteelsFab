import json
import base64
import tempfile
import unittest
from pathlib import Path

from merge_update_manifests import merge


class UpdateManifestTests(unittest.TestCase):
    def test_merge_preserves_all_desktop_targets(self):
        with tempfile.TemporaryDirectory() as root:
            directory = Path(root)
            files = []
            for target in ("windows-x64", "linux-arm64-rpm", "linux-x64-pacman", "windows-arm64-msi"):
                file = directory / f"{target}.json"
                suffix = (
                    "exe" if target == "windows-x64" else
                    "msi" if target.endswith("-msi") else
                    "rpm" if target.endswith("-rpm") else
                    "pkg.tar.zst"
                )
                file.write_text(
                    json.dumps(
                        {
                            "schemaVersion": 1,
                            "version": "1.2.3",
                            "product": "SteelsFab",
                            "target": target,
                            "asset": f"{target}.{suffix}",
                            "size": 12,
                            "sha256": "a" * 64,
                        }
                    ),
                    encoding="utf-8",
                )
                files.append(file)
            catalog = merge(files, "1.2.3")
            self.assertEqual(
                set(catalog["entries"]),
                {"windows-x64", "linux-arm64-rpm", "linux-x64-pacman", "windows-arm64-msi"},
            )
            decoded = json.loads(
                base64.b64decode(catalog["entries"]["windows-x64"]["manifest"])
            )
            self.assertEqual(decoded["target"], "windows-x64")

    def test_duplicate_target_is_rejected(self):
        with tempfile.TemporaryDirectory() as root:
            file = Path(root) / "manifest.json"
            content = {
                "schemaVersion": 1,
                "version": "1.2.3",
                "product": "SteelsFab",
                "target": "linux-x64",
                "asset": "a.tar.gz",
                "size": 1,
                "sha256": "a" * 64,
            }
            file.write_text(json.dumps(content), encoding="utf-8")
            with self.assertRaises(ValueError):
                merge([file, file], "1.2.3")

    def test_missing_release_asset_is_rejected(self):
        with tempfile.TemporaryDirectory() as root:
            directory = Path(root)
            manifest_file = directory / "manifest.json"
            manifest_file.write_text(
                json.dumps(
                    {
                        "schemaVersion": 1,
                        "version": "1.2.3",
                        "product": "SteelsFab",
                        "target": "linux-x64",
                        "asset": "missing.deb",
                        "size": 1,
                        "sha256": "a" * 64,
                    }
                ),
                encoding="utf-8",
            )
            with self.assertRaises(ValueError):
                merge([manifest_file], "1.2.3", assets_directory=directory)

    def test_only_arm64_android_manifest_is_allowed(self):
        with tempfile.TemporaryDirectory() as root:
            directory = Path(root)
            manifest_file = directory / "manifest.json"
            base = {
                "schemaVersion": 1,
                "version": "1.2.3",
                "product": "SteelsFab",
                "target": "android-arm64",
                "asset": "SteelsFab-1.2.3-android-arm64.apk",
                "size": 1,
                "sha256": "a" * 64,
            }
            manifest_file.write_text(json.dumps(base), encoding="utf-8")
            catalog = merge([manifest_file], "1.2.3")
            self.assertIn("android-arm64", catalog["entries"])


if __name__ == "__main__":
    unittest.main()
