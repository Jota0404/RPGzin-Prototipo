#!/usr/bin/env python3
"""Mede os builds existentes sem guardar os ZIPs produzidos pela medição."""

import argparse
import json
import os
from pathlib import Path
import platform
import tempfile
import zipfile
import zlib


def debug_entry(path):
    return any(
        part.casefold().endswith(
            (".pdb", ".dsym", ".debug", "_donotship", "_butdontshipitwithyourgame")
        )
        for part in path.parts
    )


def files_in(root):
    return sorted(
        path for path in root.rglob("*") if path.is_symlink() or path.is_file()
    )


def measure(files, archive_root):
    unpacked_bytes = 0
    with tempfile.TemporaryFile() as buffer:
        with zipfile.ZipFile(buffer, "w", zipfile.ZIP_DEFLATED, compresslevel=6) as archive:
            for path in files:
                name = path.relative_to(archive_root).as_posix()
                entry_stat = path.lstat()
                if path.is_symlink():
                    target = os.fsencode(os.readlink(path))
                    entry = zipfile.ZipInfo(name)
                    entry.create_system = 3
                    entry.external_attr = entry_stat.st_mode << 16
                    archive.writestr(entry, target)
                    unpacked_bytes += len(target)
                else:
                    archive.write(path, name)
                    unpacked_bytes += entry_stat.st_size
        zip_bytes = buffer.seek(0, os.SEEK_END)
    return {"files": len(files), "unpacked_bytes": unpacked_bytes, "zip_bytes": zip_bytes}


def measure_build(player, output_dir):
    payload_files = files_in(player)
    release_files = [
        path for path in payload_files if not debug_entry(path.relative_to(player))
    ]
    debug_files = [
        path for path in files_in(output_dir) if debug_entry(path.relative_to(output_dir))
    ]
    return {
        "player": measure(release_files, output_dir),
        "debug": measure(debug_files, output_dir),
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("builds", type=Path, help="Diretório Builds com saídas Mac e Windows")
    options = parser.parse_args()
    mac_dir = options.builds / "Mac"
    mac_app = mac_dir / "RPGzin.app"
    windows_dir = options.builds / "Windows"
    required = (
        mac_app / "Contents/Info.plist",
        mac_app / "Contents/Resources/Data/globalgamemanagers",
        windows_dir / "RPGzin.exe",
        windows_dir / "RPGzin_Data/globalgamemanagers",
    )
    missing = [str(path) for path in required if not path.is_file() or path.stat().st_size == 0]
    if missing:
        parser.error("arquivos do build ausentes: " + ", ".join(missing))
    result = {
        "python": platform.python_version(),
        "zlib": zlib.ZLIB_RUNTIME_VERSION,
        "macos": measure_build(mac_app, mac_dir),
        "windows": measure_build(windows_dir, windows_dir),
    }
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
