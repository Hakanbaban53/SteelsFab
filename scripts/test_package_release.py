import hashlib
import json
import shutil
import tarfile
import tempfile
import unittest
from unittest.mock import patch
from pathlib import Path

from package_release import make_msi, make_nfpm_package, package, validate_target, validate_version
from create_update_manifest import create_manifest


class PackageReleaseTests(unittest.TestCase):
    def test_desktop_archive_contains_runtime_and_manifest_hash(self):
        with tempfile.TemporaryDirectory() as root:
            publish = Path(root) / "publish"
            output = Path(root) / "output"
            (publish / "Simulator").mkdir(parents=True)
            (publish / "SteelsFab").write_bytes(b"desktop")
            (publish / "Simulator" / "SteelsFabSimulator").write_bytes(b"simulator")
            archive, manifest_file = package(publish, output, "1.2.3", "linux", "x64")

            self.assertTrue(archive.name == "SteelsFab-1.2.3-linux-x64.tar.gz")
            manifest = json.loads(manifest_file.read_text(encoding="utf-8"))
            self.assertEqual(manifest["target"], "linux-x64")
            self.assertEqual(manifest["size"], archive.stat().st_size)
            self.assertEqual(
                manifest["sha256"], hashlib.sha256(archive.read_bytes()).hexdigest()
            )

    def test_debug_symbols_are_not_packaged(self):
        with tempfile.TemporaryDirectory() as root:
            publish = Path(root) / "publish"
            output = Path(root) / "output"
            (publish / "Simulator").mkdir(parents=True)
            (publish / "SteelsFab").write_bytes(b"desktop")
            (publish / "SteelsFab.pdb").write_bytes(b"debug")
            (publish / "Simulator" / "SteelsFabSimulator").write_bytes(b"simulator")
            archive, _ = package(publish, output, "1.2.3", "macos", "arm64")
            with tarfile.open(archive, "r:gz") as stream:
                self.assertNotIn("SteelsFab/SteelsFab.pdb", stream.getnames())

    def test_android_and_portable_targets_are_rejected(self):
        with self.assertRaises(ValueError):
            validate_target("android", "arm64")
        with self.assertRaises(ValueError):
            validate_target("portable", "x64")

    def test_invalid_version_is_rejected(self):
        with self.assertRaises(ValueError):
            validate_version("release/latest")

    def test_unknown_update_target_is_rejected(self):
        with tempfile.TemporaryDirectory() as root:
            asset = Path(root) / "SteelsFab.deb"
            asset.write_bytes(b"deb")
            with self.assertRaises(ValueError):
                package(Path(root), Path(root) / "output", "1.2.3", "linux", "x64", target="linux-x64-portable")

    def test_android_manifest_accepts_only_arm64(self):
        with tempfile.TemporaryDirectory() as root:
            asset = Path(root) / "SteelsFab.apk"
            asset.write_bytes(b"apk")
            self.assertEqual(
                create_manifest(asset, "1.2.3", "android", "arm64")["target"],
                "android-arm64",
            )
            with self.assertRaises(ValueError):
                create_manifest(asset, "1.2.3", "android", "x64")

    def test_linux_package_targets_match_their_asset_suffixes(self):
        with tempfile.TemporaryDirectory() as root:
            directory = Path(root)
            for target, suffix in (("linux-x64-rpm", ".rpm"), ("linux-arm64-pacman", ".pkg.tar.zst")):
                asset = directory / f"SteelsFab-1.2.3{suffix}"
                asset.write_bytes(b"package")
                manifest = create_manifest(asset, "1.2.3", "linux", target.split("-")[1], target=target)
                self.assertEqual(manifest["target"], target)

    def test_windows_msi_manifest_target(self):
        with tempfile.TemporaryDirectory() as root:
            asset = Path(root) / "SteelsFab.msi"
            asset.write_bytes(b"msi")
            manifest = create_manifest(asset, "1.2.3", "windows", "x64", target="windows-x64-msi")
            self.assertEqual(manifest["target"], "windows-x64-msi")

    def test_rpm_and_arch_builders_select_nfpm_packagers(self):
        with tempfile.TemporaryDirectory() as root:
            publish = Path(root) / "publish"
            output = Path(root) / "output"
            (publish / "Simulator").mkdir(parents=True)
            (publish / "SteelsFab").write_bytes(b"desktop")
            (publish / "Simulator" / "SteelsFabSimulator").write_bytes(b"simulator")
            with patch("package_release.subprocess.run") as run:
                rpm = make_nfpm_package(publish, output, "1.2.3", "x64", "rpm")
                pacman = make_nfpm_package(publish, output, "1.2.3", "x64", "pacman")
            self.assertTrue(rpm.name.endswith(".rpm"))
            self.assertTrue(pacman.name.endswith(".pkg.tar.zst"))
            packagers = [call.args[0][3] for call in run.call_args_list]
            self.assertEqual(packagers, ["rpm", "archlinux"])

    def test_msi_builder_invokes_wix_with_payload_directory(self):
        with tempfile.TemporaryDirectory() as root:
            publish = Path(root) / "publish"
            output = Path(root) / "output"
            (publish / "Simulator").mkdir(parents=True)
            (publish / "SteelsFab.exe").write_bytes(b"desktop")
            (publish / "Simulator" / "SteelsFabSimulator.exe").write_bytes(b"simulator")
            with patch("package_release.subprocess.run") as run:
                package_file = make_msi(publish, output, "1.2.3", "arm64")
            self.assertTrue(package_file.name.endswith("windows-arm64.msi"))
            command = run.call_args.args[0]
            self.assertEqual(command[0:2], ["wix", "build"])
            self.assertIn("-arch", command)
            self.assertIn("arm64", command)

    def test_default_packages_need_no_target(self):
        for platform, package_format, builder in (("linux", "deb", "make_deb"), ("macos", "pkg", "make_macos_pkg")):
            with self.subTest(package_format), tempfile.TemporaryDirectory() as root:
                publish = Path(root) / "publish"
                output = Path(root) / "output"
                (publish / "Simulator").mkdir(parents=True)
                (publish / "SteelsFab").write_bytes(b"desktop")
                (publish / "Simulator" / "SteelsFabSimulator").write_bytes(b"simulator")
                artifact = output / f"SteelsFab-1.2.3-{platform}-x64.{package_format}"

                def build(*_):
                    artifact.write_bytes(b"package")
                    return artifact

                with patch(f"package_release.{builder}", side_effect=build):
                    _, manifest = package(publish, output, "1.2.3", platform, "x64", package_format=package_format)
                self.assertEqual(json.loads(manifest.read_text(encoding="utf-8"))["target"], f"{platform}-x64")

    @unittest.skipUnless(shutil.which("dpkg-deb"), "dpkg-deb is available on the Linux release runner")
    def test_linux_release_is_a_deb_package(self):
        with tempfile.TemporaryDirectory() as root:
            publish = Path(root) / "publish"
            output = Path(root) / "output"
            (publish / "Simulator").mkdir(parents=True)
            (publish / "SteelsFab").write_bytes(b"desktop")
            (publish / "Simulator" / "SteelsFabSimulator").write_bytes(b"simulator")
            package_file, manifest = package(publish, output, "1.2.3", "linux", "x64", package_format="deb")
            self.assertTrue(package_file.name.endswith("-linux-x64.deb"))
            self.assertEqual(json.loads(manifest.read_text(encoding="utf-8"))["asset"], package_file.name)


if __name__ == "__main__":
    unittest.main()
