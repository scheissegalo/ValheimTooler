#!/usr/bin/env bash
#
# Build ValheimTooler.dll and ValheimToolerMod.dll on Linux.
#
# The projects are old-style .NET Framework 4.7.2 projects and the game now
# ships Unity 6 (netstandard 2.1) assemblies, so `dotnet build` cannot restore
# or compile them here. This script drives Roslyn directly against the game's
# own valheim_Data/Managed assemblies, which is what the game itself compiles
# against.
#
# Usage:
#   ./scripts/build.sh [--valheim-dir PATH] [--debug] [--install] [--clean]
#
#   --valheim-dir PATH  Valheim install (default: auto-detect / $VALHEIM_DIR)
#   --debug             Debug build (no optimisation, portable PDB)
#   --install           Copy the DLLs into <Valheim>/BepInEx/plugins
#   --clean             Remove .build/ and dist/ before building
#   --clean-only        Remove .build/ and dist/, then exit
#
# Requires: dotnet SDK, python3, curl, unzip.

set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"

CONFIGURATION="Release"
DO_INSTALL=0
DO_CLEAN=0
CLEAN_ONLY=0
VALHEIM_DIR="${VALHEIM_DIR:-}"

usage() {
    sed -n '2,20p' "${BASH_SOURCE[0]}" | sed 's/^# \{0,1\}//'
}

while [[ $# -gt 0 ]]; do
    case "$1" in
        --valheim-dir)
            VALHEIM_DIR="${2:?--valheim-dir needs a path}"
            shift 2
            ;;
        --debug)
            CONFIGURATION="Debug"
            shift
            ;;
        --install)
            DO_INSTALL=1
            shift
            ;;
        --clean)
            DO_CLEAN=1
            shift
            ;;
        --clean-only)
            DO_CLEAN=1
            CLEAN_ONLY=1
            shift
            ;;
        -h|--help)
            usage
            exit 0
            ;;
        *)
            echo "error: unknown option: $1" >&2
            usage >&2
            exit 1
            ;;
    esac
done

BUILD_DIR="$ROOT/.build"
OBJ_DIR="$BUILD_DIR/obj"
OUT_DIR="$BUILD_DIR/out"
PKG_DIR="$BUILD_DIR/packages"
NUGET_DIR="$BUILD_DIR/nuget"
DIST_DIR="$ROOT/dist"

if [[ "$DO_CLEAN" -eq 1 ]]; then
    rm -rf "$BUILD_DIR" "$DIST_DIR"
    echo "Removed $BUILD_DIR and $DIST_DIR"
fi
if [[ "$CLEAN_ONLY" -eq 1 ]]; then
    exit 0
fi

# --- tools -----------------------------------------------------------------

find_dotnet() {
    if [[ -n "${DOTNET_ROOT:-}" && -x "$DOTNET_ROOT/dotnet" ]]; then
        echo "$DOTNET_ROOT/dotnet"
        return 0
    fi
    if command -v dotnet >/dev/null 2>&1; then
        command -v dotnet
        return 0
    fi
    if [[ -x "$HOME/.dotnet/dotnet" ]]; then
        echo "$HOME/.dotnet/dotnet"
        return 0
    fi
    return 1
}

DOTNET="$(find_dotnet)" || {
    echo "error: dotnet SDK not found (set DOTNET_ROOT or add dotnet to PATH)" >&2
    exit 1
}

sdk_line="$(DOTNET_NOLOGO=1 "$DOTNET" --list-sdks | sort -V | tail -1)"
if [[ -z "$sdk_line" ]]; then
    echo "error: no .NET SDK installed" >&2
    exit 1
fi
SDK_VERSION="${sdk_line%% *}"
SDK_DIR="${sdk_line#*[}"
SDK_DIR="${SDK_DIR%]}"
CSC="$SDK_DIR/$SDK_VERSION/Roslyn/bincore/csc.dll"
if [[ ! -f "$CSC" ]]; then
    echo "error: Roslyn compiler not found at $CSC" >&2
    exit 1
fi

for tool in python3 curl unzip; do
    command -v "$tool" >/dev/null 2>&1 || {
        echo "error: required tool '$tool' is missing" >&2
        exit 1
    }
done

# --- locate Valheim --------------------------------------------------------

