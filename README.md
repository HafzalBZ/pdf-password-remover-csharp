# PDF Password Remover for C#

**[Try the live browser demo](https://hafzalbz.github.io/pdf-password-remover/)**

By HafzalBZ. Call `PdfPasswordRemover.DecryptPdfAsync` with a local PDF path or file handle and its password.
It returns the unlocked PDF as bytes. Use it only with documents you are authorized to decrypt.

This build includes standalone QPDF executables for Linux ARM64 and x86-64.
It also includes the official macOS QPDF executable and dylib for Apple Silicon
and Intel. The macOS smoke test has been run on Apple Silicon.
The package launches its bundled engine and passes passwords through standard
input. Passwords containing carriage returns, line feeds, or NUL are rejected.
The optional Docker checks run without a system QPDF installation.

Pass the password obtained from your caller:

```csharp
byte[] unlocked = await HafzalBZ.PdfPasswordRemover.DecryptPdfAsync("protected.pdf", password);
```

Run the optional container checks:

```sh
docker build --platform linux/arm64 -t pdf-password-remover-csharp .
docker run --rm --network none pdf-password-remover-csharp
```

For the x86-64 checks, use `--platform linux/amd64` on both Docker commands.

The Windows x86-64 bundle includes QPDF and its adjacent DLLs. On Windows,
run `pwsh -File test-windows.ps1` with PowerShell 7.4+ and the language toolchain installed.
Native Windows validation is pending.

Rebuild the bundled engine:

```sh
docker build --platform linux/arm64 -f Dockerfile.qpdf --output type=local,dest=engine .
```

The engine directory records the upstream release and binary checksum.
For x86-64, export with `--platform linux/amd64` into a separate directory
and copy its `qpdf` executable into the engine directory as `qpdf-x86_64`.

## PDF Password Remover in other languages

| Language | Source | Package |
| --- | --- | --- |
| JavaScript (browser) | [GitHub](https://github.com/HafzalBZ/pdf-password-remover) | [npm](https://www.npmjs.com/package/pdf-password-remover) |
| Node.js | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-node) | [npm](https://www.npmjs.com/package/pdf-password-remover-node) |
| Python | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-python) | [PyPI](https://pypi.org/project/hafzalbz-pdf-password-remover/) |
| Rust | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-rust) | [crates.io](https://crates.io/crates/pdf-password-remover) |
| Go | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-go) | [pkg.go.dev](https://pkg.go.dev/github.com/HafzalBZ/pdf-password-remover-go) |
| C# | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-csharp) | [NuGet](https://www.nuget.org/packages/HafzalBZ.PdfPasswordRemover) |
| Java | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-java) | Maven Central publication pending |
| Swift | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-swift) | [Swift Package Manager (v0.1.0)](https://github.com/HafzalBZ/pdf-password-remover-swift/tree/v0.1.0) |
| Kotlin | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-kotlin) | Maven Central publication pending |
| PHP | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-php) | [Packagist](https://packagist.org/packages/hafzalbz/pdf-password-remover) |
| Ruby | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-ruby) | [RubyGems](https://rubygems.org/gems/pdf-password-remover) |
| Dart | [GitHub](https://github.com/HafzalBZ/pdf-password-remover-dart) | [pub.dev](https://pub.dev/packages/pdf_password_remover) |
