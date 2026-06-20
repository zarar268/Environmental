$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$matches = Select-String -Path $logPath -Pattern "SaveAs"
Write-Host "Total SaveAs occurrences: $($matches.Count)"
foreach ($m in $matches | Select-Object -Last 5) {
    Write-Host "Line $($m.LineNumber): $($m.Line)"
}
