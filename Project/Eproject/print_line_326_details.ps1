$txt = Get-Content -Path "c:\Users\Wahid Computer\source\repos\Eproject\line_326.txt" -Raw
$json = ConvertFrom-Json $txt
Write-Host "Keys in JSON: $($json.PSObject.Properties.Name -join ', ')"
Write-Host "Tool calls count: $($json.tool_calls.Count)"
foreach ($tc in $json.tool_calls) {
    Write-Host "Tool Name: $($tc.name)"
    foreach ($arg in $tc.args.PSObject.Properties) {
        Write-Host "  $($arg.Name) length = $($arg.Value.ToString().Length)"
        if ($arg.Name -eq "CodeContent") {
            # Show first 100 and last 100 characters of CodeContent
            $cc = $arg.Value.ToString()
            Write-Host "  CodeContent Start: $($cc.Substring(0, [Math]::Min(100, $cc.Length)))"
            Write-Host "  CodeContent End: $($cc.Substring([Math]::Max(0, $cc.Length - 100)))"
        }
    }
}
