$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$lines = Get-Content -Path $logPath
for ($i = 0; $i -lt $lines.Count; $i++) {
    $line = $lines[$i]
    if ($line -match '"TargetFile"' -and $line -notmatch 'find_writes|find_saveas|inspect_') {
        # Find where TargetFile is in the line
        $idx = $line.IndexOf('"TargetFile"')
        $start = [Math]::Max(0, $idx - 50)
        $len = [Math]::Min($line.Length - $start, 300)
        $sub = $line.Substring($start, $len)
        Write-Host "Line $($i+1): $sub"
    }
}
