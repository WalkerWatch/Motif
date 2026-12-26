Add-Type -AssemblyName System.Drawing
$b=[Drawing.Bitmap]::new(512,512)
$g=[Drawing.Graphics]::FromImage($b)
$g.SmoothingMode='AntiAlias'
function Ink($c){[Drawing.ColorTranslator]::FromHtml("#"+$c)}
$path=[Drawing.Drawing2D.GraphicsPath]::new()
$path.AddArc(0,0,212,212,180,90);$path.AddArc(299,0,212,212,270,90);$path.AddArc(299,299,212,212,0,90);$path.AddArc(0,299,212,212,90,90);$path.CloseFigure()
$bg=[Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.Point]::new(0,0),[Drawing.Point]::new(520,520),(Ink '402967'),(Ink '141427'))
$g.FillPath($bg,$path)
$purple=[Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.Point]::new(56,352),[Drawing.Point]::new(408,100),(Ink 'A681FF'),(Ink 'EDD9FF'))
$mint=[Drawing.SolidBrush]::new((Ink '68F0DB'))
function Fill-LogoShape($brush,[int[]]$xy){
 $points=for($i=0;$i -lt $xy.Length;$i+=2){[Drawing.Point]::new($xy[$i],$xy[$i+1])}
 $g.FillPolygon($brush,[Drawing.Point[]]$points)
}
Fill-LogoShape $purple @(48,366,198,120,256,203,379,119,440,119,415,227,345,240,352,211,242,298,192,232,114,366)
Fill-LogoShape $mint @(274,54,317,97,274,140,231,97)
Fill-LogoShape $mint @(322,269,450,245,450,383,422,383,422,293,350,307,350,402,322,402)
foreach($point in @(@(302,401),@(402,382))){
 $g.TranslateTransform($point[0],$point[1]);$g.RotateTransform(-20)
 $g.FillEllipse($mint,-49,-36,98,72);$g.ResetTransform()
}
$b.Save("$PSScriptRoot/icon.png",[Drawing.Imaging.ImageFormat]::Png)
$purple.Dispose();$mint.Dispose();$bg.Dispose();$path.Dispose();$g.Dispose();$b.Dispose()
