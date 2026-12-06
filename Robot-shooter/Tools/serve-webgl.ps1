param([string]$Root = (Join-Path $PSScriptRoot '..\Builds\WebGL'), [int]$Port = 8088)
$ErrorActionPreference = 'Stop'
$webRoot = (Resolve-Path -LiteralPath $Root).Path.TrimEnd('\')
if (!(Test-Path -LiteralPath (Join-Path $webRoot 'index.html'))) { throw 'Build WebGL successfully before opening the preview.' }
$mime = @{'.html'='text/html; charset=utf-8'; '.js'='application/javascript'; '.wasm'='application/wasm'; '.png'='image/png'; '.json'='application/json'; '.css'='text/css'}
$listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, $Port)
$listener.Start()
Write-Host "Local WebGL review: http://127.0.0.1:$Port/"
try {
    while ($true) {
        $client = $listener.AcceptTcpClient()
        try {
            $client.ReceiveTimeout = 5000; $client.SendTimeout = 15000
            $stream = $client.GetStream()
            $reader = [IO.StreamReader]::new($stream, [Text.Encoding]::ASCII, $false, 1024, $true)
            $request = $reader.ReadLine()
            if (!$request) { continue }
            while ($reader.ReadLine()) { }
            $parts = $request.Split(' ')
            $status = '200 OK'; $type = 'application/octet-stream'
            $body = [byte[]]@()
            if ($parts.Length -lt 2 -or $parts[0] -ne 'GET') {
                $status = '405 Method Not Allowed'
            } else {
                $uri = [Uri]::new('http://127.0.0.1' + $parts[1])
                $relative = [Uri]::UnescapeDataString($uri.AbsolutePath).TrimStart('/').Replace('/', '\')
                $file = [IO.Path]::GetFullPath([IO.Path]::Combine($webRoot, $relative))
                if ($file -ne $webRoot -and !$file.StartsWith($webRoot + '\', [StringComparison]::OrdinalIgnoreCase)) {
                    $status = '403 Forbidden'
                } else {
                    if ([IO.Directory]::Exists($file)) { $file = Join-Path $file 'index.html' }
                    if ([IO.File]::Exists($file)) {
                        $body = [IO.File]::ReadAllBytes($file)
                        $extension = [IO.Path]::GetExtension($file)
                        if ($mime.ContainsKey($extension)) { $type = $mime[$extension] }
                    } else { $status = '404 Not Found' }
                }
            }
            $header = [Text.Encoding]::ASCII.GetBytes("HTTP/1.1 $status`r`nContent-Type: $type`r`nContent-Length: $($body.Length)`r`nCache-Control: no-store`r`nConnection: close`r`n`r`n")
            $stream.Write($header, 0, $header.Length)
            if ($body.Length) { $stream.Write($body, 0, $body.Length) }
            $stream.Flush()
        } catch { Write-Verbose $_.Exception.Message }
        finally { $client.Close() }
    }
} finally { $listener.Stop() }
