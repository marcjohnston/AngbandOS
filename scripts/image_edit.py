#!/usr/bin/env python3
"""Apply one instruction-driven edit to a repository image using the OpenAI Images API."""

from __future__ import annotations

import base64
import os
import sys
import tempfile
from pathlib import Path

from openai import OpenAI
from PIL import Image


SUPPORTED_SUFFIXES = {".png", ".jpg", ".jpeg", ".webp"}
MODEL_DEFAULT = "gpt-image-2.6-sunburst"


def main() -> int:
    image_path_value = os.environ.get("IMAGE_EDIT_PATH", "").strip()
    instruction = os.environ.get("IMAGE_EDIT_INSTRUCTION", "").strip()
    api_key = os.environ.get("OPENAI_API_KEY", "").strip()
    model = os.environ.get("OPENAI_IMAGE_MODEL", MODEL_DEFAULT).strip()

    if not image_path_value:
        raise ValueError("IMAGE_EDIT_PATH is required.")
    if not instruction:
        raise ValueError("IMAGE_EDIT_INSTRUCTION is required.")
    if not api_key:
        raise ValueError("OPENAI_API_KEY is required.")

    image_path = Path(image_path_value).resolve()
    repository_root = Path.cwd().resolve()

    if repository_root not in image_path.parents:
        raise ValueError("The image path must point to a file inside the checked-out repository.")
    if not image_path.is_file():
        raise FileNotFoundError(f"Image not found: {image_path_value}")
    if image_path.suffix.lower() not in SUPPORTED_SUFFIXES:
        raise ValueError(f"Unsupported image type: {image_path.suffix}")

    with Image.open(image_path) as source:
        source_format = source.format
        original_size = source.size
        source.verify()

    if source_format not in {"PNG", "JPEG", "WEBP"}:
        raise ValueError(f"Unsupported source image format: {source_format}")

    prompt = (
        "Edit the supplied image according to the user's instruction. "
        "This is a precision edit of an existing image, not a redesign or recreation. "
        "Preserve the original composition, layout, framing, canvas dimensions, "
        "typography, colors, spacing, and all details not explicitly mentioned. "
        "Make only the requested change. Do not add, remove, or alter anything else. "
        "If the instruction identifies a particular object, letter, or region, "
        "confine the edit to that target and leave the surrounding content unchanged.\n\n"
        f"USER INSTRUCTION:\n{instruction}"
    )

    client = OpenAI(api_key=api_key)

    with image_path.open("rb") as image_file:
        result = client.images.edit(
            model=model,
            image=(image_path.name, image_file),
            prompt=prompt,
            quality="high",
            size="auto",
        )

    if not result.data or not result.data[0].b64_json:
        raise RuntimeError("The image-editing API returned no image.")

    edited_bytes = base64.b64decode(result.data[0].b64_json, validate=True)

    with tempfile.NamedTemporaryFile(
        prefix=f"{image_path.stem}-edited-",
        suffix=".png",
        dir=image_path.parent,
        delete=False,
    ) as temporary_file:
        temporary_path = Path(temporary_file.name)
        temporary_file.write(edited_bytes)

    try:
        with Image.open(temporary_path) as edited:
            edited.load()
            if edited.size != original_size:
                raise RuntimeError(
                    "The edited image dimensions changed from "
                    f"{original_size[0]}x{original_size[1]} to "
                    f"{edited.width}x{edited.height}. The source file was not replaced."
                )

            if source_format == "PNG":
                edited.save(image_path, format="PNG")
            elif source_format == "JPEG":
                edited.convert("RGB").save(image_path, format="JPEG", quality=95)
            else:
                edited.save(image_path, format="WEBP", quality=95)
    finally:
        temporary_path.unlink(missing_ok=True)

    print(f"Edited: {image_path.relative_to(repository_root)}")
    print(f"Dimensions preserved: {original_size[0]}x{original_size[1]}")
    print(f"Model: {model}")
    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as error:
        print(f"Image edit failed: {error}", file=sys.stderr)
        raise
