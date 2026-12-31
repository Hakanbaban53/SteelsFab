#!/usr/bin/env bash
# Run from a dfefc97c worktree with only the new test and this fixture directory copied in.
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"
original=dfefc97cb75e3e534d0c1db3fd2d64757cd2456b
if [[ "$(git rev-parse HEAD)" != "$original" ]]; then
    echo "Refusing to record: check out original $original in a separate worktree." >&2
    exit 1
fi
if ! git diff --quiet "$original" -- . \
    ':!Tests/MachineOutputPreservationTests.cs' ':!Tests/Fixtures/MachineOutput'; then
    echo "Refusing to record: original product sources or existing tests have changed." >&2
    exit 1
fi
if [[ "$(uname -s)" != Linux ]]; then
    echo "These exact raw-byte and floating-point snapshots were captured on Linux x64." >&2
    exit 1
fi
command -v dotnet >/dev/null || {
    echo "Install the SDK specified by global.json and the documented native dependencies." >&2
    exit 1
}
target="$PWD/Tests/Fixtures/MachineOutput"
mkdir -p "$target"
dotnet build Tests/SteelsFab.Tests.csproj -c Release -warnaserror
export STEELSFAB_RECORD_MACHINE_BYTES="$target"
for method in GeneratedMachineFilesMatchOriginalBytes OriginalMpgOpensAndRegeneratesOriginalBytes SimulatorParsesOriginalMachineFilesWithOriginalSemantics; do
    dotnet test --project Tests/SteelsFab.Tests.csproj -c Release --no-build --filter-method "*$method"
done
unset STEELSFAB_RECORD_MACHINE_BYTES
# Copy the recorded source fixtures to the test output and validate in a fresh process.
dotnet build Tests/SteelsFab.Tests.csproj -c Release -warnaserror
dotnet test --project Tests/SteelsFab.Tests.csproj -c Release --no-build --filter-class '*MachineOutputPreservationTests'
(
    cd "$target"
    find . -maxdepth 1 -type f \
        ! -name README.md ! -name capture-original.sh ! -name SHA256SUMS ! -name .gitattributes \
        -printf '%P\0' | LC_ALL=C sort -z | xargs -0 sha256sum > SHA256SUMS
    sha256sum --check SHA256SUMS
)
