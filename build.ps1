Set-Location $PSScriptRoot
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /main:Classic /resource:index.html,studio /out:PrankerUltra.exe Ultra.cs Classic.cs
if ($LASTEXITCODE) {throw "Build failed"}
