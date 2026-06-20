$logPath = "C:\Users\Wahid Computer\.gemini\antigravity\brain\25abd4cd-3354-409f-b164-283e6e33a761\.system_generated\logs\transcript.jsonl"
$lines = Get-Content -Path $logPath
$line = $lines[325] # index 325 is line 326
$json = ConvertFrom-Json $line
if ($json.tool_calls) {
    foreach ($tc in $json.tool_calls) {
        if ($tc.name -eq "write_to_file" -and $tc.args.TargetFile -match "Environmental_Survey_Documentation_Final.html") {
            $code = $tc.args.CodeContent
            Write-Host "CodeContent length: $($code.Length)"
            Write-Host "CodeContent (first 2000 chars):"
            Write-Host $code.Substring(0, [Math]::Min(2000, $code.Length))
        }
    }
} else {
    Write-Host "No tool calls found on line 326."
}
