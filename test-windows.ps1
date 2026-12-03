#Requires -Version 7.4
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (Get-Command qpdf -ErrorAction SilentlyContinue) { throw 'System qpdf must be absent from PATH' }
$engine = (Resolve-Path 'engine/windows-x86_64/qpdf.exe').Path
dotnet build smoke
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
$command = 'dotnet'
$prefix = @('smoke/bin/Debug/net8.0/Smoke.dll')
function Invoke-Smoke($inputPath, $password, $outputPath, $expectSuccess) {
    $start = [Diagnostics.ProcessStartInfo]::new()
    $start.FileName = $command
    $start.UseShellExecute = $false
    $start.RedirectStandardOutput = $true
    foreach ($argument in ($prefix + @($inputPath, $password))) {
        $start.ArgumentList.Add($argument)
    }
    $process = [Diagnostics.Process]::Start($start)
    try {
        $file = [IO.File]::OpenWrite($outputPath)
        try { $process.StandardOutput.BaseStream.CopyTo($file) }
        finally { $file.Dispose() }
        $process.WaitForExit()
        if (($process.ExitCode -eq 0) -ne $expectSuccess) { throw 'Unexpected result from smoke runner' }
        if (!$expectSuccess -and (Get-Item $outputPath).Length -ne 0) { throw 'Failed operation returned output' }
    } finally {
        $process.Dispose()
    }
}
$work = [IO.Directory]::CreateTempSubdirectory('pdf-remover-test-').FullName
try {
    $inputPdf = Join-Path $work 'protected.pdf'
    $outputPdf = Join-Path $work 'unlocked.pdf'
    $badPdf = Join-Path $work 'invalid.pdf'
    & $engine --empty --encrypt test-secret owner-secret 256 -- $inputPdf
    if ($LASTEXITCODE -ne 0) { throw 'Unable to generate encrypted fixture' }
    Invoke-Smoke $inputPdf 'test-secret' $outputPdf $true
    $report = & $engine --show-encryption $outputPdf
    if ($LASTEXITCODE -ne 0 -or $report -notcontains 'File is not encrypted') { throw 'Output is not a valid unlocked PDF' }
    Invoke-Smoke $inputPdf 'wrong' (Join-Path $work 'wrong.pdf') $false
    [IO.File]::WriteAllText($badPdf, 'invalid PDF')
    Invoke-Smoke $badPdf 'test-secret' (Join-Path $work 'invalid-out.pdf') $false
    Write-Output 'Passed: correct password, wrong password, invalid PDF'
} finally {
    [IO.Directory]::Delete($work, $true)
}
