"""Small OpenSSL-backed signing helper shared by release scripts."""

from __future__ import annotations

import base64
import os
from pathlib import Path
import subprocess
import tempfile


def configured_private_key(value: str | None = None) -> str | None:
    return value or os.environ.get("STEELSFAB_UPDATE_PRIVATE_KEY_BASE64")


def sign_bytes(data: bytes, private_key_base64: str) -> str:
    """Return an RSA-SHA256 signature encoded as base64."""
    try:
        key = base64.b64decode(private_key_base64, validate=True)
    except (ValueError, UnicodeEncodeError) as error:
        raise ValueError("STEELSFAB_UPDATE_PRIVATE_KEY_BASE64 is not valid base64") from error
    with tempfile.TemporaryDirectory(prefix="steelsfab-sign-") as directory:
        directory_path = Path(directory)
        input_path = directory_path / "input"
        key_path = directory_path / "private.pem"
        output_path = directory_path / "signature"
        input_path.write_bytes(data)
        key_path.write_bytes(key)
        # The key is encrypted with the release password; openssl reads it from the environment.
        password = ["-passin", "env:STEELSFAB_SIGNING_PASSWORD"] if os.environ.get("STEELSFAB_SIGNING_PASSWORD") else []
        result = subprocess.run(
            [
                "openssl",
                "dgst",
                "-sha256",
                "-sign",
                str(key_path),
                *password,
                "-out",
                str(output_path),
                str(input_path),
            ],
            capture_output=True,
            text=True,
        )
        if result.returncode != 0:
            raise ValueError(f"OpenSSL could not sign release metadata: {result.stderr.strip()}")
        return base64.b64encode(output_path.read_bytes()).decode("ascii")
