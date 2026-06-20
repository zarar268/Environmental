$word = New-Object -ComObject Word.Application
$word.Visible = $false
try {
    $doc = $word.Documents.Open("C:\Users\Wahid Computer\Desktop\Environmental_Survey_Documentation_Final.docx", $false, $true)
    Write-Host "Total Paragraphs: $($doc.Paragraphs.Count)"
    
    # Print the first 100 paragraphs to see headings and content outline
    $headings = @()
    for ($i = 1; $i -le $doc.Paragraphs.Count; $i++) {
        $p = $doc.Paragraphs.Item($i)
        $text = $p.Range.Text.Trim()
        $style = $p.Style.NameLocal
        if ($text -and ($style -match "Heading" -or $text.Length -lt 100 -and ($text -match "^\d+\." -or $text -match "Table of Contents" -or $text -match "Certificate" -or $text -match "Task Sheet" -or $text -match "Project Plan"))) {
            $headings += "$i ($style): $text"
        }
    }
    Write-Host "Headings / Structural elements found:"
    $headings | Out-String
} catch {
    Write-Error $_
} finally {
    if ($doc) { $doc.Close($false) }
    $word.Quit()
}
