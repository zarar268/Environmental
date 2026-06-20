$word = New-Object -ComObject Word.Application
$word.Visible = $false
try {
    $doc = $word.Documents.Open("C:\Users\Wahid Computer\Desktop\Environmental_Survey_Documentation_Final.docx", $false, $true)
    for ($i = 1; $i -le [Math]::Min(120, $doc.Paragraphs.Count); $i++) {
        $p = $doc.Paragraphs.Item($i)
        $text = $p.Range.Text.Trim()
        if ($text) {
            Write-Host "$i : $text"
        }
    }
} catch {
    Write-Error $_
} finally {
    if ($doc) { $doc.Close($false) }
    $word.Quit()
}
