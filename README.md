# MS.InterLogistico.backend · Estructura base

API REST .NET 10 con arquitectura hexagonal y cuatro proyectos en la raiz: `MS.InterLogistico.backend.Dominio`, `MS.InterLogistico.backend.Aplicacion`, `MS.InterLogistico.backend.Infraestructura` y `MS.InterLogistico.backend.Presentacion`. Leer `AGENTS.md` antes de trabajar.

## Requisitos y ejecucion

SDK .NET 10, PowerShell y SQL Server. La configuracion de desarrollo apunta a `.\SQLEXPRESS` y conserva la base `PruebaTecnica`. El contexto aun no contiene entidades ni crea tablas.

```powershell
dotnet restore MS.InterLogistico.backend.slnx --locked-mode
dotnet dev-certs https --trust
dotnet run --project MS.InterLogistico.backend.Presentacion --launch-profile https
```

La API publica `GET /api/estado`. Swagger esta disponible en `https://localhost:7092/swagger` durante desarrollo. CORS permite el frontend local `http://localhost:4200`. Configurar conexiones mediante variables de entorno o user-secrets; no versionar secretos.

## Arquitectura y pruebas

Dominio define contratos y modelos; Aplicacion implementa casos de uso; Infraestructura contiene SQL Server; Presentacion configura la API. Cada capa registra dependencias mediante su modulo `Configurar`. Hay carpetas Ayudantes por capa. No se utiliza `var`.

```powershell
dotnet format MS.InterLogistico.backend.slnx --verify-no-changes --no-restore
.\Tests\cobertura.ps1
```

Las pruebas cubren estado, CORS, Swagger, dependencias entre capas y ciclos de vida de DI. Se exige cobertura de lineas y ramas de al menos 91%, sin excluir logica. Los archivos de bloqueo fijan las dependencias. La auditoria NuGet permanece habilitada; solo NU1900 no bloquea Debug local.

Pendiente: autenticacion JWT (HU-01), cotizacion, registro de envios, ciudades, remesas, facturacion y reportes.
