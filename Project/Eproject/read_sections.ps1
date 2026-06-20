$html = Get-Content -Path "C:\Users\Wahid Computer\Desktop\care_design.html" -Raw
# Find all paragraphs or headings that look like chapter headings
$matches = [regex]::Matches($html, "<p[^>]*>.*?h1.*?</p>|<h[12][^>]*>.*?</h[12]>|<p[^>]*>\s*<b>\s*\d+\.\s*.*?</p>")
Write-Host "Total matches: $($matches.Count)"
for ($i = 0; $i -lt [Math]::Min(50, $matches.Count); $i++) {
    Write-Host "$i : $($matches[$i].Value.Trim())"
}
