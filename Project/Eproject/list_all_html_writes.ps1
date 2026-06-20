$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$lines = Get-Content -Path $logPath
for ($i = 0; $i -lt $lines.Count; $i++) {
    $line = $lines[$i]
    if ($line -match '"write_to_file"' -and $line -match 'Environmental_Survey_Documentation_Final\.html') {
        $json = ConvertFrom-Json $line
        foreach ($tc in $json.tool_calls) {
            if ($tc.name -eq "write_to_file" -and $tc.args.TargetFile -match "Environmental_Survey_Documentation_Final.html") {
                Write-Host "Line $($i+1): step_index=$($json.step_index), content length=$($tc.args.CodeContent.Length)"
            }
        }
    }
}
