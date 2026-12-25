import base64
import os
import subprocess
import tempfile
import unittest
from pathlib import Path
from unittest import mock

from release_signing import sign_bytes


class ReleaseSigningTests(unittest.TestCase):
    def test_signs_with_password_protected_key(self):
        with tempfile.TemporaryDirectory() as root:
            key = Path(root) / "key.pem"
            subprocess.run(
                ["openssl", "genpkey", "-algorithm", "RSA", "-pkeyopt", "rsa_keygen_bits:2048",
                 "-aes-256-cbc", "-pass", "pass:test-password", "-out", str(key)],
                check=True,
                capture_output=True,
            )
            encoded = base64.b64encode(key.read_bytes()).decode("ascii")
            with mock.patch.dict(os.environ, {"STEELSFAB_SIGNING_PASSWORD": "test-password"}):
                self.assertTrue(sign_bytes(b"data", encoded))
            with mock.patch.dict(os.environ, {"STEELSFAB_SIGNING_PASSWORD": "wrong-password"}):
                with self.assertRaises(ValueError):
                    sign_bytes(b"data", encoded)


if __name__ == "__main__":
    unittest.main()
