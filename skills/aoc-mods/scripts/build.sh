#!/usr/bin/env bash
# usage: build.sh <android|pc> <ModName> <source-dir> <out-dir>
# Compiles <source-dir>/*.cs and writes <out-dir>/<ModName>-<platform>.zip
# Other files in <source-dir> (txt, ttf, png...) are packed with the DLL.
set -e
P=$1; NAME=$2; SRC=$3; OUT=$4
SKILL=$(cd "$(dirname "$0")/.." && pwd)
REFS=${AOC_REFS:?set AOC_REFS to the folder holding pc/ and android/}
ls "$REFS/$P"/*.dll >/dev/null 2>&1 || { echo "no DLLs in $REFS/$P"; exit 1; }
STAGE=$(mktemp -d); mkdir -p "$STAGE/$NAME" "$OUT"
cp "$SRC"/* "$STAGE/$NAME/"
if [ "$P" = android ]; then
  ls -d /usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref/10* >/dev/null 2>&1 || { apt-get update -qq; apt-get install -y -qq dotnet-sdk-10.0 >/dev/null; }
  REF=$(ls -d /usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref/10*/ref/net10.0 | head -1)
  CSC=$(ls /usr/lib/dotnet/sdk/10*/Roslyn/bincore/csc.dll | head -1)
  R=(); for f in "$REF"/*.dll "$REFS"/android/*.dll; do R+=("-r:$f"); done
  dotnet "$CSC" -nologo -noconfig -nostdlib -nowarn:1701,1702 -target:library "${R[@]}" -out:"$STAGE/$NAME/$NAME.dll" "$SRC"/*.cs
elif [ "$P" = pc ]; then
  command -v mcs >/dev/null || { apt-get update -qq; apt-get install -y -qq mono-devel >/dev/null; }
  R=(); for f in "$REFS"/pc/*.dll; do R+=("-r:$f"); done
  mcs -target:library -nostdlib -noconfig "${R[@]}" -out:"$STAGE/$NAME/$NAME.dll" "$SRC"/*.cs
else echo "platform must be android or pc"; exit 1; fi
rm -f "$OUT/$NAME-$P.zip"
(cd "$STAGE" && zip -qr - "$NAME") > "$OUT/$NAME-$P.zip"
echo "built $OUT/$NAME-$P.zip"
