$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$lines = Get-Content -Path $logPath
for ($i = 0; $i -lt $lines.Count; $i++) {
    $line = $lines[$i]
    if ($line -match 'Environmental_Survey_Documentation_Final\.html' -and $line -match '"type":"CODE_ACTION"') {
        Write-Host "Found write action at Line $($i+1)"
        Write-Host "Length: $($line.Length)"
        # Print a portion of the content
        # Write-Host $line.Substring(0, [Math]::Min(2000, $line.Length))
        
        # Let's parse JSON to get the content
        $json = ConvertFrom-Json $line
        Write-Host "JSON Type: $($json.type)"
        Write-Host "JSON Status: $($json.status)"
        Write-Host "Content (first 2000 chars):"
        if ($json.content) {
            Write-Host $json.content.Substring(0, [Math]::Min(2000, $json.content.Length))
        }
    }
}
