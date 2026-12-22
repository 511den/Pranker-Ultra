Set-Location $PSScriptRoot
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /resource:index.html,studio /out:PrankerUltra.exe Ultra.cs
if ($LASTEXITCODE) {throw "Build failed"}
