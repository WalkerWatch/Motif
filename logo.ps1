Add-Type -AssemblyName System.Drawing
$b=[Drawing.Bitmap]::new(512,512)
$g=[Drawing.Graphics]::FromImage($b)
$g.SmoothingMode='AntiAlias'
function Ink($c){[Drawing.ColorTranslator]::FromHtml("#"+$c)}
$path=[Drawing.Drawing2D.GraphicsPath]::new()
$path.AddArc(0,0,212,212,180,90);$path.AddArc(299,0,212,212,270,90);$path.AddArc(299,299,212,212,0,90);$path.AddArc(0,299,212,212,90,90);$path.CloseFigure()
$bg=[Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.Point]::new(0,0),[Drawing.Point]::new(520,520),(Ink '402967'),(Ink '141427'))
$g.FillPath($bg,$path)
$pen=[Drawing.Pen]::new((Ink 'C8A5FF'),54)
$pen.StartCap='Round';$pen.EndCap='Round';$pen.LineJoin='Round'
$g.DrawLines($pen,[Drawing.Point[]]@([Drawing.Point]::new(90,356),[Drawing.Point]::new(144,135),[Drawing.Point]::new(230,282),[Drawing.Point]::new(390,111),[Drawing.Point]::new(339,348)))
$g.TranslateTransform(301,362);$g.RotateTransform(-25)
$g.FillEllipse([Drawing.SolidBrush]::new((Ink '68F0DB')),-70,-47,140,94);$g.ResetTransform()
$g.FillPolygon([Drawing.SolidBrush]::new((Ink '68F0DB')),[Drawing.Point[]]@([Drawing.Point]::new(258,61),[Drawing.Point]::new(271,98),[Drawing.Point]::new(307,111),[Drawing.Point]::new(271,124),[Drawing.Point]::new(258,161),[Drawing.Point]::new(245,124),[Drawing.Point]::new(209,111),[Drawing.Point]::new(245,98)))
$b.Save("$pwd/icon.png",[Drawing.Imaging.ImageFormat]::Png)
$g.Dispose();$b.Dispose()

