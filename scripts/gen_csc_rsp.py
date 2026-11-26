#!/usr/bin/env python3
"""Generate a Roslyn (csc) response file from an old-style .NET Framework csproj.

The ValheimTooler projects target .NET Framework 4.7.2 and rely on the game's
own Unity assemblies. Building them on Linux with `dotnet build` is not
possible (packages.config, netstandard 2.1 references, WPF launcher), so the
Linux build script compiles them directly with the SDK's Roslyn compiler
against valheim_Data/Managed.

This helper keeps the source list in sync with the csproj: every <Compile> and
<EmbeddedResource> item is picked up automatically.
"""

import argparse
import os
import sys
import xml.etree.ElementTree as ET

MSBUILD_NS = "{http://schemas.microsoft.com/developer/msbuild/2003}"


def find_child(element, name):
    for child in element:
        if child.tag == MSBUILD_NS + name:
            return child
    return None


def read_property(root, name, default):
    for group in root.findall(MSBUILD_NS + "PropertyGroup"):
        node = find_child(group, name)
        if node is not None and node.text and node.text.strip():
            return node.text.strip()
    return default


def collect_items(root, item_type):
    items = []
    for group in root.findall(MSBUILD_NS + "ItemGroup"):
        for node in group.findall(MSBUILD_NS + item_type):
            include = node.get("Include")
            if include:
                items.append((include, node.get("LogicalName")))
    return items


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--project", required=True, help="Path to the .csproj")
    parser.add_argument("--managed", required=True, help="valheim_Data/Managed directory")
    parser.add_argument("--out", required=True, help="Response file to write")
    parser.add_argument("--out-assembly", required=True, help="Output assembly path")
    parser.add_argument("--debug", action="store_true")
    parser.add_argument("--extra-ref", action="append", default=[])
    parser.add_argument("--define", action="append", default=[])
    args = parser.parse_args()

    project = os.path.abspath(args.project)
    project_dir = os.path.dirname(project)
    managed = os.path.abspath(args.managed)

    if not os.path.isfile(os.path.join(managed, "mscorlib.dll")):
        sys.exit("error: %s does not look like valheim_Data/Managed" % managed)

    tree = ET.parse(project)
    root = tree.getroot()

    root_namespace = read_property(root, "RootNamespace", "ValheimTooler")
    compile_items = collect_items(root, "Compile")
    resource_items = collect_items(root, "EmbeddedResource")

    def resolve(relative):
        return os.path.normpath(os.path.join(project_dir, relative.replace("\\", "/")))

    lines = [
        "-nologo",
        "-target:library",
        "-platform:x64",
        "-langversion:7.3",
        "-nostdlib+",
        "-unsafe+",
        "-deterministic",
        '-out:"%s"' % os.path.abspath(args.out_assembly),
    ]

    if args.debug:
        lines += ["-optimize-", "-debug:portable"]
    else:
        lines += ["-optimize+", "-debug-"]

    defines = list(args.define)
    if not defines:
        defines = ["DEBUG", "TRACE"] if args.debug else ["TRACE"]
    lines.append("-define:%s" % ";".join(defines))

    # The game's Managed directory contains the exact framework + Unity
    # assemblies the game uses (mscorlib, netstandard 2.1, UnityEngine.*).
    seen_refs = set()
    for name in sorted(os.listdir(managed)):
        if not name.lower().endswith(".dll"):
            continue
        path = os.path.join(managed, name)
        key = name.lower()
        if key in seen_refs:
            continue
        seen_refs.add(key)
        lines.append('-r:"%s"' % path)

    for extra in args.extra_ref:
        path = os.path.abspath(extra)
        if not os.path.isfile(path):
            sys.exit("error: reference not found: %s" % path)
        key = os.path.basename(path).lower()
        if key in seen_refs:
            continue
        seen_refs.add(key)
        lines.append('-r:"%s"' % path)

    for include, _ in compile_items:
        path = resolve(include)
        if not os.path.isfile(path):
            sys.exit("error: source file not found: %s" % path)
        lines.append('"%s"' % path)

    for include, logical_name in resource_items:
        # Resources.resx is unused by ValheimTooler and would require resgen.
        if include.lower().endswith(".resx"):
            continue
        path = resolve(include)
        if not os.path.isfile(path):
            sys.exit("error: resource file not found: %s" % path)
        if logical_name:
            name = logical_name
        else:
            name = root_namespace + "." + include.replace("\\", ".").replace("/", ".")
        lines.append('-resource:"%s",%s' % (path, name))

    out_path = os.path.abspath(args.out)
    os.makedirs(os.path.dirname(out_path), exist_ok=True)
    with open(out_path, "w", encoding="utf-8") as handle:
        handle.write("\n".join(lines) + "\n")

    print("wrote %s (%d sources, %d resources)" % (
        out_path,
        len(compile_items),
        sum(1 for include, _ in resource_items if not include.lower().endswith(".resx")),
    ))


if __name__ == "__main__":
    main()
