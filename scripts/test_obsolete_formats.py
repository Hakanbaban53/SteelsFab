from pathlib import Path
import re
import unittest
import xml.etree.ElementTree as ET


ROOT = Path(__file__).resolve().parents[1]


class ObsoleteDrawingFormatsTests(unittest.TestCase):
    def test_windows_installation_advertises_dxf_nest_and_machine_programs_only(self):
        installer = (ROOT / "Installer" / "SteelsFab.iss").read_text(encoding="utf-8")
        registrations = [
            line for line in installer.splitlines()
            if "ValueData:" in line and "FileAssociations" in line
        ]
        self.assertEqual(
            {re.search(r'ValueName: "([^"]+)"', line).group(1) for line in registrations},
            {".dxf", ".nest", ".mpg", ".essi"},
        )
        self.assertNotIn('#define CcaProgId ', installer)
        self.assertIn('Subkey: "Software\\Classes\\SteelsFab.Desktop.CCA"; Flags: deletekey', installer)
        self.assertIn('ValueName: "SteelsFab.Desktop.CCA"; Flags: deletevalue', installer)
        self.assertNotIn('UserChoice', installer)

    def test_all_nine_locales_explain_unsupported_drawing_formats(self):
        resources = sorted((ROOT / "Localization").glob("Strings*.resx"))
        self.assertEqual(9, len(resources))
        for path in resources:
            with self.subTest(locale=path.name):
                entries = ET.parse(path).getroot().findall("data")
                matches = [entry for entry in entries if entry.attrib["name"] == "Drawing.ObsoleteCadFormat"]
                self.assertEqual(1, len(matches))
                message = matches[0].findtext("value")
                for extension in ("CCA", "PIPE", "DXF", "NEST"):
                    self.assertIn(extension, message)
                for entry in entries:
                    if entry.attrib["name"] in ("Messages.CAD_CAM_FILE_FILTER", "LegacyMessages.CAD_CAM_FILE_FILTER"):
                        self.assertNotIn("*.CCA", entry.findtext("value"))
                        self.assertIn("*.DXF", entry.findtext("value"))


if __name__ == "__main__":
    unittest.main()
