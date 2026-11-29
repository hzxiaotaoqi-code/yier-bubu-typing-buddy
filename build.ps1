param(
    [string]$AssetDirectory = (Join-Path $PSScriptRoot 'assets'),
    [string]$OutputPath = (Join-Path $PSScriptRoot 'YierBubuDesk.exe')
)

$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler = Join-Path $framework 'csc.exe'
if (-not (Test-Path -LiteralPath $compiler -PathType Leaf)) {
    throw 'The Windows .NET Framework 4 compiler was not found. Build on 64-bit Windows 10 or 11.'
}

$output = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputPath)
[System.IO.Directory]::CreateDirectory([System.IO.Path]::GetDirectoryName($output)) | Out-Null
$flags = @(
    '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/unsafe+',
    '/warn:4', '/codepage:65001', "/out:$output",
    "/win32manifest:$(Join-Path $PSScriptRoot 'app.manifest')"
)
$references = @(
    'System.dll',
    'System.Core.dll',
    'System.Drawing.dll',
    'System.Windows.Forms.dll',
    'System.Xaml.dll',
    'WPF\WindowsBase.dll',
    'WPF\PresentationCore.dll',
    'WPF\PresentationFramework.dll',
    'WPF\System.Windows.Presentation.dll'
)
foreach ($file in $references) {
    $flags += "/reference:$(Join-Path $framework $file)"
}
$icon = Join-Path $AssetDirectory 'icon.ico'
if (Test-Path -LiteralPath $icon -PathType Leaf) {
    $flags += "/win32icon:$((Resolve-Path -LiteralPath $icon).Path)"
}
$files = @('App.cs', 'NativeInput.cs', 'PetView.cs', 'PetWindow.cs', 'BearArt.cs', 'DeskArt.cs', 'CompanionScenes.cs')
$sources = @($files | ForEach-Object { Join-Path $PSScriptRoot $_ })
& $compiler @flags @sources
if ($LASTEXITCODE -ne 0) {
    throw "C# compilation failed (exit $LASTEXITCODE)."
}
Write-Output $output
