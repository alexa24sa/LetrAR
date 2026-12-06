<#
.SYNOPSIS
Genera los íconos de la interfaz sin texto de LetrAR.
Entradas: ninguna.
Salidas: Assets\LetrAR\Resources\Iconos\<nombre>.png (512 x 512, fondo transparente).
#>
Add-Type -AssemblyName System.Drawing
$raiz = Split-Path -Parent $PSScriptRoot
$salida = Join-Path $raiz "Assets\LetrAR\Resources\Iconos"
New-Item -ItemType Directory -Force $salida | Out-Null

function New-Lienzo { $b = New-Object System.Drawing.Bitmap 512,512; $g=[System.Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.Clear([System.Drawing.Color]::Transparent); return @($b,$g) }
function Pincel($r,$g,$b){ New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb($r,$g,$b)) }
function Lapiz($r,$g,$b,$w){ $p = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb($r,$g,$b)), $w; $p.StartCap='Round'; $p.EndCap='Round'; $p.LineJoin='Round'; return $p }
function Save-Icono($par,$nombre){ $par[1].Dispose(); $par[0].Save((Join-Path $salida "$nombre.png"),[System.Drawing.Imaging.ImageFormat]::Png); $par[0].Dispose() }
$blanco = Pincel 255 255 255

# Cartillas: dos tarjetas con figura
$c = New-Lienzo; $g = $c[1]
$g.FillRectangle((Pincel 240 170 0), 60, 110, 230, 320)
$g.FillRectangle((Pincel 20 90 200), 220, 80, 230, 320)
$g.FillEllipse($blanco, 275, 160, 120, 120)
$g.FillPolygon($blanco, @((New-Object System.Drawing.Point 255,360),(New-Object System.Drawing.Point 335,290),(New-Object System.Drawing.Point 415,360)))
Save-Icono $c "cartillas"

# Lee tu mundo: cámara
$c = New-Lienzo; $g = $c[1]
$g.FillRectangle((Pincel 200 30 40), 50, 150, 412, 270)
$g.FillRectangle((Pincel 200 30 40), 180, 100, 150, 70)
$g.FillEllipse($blanco, 166, 195, 180, 180)
$g.FillEllipse((Pincel 200 30 40), 206, 235, 100, 100)
Save-Icono $c "mundo"

# Juego: mano tocando estrella
$c = New-Lienzo; $g = $c[1]
$pts = @(); for($i=0;$i -lt 10;$i++){ $r = if($i%2 -eq 0){210}else{90}; $a = -[math]::PI/2 + $i*[math]::PI/5; $pts += New-Object System.Drawing.PointF (256+$r*[math]::Cos($a)), (266+$r*[math]::Sin($a)) }
$g.FillPolygon((Pincel 0 140 70), $pts)
Save-Icono $c "juego"

# Modo lector: letrero que habla (letrero con renglones + ondas de sonido)
$c = New-Lienzo; $g = $c[1]
$morado = Pincel 110 50 170
$g.FillRectangle($morado, 30, 120, 330, 230)
$g.FillRectangle($morado, 180, 350, 30, 110)
$g.FillRectangle($blanco, 60, 150, 270, 170)
$l = Lapiz 110 50 170 26; $g.DrawLine($l, 95, 195, 295, 195); $g.DrawLine($l, 95, 240, 255, 240); $g.DrawLine($l, 95, 285, 215, 285)
$l = Lapiz 110 50 170 26; $g.DrawArc($l, 330, 165, 80, 140, -60, 120); $g.DrawArc($l, 330, 115, 150, 240, -60, 120)
Save-Icono $c "lector"

# Regresar: flecha
$c = New-Lienzo; $g = $c[1]
$g.FillEllipse((Pincel 60 60 60), 16, 16, 480, 480)
$l = Lapiz 255 255 255 56; $g.DrawLine($l, 380, 256, 150, 256); $g.DrawLine($l, 240, 150, 140, 256); $g.DrawLine($l, 240, 362, 140, 256)
Save-Icono $c "regresar"

# Repetir voz: bocina
$c = New-Lienzo; $g = $c[1]
$g.FillEllipse((Pincel 20 90 200), 16, 16, 480, 480)
$g.FillPolygon($blanco, @((New-Object System.Drawing.Point 110,200),(New-Object System.Drawing.Point 180,200),(New-Object System.Drawing.Point 270,120),(New-Object System.Drawing.Point 270,392),(New-Object System.Drawing.Point 180,312),(New-Object System.Drawing.Point 110,312)))
$l = Lapiz 255 255 255 26; $g.DrawArc($l, 250, 180, 110, 152, -60, 120); $g.DrawArc($l, 230, 130, 190, 252, -60, 120)
Save-Icono $c "voz"

# Progreso: trofeo
$c = New-Lienzo; $g = $c[1]
$oro = Pincel 240 170 0
$g.FillPie($oro, 120, 0, 272, 320, 0, 180)
$g.FillRectangle($oro, 236, 300, 40, 90); $g.FillRectangle($oro, 160, 390, 192, 60)
$l = Lapiz 240 170 0 28; $g.DrawArc($l, 60, 150, 120, 120, 90, 180); $g.DrawArc($l, 332, 150, 120, 120, 270, 180)
Save-Icono $c "progreso"

# Bien / mal (sin texto)
$c = New-Lienzo; $g = $c[1]; $g.FillEllipse((Pincel 0 140 70), 16,16,480,480); $l = Lapiz 255 255 255 60; $g.DrawLines($l, @((New-Object System.Drawing.Point 130,270),(New-Object System.Drawing.Point 220,360),(New-Object System.Drawing.Point 390,170))); Save-Icono $c "bien"
$c = New-Lienzo; $g = $c[1]; $g.FillEllipse((Pincel 240 170 0), 16,16,480,480); $l = Lapiz 255 255 255 60; $g.DrawArc($l, 150, 130, 212, 212, 200, 250); $g.DrawLine($l, 256, 340, 256, 345); Save-Icono $c "otra_vez"

# Foto (modo sin AR / capturar)
$c = New-Lienzo; $g = $c[1]; $g.FillEllipse((Pincel 255 255 255), 16,16,480,480); $g.FillEllipse((Pincel 200 30 40), 76,76,360,360); Save-Icono $c "capturar"
"Iconos listos en $salida"
