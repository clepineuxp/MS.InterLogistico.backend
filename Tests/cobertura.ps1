param(
    [string]$ConexionSqlServer
)

$ErrorActionPreference = 'Stop'
[string]$conexionAnterior = $env:PRUEBAS_SQLSERVER
if ($PSBoundParameters.ContainsKey('ConexionSqlServer')) {
    $env:PRUEBAS_SQLSERVER = $ConexionSqlServer
}
Push-Location (Join-Path $PSScriptRoot '..')
try {
    dotnet test MS.InterLogistico.backend.slnx --configuration Release /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:CoverletOutput=./TestResults/ /p:Threshold=91 /p:ThresholdType="line%2cbranch" /p:ThresholdStat=total
    if ($LASTEXITCODE -ne 0) { throw 'Las pruebas o el umbral de cobertura fallaron.' }
}
finally {
    Pop-Location
    $env:PRUEBAS_SQLSERVER = $conexionAnterior
}
