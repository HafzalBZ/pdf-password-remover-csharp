#!/bin/sh
set -eu
if command -v qpdf >/dev/null 2>&1; then
    echo 'A system qpdf executable is present' >&2
    exit 1
fi
case "$(uname -s):$(uname -m)" in
    Linux:aarch64) engine="$PWD/engine/qpdf" ;;
    Linux:x86_64) engine="$PWD/engine/qpdf-x86_64" ;;
    Darwin:arm64) engine="$PWD/engine/macos-arm64/bin/qpdf" ;;
    Darwin:x86_64) engine="$PWD/engine/macos-x86_64/bin/qpdf" ;;
    *) echo 'Unexpected test architecture' >&2; exit 1 ;;
esac
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
"$engine" --empty --encrypt test-secret owner-secret 256 -- "$work/protected.pdf"
dotnet smoke/bin/Debug/net8.0/Smoke.dll "$work/protected.pdf" test-secret > "$work/unlocked.pdf"
"$engine" --show-encryption "$work/unlocked.pdf" | grep -Fx 'File is not encrypted'
if dotnet smoke/bin/Debug/net8.0/Smoke.dll "$work/protected.pdf" wrong > "$work/wrong.pdf" 2>/dev/null; then
    echo 'Wrong password unexpectedly succeeded' >&2
    exit 1
fi
printf 'invalid PDF' > "$work/invalid.pdf"
if dotnet smoke/bin/Debug/net8.0/Smoke.dll "$work/invalid.pdf" test-secret > "$work/invalid-out.pdf" 2>/dev/null; then
    echo 'Invalid input unexpectedly succeeded' >&2
    exit 1
fi
test ! -s "$work/wrong.pdf"
test ! -s "$work/invalid-out.pdf"
echo 'Passed: correct password, wrong password, invalid PDF'
