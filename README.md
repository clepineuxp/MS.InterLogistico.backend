# MS.InterLogistico.backend · Backend

API REST en .NET 10 con arquitectura hexagonal, autenticación JWT y persistencia SQL Server mediante EF Core 10. Leer `AGENTS.md` antes de trabajar en el repositorio.

## Preparación y ejecución

Requisitos: SDK .NET 10, PowerShell, SQL Server y acceso integrado de Windows a la instancia local. La carpeta de trabajo es `C:\Users\clepi\Proyectos\Interrapidisimo\backend`.

```powershell
dotnet restore MS.InterLogistico.backend.slnx --locked-mode
dotnet tool restore --configfile NuGet.Config
.\scripts\Configurar-Desarrollo.ps1
dotnet dev-certs https --trust
dotnet run --project MS.InterLogistico.backend.Presentacion --launch-profile https
```

El perfil HTTPS usa el entorno `Development`, escucha en `https://localhost:7092` y redirige desde `http://localhost:5092`. Swagger está en `https://localhost:7092/swagger` únicamente durante desarrollo.

El script de configuración genera una clave JWT aleatoria de 64 bytes y guarda la contraseña del usuario inicial en `dotnet user-secrets`. Conserva los secretos existentes: ejecutarlo otra vez no rota la clave ni cambia la contraseña configurada. La clave de firma no se escribe en el repositorio ni se muestra en la salida.

## Ejecutar desde Visual Studio y resolver NU1900

Abrir `MS.InterLogistico.backend.slnx` y establecer **MS.InterLogistico.backend.Presentacion** como proyecto de inicio: clic derecho sobre ese proyecto en el Explorador de soluciones → **Establecer como proyecto de inicio**. Seleccionar el perfil **https**. Dominio, Aplicacion e Infraestructura son bibliotecas y no se ejecutan por separado.

`NU1900` indica que NuGet no pudo consultar los datos de vulnerabilidades. No equivale a una vulnerabilidad detectada ni a un error de C#. El repositorio usa el endpoint oficial `https://data.nuget.org/v3/index.json` exclusivamente para auditoría y mantiene `api.nuget.org` para descargar paquetes.

En Debug local, solo `NU1900` se conserva como advertencia para que una interrupción de esa consulta no bloquee la ejecución. La auditoría de dependencias directas y transitivas sigue activa; los avisos de vulnerabilidades `NU1901`–`NU1904` continúan siendo errores. En Release y CI no se aplica la excepción de `NU1900`.

Para renovar la restauración sin usar su caché HTTP, desde la carpeta del backend:

```powershell
dotnet restore MS.InterLogistico.backend.slnx --locked-mode --force --no-http-cache -p:Configuration=Debug
dotnet build MS.InterLogistico.backend.slnx --configuration Debug --no-restore
```

