# Stop any existing dotnet processes
Get-Process dotnet -ErrorAction SilentlyContinue | ForEach-Object { Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue }

# Start the application
$proc = Start-Process -FilePath 'dotnet' -ArgumentList 'run','--project','BibliotecaSERONWeb/BibliotecaSERONWeb.csproj','--urls','http://localhost:5000' -PassThru

# Wait loop for server
$maxAttempts =30
$attempt =0
$response = $null
while ($attempt -lt $maxAttempts) {
 Start-Sleep -Seconds 1
 try {
 $response = Invoke-WebRequest -Uri 'http://localhost:5000' -UseBasicParsing -TimeoutSec5
 break
 } catch {
 $attempt = $attempt +1
 }
}

if ($response -ne $null) {
 Write-Output ('STATUS:' + $response.StatusCode)
 Write-Output ('LENGTH:' + $response.Content.Length)
 $snippet = $response.Content.Substring(0,[Math]::Min(4000,$response.Content.Length))
 Write-Output 'SNIPPET_START'
 Write-Output $snippet
 Write-Output 'SNIPPET_END'
} else {
 Write-Output 'ERROR: server did not respond'
}

# Stop the process
if ($proc -and $proc.Id) {
 Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
}
