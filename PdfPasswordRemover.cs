using System.Diagnostics;

namespace HafzalBZ;

public static class PdfPasswordRemover
{
    public static async Task<byte[]> DecryptPdfAsync(string file, string password)
    {
        if (password.IndexOfAny(['\r', '\n', '\0']) >= 0)
            throw new ArgumentException("Invalid password format", nameof(password));

        var options = new ProcessStartInfo("qpdf") {
            UseShellExecute = false, RedirectStandardInput = true,
            RedirectStandardOutput = true, RedirectStandardError = true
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
