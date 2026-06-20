$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$lines = Get-Content -Path $logPath
for ($i = 310; $i -lt 335; $i++) {
    Write-Host "--- Line $($i+1) ---"
    Write-Host $lines[$i]
}