Después, reconstruir la solución en Visual Studio. Si el IDE conserva el diagnóstico anterior, recargar la solución. Más información: [NU1900](https://learn.microsoft.com/en-us/nuget/reference/errors-and-warnings/nu1900) y [orígenes de auditoría de NuGet](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages).

## SQL Server y configuración por entorno

La instancia de desarrollo es `.\SQLEXPRESS`, con base `PruebaTecnica` y autenticación integrada de Windows. El prefijo `(localdb)` se reserva para instancias LocalDB; no corresponde a la instancia de servicio SQLEXPRESS instalada.

La solución y los proyectos usan el nombre `MS.InterLogistico.backend`. Se conserva el nombre de la base SQL existente y el identificador de user-secrets para mantener los datos y la configuración local durante el cambio de nombre.

- `appsettings.json`: cifrado habilitado y `TrustServerCertificate=false`; migraciones automáticas y usuario de prueba deshabilitados.
- `appsettings.Development.json`: conexión local con cifrado y `TrustServerCertificate=true`, autorizado para el certificado de desarrollo de esta instancia; migraciones al iniciar y carga del usuario de prueba habilitadas.
- Fuera de desarrollo se debe configurar el servidor real con un certificado válido, la clave de firma y las credenciales mediante variables de entorno o un gestor de secretos. No utilizar el usuario de prueba en producción.

Para otra instancia con certificado válido se puede sobrescribir la conexión sin modificar el código:

```powershell
dotnet user-secrets set 'ConnectionStrings:SqlServer' 'Server=servidor;Database=PruebaTecnica;Integrated Security=true;Encrypt=true;TrustServerCertificate=false' --project MS.InterLogistico.backend.Presentacion
```

Las variables de entorno equivalentes son `ConnectionStrings__SqlServer`, `Jwt__ClaveFirma`, `Jwt__Emisor`, `Jwt__Audiencia`, `Jwt__ExpiracionMinutos`, `CargaInicial__Habilitada`, `CargaInicial__NombreUsuario`, `CargaInicial__Contrasena` e `InicializacionBaseDatos__AplicarMigracionesAlIniciar`. La clave JWT es Base64 de al menos 32 bytes aleatorios. La duración del token admite entre 1 y 60 minutos; por defecto son 15.

La configuración JWT y las credenciales iniciales se validan al iniciar. La API falla con un error de configuración si falta una clave válida, emisor o audiencia, o si se habilita la carga inicial con credenciales inválidas. No se utiliza una clave de respaldo incorporada al código.

La restauración utiliza el `NuGet.Config` del repositorio mediante `Directory.Build.props`, con nuget.org como origen explícito y archivos `packages.lock.json` versionables.

## Usuario de prueba e inicio de sesión

Con la configuración inicial incluida para desarrollo:

| Dato | Valor |
| --- | --- |
| Usuario | `operador.prueba` |
| Contraseña | `PruebaLogistica!2026` |
| Rol | `Operador` |

Son credenciales públicas de la prueba técnica. La contraseña se almacena en SQL Server exclusivamente como hash con sal, generado mediante `PasswordHasher` de ASP.NET Core Identity, formato IdentityV3 y 210.000 iteraciones. El nombre de usuario no distingue mayúsculas y minúsculas; la contraseña sí.

```http
POST /api/autenticacion/iniciar-sesion
Content-Type: application/json

{
  "nombreUsuario": "operador.prueba",
  "contrasena": "PruebaLogistica!2026"
}
```

Una respuesta exitosa tiene este contrato; el token real se obtiene en cada inicio de sesión:

```json
{
  "tokenAcceso": "<JWT>",
  "tipoToken": "Bearer",
  "fechaExpiracionUtc": "2026-12-19T12:15:00+00:00",
  "usuario": {
    "identificador": "ed5479a8-8b13-41de-aa8f-a609636db12c",
    "nombreUsuario": "operador.prueba",
    "rol": "Operador"
  }
}
```

Para consultar la sesión:

```http
GET /api/autenticacion/sesion
Authorization: Bearer <JWT>
```

En Swagger, ejecutar el login y pegar únicamente `tokenAcceso` en **Authorize**. La interfaz añade el prefijo Bearer.

El JWT utiliza HS256 e incluye `sub`, `unique_name`, `role`, `jti`, `iat`, `nbf`, `exp`, emisor y audiencia. La API comprueba firma, algoritmo permitido, emisor, audiencia, expiración y datos mínimos de identidad, mediante las bibliotecas de Microsoft. Los tokens emitidos son válidos hasta su expiración; cambiar la contraseña o desactivar un usuario impide nuevos logins, pero no revoca tokens ya emitidos. Refresh tokens y revocación no forman parte de esta etapa.

| Endpoint / situación | Resultado |
| --- | --- |
| `GET /api/estado` | Público; indica disponibilidad de la API, sin comprobar SQL Server |
| `POST /api/autenticacion/iniciar-sesion` | Público; valida credenciales y emite JWT |
| `GET /api/autenticacion/sesion` | Requiere JWT válido |
| Nuevos endpoints sin una excepción `[AllowAnonymous]` | Requieren autenticación por la política global |
| Entrada inválida | 400 con ValidationProblemDetails |
| Usuario inexistente, contraseña incorrecta o usuario inactivo | 401 con el mismo mensaje genérico |
| JWT ausente, inválido o expirado | 401 con ProblemDetails y desafío Bearer |
| Autorización sin el rol requerido | 403 con ProblemDetails |
| Más de 10 intentos de login por IP en un minuto | 429 con ProblemDetails |
| Error inesperado | 500 con mensaje genérico y detalle reservado al registro del servidor |

Las respuestas con tokens o datos de sesión incluyen `Cache-Control: no-store`. El límite de intentos usa la IP observada por el servidor; al desplegar detrás de un proxy se debe configurar el reenvío de IP exclusivamente desde proxies de confianza. CORS permite `http://localhost:4200`; otros orígenes se añaden en `Cors:Origenes`.

## Migración y carga inicial idempotente

La primera migración crea `Usuarios`, su clave primaria y un índice único de nombre normalizado. No hay CRUD de usuarios ni `HasData` con contraseñas. El hashing y la carga inicial residen en Infraestructura.

En desarrollo, el servicio de arranque de Presentacion invoca el puerto `IInicializadorBaseDatos`. Su adaptador ejecuta `MigrateAsync`, que aplica migraciones y llama a `UseAsyncSeeding`. Las herramientas de EF y la migración síncrona utilizan también `UseSeeding`. Ambas rutas comparten el mismo criterio de solo inserción y utilizan el bloqueo de migración de EF Core para serializar la carga.

La carga busca al usuario por un identificador estable o por su nombre normalizado. Si cualquiera existe, termina sin actualizarlo: conserva su hash, nombre, estado, rol y fecha de creación, aunque hayan cambiado en la base o en la configuración. Modificar `CargaInicial:Contrasena` o volver a ejecutar el script local no restablece la contraseña de un usuario existente.

Para aplicar migraciones y cargar el usuario sin iniciar el servidor web:

```powershell
dotnet ef database update --project MS.InterLogistico.backend.Infraestructura --startup-project MS.InterLogistico.backend.Presentacion -- --environment Development
```

También se incluye el script de esquema idempotente `MS.InterLogistico.backend.Infraestructura/Persistencia/Scripts/InicializarBaseDatos.sql`. Este script crea el esquema y el historial de migraciones; no contiene contraseñas ni ejecuta la carga inicial. Después de aplicarlo se debe ejecutar `database update` con la carga habilitada o iniciar la API en desarrollo.

Para regenerarlo:

```powershell
dotnet ef migrations script --idempotent --project MS.InterLogistico.backend.Infraestructura --startup-project MS.InterLogistico.backend.Presentacion --output MS.InterLogistico.backend.Infraestructura/Persistencia/Scripts/InicializarBaseDatos.sql
```

En despliegue se recomienda aplicar migraciones con una identidad de despliegue y mantener `AplicarMigracionesAlIniciar=false` en la API. La carga del usuario público de prueba queda deshabilitada por defecto fuera de desarrollo.

## Arquitectura

```text
MS.InterLogistico.backend.Dominio/
  Entidades/Usuario.cs
  Dtos/  Enums/  Common/  Ayudantes/
  Interfaces/CasosDeUso/  Repositorios/  Puertos/  Adaptadores/  Servicios/
  DominioModulo.cs
MS.InterLogistico.backend.Aplicacion/
  CasosDeUso/AutenticarUsuario.cs
  Servicios/NormalizadorNombreUsuario.cs
  Excepciones/  Ayudantes/  AplicacionModulo.cs
MS.InterLogistico.backend.Infraestructura/
  Seguridad/  Repositorios/
  Persistencia/Configuraciones/  CargaInicial/  Migraciones/  Scripts/
  Puertos/  Adaptadores/  Ayudantes/  InfraestructuraModulo.cs
MS.InterLogistico.backend.Presentacion/
  Controladores/  Configuracion/  Ayudantes/
  PresentacionModulo.cs  Program.cs
Tests/
  Aplicacion/  Infraestructura/  Presentacion/  Arquitectura/  Ayudantes/
```

Las capas se ubican directamente en la raíz y sus proyectos, ensamblados y namespaces usan `MS.InterLogistico.backend.`. Aplicacion e Infraestructura dependen únicamente de Dominio. Presentacion compone los módulos mediante su único método público `Configurar`.

Dominio mantiene entidades, DTOs, enums y contratos; no referencia JWT, Identity ni EF Core. La única dependencia técnica de Dominio sigue siendo la abstracción de DI utilizada por `DominioModulo`. Aplicacion decide si el usuario puede autenticarse y utiliza puertos para consultar usuarios, verificar contraseñas y emitir tokens. Infraestructura implementa estos puertos con las bibliotecas establecidas y SQL Server. Presentacion enlaza y valida la configuración, expone controladores y configura JWT Bearer, autorización, errores, límites y Swagger.

Los modelos de opciones específicos del adaptador se encuentran en Infraestructura; la lectura y validación de la configuración del sistema están en Presentacion. El nombre normalizado se calcula mediante el servicio de Aplicacion definido en Dominio, que también consume la carga inicial sin introducir una dependencia de Infraestructura hacia Aplicacion.

## Pruebas y cobertura

```powershell
dotnet build MS.InterLogistico.backend.slnx --configuration Release --no-restore
dotnet format MS.InterLogistico.backend.slnx --verify-no-changes --no-restore
.\Tests\cobertura.ps1
```

Las pruebas incluyen casos de uso, hashing con sal y compatibilidad de Identity, contenido del JWT, validación de configuración, carga inicial síncrona y asíncrona, repositorios con SQLite en memoria, metadatos de migraciones, contrato HTTP de login y sesión, autorización global, 400/401/403/429/500, Swagger, CORS y dependencias entre capas. Los controladores de prueba se registran exclusivamente en el servidor de pruebas.

El script exige cobertura total de líneas y ramas >= 91% e incluye las cuatro capas, migraciones y punto de entrada, sin excluir lógica. El reporte queda en `Tests/TestResults/coverage.cobertura.xml`.

Para incluir la prueba real en la instancia SQL Server de desarrollo:

```powershell
.\Tests\cobertura.ps1 -ConexionSqlServer 'Server=.\SQLEXPRESS;Database=master;Integrated Security=true;Encrypt=true;TrustServerCertificate=true'
```

Esta prueba crea una base temporal con prefijo `PruebaTecnica_Pruebas_`, comprueba migración, login con persistencia real, reinicios concurrentes, conservación de cambios, reversión y reaplicación del esquema, y elimina únicamente esa base al finalizar. Requiere permisos para crear y eliminar bases de prueba. El script restaura la variable de entorno de pruebas al terminar. Sin conexión explícita, esa única prueba se omite y las demás se ejecutan sin SQL Server.

## Funcionalidades pendientes

Cotización pública, catálogo de ciudades, registro y liquidación definitiva de envíos, remesa desde 1000001, factura al remitente, reportes e impresión. La portada del frontend es pública; el login y la sesión implementan la HU-01.

Referencias de implementación: [JWT Bearer en ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0), [PasswordHasher de Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration), [seeding de EF Core](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding).
