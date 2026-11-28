#!/usr/bin/env bash
set -euo pipefail

export DOTNET_ROLL_FORWARD=Major

REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$REPO_ROOT"

python3 tools/verify-locales.py
python3 tools/verify-xaml.py
python3 tools/verify-manifests.py
python3 tools/verify-fixtures.py

for proj in \
  tests/CreigPlay.Core.Tests/CreigPlay.Core.Tests.csproj \
  tests/CreigPlay.Lyrics.UnitTests/CreigPlay.Lyrics.UnitTests.csproj \
  tests/CreigPlay.Playback.Tests/CreigPlay.Playback.Tests.csproj \
  tests/CreigPlay.Storage.Tests/CreigPlay.Storage.Tests.csproj \
  tests/CreigPlay.Presentation.Tests/CreigPlay.Presentation.Tests.csproj \
  tests/CreigPlay.Localization.Tests/CreigPlay.Localization.Tests.csproj \
  tests/CreigPlay.Integration.Tests/CreigPlay.Integration.Tests.csproj; do
  dotnet test "$proj" --configuration Release --verbosity minimal
done
