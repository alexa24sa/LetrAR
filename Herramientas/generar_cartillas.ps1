<#
.SYNOPSIS
Genera las cartillas de LetrAR (las sílabas están en Herramientas\silabas.txt, una por renglón).
Entradas: ninguna (la lista de sílabas está abajo).
Salidas: Assets\LetrAR\Resources\Cartillas\<SILABA>.png (imagen que usa Vuforia como Image Target)
         Cartillas_Imprimibles\Hoja_N.png (hojas A4 a 300 ppp, 4 cartillas de 9 x 12 cm por hoja)
#>
Add-Type -AssemblyName System.Drawing

$raiz = Split-Path -Parent $PSScriptRoot
$salidaTargets = Join-Path $raiz "Assets\LetrAR\Resources\Cartillas"
$salidaHojas = Join-Path $raiz "Cartillas_Imprimibles"
New-Item -ItemType Directory -Force $salidaTargets, $salidaHojas | Out-Null

# El orden importa: cada cartilla usa una semilla según su lugar en la lista, así las que ya se
# imprimieron no cambian al agregar cartillas nuevas al final.
$silabas = @(Get-Content (Join-Path $PSScriptRoot "silabas.txt") -Encoding UTF8 | Where-Object { $_.Trim() -ne "" } | ForEach-Object { $_.Trim() })
$colores = @(
    [System.Drawing.Color]::FromArgb(20,20,20),
    [System.Drawing.Color]::FromArgb(200,30,40),
    [System.Drawing.Color]::FromArgb(20,90,200),
    [System.Drawing.Color]::FromArgb(240,170,0),
    [System.Drawing.Color]::FromArgb(0,140,70)
)

$ancho = 1063; $alto = 1417

function New-Cartilla([string]$silaba, [int]$semilla) {
    $bmp = New-Object System.Drawing.Bitmap $ancho, $alto
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'
    $g.TextRenderingHint = 'AntiAliasGridFit'
    $g.Clear([System.Drawing.Color]::White)
    $rnd = New-Object System.Random $semilla

    for ($k = 0; $k -lt 140; $k++) {
        $c = $colores[$rnd.Next($colores.Count)]
        $pincel = New-Object System.Drawing.SolidBrush $c
        $x = $rnd.Next(30, $ancho - 30); $y = $rnd.Next(30, $alto - 30)
        $t = $rnd.Next(18, 90)
        switch ($rnd.Next(3)) {
            0 {
                $p = @(
                    (New-Object System.Drawing.PointF ($x + $rnd.Next(-$t,$t)), ($y + $rnd.Next(-$t,$t))),
                    (New-Object System.Drawing.PointF ($x + $rnd.Next(-$t,$t)), ($y + $rnd.Next(-$t,$t))),
                    (New-Object System.Drawing.PointF ($x + $rnd.Next(-$t,$t)), ($y + $rnd.Next(-$t,$t)))
                )
                $g.FillPolygon($pincel, $p)
            }
            1 { $g.FillRectangle($pincel, $x, $y, $t, [int]($t * (0.3 + $rnd.NextDouble()))) }
            2 { $g.FillEllipse($pincel, $x, $y, $t, $t) }
        }
        $pincel.Dispose()
    }

    $caja = New-Object System.Drawing.Rectangle 130, 380, ($ancho - 260), 660
    $g.FillRectangle([System.Drawing.Brushes]::White, $caja)
    $lapiz = New-Object System.Drawing.Pen ([System.Drawing.Color]::Black), 14
    $g.DrawRectangle($lapiz, $caja)

    $tam = if ($silaba.Length -eq 1) { 400 } elseif ($silaba.Length -eq 2) { 300 } else { 230 }
    $fuente = New-Object System.Drawing.Font "Arial Black", $tam, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
    $formato = New-Object System.Drawing.StringFormat
    $formato.Alignment = 'Center'; $formato.LineAlignment = 'Center'
    $g.DrawString($silaba, $fuente, [System.Drawing.Brushes]::Black, (New-Object System.Drawing.RectangleF $caja.X, ($caja.Y + 20), $caja.Width, $caja.Height), $formato)

    $borde = New-Object System.Drawing.Pen ([System.Drawing.Color]::Black), 40
    $g.DrawRectangle($borde, 20, 20, $ancho - 40, $alto - 40)
    $g.Dispose()
    return $bmp
}

# Se dibuja hoja por hoja (4 cartillas) para no tener 100 imágenes grandes en memoria.
$hojaAncho = 2480; $hojaAlto = 3508
$margenX = [int](($hojaAncho - 2 * $ancho) / 3); $margenY = [int](($hojaAlto - 2 * $alto) / 3)
$pagina = 1
for ($i = 0; $i -lt $silabas.Count; $i += 4) {
    $hoja = New-Object System.Drawing.Bitmap $hojaAncho, $hojaAlto
    $hoja.SetResolution(300, 300)
    $g = [System.Drawing.Graphics]::FromImage($hoja)
    $g.Clear([System.Drawing.Color]::White)
    for ($j = 0; $j -lt 4 -and ($i + $j) -lt $silabas.Count; $j++) {
        $k = $i + $j
        $bmp = New-Cartilla ($silabas[$k] -split '_')[0] (1000 + $k * 37)
        $chica = New-Object System.Drawing.Bitmap $bmp, 600, 800
        $chica.Save((Join-Path $salidaTargets "$($silabas[$k]).png"), [System.Drawing.Imaging.ImageFormat]::Png)
        $chica.Dispose()
        $col = $j % 2; $fila = [math]::Floor($j / 2)
        $x = $margenX + $col * ($ancho + $margenX); $y = $margenY + $fila * ($alto + $margenY)
        $g.DrawImage($bmp, $x, $y, $ancho, $alto)
        $bmp.Dispose()
        $guia = New-Object System.Drawing.Pen ([System.Drawing.Color]::LightGray), 2
        $guia.DashStyle = 'Dash'
        $g.DrawRectangle($guia, $x - 15, $y - 15, $ancho + 30, $alto + 30)
    }
    $g.Dispose()
    $hoja.Save((Join-Path $salidaHojas "Hoja_$pagina.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $hoja.Dispose()
    $pagina++
}
"Cartillas: $($silabas.Count). Hojas: $($pagina - 1)."
