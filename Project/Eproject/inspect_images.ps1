$word = New-Object -ComObject Word.Application
$word.Visible = $false
try {
    $doc = $word.Documents.Open("C:\Users\Wahid Computer\Desktop\Environmental_Survey_Documentation_Final.docx", $false, $true)
    Write-Host "Total InlineShapes: $($doc.InlineShapes.Count)"
    for ($i = 1; $i -le $doc.InlineShapes.Count; $i++) {
        $shape = $doc.InlineShapes.Item($i)
        $linkFormat = $shape.LinkFormat
        if ($linkFormat) {
            Write-Host "Shape $i is LINKED. Source: $($linkFormat.SourceFullName)"
        } else {
            Write-Host "Shape $i is EMBEDDED."
        }
    }
} catch {
    Write-Error $_
} finally {
    if ($doc) { $doc.Close($false) }
    $word.Quit()
}
