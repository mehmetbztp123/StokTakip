# StokTakip rapor ekran goruntusu yakalayici
# Rapor\ekranlar\istek.txt dosyasini bekler. Icerik: "dosya.png|SurecDeseni"
# Desene uyan surecin en ustteki penceresini PrintWindow ile yakalar.
Add-Type @"
using System; using System.Runtime.InteropServices;
public class W {
 public delegate bool EnumProc(IntPtr h, IntPtr l);
 [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc f, IntPtr l);
 [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
 [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
 [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint f);
 [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out RECT r, int s);
 [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
}
"@
Add-Type -AssemblyName System.Drawing
[void][W]::SetProcessDPIAware()

$dir = Join-Path $PSScriptRoot '..\Rapor\ekranlar'
New-Item -ItemType Directory -Force -Path $dir | Out-Null
$dir = (Resolve-Path $dir).Path
$istek = Join-Path $dir 'istek.txt'
$sonuc = Join-Path $dir 'sonuc.txt'
$dur = Join-Path $dir 'dur.txt'
Write-Host "Ekran yakalayici calisiyor. Klasor: $dir"
Set-Content -Path $sonuc -Value "HAZIR"

function Yakala($ad, $desen, $mod) {
  $pids = @(Get-Process | Where-Object { $_.ProcessName -like $desen } | ForEach-Object { [uint32]$_.Id })
  if ($pids.Count -eq 0) { return "HATA: surec bulunamadi ($desen)" }
  $script:bulunan = [IntPtr]::Zero
  $cb = [W+EnumProc]{ param($h, $l)
    if ($script:bulunan -ne [IntPtr]::Zero) { return $true }
    $p = [uint32]0; [void][W]::GetWindowThreadProcessId($h, [ref]$p)
    if ($pids -contains $p -and [W]::IsWindowVisible($h)) {
      $r = New-Object W+RECT; [void][W]::GetWindowRect($h, [ref]$r)
      if (($r.R - $r.L) -gt 200 -and ($r.B - $r.T) -gt 120) { $script:bulunan = $h }
    }
    return $true }
  [void][W]::EnumWindows($cb, [IntPtr]::Zero)
  $h = $script:bulunan
  if ($h -eq [IntPtr]::Zero) { return "HATA: pencere bulunamadi" }
  $r = New-Object W+RECT; [void][W]::GetWindowRect($h, [ref]$r)
  $w = $r.R - $r.L; $hh = $r.B - $r.T
  if ($mod -eq 'ekran') {
    $e = New-Object W+RECT
    if ([W]::DwmGetWindowAttribute($h, 9, [ref]$e, 16) -ne 0) { $e = $r }
    $bmp = New-Object System.Drawing.Bitmap ($e.R - $e.L), ($e.B - $e.T)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($e.L, $e.T, 0, 0, $bmp.Size); $g.Dispose()
    $yol = Join-Path $dir $ad
    $bmp.Save($yol, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
    return "OK (ekran): $ad ($($e.R - $e.L)x$($e.B - $e.T))"
  }
  $bmp = New-Object System.Drawing.Bitmap $w, $hh
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $hdc = $g.GetHdc(); [void][W]::PrintWindow($h, $hdc, 2); $g.ReleaseHdc($hdc); $g.Dispose()
  $e = New-Object W+RECT
  if ([W]::DwmGetWindowAttribute($h, 9, [ref]$e, 16) -eq 0) {
    $rect = New-Object System.Drawing.Rectangle ($e.L - $r.L), ($e.T - $r.T), ($e.R - $e.L), ($e.B - $e.T)
    if ($rect.Width -gt 0 -and $rect.Height -gt 0 -and $rect.Right -le $w -and $rect.Bottom -le $hh) {
      $k = $bmp.Clone($rect, $bmp.PixelFormat); $bmp.Dispose(); $bmp = $k }
  }
  $yol = Join-Path $dir $ad
  $bmp.Save($yol, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
  return "OK: $ad ($($w)x$($hh))"
}

# Desene uyan surecin penceresi ondeyken ekrandan yakalar; yalnizca goruntu degisince kaydeder.
function Izle($desen, $onek, $sure, $ust) {
  $md5 = [System.Security.Cryptography.MD5]::Create()
  $son = ''; $n = 0; $bitis = (Get-Date).AddSeconds($sure); $goruldu = $false
  while ((Get-Date) -lt $bitis) {
    $pids = @(Get-Process | Where-Object { $_.ProcessName -like $desen } | ForEach-Object { [uint32]$_.Id })
    if ($pids.Count -eq 0) { if ($goruldu) { break } else { Start-Sleep -Milliseconds 300; continue } }
    $goruldu = $true
    $h = [W]::GetForegroundWindow(); $p = [uint32]0; [void][W]::GetWindowThreadProcessId($h, [ref]$p)
    if ($ust -eq 'ust' -and -not ($pids -contains $p)) {
      # On planda olmasa da surecin en ustteki penceresini al (acilis ekrani icin)
      $script:bulunan = [IntPtr]::Zero
      $cb = [W+EnumProc]{ param($hw, $l)
        if ($script:bulunan -ne [IntPtr]::Zero) { return $true }
        $pp = [uint32]0; [void][W]::GetWindowThreadProcessId($hw, [ref]$pp)
        if ($pids -contains $pp -and [W]::IsWindowVisible($hw)) {
          $rr = New-Object W+RECT; [void][W]::GetWindowRect($hw, [ref]$rr)
          if (($rr.R - $rr.L) -gt 200 -and ($rr.B - $rr.T) -gt 120) { $script:bulunan = $hw } }
        return $true }
      [void][W]::EnumWindows($cb, [IntPtr]::Zero)
      if ($script:bulunan -ne [IntPtr]::Zero) { $h = $script:bulunan; $p = $pids[0] }
    }
    if ($pids -contains $p) {
      $e = New-Object W+RECT
      if ([W]::DwmGetWindowAttribute($h, 9, [ref]$e, 16) -ne 0) { [void][W]::GetWindowRect($h, [ref]$e) }
      $w = $e.R - $e.L; $hh = $e.B - $e.T
      if ($w -gt 200 -and $hh -gt 120) {
        $bmp = New-Object System.Drawing.Bitmap $w, $hh
        $g = [System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen($e.L, $e.T, 0, 0, $bmp.Size); $g.Dispose()
        $ms = New-Object System.IO.MemoryStream; $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
        $hash = [BitConverter]::ToString($md5.ComputeHash($ms.ToArray()))
        if ($hash -ne $son) { $n++; $son = $hash; [System.IO.File]::WriteAllBytes((Join-Path $dir ("{0}_{1:D2}.png" -f $onek, $n)), $ms.ToArray()) }
        $ms.Dispose(); $bmp.Dispose()
      }
    }
    Start-Sleep -Milliseconds 600
  }
  return "OK izleme: $onek, $n kare"
}

$bitis = (Get-Date).AddMinutes(60)
while ((Get-Date) -lt $bitis) {
  if (Test-Path $istek) {
    Start-Sleep -Milliseconds 200
    $satir = (Get-Content $istek -Raw).Trim(); Remove-Item $istek -Force
    $parca = $satir.Split('|')
    try { if ($parca[0] -eq 'IZLE') { $s = Izle $parca[1] $parca[2] ([int]$parca[3]) $parca[4] } else { $s = Yakala $parca[0] $parca[1] $parca[2] } } catch { $s = "HATA: $($_.Exception.Message)" }
    Set-Content -Path $sonuc -Value $s; Write-Host $s
  }
  if (Test-Path $dur) { Remove-Item $dur -Force; break }
  Start-Sleep -Milliseconds 300
}
