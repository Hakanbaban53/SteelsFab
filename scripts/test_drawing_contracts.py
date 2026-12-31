"""CI checks the explicit AOT-safe schema without running a Native AOT publish."""
import unittest
import json
from pathlib import Path

import generate_drawing_contracts


class DrawingContractTests(unittest.TestCase):
    def test_axis_dimensions_include_their_serialized_grandparent(self):
        document = json.loads(generate_drawing_contracts.SCHEMA.read_text())
        contracts = {item["name"]: item for item in document["contracts"]}
        prefix = "SteelsFab.CadCam.Shared.Core."
        self.assertEqual(
            prefix + "CompositeDimensionParameter",
            document["unserializedBases"][prefix + "AxisDimensionParameter"],
        )
        for kind in ("Align", "Horizontal", "Vertical"):
            self.assertEqual(
                prefix + "AxisDimensionParameter",
                contracts[prefix + kind + "DimensionParameter"]["baseType"],
            )

    def test_compiled_registry_matches_its_schema(self):
        self.assertEqual(
            generate_drawing_contracts.generate(),
            generate_drawing_contracts.OUTPUT.read_text(),
            "Run python scripts/generate_drawing_contracts.py after editing the drawing schema.",
        )

    def test_obsolete_dynamic_serializers_are_not_dependencies(self):
        props = (Path(__file__).resolve().parents[1] / "Directory.Build.props").read_text()
        self.assertNotIn('Include="protobuf-net"', props)
        self.assertNotIn('Include="System.Formats.Nrbf"', props)


if __name__ == "__main__":
    unittest.main()
