$word = New-Object -ComObject Word.Application
$word.Visible = $false
try {
    $doc = $word.Documents.Open("C:\Users\Wahid Computer\Desktop\Environmental_Survey_Documentation_Final.docx", $false, $true)
    Write-Host "Doc Page Count: $($doc.ComputeStatistics(2))"
    $text = $doc.Content.Text
    Write-Host "Contains ENVIRONMENTAL: $($text.Contains('ENVIRONMENTAL'))"
    Write-Host "Contains CARE: $($text.Contains('CARE'))"
    Write-Host "Contains 29-Apr-2026: $($text.Contains('29-Apr-2026'))"
    Write-Host "Contains Care (case insensitive): $([bool]($text -match 'Care'))"
    
    $len = [Math]::Min(1000, $text.Length)
    Write-Host "Sample Text (first 1000 chars):"
    Write-Host $text.Substring(0, $len)
} catch {
    Write-Error $_
} finally {
    if ($doc) { $doc.Close($false) }
    $word.Quit()
}
