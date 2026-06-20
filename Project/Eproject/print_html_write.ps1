$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$lines = Get-Content -Path $logPath
# Write-Host $lines[325] # 0-indexed line 326 is index 325
Write-Host "Length of line 326: $($lines[325].Length)"
Write-Host "Sub of line 326 (first 1000):"
Write-Host $lines[325].Substring(0, [Math]::Min(1000, $lines[325].Length))