find_valheim() {
    local candidates=()
    local vdf path

    [[ -n "$VALHEIM_DIR" ]] && candidates+=("$VALHEIM_DIR")
    candidates+=("$HOME/.steam/steam/steamapps/common/Valheim")
    candidates+=("$HOME/.local/share/Steam/steamapps/common/Valheim")

    for vdf in \
        "$HOME/.steam/steam/steamapps/libraryfolders.vdf" \
        "$HOME/.local/share/Steam/steamapps/libraryfolders.vdf"; do
        [[ -f "$vdf" ]] || continue
        while IFS= read -r path; do
            candidates+=("$path/steamapps/common/Valheim")
        done < <(grep -oE '"path"[[:space:]]+"[^"]+"' "$vdf" \
            | sed -E 's/.*"path"[[:space:]]+"([^"]+)"/\1/')
    done

    for path in \
        /media/*/SteamLibrary/steamapps/common/Valheim \
        /media/*/steamapps/common/Valheim \
        /mnt/*/SteamLibrary/steamapps/common/Valheim \
        /mnt/*/steamapps/common/Valheim; do
        [[ -d "$path" ]] && candidates+=("$path")
    done

    for path in "${candidates[@]}"; do
        if [[ -n "$path" && -f "$path/valheim_Data/Managed/assembly_valheim.dll" ]]; then
            echo "$path"
            return 0
        fi
    done
    return 1
}

VALHEIM_DIR="$(find_valheim)" || {
    echo "error: Valheim not found." >&2
    echo "       Pass --valheim-dir or set VALHEIM_DIR." >&2
    exit 1
}

MANAGED="$VALHEIM_DIR/valheim_Data/Managed"
BEPINEX_CORE="$VALHEIM_DIR/BepInEx/core"

for required in \
    "$MANAGED/assembly_valheim.dll" \
    "$MANAGED/mscorlib.dll" \
    "$MANAGED/UnityEngine.CoreModule.dll"; do
    [[ -f "$required" ]] || {
        echo "error: missing game assembly: $required" >&2
        exit 1
    }
done
for required in "$BEPINEX_CORE/0Harmony.dll" "$BEPINEX_CORE/BepInEx.dll"; do
    [[ -f "$required" ]] || {
        echo "error: missing BepInEx assembly: $required" >&2
        exit 1
    }
done

echo "Valheim: $VALHEIM_DIR"
echo "SDK:     $SDK_VERSION"
echo "Config:  $CONFIGURATION"

# --- NuGet packages --------------------------------------------------------

fetch_pkg() {
    local id="$1"
    local version="$2"
    local dirname="$3"
    local nupkg="$NUGET_DIR/${id}.${version}.nupkg"
    local dest="$PKG_DIR/$dirname"

    if [[ -f "$dest/.complete" ]]; then
        return 0
    fi

    mkdir -p "$NUGET_DIR"
    if [[ ! -f "$nupkg" ]]; then
        echo "Downloading $id $version"
        curl -fsSL \
            "https://api.nuget.org/v3-flatcontainer/${id}/${version}/${id}.${version}.nupkg" \
            -o "$nupkg"
    fi

    rm -rf "$dest"
    mkdir -p "$dest"
    unzip -qo "$nupkg" -d "$dest"
    touch "$dest/.complete"
}

fetch_pkg harmonyx 2.9.0 HarmonyX.2.9.0
fetch_pkg mono.cecil 0.11.4 Mono.Cecil.0.11.4
fetch_pkg monomod.runtimedetour 22.1.29.1 MonoMod.RuntimeDetour.22.1.29.1
fetch_pkg monomod.utils 22.1.29.1 MonoMod.Utils.22.1.29.1
fetch_pkg sharpconfig 3.2.9.1 SharpConfig.3.2.9.1

PACKAGE_REFS=(
    "$PKG_DIR/HarmonyX.2.9.0/lib/net45/0Harmony.dll"
    "$PKG_DIR/Mono.Cecil.0.11.4/lib/net40/Mono.Cecil.dll"
    "$PKG_DIR/Mono.Cecil.0.11.4/lib/net40/Mono.Cecil.Mdb.dll"
    "$PKG_DIR/Mono.Cecil.0.11.4/lib/net40/Mono.Cecil.Pdb.dll"
    "$PKG_DIR/Mono.Cecil.0.11.4/lib/net40/Mono.Cecil.Rocks.dll"
    "$PKG_DIR/MonoMod.RuntimeDetour.22.1.29.1/lib/net452/MonoMod.RuntimeDetour.dll"
    "$PKG_DIR/MonoMod.Utils.22.1.29.1/lib/net452/MonoMod.Utils.dll"
    "$PKG_DIR/SharpConfig.3.2.9.1/lib/net461/SharpConfig.dll"
)
for ref in "${PACKAGE_REFS[@]}"; do
    [[ -f "$ref" ]] || {
        echo "error: package file missing: $ref" >&2
        exit 1
    }
