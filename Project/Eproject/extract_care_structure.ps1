$html = Get-Content -Path "C:\Users\Wahid Computer\Desktop\care_design.html" -Raw

# Replace common entities
$html = $html -replace '&nbsp;', ' '
$html = $html -replace '&amp;', '&'
$html = $html -replace '&quot;', '"'

# Match paragraph and heading tags and extract their inner text
$matches = [regex]::Matches($html, "<(p|h1|h2|h3|td)[^>]*>(.*?)</\1>", [System.Text.RegularExpressions.RegexOptions]::Singleline)

$out = @()
$paraIdx = 1
foreach ($m in $matches) {
    $tag = $m.Groups[1].Value
    $innerHtml = $m.Groups[2].Value
    
    # Strip HTML tags
    $text = [regex]::Replace($innerHtml, "<[^>]+>", "").Trim()
    
    # Check if there is an image in the inner HTML
    $imgMatches = [regex]::Matches($innerHtml, "<img[^>]+src=`"([^`"]+)`"[^>]*>")
    $imgList = @()
    foreach ($im in $imgMatches) {
        $imgList += "[IMAGE: $($im.Groups[1].Value)]"
    }
    
    $imgStr = if ($imgList.Count -gt 0) { " " + ($imgList -join " ") } else { "" }
    
    if ($text -or $imgStr) {
        $out += "$paraIdx ($tag): $text$imgStr"
        $paraIdx++
    }
}

$out | Out-File -FilePath "C:\Users\Wahid Computer\Desktop\care_structure.txt" -Encoding utf8
Write-Host "Wrote care structure to C:\Users\Wahid Computer\Desktop\care_structure.txt"
