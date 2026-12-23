# Wywołanie narzędzia unityMCP przez HTTP z nową sesją.
# Każde uruchomienie: initialize -> notifications/initialized -> tools/call.
# Użycie:
#   1. Zapisz argumenty narzędzia jako JSON do pliku, np. $env:TEMP\mcp_args.json
#      '{"action":"get","types":["error"],"count":20}' | Set-Content $env:TEMP\mcp_args.json -Encoding UTF8
#   2. powershell -NoProfile -File .kiro\tools\unity_mcp_call.ps1 -Tool read_console -ArgsFile $env:TEMP\mcp_args.json
# Wynik: odpowiedź JSON z serwera. Pole result.structuredContent zawiera dane.
# Serwer: http://127.0.0.1:8080/mcp (uruchomiony przez edytor Unity z pakietem MCP for Unity).

param([string]$Tool, [string]$ArgsFile)
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$u = 'http://127.0.0.1:8080/mcp'
$acc = 'application/json, text/event-stream'

$init = @{ jsonrpc = '2.0'; id = 1; method = 'initialize'; params = @{ protocolVersion = '2025-03-26'; capabilities = @{}; clientInfo = @{ name = 'unity_mcp_call'; version = '1' } } } | ConvertTo-Json -Depth 10 -Compress
$r0 = Invoke-WebRequest -Uri $u -Method Post -ContentType 'application/json' -Headers @{ Accept = $acc } -Body $init -TimeoutSec 30 -UseBasicParsing
$sid = $r0.Headers['Mcp-Session-Id']; if ($sid -is [array]) { $sid = $sid[0] }
$h = @{ Accept = $acc; 'Mcp-Session-Id' = $sid }
$n = @{ jsonrpc = '2.0'; method = 'notifications/initialized' } | ConvertTo-Json -Compress
Invoke-WebRequest -Uri $u -Method Post -ContentType 'application/json' -Headers $h -Body $n -TimeoutSec 30 -UseBasicParsing | Out-Null

$ArgsJson = Get-Content -Raw -Path $ArgsFile -Encoding UTF8
$toolArgs = $ArgsJson | ConvertFrom-Json

$b = @{ jsonrpc = '2.0'; id = (Get-Random); method = 'tools/call'; params = @{ name = $Tool; arguments = $toolArgs } } | ConvertTo-Json -Depth 20 -Compress
$r = Invoke-WebRequest -Uri $u -Method Post -ContentType 'application/json' -Headers $h -Body $b -TimeoutSec 180 -UseBasicParsing
($r.Content -split "`n" | Where-Object { $_ -like 'data:*' } | ForEach-Object { $_.Substring(5) }) -join ''