done

mkdir -p "$OBJ_DIR" "$OUT_DIR" "$DIST_DIR"

DEBUG_ARGS=()
if [[ "$CONFIGURATION" == "Debug" ]]; then
    DEBUG_ARGS+=(--debug)
fi

PACKAGE_REF_ARGS=()
for ref in "${PACKAGE_REFS[@]}"; do
    PACKAGE_REF_ARGS+=(--extra-ref "$ref")
done

# --- build ValheimTooler ---------------------------------------------------

echo "Building ValheimTooler.dll"
python3 "$ROOT/scripts/gen_csc_rsp.py" \
    --project "$ROOT/ValheimTooler/ValheimTooler.csproj" \
    --managed "$MANAGED" \
    --out "$OBJ_DIR/ValheimTooler.rsp" \
    --out-assembly "$OUT_DIR/ValheimTooler.dll" \
    ${DEBUG_ARGS[@]+"${DEBUG_ARGS[@]}"} \
    "${PACKAGE_REF_ARGS[@]}"

"$DOTNET" "$CSC" "@$OBJ_DIR/ValheimTooler.rsp"

# --- stage & build ValheimToolerMod ---------------------------------------

LIBS="$ROOT/ValheimToolerMod/Libs"
mkdir -p "$LIBS"
cp -f "$BEPINEX_CORE/0Harmony.dll" "$LIBS/"
cp -f "$BEPINEX_CORE/BepInEx.dll" "$LIBS/"
cp -f "$MANAGED/assembly_valheim.dll" "$LIBS/"
cp -f "$MANAGED/UnityEngine.dll" "$LIBS/"
cp -f "$MANAGED/UnityEngine.CoreModule.dll" "$LIBS/"
cp -f "$OUT_DIR/ValheimTooler.dll" "$LIBS/"

echo "Building ValheimToolerMod.dll"
python3 "$ROOT/scripts/gen_csc_rsp.py" \
    --project "$ROOT/ValheimToolerMod/ValheimToolerMod.csproj" \
    --managed "$MANAGED" \
    --out "$OBJ_DIR/ValheimToolerMod.rsp" \
    --out-assembly "$OUT_DIR/ValheimToolerMod.dll" \
    --extra-ref "$BEPINEX_CORE/0Harmony.dll" \
    --extra-ref "$BEPINEX_CORE/BepInEx.dll" \
    --extra-ref "$OUT_DIR/ValheimTooler.dll" \
    ${DEBUG_ARGS[@]+"${DEBUG_ARGS[@]}"}

"$DOTNET" "$CSC" "@$OBJ_DIR/ValheimToolerMod.rsp"

# --- package & install -----------------------------------------------------

cp -f "$OUT_DIR/ValheimTooler.dll" "$OUT_DIR/ValheimToolerMod.dll" "$DIST_DIR/"
cp -f "$PKG_DIR/SharpConfig.3.2.9.1/lib/net461/SharpConfig.dll" "$DIST_DIR/"

if [[ "$DO_INSTALL" -eq 1 ]]; then
    PLUGINS="$VALHEIM_DIR/BepInEx/plugins"
    BACKUP="$DIST_DIR/backup-$(date +%Y%m%d-%H%M%S)"
    mkdir -p "$PLUGINS" "$BACKUP"

    for file in ValheimTooler.dll ValheimToolerMod.dll SharpConfig.dll; do
        if [[ -f "$PLUGINS/$file" ]]; then
            cp -p "$PLUGINS/$file" "$BACKUP/$file"
        fi
    done

    cp -f "$OUT_DIR/ValheimTooler.dll" "$OUT_DIR/ValheimToolerMod.dll" "$PLUGINS/"
    cp -f "$PKG_DIR/SharpConfig.3.2.9.1/lib/net461/SharpConfig.dll" "$PLUGINS/"
    echo "Installed into $PLUGINS"
    echo "Backup: $BACKUP"
fi

echo
echo "Build complete:"
ls -l "$DIST_DIR"/*.dll
