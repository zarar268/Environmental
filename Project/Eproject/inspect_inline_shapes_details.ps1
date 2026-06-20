$word = New-Object -ComObject Word.Application
$word.Visible = $false
try {
    $doc = $word.Documents.Open("C:\Users\Wahid Computer\Desktop\Environmental_Survey_Documentation_Final.docx", $false, $true)
    for ($i = 1; $i -le $doc.InlineShapes.Count; $i++) {
        $shape = $doc.InlineShapes.Item($i)
        Write-Host "Shape $i :"
        Write-Host "  Type: $($shape.Type)"
        Write-Host "  Width: $($shape.Width)"
        Write-Host "  Height: $($shape.Height)"
        Write-Host "  AlternativeText: $($shape.AlternativeText)"
        Write-Host "  Title: $($shape.Title)"
    }
} catch {
    Write-Error $_
} finally {
    if ($doc) { $doc.Close($false) }
    $word.Quit()
}
