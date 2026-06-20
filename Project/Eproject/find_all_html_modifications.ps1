$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$lines = Get-Content -Path $logPath
for ($i = 0; $i -lt $lines.Count; $i++) {
    $line = $lines[$i]
    if ($line -match 'Environmental_Survey_Documentation_Final\.html') {
        # Check what tool it was
        $tool = "unknown"
        if ($line -match '"name"\s*:\s*"([^"]+)"') {
            $tool = $Matches[1]
        }
        Write-Host "Line $($i+1): Type=$tool"
    }
}
