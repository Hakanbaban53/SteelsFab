"""Fast checks for the ordinary-build XAML binding guard (no AOT publish)."""

from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest
from xml.sax.saxutils import escape


ROOT = Path(__file__).resolve().parents[1]


@unittest.skipUnless(shutil.which("dotnet"), "The SDK from global.json is required.")
class CompiledBindingBuildTests(unittest.TestCase):
    def run_guard(self, content, compiled_by_default=True, resource="screen.axaml"):
        with tempfile.TemporaryDirectory() as directory:
            folder = Path(directory)
            (folder / resource).write_text(content, encoding="utf-8")
            (folder / "binding-check.proj").write_text(
                '<Project>'
                '<PropertyGroup><AvaloniaUseCompiledBindingsByDefault>'
                f'{str(compiled_by_default).lower()}'
                '</AvaloniaUseCompiledBindingsByDefault></PropertyGroup>'
                '<ItemGroup>'
                f'<AvaloniaResource Include="{resource}" />'
                '</ItemGroup>'
                f'<Import Project="{escape(str(ROOT / "Directory.Build.targets"))}" />'
                '</Project>',
                encoding="utf-8",
            )
            return subprocess.run(
                ["dotnet", "msbuild", str(folder / "binding-check.proj"),
                 "-target:ValidateCompiledBindings", "-nologo"],
                cwd=ROOT,
                capture_output=True,
                text=True,
                check=False,
                timeout=60,
            )

    def test_compiled_binding_is_accepted(self):
        result = self.run_guard(
            '<TextBlock xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" '
            'x:DataType="local:ActualViewModel" Text="{Binding Title}" />'
        )
        self.assertEqual(0, result.returncode, result.stdout + result.stderr)

    def test_reflection_markup_is_rejected(self):
        for markup in ("{ReflectionBinding Title}", "{data:ReflectionBinding Title}",
                       "{ReflectionBindingExtension Title}"):
            with self.subTest(markup=markup):
                result = self.run_guard(f'<TextBlock Text="{markup}" />')
                self.assertNotEqual(0, result.returncode, result.stdout)
                self.assertIn("SFABXAML001", result.stdout)
                self.assertIn("screen.axaml(1,", result.stdout)

    def test_reflection_object_is_rejected(self):
        for binding_type in ("Binding", "BindingExtension", "ReflectionBinding",
                             "ReflectionBindingExtension"):
            with self.subTest(binding_type=binding_type):
                result = self.run_guard('<TextBlock><TextBlock.Text>'
                                        f'<{binding_type} Path="Title" />'
                                        '</TextBlock.Text></TextBlock>')
                self.assertNotEqual(0, result.returncode, result.stdout)
                self.assertIn("SFABXAML001", result.stdout)

    def test_local_compilation_opt_out_is_rejected(self):
        for value in ("False", "false", "0"):
            with self.subTest(value=value):
                result = self.run_guard(
                    '<UserControl xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" '
                    f'x:CompileBindings="{value}" />'
                )
                self.assertNotEqual(0, result.returncode, result.stdout)
                self.assertIn("SFABXAML001", result.stdout)

    def test_project_compilation_opt_out_is_rejected(self):
        result = self.run_guard('<UserControl />', compiled_by_default=False)
        self.assertNotEqual(0, result.returncode, result.stdout)
        self.assertIn("SFABXAML002", result.stdout)

    def test_comments_do_not_trigger_the_guard(self):
        result = self.run_guard(
            '<UserControl><!-- Use x:DataType, never {ReflectionBinding Title}. -->'
            '</UserControl>'
        )
        self.assertEqual(0, result.returncode, result.stdout + result.stderr)

    def test_binary_resources_are_not_parsed_as_xaml(self):
        result = self.run_guard("not XML", resource="image.png")
        self.assertEqual(0, result.returncode, result.stdout + result.stderr)


if __name__ == "__main__":
    unittest.main()
