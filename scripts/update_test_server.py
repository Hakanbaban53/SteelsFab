#!/usr/bin/env python3
"""Serve the signed update fixture through the same shape as the GitHub API.

Run from the repository root with:
  python3 scripts/update_test_server.py --port 8765

Then launch the desktop app with:
  STEELSFAB_UPDATE_API_URL=http://127.0.0.1:8765/repos/test/steelsfab/releases?per_page=30 \
  STEELSFAB_UPDATE_TARGET=linux-x64 \
  dotnet run --project Desktop/SteelsFab.Desktop.csproj -c Release --no-build

The fixture is signed by the public key embedded in the product, so the normal
catalog and payload verification paths remain active during manual testing.
"""

from __future__ import annotations

import argparse
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import urlparse


ROOT = Path(__file__).resolve().parents[1]
FIXTURE = ROOT / "Tests" / "Fixtures" / "Updates"


class Handler(BaseHTTPRequestHandler):
    server_version = "SteelsFabUpdateTestServer/1.0"

    def do_GET(self) -> None:  # noqa: N802
        path = urlparse(self.path).path
        if path.endswith("/releases"):
            port = self.server.server_address[1]
            body = [{
                "tag_name": "v9.9.9",
                "draft": False,
                "prerelease": False,
                "html_url": f"http://127.0.0.1:{port}/release/9.9.9",
                "assets": [
                    {"name": "updater.json", "browser_download_url": f"http://127.0.0.1:{port}/updater.json"},
                    {"name": "fixture.deb", "browser_download_url": f"http://127.0.0.1:{port}/fixture.deb"},
                ],
            }]
            self._send(json.dumps(body).encode(), "application/json")
            return
        if path == "/updater.json":
            self._send((FIXTURE / "updater.json").read_bytes(), "application/json")
            return
        if path == "/fixture.deb":
            self._send((FIXTURE / "fixture.deb").read_bytes(), "application/octet-stream")
            return
        self.send_error(404)

    def log_message(self, format: str, *args: object) -> None:
        print(format % args)

    def _send(self, body: bytes, content_type: str) -> None:
        self.send_response(200)
        self.send_header("Content-Type", content_type)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--port", type=int, default=8765)
    args = parser.parse_args()
    server = ThreadingHTTPServer(("127.0.0.1", args.port), Handler)
    print(f"Serving signed update fixture at http://127.0.0.1:{args.port}")
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()


if __name__ == "__main__":
    main()
