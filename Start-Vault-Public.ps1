$ErrorActionPreference = "Stop"

$Root = "C:\Users\abhis\Desktop\vault-enterprise"
$Frontend = Join-Path $Root "frontend"
$Backend = Join-Path $Root "backend"
$Cloudflared = "C:\Program Files (x86)\cloudflared\cloudflared.exe"
$Dotnet = "C:\Program Files\dotnet\dotnet.exe"

Get-Process cloudflared -ErrorAction SilentlyContinue | Stop-Process -Force

if (-not (Get-NetTCPConnection -LocalPort 8088 -State Listen -ErrorAction SilentlyContinue)) {
  Start-Process -FilePath $Dotnet `
    -ArgumentList "run","--project","src\Vault.Api\Vault.Api.csproj","--no-build","--urls","http://localhost:8088" `
    -WorkingDirectory $Backend `
    -RedirectStandardOutput (Join-Path $Backend "api.log") `
    -RedirectStandardError (Join-Path $Backend "api.err.log") `
    -WindowStyle Hidden
}

if (-not (Get-NetTCPConnection -LocalPort 3000 -State Listen -ErrorAction SilentlyContinue)) {
  Start-Process -FilePath "npm.cmd" `
    -ArgumentList "run","dev","--","--port","3000" `
    -WorkingDirectory $Frontend `
    -RedirectStandardOutput (Join-Path $Frontend "frontend.log") `
    -RedirectStandardError (Join-Path $Frontend "frontend.err.log") `
    -WindowStyle Hidden
}

Start-Sleep -Seconds 8

$TunnelLog = Join-Path $Root "cloudflared.log"
$TunnelErr = Join-Path $Root "cloudflared.err.log"
if (Test-Path $TunnelLog) { Remove-Item -LiteralPath $TunnelLog -Force }
if (Test-Path $TunnelErr) { Remove-Item -LiteralPath $TunnelErr -Force }

Start-Process -FilePath $Cloudflared `
  -ArgumentList "tunnel","--url","http://localhost:3000","--no-autoupdate" `
  -WorkingDirectory $Root `
  -RedirectStandardOutput $TunnelLog `
  -RedirectStandardError $TunnelErr `
  -WindowStyle Hidden

Start-Sleep -Seconds 10
$LogText = Get-Content -LiteralPath $TunnelLog -Raw
$Url = [regex]::Match($LogText, "https://[a-zA-Z0-9-]+\.trycloudflare\.com").Value

if ($Url) {
  Set-Content -LiteralPath (Join-Path $Root "PUBLIC_URL.txt") -Value $Url
  Write-Host "Vault public URL: $Url"
} else {
  Write-Host "Tunnel started but URL was not found yet. Check $TunnelLog"
}
