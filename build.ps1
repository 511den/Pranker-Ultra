Set-Location $PSScriptRoot
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /out:PrankerUltra.exe Classic.cs Blocks.cs App.cs
if ($LASTEXITCODE) {throw "Build failed"}
