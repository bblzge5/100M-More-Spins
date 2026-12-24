$ErrorActionPreference = 'Stop'
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (!(Test-Path -LiteralPath $compiler)) { $compiler = $compiler.Replace('Framework64','Framework') }
$work = Join-Path $PSScriptRoot ('tests-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $work | Out-Null
Push-Location $work
try {
    New-Item -ItemType Directory -Path '预览','源码' | Out-Null
    $files = (Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs' -File).FullName
    foreach ($entry in 'Checks','MotionChecks','MenuChecks','Balance') {
        $exe = Join-Path $work ($entry + '.exe')
        & $compiler /nologo /optimize+ /codepage:65001 /r:System.Numerics.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "/out:$exe" "/main:$entry" $files
        if ($LASTEXITCODE) { throw "Build failed for $entry" }
        & $exe
        if ($LASTEXITCODE) { throw "Test failed for $entry" }
    }
    Write-Output "Test files: $work"
} finally { Pop-Location }
