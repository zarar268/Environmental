$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$matches = Select-String -Path $logPath -Pattern '"TargetFile"'
Write-Host "Total TargetFile occurrences: $($matches.Count)"
foreach ($m in $matches) {
    if ($m.Line -match '"TargetFile"\s*:\s*"([^"]+)"') {
        $path = $Matches[1]
        if ($path -notmatch 'find_writes|find_saveas|inspect_') {
            Write-Host "Line $($m.LineNumber): $path"
        }
    }
}
