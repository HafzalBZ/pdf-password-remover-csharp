using System.Diagnostics;
using System.Runtime.InteropServices;

namespace HafzalBZ;

public static class PdfPasswordRemover
{
    public static async Task<byte[]> DecryptPdfAsync(string file, string password)
    {
        if (password.IndexOfAny(['\r', '\n', '\0']) >= 0)
            throw new ArgumentException("Invalid password format", nameof(password));

        bool mac = OperatingSystem.IsMacOS();
        bool windows = OperatingSystem.IsWindows();
        if (!OperatingSystem.IsLinux() && !mac && !windows)
            throw new PlatformNotSupportedException("Unsupported platform for bundled qpdf");
        if (windows && RuntimeInformation.ProcessArchitecture != Architecture.X64)
            throw new PlatformNotSupportedException("The Windows bundle requires x86-64");
        var resource = (mac, RuntimeInformation.ProcessArchitecture) switch
        {
            (false, Architecture.Arm64) => "PdfPasswordRemover.qpdf",
            (false, Architecture.X64) => "PdfPasswordRemover.qpdf-x86_64",
            (true, Architecture.Arm64) => "PdfPasswordRemover.macos-arm64",
            (true, Architecture.X64) => "PdfPasswordRemover.macos-x86_64",
            _ => throw new PlatformNotSupportedException("Bundled qpdf requires ARM64 or x86-64")
        };

        var directory = Directory.CreateTempSubdirectory("pdf-remover-");
        try {
            var executable = Path.Combine(directory.FullName, windows ? "qpdf.exe" : mac ? "bin/qpdf" : "qpdf");
            if (windows)
            {
                foreach (var name in new[] { "qpdf.exe", "qpdf30.dll", "libgcc_s_seh-1.dll", "libstdc++-6.dll", "libwinpthread-1.dll" })
                    await ExtractAsync("PdfPasswordRemover.windows." + name, Path.Combine(directory.FullName, name));
            }
            else
            {
                await ExtractAsync(resource, executable);
                if (mac)
                    await ExtractAsync(resource + ".dylib", Path.Combine(directory.FullName, "lib/libqpdf.30.dylib"));
                File.SetUnixFileMode(executable, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            }
            return await RunEngineAsync(executable, file, password);
        } finally {
            directory.Delete(recursive: true);
        }
    }

    private static async Task ExtractAsync(string resource, string destination)
    {
        using var engine = typeof(PdfPasswordRemover).Assembly.GetManifestResourceStream(resource)
            ?? throw new IOException("Bundled qpdf asset is unavailable");
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        await using var stream = File.Create(destination);
        await engine.CopyToAsync(stream);
    }

    private static async Task<byte[]> RunEngineAsync(string executable, string file, string password)
    {
        var options = new ProcessStartInfo(executable) {
            UseShellExecute = false, RedirectStandardInput = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = new System.Text.UTF8Encoding(false)
        };
        foreach (var arg in new[] { "--warning-exit-0", "--password-file=-", "--decrypt", Path.GetFullPath(file), "-" })
            options.ArgumentList.Add(arg);

        using var process = Process.Start(options) ?? throw new IOException("Unable to start qpdf");
        var stderr = process.StandardError.BaseStream.CopyToAsync(Stream.Null);
        using var output = new MemoryStream();
        var copy = process.StandardOutput.BaseStream.CopyToAsync(output);
        try {
            await process.StandardInput.WriteAsync(password + "\n");
            process.StandardInput.Close();
            await Task.WhenAll(copy, stderr, process.WaitForExitAsync());
            if (process.ExitCode != 0) throw new IOException("Unable to unlock PDF");
            return output.ToArray();
        } finally {
            if (!process.HasExited) process.Kill();
        }
    }
}
