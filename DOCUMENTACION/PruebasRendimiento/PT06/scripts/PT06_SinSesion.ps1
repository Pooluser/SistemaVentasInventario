# PT-06: evaluacion de rutas publicas y control de acceso SIN autenticacion.
# Proyecto: SistemaVentasInventario | Solo entorno QA local.
# Compatible con Windows PowerShell 5.1 y PowerShell 7.
# NO introduce credenciales, NO inicia sesion, NO cambia datos.
param(
    [string]$BaseUrl = 'http://127.0.0.1:5311',
    [string]$Salida = (Join-Path $PSScriptRoot 'evidencias')
)

$ErrorActionPreference = 'Stop'
$BaseUrl = $BaseUrl.TrimEnd('/')
if ($BaseUrl -ne 'http://127.0.0.1:5311') {
    throw 'Seguridad PT-06: esta version solo permite http://127.0.0.1:5311 (instalacion QA local).'
}
New-Item -ItemType Directory -Force -Path $Salida | Out-Null

function Obtener-Respuesta([string]$Metodo, [string]$Ruta) {
    $url = $BaseUrl + $Ruta
    $solicitud = [System.Net.HttpWebRequest][System.Net.WebRequest]::Create($url)
    $solicitud.Method = $Metodo
    $solicitud.AllowAutoRedirect = $false
    $solicitud.Timeout = 12000
    $solicitud.ReadWriteTimeout = 12000
    $solicitud.KeepAlive = $false
    $solicitud.UserAgent = 'PT06-Analisis-Seguridad-QA/1.0'
    # Cada solicitud tiene un contenedor nuevo: ninguna cookie de sesion es reutilizada.
    $solicitud.CookieContainer = New-Object System.Net.CookieContainer
    if ($Metodo -eq 'POST') {
        $solicitud.ContentType = 'application/x-www-form-urlencoded'
        $solicitud.ContentLength = 0
    }
    $reloj = [System.Diagnostics.Stopwatch]::StartNew()
    $respuesta = $null
    $errorRed = ''
    try {
        $respuesta = [System.Net.HttpWebResponse]$solicitud.GetResponse()
    }
    catch [System.Net.WebException] {
        if ($_.Exception.Response -ne $null) {
            $respuesta = [System.Net.HttpWebResponse]$_.Exception.Response
        }
        else {
            $errorRed = $_.Exception.Message
        }
    }
    $reloj.Stop()
    $estado = 0
    $destino = ''
    $cuerpo = ''
    if ($null -ne $respuesta) {
        try {
            $estado = [int]$respuesta.StatusCode
            $destino = [string]$respuesta.Headers['Location']
            $flujo = $respuesta.GetResponseStream()
            if ($null -ne $flujo) {
                $lector = New-Object System.IO.StreamReader($flujo)
                try { $cuerpo = $lector.ReadToEnd() }
                finally { $lector.Dispose() }
            }
        }
        finally { $respuesta.Dispose() }
    }
    return [pscustomobject]@{ Estado = $estado; Destino = $destino; Cuerpo = $cuerpo; Ms = $reloj.ElapsedMilliseconds; Error = $errorRed }
}

