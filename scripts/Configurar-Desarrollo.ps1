param(
    [ValidateLength(12, 128)]
    [string]$ContrasenaUsuarioPrueba = 'PruebaLogistica!2026'
)

$ErrorActionPreference = 'Stop'
[string]$raizProyecto = Split-Path -Parent $PSScriptRoot
[string]$proyecto = Join-Path $raizProyecto 'MS.InterLogistico.backend.Presentacion'
[string]$rutaSecretos = Join-Path $env:APPDATA 'Microsoft\UserSecrets\prueba-tecnica-presentacion-desarrollo\secrets.json'
[pscustomobject]$secretos = [pscustomobject]@{}
if (Test-Path -LiteralPath $rutaSecretos) {
    $secretos = Get-Content -LiteralPath $rutaSecretos -Raw | ConvertFrom-Json
}

if ($null -eq $secretos.PSObject.Properties['Jwt:ClaveFirma']) {
    [byte[]]$contenidoClave = New-Object byte[] 64
    [System.Security.Cryptography.RandomNumberGenerator]$generador = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $generador.GetBytes($contenidoClave)
    }
    finally {
        $generador.Dispose()
    }
    [string]$claveFirma = [Convert]::ToBase64String($contenidoClave)
    dotnet user-secrets set 'Jwt:ClaveFirma' $claveFirma --project $proyecto
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo guardar la clave JWT de desarrollo.' }
}

if ($null -eq $secretos.PSObject.Properties['CargaInicial:Contrasena']) {
    dotnet user-secrets set 'CargaInicial:Contrasena' $ContrasenaUsuarioPrueba --project $proyecto
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo guardar la contrasena inicial de desarrollo.' }
}

Write-Output 'Configuracion local preparada. Se conservaron los secretos previamente configurados.'
