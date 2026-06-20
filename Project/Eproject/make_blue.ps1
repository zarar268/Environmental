Add-Type -AssemblyName System.Drawing

function Swap-RedBlue ($path, $outPath) {
    $img = [System.Drawing.Image]::FromFile($path)
    $bmp = New-Object System.Drawing.Bitmap($img.Width, $img.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bmp)
    
    $colorMatrix = New-Object System.Drawing.Imaging.ColorMatrix
    $colorMatrix.Matrix00 = 0
    $colorMatrix.Matrix02 = 1
    $colorMatrix.Matrix20 = 1
    $colorMatrix.Matrix22 = 0
    $colorMatrix.Matrix11 = 1
    $colorMatrix.Matrix33 = 1
    $colorMatrix.Matrix44 = 1
    
    $imageAttributes = New-Object System.Drawing.Imaging.ImageAttributes
    $imageAttributes.SetColorMatrix($colorMatrix)
    
    $rect = New-Object System.Drawing.Rectangle(0, 0, $img.Width, $img.Height)
    $graphics.DrawImage($img, $rect, 0, 0, $img.Width, $img.Height, [System.Drawing.GraphicsUnit]::Pixel, $imageAttributes)
    
    $bmp.Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png)
    
    $graphics.Dispose()
    $bmp.Dispose()
    $img.Dispose()
}

Write-Host "Creating blue banners..."
$images = @("image1.png", "image2.png", "image3.png", "image5.png")
foreach ($i in $images) {
    Swap-RedBlue ".\original_care\word\media\$i" ".\blue_$i"
}

Write-Host "Unzipping current final doc..."
Copy-Item "C:\Users\Wahid Computer\Desktop\Environmental_Survey_Documentation_Final.docx" ".\temp_final.zip" -Force
Expand-Archive -Path ".\temp_final.zip" -DestinationPath ".\doc_final" -Force

Write-Host "Replacing images..."
foreach ($i in $images) {
    Copy-Item ".\blue_$i" ".\doc_final\word\media\$i" -Force
}

Write-Host "Repackaging doc..."
Compress-Archive -Path ".\doc_final\*" -DestinationPath ".\Environmental_Survey_Documentation_Final.zip" -Force
Rename-Item ".\Environmental_Survey_Documentation_Final.zip" "Environmental_Survey_Documentation_Final.docx" -Force
Copy-Item ".\Environmental_Survey_Documentation_Final.docx" "C:\Users\Wahid Computer\Desktop\Environmental_Survey_Documentation_Final.docx" -Force

Write-Host "Changing text color to Blue in Word..."
$word = New-Object -ComObject Word.Application
$word.Visible = $false
try {
    $doc = $word.Documents.Open("C:\Users\Wahid Computer\Desktop\Environmental_Survey_Documentation_Final.docx")
    $selection = $word.Selection
    $selection.HomeKey(6) | Out-Null
    $find = $selection.Find
    $find.ClearFormatting()
    $find.Text = "ENVIRONMENTAL"
    if ($find.Execute()) {
        $selection.Font.Color = 8388608 # wdColorDarkBlue
        Write-Host "Color updated!"
    }
    $doc.Save()
    Write-Host "Saved successfully!"
} catch {
    Write-Error $_
} finally {
    if ($doc) { $doc.Close(0) }
    $word.Quit()
}

Write-Host "Cleaning up..."
Remove-Item .\temp_final.zip -Force
Remove-Item .\Environmental_Survey_Documentation_Final.docx -Force
Remove-Item .\doc_final -Recurse -Force
foreach ($i in $images) { Remove-Item ".\blue_$i" -Force }
Remove-Item .\original_care.zip -Force
Remove-Item .\original_care -Recurse -Force