$casos = @(
    @{ ID='PT06-01'; Nombre='Login publico'; Metodo='GET'; Ruta='/Account/Login'; Tipo='publica'; Esperado='200' },
    @{ ID='PT06-02'; Nombre='Catalogo publico PT04'; Metodo='GET'; Ruta='/Portal/Index?buscar=PT04'; Tipo='catalogo'; Esperado='200 y contenido PT04' },
    @{ ID='PT06-03'; Nombre='Inicio privado'; Metodo='GET'; Ruta='/Inicio/Index'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-04'; Nombre='Dashboard privado'; Metodo='GET'; Ruta='/Home/Index'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-05'; Nombre='Usuarios privados'; Metodo='GET'; Ruta='/Usuarios/Index'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-06'; Nombre='Categorias privadas'; Metodo='GET'; Ruta='/Categorias/Index'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-07'; Nombre='Ventas privadas'; Metodo='GET'; Ruta='/Ventas/Index'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-08'; Nombre='Inventario privado'; Metodo='GET'; Ruta='/Inventario/Index'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-09'; Nombre='Reportes privados'; Metodo='GET'; Ruta='/Reportes/Ventas'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-10'; Nombre='Crear producto privado'; Metodo='GET'; Ruta='/Productos/Create'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-11'; Nombre='Gestion portal privada'; Metodo='GET'; Ruta='/PortalGestion/Index'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-12'; Nombre='Cuentas clientes privadas'; Metodo='GET'; Ruta='/PortalGestion/Cuentas'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-13'; Nombre='Carrito requiere cliente'; Metodo='GET'; Ruta='/Portal/Carrito'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-14'; Nombre='Cuenta cliente privada'; Metodo='GET'; Ruta='/PortalCuenta/Index'; Tipo='privada'; Esperado='302 hacia /Account/Login' },
    @{ ID='PT06-15'; Nombre='Login POST sin token CSRF'; Metodo='POST'; Ruta='/Account/Login'; Tipo='csrf'; Esperado='400 por token antifalsificacion ausente' }
)

Write-Host ''
Write-Host '========== PT-06 | ACCESO SIN SESION | QA ==========' -ForegroundColor Cyan
Write-Host ('Destino: ' + $BaseUrl)
Write-Host 'Modo: solicitudes HTTP sin cookies; solo un POST vacio sin credenciales'
Write-Host ''

# Chequeo de disponibilidad: no contabilizar un servidor apagado como un fallo de seguridad.
$pre = Obtener-Respuesta 'GET' '/Account/Login'
if ($pre.Estado -eq 0) {
    Write-Host ('ERROR: el servidor no responde en ' + $BaseUrl + '. ' + $pre.Error) -ForegroundColor Red
    Write-Host 'Enciende el aplicativo con la conexion a SistemaVentasDB_InstalacionQA y vuelve a ejecutar.'
    exit 2
}

$resultados = New-Object System.Collections.Generic.List[object]
foreach ($caso in $casos) {
    $r = Obtener-Respuesta $caso.Metodo $caso.Ruta
    $ok = $false
    switch ($caso.Tipo) {
        'publica' { $ok = $r.Estado -eq 200 }
        'catalogo' { $ok = ($r.Estado -eq 200) -and ($r.Cuerpo -match 'PT04') }
        'privada' { $ok = ($r.Estado -eq 302) -and ($r.Destino -match '/Account/Login') }
        'csrf' { $ok = $r.Estado -eq 400 }
    }
    $estado = if ($ok) { 'APROBADO' } else { 'REVISAR' }
    $detalle = if ($r.Error) { $r.Error } else { $r.Destino }
    $fila = [pscustomobject]@{
        Caso = $caso.ID
        Escenario = $caso.Nombre
        Metodo = $caso.Metodo
        Ruta = $caso.Ruta
        Esperado = $caso.Esperado
        EstadoHTTP = $r.Estado
        DestinoRedireccion = $r.Destino
        TiempoMs = $r.Ms
        Resultado = $estado
        Detalle = $detalle
    }
    $resultados.Add($fila)
    $color = if ($ok) { 'Green' } else { 'Yellow' }
    Write-Host ('{0,-8} {1,-8} HTTP {2,-3} {3}' -f $caso.ID,$estado,$r.Estado,$caso.Nombre) -ForegroundColor $color
}

$aprobados = @($resultados | Where-Object { $_.Resultado -eq 'APROBADO' }).Count
$total = $resultados.Count
$csv = Join-Path $Salida 'PT06_resultados_sin_sesion.csv'
$resultados | Export-Csv -Path $csv -NoTypeInformation -Encoding UTF8

$md = Join-Path $Salida 'PT06_resultados_sin_sesion.md'
$lineas = New-Object System.Collections.Generic.List[string]
$lineas.Add('# PT-06 | Seguridad: acceso sin sesión y antifalsificación')
$lineas.Add('')
$lineas.Add('**Entorno:** aplicación local en `http://127.0.0.1:5311`, con base QA configurada externamente.')
$lineas.Add('**Alcance:** HTTP sin cookies; esta prueba NO verifica autorización por roles autenticados ni vulnerabilidades de forma exhaustiva.')
$lineas.Add(('**Resultados:** {0}/{1} escenarios aprobados.' -f $aprobados,$total))
$lineas.Add('')
$lineas.Add('| Caso | Escenario | Esperado | HTTP observado | Resultado |')
$lineas.Add('|---|---|---|---:|---|')
foreach ($fila in $resultados) {
    $lineas.Add(('| {0} | {1} | {2} | {3} | {4} |' -f $fila.Caso,$fila.Escenario,$fila.Esperado,$fila.EstadoHTTP,$fila.Resultado))
}
$lineas.Add('')
$lineas.Add('Los redireccionamientos 302 a Login son el resultado esperado de los endpoints privados cuando no existe una sesión.')
$lineas.Add('El rechazo 400 al POST sin token solo cubre esa solicitud sin autenticación; no constituye una auditoría CSRF completa.')
$lineas | Out-File -LiteralPath $md -Encoding UTF8
Write-Host ''
Write-Host ('RESULTADO PT-06: ' + $aprobados + '/' + $total + ' APROBADOS') -ForegroundColor $(if ($aprobados -eq $total) {'Green'} else {'Yellow'})
Write-Host ('CSV: ' + $csv)
Write-Host ('Informe: ' + $md)
if ($aprobados -eq $total) { exit 0 } else { exit 1 }
