param(
    [Parameter(Mandatory)][string]$Artwork,
    [Parameter(Mandatory)][string]$Identity,
    [Parameter(Mandatory)][string]$Output
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$name, $version = Get-Content -Encoding UTF8 -LiteralPath $Identity
$image = [Drawing.Image]::FromFile([IO.Path]::GetFullPath($Artwork))
$canvas = [Drawing.Bitmap]::new(940, 400)
$graphics = [Drawing.Graphics]::FromImage($canvas)
$title = [Drawing.Font]::new('Segoe UI Semibold', 47, [Drawing.GraphicsUnit]::Pixel)
$small = [Drawing.Font]::new('Segoe UI', 17, [Drawing.GraphicsUnit]::Pixel)
$text = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#FAF0E3'))
$subtle = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#DAC5AD'))
$accent = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#DB954D'))

try {
    $graphics.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $graphics.TextRenderingHint = [Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    $graphics.DrawImage($image, 0, 0, $canvas.Width, $canvas.Height)

    $titleWidth = $graphics.MeasureString($name, $title).Width
    if ($titleWidth -gt 340) {
        $size = $title.Size * 340 / $titleWidth
        $title.Dispose()
        $title = [Drawing.Font]::new('Segoe UI Semibold', $size, [Drawing.GraphicsUnit]::Pixel)
    }

    $graphics.FillRectangle($accent, 49, 142, 36, 2)
    $graphics.DrawString($name, $title, $text, 42, 159)
    $graphics.DrawString($version, $small, $subtle, 47, 229)
    $jpeg = [Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() |
        Where-Object MimeType -eq 'image/jpeg'
    $encoder = [Drawing.Imaging.EncoderParameters]::new(1)
    try {
        $encoder.Param[0] = [Drawing.Imaging.EncoderParameter]::new([Drawing.Imaging.Encoder]::Quality, [long]93)
        $canvas.Save([IO.Path]::GetFullPath($Output), $jpeg, $encoder)
    } finally {
        $encoder.Dispose()
    }
} finally {
    foreach ($resource in @($graphics, $canvas, $image, $title, $small, $text, $subtle, $accent)) {
        $resource.Dispose()
    }
}
