$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$lines = Get-Content -Path $logPath
$lines[325] | Out-File -FilePath "c:\Users\Wahid Computer\source\repos\Eproject\line_326.txt" -Encoding utf8
Write-Host "Wrote line 326 to line_326.txt"
