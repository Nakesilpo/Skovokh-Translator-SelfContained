import re
import sys
from pathlib import Path


def make_safe_identifier(raw: str) -> str:
    cleaned = re.sub(r"[^a-zA-Z0-9_]", "_", raw)
    if not cleaned or cleaned[0].isdigit():
        cleaned = "_" + cleaned
    return cleaned


def parse_bake_file(content: str) -> list[dict]:
    entries: list[dict] = []
    current: dict | None = None

    for raw_line in content.splitlines():
        line = raw_line.strip()
        if not line:
            continue

        # Closing brace: "}" or "},".
        if line in ("}", "},"):
            if current is not None:
                entries.append(current)
                current = None
            continue

        # Opening header: "1_29_105: {".
        # NAME_WIDTH_HEIGHT.
        if current is None:
            if line == "{":
                continue

            if ":" not in line:
                raise ValueError(f"Expected 'IMG_NAME_WIDTH_HEIGHT: {{' header, got: '{line}'")

            header = line.split(":", 1)[0].strip()
            parts = header.split("_")
            if len(parts) < 3:
                raise ValueError(f"Header '{header}' must follow IMG_NAME_WIDTH_HEIGHT.")

            try:
                width = int(parts[-2])
                height = int(parts[-1])
            except ValueError as exc:
                raise ValueError(f"Invalid width/height in header '{header}'.") from exc

            img_name = "_".join(parts[:-2])
            current = {
                "name": img_name,
                "width": width,
                "height": height,
                "rows": [],
            }
            continue

        if line == "{":
            continue

        # Pixel row: "0,0,1,0,..."
        row_values = [v.strip() for v in line.split(",") if v.strip()]
        if row_values:
            current["rows"].append(row_values)

    if current is not None:
        entries.append(current)

    return entries


def generate_csharp(entries: list[dict]) -> str:
    lines: list[str] = [
        "// Auto-generated from result.bake",
        "using System.Collections.Generic;",
        "",
        "namespace Skovokh_Translator.SelfContained",
        "{",
        "    public static class BakedImages",
        "    {",
    ]

    identifier_map: list[tuple[str, int, int, str]] = []
    used_field_names: set[str] = set()

    for entry in entries:
        field_name = make_safe_identifier("Img_" + entry["name"])
        while field_name in used_field_names:
            field_name += "_dup"
        used_field_names.add(field_name)

        identifier_map.append((entry["name"], entry["width"], entry["height"], field_name))

        lines.append(f"        public static readonly int[] {field_name} = new int[]")
        lines.append("        {")

        rows = entry["rows"]
        for r, row in enumerate(rows):
            row_joined = ",".join(row)
            trailing_comma = "," if r < len(rows) - 1 else ""
            lines.append(f"            {row_joined}{trailing_comma}")

        lines.append("        };")
        lines.append("")

    lines.append("        public static readonly Dictionary<string, (int Width, int Height, int[] Pixels)> Images = new()")
    lines.append("        {")

    for i, (raw_name, width, height, field_name) in enumerate(identifier_map):
        comma = "," if i < len(identifier_map) - 1 else ""
        escaped_key = raw_name.replace("\\", "\\\\").replace('"', '\\"')
        lines.append(f'            {{ "{escaped_key}", ({width}, {height}, {field_name}) }}{comma}')

    lines.append("        };")
    lines.append("    }")
    lines.append("}")

    return "\n".join(lines) + "\n"


def main() -> None:
    input_path = Path(sys.argv[1]) if len(sys.argv) > 1 else Path("result.bake")
    output_path = Path(sys.argv[2]) if len(sys.argv) > 2 else Path("BakedImages.cs")

    if not input_path.is_file():
        print(f"Input file not found: {input_path}", file=sys.stderr)
        sys.exit(1)

    entries = parse_bake_file(input_path.read_text(encoding="utf-8"))
    csharp_code = generate_csharp(entries)

    output_path.write_text(csharp_code, encoding="utf-8")
    print(f"Generated {output_path} with {len(entries)} baked images.")


if __name__ == "__main__":
    main()