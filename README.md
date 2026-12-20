# MS.InterLogistico.backend · Backend

API REST en .NET 10 con arquitectura hexagonal, autenticación JWT y persistencia SQL Server mediante EF Core 10. Leer `AGENTS.md` antes de trabajar en el repositorio.

## Preparación y ejecución

Requisitos: SDK .NET 10, PowerShell, SQL Server y acceso integrado de Windows a la instancia local. Ejecutar los comandos desde la raíz del repositorio backend.

```powershell
dotnet restore MS.InterLogistico.backend.slnx --locked-mode
dotnet tool restore --configfile NuGet.Config
.\scripts\Configurar-Desarrollo.ps1
dotnet dev-certs https --trust
dotnet run --project MS.InterLogistico.backend.Presentacion --launch-profile https
```

El perfil HTTPS usa el entorno `Development`, escucha en `https://localhost:7092` y redirige desde `http://localhost:5092`. Swagger está en `https://localhost:7092/swagger` únicamente durante desarrollo, con esquema Bearer JWT (`SeguridadSwaggerFiltro`) y ejemplos explícitos RFC 7807 `ProblemDetails` / `ValidationProblemDetails` para `400`, `401`, `404`, `409`, `422`, `429`, `500` y `503` (`EjemplosErrorSwaggerFiltro`).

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

## Decisiones arquitectónicas y justificación

- **Núcleo puro de modelos/contratos en `Dominio` y reglas de negocio en `Aplicacion` (Opción B):** `MS.InterLogistico.backend.Dominio` almacena exclusivamente entidades puras, objetos de valor (`ContactoEnvio`), DTOs con validación de contrato, enums, expresiones de formato (`ReglasEntrada`) y los puertos/interfaces de casos de uso, servicios y repositorios, sin referencias a EF Core, HTTP ni adaptadores concretos. La lógica de negocio, la liquidación compartida (`LiquidacionPaqueteAyudante`, `PaqueteAyudante`, `ContactoEnvioAyudante`), los casos de uso y las excepciones de negocio residen en `MS.InterLogistico.backend.Aplicacion`. Esta decisión evita dispersar reglas u orquestación en entidades anémicas, garantiza el principio de **cero confianza en el cliente** recalculando y validando todo en servidor antes de persistir, permite probar la liquidación y sus límites de forma unitaria sin BD ni HTTP y mantiene intacta la dirección hexagonal de dependencias verificada automáticamente por `DependenciasPruebas`. La única dependencia técnica de `Dominio` es `Microsoft.Extensions.DependencyInjection.Abstractions` para conservar el mismo patrón modular `<NombreCapa>Modulo.Configurar` en las cuatro capas.
- **Parametrización en SQL Server sin caché y carga inicial solo-inserción:** `RepositorioParametrosCotizacion` consulta `ParametrosCotizacion` y `RangosValorDeclarado` con `AsNoTracking()` en cada solicitud, sin caché en memoria. `UseSeeding` / `UseAsyncSeeding` verifican existencia por identificador o clave antes de insertar, de modo que modificar tarifas, rangos, IVA o `FactorVolumetrico` directamente en SQL se refleja de inmediato sin recompilar y no se sobrescribe al reiniciar.
- **Separación de `CostosEnvios` y consecutivo transaccional desde `1000001`:** la tabla `CostosEnvios` guarda una fotografía inmutable del desglose confirmado al registrar, vinculada por FK compuesta `(Identificador, NumeroGuia)` a `Envios` e índice único sobre la guía. El incremento en `ConsecutivosEnvio` y la inserción de envío y costo comparten una misma transacción SQL: un fallo revierte todo y no consume números ni duplica guías.
- **Política global `[Authorize]` con excepción explícita para el cotizador público:** todos los endpoints de registro de envíos, catálogo de ciudades, documentos y reportes exigen JWT Bearer válido y retornan `Cache-Control: no-store`. Solo el estado, el login y el cotizador rápido (`GET /api/cotizaciones/parametros` y `POST /api/cotizaciones`) son `[AllowAnonymous]` porque la portada pública permite estimar tarifas sin exponer datos de clientes ni registrar ventas.
- **Manejo global de excepciones con `IExceptionHandler` y ejemplos RFC 7807 en Swagger:** `ManejadorExcepciones` traduce excepciones de negocio, validación, seguridad y disponibilidad a códigos HTTP semánticos (`400`, `401`, `403`, `404`, `409`, `422`, `429`, `500`, `503`) usando `ProblemDetails` con `traceId`. `EjemplosErrorSwaggerFiltro` publica payloads de ejemplo coherentes en OpenAPI para facilitar la integración y la sustentación.

## Pruebas y cobertura

```powershell
dotnet build MS.InterLogistico.backend.slnx --configuration Release --no-restore
dotnet format MS.InterLogistico.backend.slnx --verify-no-changes --no-restore
.\Tests\cobertura.ps1
```

Las pruebas incluyen casos de uso, hashing con sal y compatibilidad de Identity, contenido del JWT, validación de configuración, carga inicial síncrona y asíncrona, repositorios con SQLite en memoria, metadatos de migraciones, contrato HTTP de login y sesión, autorización global, 400/401/403/429/500, Swagger, CORS y dependencias entre capas. Los controladores de prueba se registran exclusivamente en el servidor de pruebas.

La validación de arranque JWT se prueba con un `IHost` cuyo inicio y cierre controla la prueba, utilizando `SeguridadConfiguracion.Configurar` y `ValidateOnStart` reales. La configuración de ese host proviene solo de datos en memoria, sin leer secretos ni variables del equipo. Se exige `OptionsValidationException` para claves ausentes, vacías, con espacios, malformadas o demasiado cortas; además se comprueba que el host no se marque como iniciado ni se invoque la inicialización de base de datos. El control positivo arranca y detiene el host con una clave válida, usando un doble del puerto de inicialización. Los contratos HTTP siguen cubiertos mediante `WebApplicationFactory`.

El script exige cobertura total de líneas y ramas >= 91% e incluye las cuatro capas, migraciones y punto de entrada, sin excluir lógica. El reporte queda en `Tests/TestResults/coverage.cobertura.xml`.

Para incluir las pruebas reales en la instancia SQL Server de desarrollo:

```powershell
.\Tests\cobertura.ps1 -ConexionSqlServer 'Server=.\SQLEXPRESS;Database=master;Integrated Security=true;Encrypt=true;TrustServerCertificate=true'
```

Estas pruebas crean bases temporales con prefijo `PruebaTecnica_Pruebas_`, comprueban migración, login con persistencia real, reinicios concurrentes, conservación de cambios, reversión y reaplicación del esquema, y eliminan únicamente esas bases al finalizar. También verifican guías concurrentes sin duplicados, rollback del contador, conservación del cobro y compatibilidad con el esquema anterior. Requiere permisos para crear y eliminar bases de prueba. El script restaura la variable de entorno de pruebas al terminar. Sin conexión explícita, las pruebas SQL Server se omiten. Para verificar la cobertura exigida de migraciones se debe proporcionar la conexión de pruebas; no se excluyen estas migraciones del reporte.

## Cotizador rápido público

`GET /api/cotizaciones/parametros` devuelve la tarifa base, peso base, valor por kilogramo adicional, límites, IVA y rangos de recargo almacenados en SQL Server. `POST /api/cotizaciones` recibe `peso` (kg), `largo`, `ancho` y `alto` (m), y `valorDeclarado` (COP), y devuelve el desglose calculado con los valores actuales de la base.

Ambos endpoints son públicos para permitir cotizar desde la portada sin login. No registran ventas, remesas o facturas. El resto de operaciones conserva la política de autenticación. Las respuestas llevan `Cache-Control: no-store`.

La migración `AgregarParametrosCotizacion` crea `ParametrosCotizacion` y `RangosValorDeclarado`. La carga coordinada por `CargaInicialSistema` inserta únicamente parámetros y rangos ausentes; no restablece tarifas o porcentajes modificados. Los parámetros se cargan también cuando el usuario de prueba está deshabilitado. Una reversión completa de migraciones omite el seeding porque ya no existe esquema aplicado.

Las tarifas iniciales corresponden al enunciado: base de 45.000 COP hasta 5 kg, 2.000 COP por kg adicional, cinco rangos de recargo de 1%, 1,5%, 2,5%, 3% y 4%, máximo declarado de 1.500.000 COP, volumen máximo de 1,2 m³ e IVA del 19%. Estos valores viven en la base después de la inserción inicial. Los kilos fraccionarios adicionales se cobran proporcionalmente; los importes se redondean a dos decimales con `AwayFromZero`.

Las restricciones del paquete devuelven 422; entradas inválidas, 400; parámetros ausentes o inconsistentes, 503. Se verifican los tres ejemplos de liquidación del PDF y todos los límites de los rangos. Las validaciones decimales usan cultura invariante, independientemente del idioma de Windows.

## HU-02 · Registro y admisión de envíos

- GET /api/ciudades consulta el catálogo de capitales. Requiere Bearer JWT y no almacena la respuesta en caché.
- POST /api/envios recibe remitente, destinatario y paquete. Requiere Bearer JWT; responde 201 con identificador, fecha UTC, volumen, numeroGuia, cobro y las tarifas aplicadas (pesoBase, tarifaBase, valorKilogramoAdicional y kilosAdicionales). El operador se obtiene exclusivamente del claim sub.
- Los datos malformados producen ValidationProblemDetails 400; documentos incompatibles con su tipo, ciudades inexistentes o restricciones de admisión producen ProblemDetails 422. No se inserta ningún envío rechazado.

Cada persona contiene tipoDocumento (CC, CE, NIT o Pasaporte), numeroDocumento, primerNombre, segundoNombre opcional, primerApellido, segundoApellido opcional, codigoCiudad, direccion y telefono. CC/CE/NIT se validan como dígitos; Pasaporte, alfanumérico ASCII. No se añaden mínimos no especificados; los máximos son 30 caracteres por documento, 60 por nombre/apellido, 200 para dirección y 20 para teléfono. Los nombres admiten letras Unicode, tildes y ñ. La dirección admite caracteres habituales como # y guion; teléfono no admite espacios ni signos. El paquete usa peso, largo, ancho, alto y valorDeclarado; medidas y peso positivos con hasta tres decimales, y valor declarado entero positivo. El servidor consulta los límites actuales en SQL Server para cada registro.

La migración RegistrarEnviosYCiudades agrega Ciudades, Envios y ConsecutivosEnvio, con remitente y destinatario como contactos owned, claves foráneas de ciudades/operador y restricciones positivas del paquete. No altera ni borra los usuarios y parámetros existentes. La carga inicial agrega las 32 ciudades capitales distintas por código DIVIPOLA y conserva cualquier ciudad modificada; Bogotá D.C. también cubre la capital de Cundinamarca. Fuente de códigos: [catálogo DIVIPOLA del DANE](https://www.datos.gov.co/Mapas-Nacionales/DIVIPOLA-C-digos-municipios/gdxc-w37w).

Las reglas residen en Aplicacion, los contratos y modelos puros en Dominio y los repositorios, mapeos y carga inicial en Infraestructura. La validación de contratos reutiliza los atributos de los parámetros de los records, igual que MVC, para mantener la misma protección al invocar el caso de uso desde otro adaptador.

Por solicitud expresa se adelanta parte de HU-04 dentro del refinamiento de HU-02: al registrar se asigna una guía/remesa consecutiva desde **1000001**, y se guarda el desglose confirmado por Aplicacion. El GUID sigue siendo el identificador técnico; `numeroGuia` es el consecutivo visible. El cotizador público no crea envíos ni consume números.

El contador SQL y la inserción del envío se actualizan en una misma transacción. El bloqueo de la fila serializa registros simultáneos; un error revierte ambos cambios y no consume la guía. `Envios.NumeroGuia` es un campo `bigint NOT NULL` con el índice único `IX_Envios_NumeroGuia` activo y sin filtro: SQL Server rechaza números repetidos o nulos incluso fuera de la API. El GUID sigue siendo la clave primaria técnica; la guía es el identificador único de negocio. El cliente no puede asignar el consecutivo ni los importes. Se conservan tarifa base, peso base, precio del kilo adicional, recargo aplicado, subtotal, IVA y total; cambios posteriores del tarifario no recalculan los cobros ya guardados.

La definición inicial de `RegistrarEnviosYCiudades` ya contiene la guía, su índice, el contador inicial en 1000000 y las columnas del cobro. `CompatibilizarGuiasYCobros` permite actualizar bases que habían aplicado la versión anterior: mantiene los GUID y contactos, numera envíos anteriores según fecha e identificador y continúa desde el máximo existente. Los registros históricos que no tenían cobro conservan su ausencia de liquidación; no se inventan precios anteriores. Esta migración pertenece al esquema previo a SepararCostosEnvios y su SQL aislado no debe ejecutarse sobre el esquema final. Usar el migrador de EF o el script completo idempotente.

**Actualización local:** detener la API anterior y volver a iniciarla desde el código actualizado; la configuración de desarrollo aplica las migraciones al arrancar. También puede ejecutarse `dotnet ef database update` con la API detenida. Backend y frontend deben actualizarse juntos porque el contrato 201 incorpora guía y cobro. No ejecutar el backend anterior contra el esquema nuevo.

**Alcance del cierre de HU-02:** registro de envíos con cotizador y liquidación compartida adelantados de HU-03, y consecutivo SQL y desglose confirmado adelantados de HU-04 por solicitud expresa. Los documentos imprimibles se incorporan en HU-04, descrita más adelante.

## Funcionalidades pendientes

HU-01 a HU-05 implementadas. No se incluye administración de usuarios, cambios de estado o seguimiento del transporte, ni facturación electrónica fiscal; no son parte de las historias solicitadas.

Referencias de implementación: [JWT Bearer en ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0), [PasswordHasher de Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration), [seeding de EF Core](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding).


## HU-03 · Liquidación parametrizada y cambios SQL

El puerto IRepositorioParametrosCotizacion entrega tarifas, peso base, precio por kilo adicional, rangos, porcentajes, IVA y límites desde SQL Server. Su adaptador consulta sin tracking ni caché por solicitud. ConsultarParametrosCotizacion, CotizarPaquete y RegistrarEnvio reutilizan los parámetros vigentes y la misma liquidación de Aplicacion; el servidor no admite importes calculados ni guías del cliente. Dominio mantiene los contratos y modelos puros conforme a la arquitectura solicitada.

La prueba LiquidacionParametrosSqlServerPruebas modifica directamente los parámetros y un rango mediante SQL, sin reconstruir el contexto ni los casos de uso. Comprueba nuevos importes y límites al cotizar/registrar, conservación al crear otro contexto y volver a ejecutar la carga inicial, y rechazo de configuración inválida antes de insertar. Se ejecuta exclusivamente en una base temporal con prefijo PruebaTecnica_Pruebas_. El esquema de tarifas quedó adelantado en HU-02. El refinamiento de sugerencias de paquete incorpora la migración adicional AgregarFactorVolumetrico.

Los importes se calculan con decimal y redondeo AwayFromZero a dos decimales. Las pruebas de medios centavos cubren tarifa por peso, recargo e IVA y comparten escenarios esperados con Angular: por ejemplo, el 1,5% de 1001 es 15,02, y no 15,01. Los cambios del tarifario no alteran liquidaciones ya guardadas.

Git mantiene los archivos de texto con finales LF mediante .gitattributes, coherentes con .editorconfig; los cambios de rama en Windows conservan el formato exigido.


La validación de cierre de HU-03 incluye coeficientes SQL de seis decimales: una tasa de recargo 0.012345 y un IVA 0.1955 se devuelven sin recortar su precisión y liquidan 555,53 COP de recargo, 8.906,11 COP de IVA y 54.461,64 COP de total sobre una tarifa de 45.000 COP. La prueba también registra un envío y verifica en SQL las tasas e importes guardados. La interfaz muestra las tasas como 1,2345% y 19,55%; su refresco cada cinco segundos fue aceptado expresamente por el usuario.

## Sugerencias de peso y medidas

`ParametrosCotizacion.FactorVolumetrico` es un divisor positivo en cm³/kg (`decimal(18,3)`), expuesto como `factorVolumetrico` en GET `/api/cotizaciones/parametros`. La migración `AgregarFactorVolumetrico` incorpora la columna con valor inicial **6000**, también usado por la carga inicial para una instalación nueva. Referencia para este divisor: [tarifario oficial de Inter Rapidísimo](https://inter-portalweb-public-docs.s3.us-east-1.amazonaws.com/documents/Tarifario.pdf). La migración conserva envíos, guías, importes y parámetros existentes; la carga inicial no sobrescribe factores modificados.

El formulario Angular usa el parámetro vigente para sugerir datos faltantes: `peso aproximado (kg) = largo (m) × ancho (m) × alto (m) × 1 000 000 / factor`; si solo hay peso y las tres medidas están vacías, cada lado sugerido es la raíz cúbica de `peso × factor / 1 000 000`. Se redondean a tres decimales y son editables. Es una equivalencia volumétrica para ayudar al ingreso; no determina el peso físico real. Las reglas de liquidación de la prueba siguen aplicándose al paquete enviado y el backend valida nuevamente todos los campos.

Para ajustar el divisor, modificar el registro vigente de `ParametrosCotizacion` (Identificador = 1), por ejemplo: `UPDATE ParametrosCotizacion SET FactorVolumetrico = 5000 WHERE Identificador = 1;`. La API lo consulta por solicitud y el monitor de Angular lo recoge cada cinco segundos; los campos ya diligenciados no se recalculan. Un factor no positivo devuelve el error controlado de configuración no disponible.

Al actualizar desde la versión anterior, detener e iniciar el backend desde el código actualizado para que aplique la migración y exponga el parámetro. Alternativamente, con la API detenida ejecutar `dotnet ef database update --project MS.InterLogistico.backend.Infraestructura --startup-project MS.InterLogistico.backend.Presentacion -- --environment Development`. No es necesario reiniciar ni borrar la base de datos. Las pruebas SQL temporales verifican la actualización del esquema, preservación de datos y factores modificados, consulta de cambios sin recrear casos de uso y reversión de migraciones.

## Separación de envíos y costos

La migración `SepararCostosEnvios` traslada la liquidación desde las columnas `Liquidacion_*` de `Envios` hacia **CostosEnvios**. En el esquema final, `Envios` conserva personas, paquete, operador, fecha e identificación; `CostosEnvios` conserva los valores confirmados al registrar:

| Campo | Uso |
| --- | --- |
| `Identificador` | GUID del envío y clave primaria compartida; una fila de costo por envío. |
| `NumeroGuia` | Consecutivo del mismo envío, obligatorio y único. |
| `PesoBase`, `TarifaBase`, `ValorKilogramoAdicional` | Condiciones de tarifa aplicadas. |
| `ValorBruto`, `PorcentajeRecargo`, `CargoValorDeclarado` | Tarifa por peso y recargo aplicado. |
| `Subtotal`, `PorcentajeIva`, `Iva`, `Total` | Desglose final del cobro confirmado. |

La clave foránea compuesta `(Identificador, NumeroGuia)` exige que ambos valores pertenezcan al mismo registro de `Envios`. La guía mantiene además su índice único en ambas tablas. No se puede guardar un costo huérfano ni eliminar un envío que tenga costo asociado. La entidad pura `CostoEnvio` vive en Dominio/Entidades; sus mapeos están en Infraestructura. La navegación `Envio.Liquidacion` permite consultar el agregado y se carga junto con el envío.

El repositorio asigna la misma guía a envío y costo y guarda ambos, junto con el incremento del contador, en una sola transacción. Un fallo en cualquiera de las inserciones revierte el conjunto. La respuesta de POST `/api/envios` conserva el contrato utilizado por Angular: `numeroGuia`, `cobro` y las condiciones del cobro. El cotizador sigue siendo público y no inserta en ninguna de las dos tablas.

La actualización copia **todos los importes y tasas existentes**, sin recalcularlos, antes de retirar las columnas anteriores. Los envíos antiguos sin liquidación no reciben una fila de costos ficticia. Si se encuentra una liquidación parcialmente nula, la migración se detiene antes de modificar datos para que se revise; no completa ni descarta importes. Su reversión restaura las columnas y el cobro en `Envios`. El script idempotente incluye la nueva migración y puede reaplicarse sin duplicar costos ni reiniciar guías.

**Para actualizar:** detener la API anterior y reiniciarla desde el código actualizado; en desarrollo se aplican las migraciones al arrancar. También puede ejecutarse `dotnet ef database update --project MS.InterLogistico.backend.Infraestructura --startup-project MS.InterLogistico.backend.Presentacion -- --environment Development` con la API detenida. No ejecutar la API anterior contra el esquema separado. No se necesita recrear la base de datos.

`CostosEnviosSqlServerPruebas` verifica actualización y reversión con cobros reales, tasas de seis decimales, SQL idempotente, integridad por identificador/guía y reversión del contador y del envío ante fallo del costo. `GuiasSqlServerPruebas` verifica además los costos de registros concurrentes y los históricos sin liquidación. Todas las pruebas SQL destructivas usan únicamente bases temporales `PruebaTecnica_Pruebas_*`.

## HU-04 · Remesa y factura desde los datos registrados

GET `/api/envios/{numeroGuia}/documentos` requiere JWT y devuelve `Cache-Control: no-store`. `ConsultarDocumentosEnvio` (Aplicacion) usa los contratos de repositorios en Dominio y los adaptadores SQL en Infraestructura para leer el envío y su costo, sin tracking ni escrituras. Los DTO de remesa, factura, contactos y paquete permanecen en Dominio/Dtos; el controlador y los códigos HTTP pertenecen a Presentacion.

La respuesta contiene:

- `remesa`: identificador técnico, guía real de SQL, fecha de registro, remitente y destinatario completos con ciudad/departamento, direcciones y teléfonos, peso, las tres medidas, volumen y valor declarado.
- `factura`: referencia a la misma guía y fecha, `titular` **siempre igual al remitente**, condiciones de tarifa aplicadas y desglose confirmado de `CostosEnvios` (bruto, recargo, subtotal, porcentaje/valor de IVA y total).

No se consultan las tarifas actuales para generar estos documentos. Cambiar tarifas o incluso dejar la configuración vigente inválida no altera los importes de una factura histórica. La consulta no inserta ventas, no consume consecutivos y no genera una nueva numeración de factura: el documento referencia la guía del envío conforme al enunciado. La presentación imprimible y el diálogo de impresión pertenecen a Angular.

Guía inexistente o anterior al inicio del consecutivo: HTTP 404 con ProblemDetails. Datos de ciudad que no permiten formar el documento: HTTP 409 controlado. Sin JWT válido: HTTP 401. Los envíos antiguos sin un costo guardado devuelven su remesa y `factura: null`; no se inventan cobros. Angular permite imprimir su remesa e informa que la factura histórica no está disponible.

Esta HU no requiere cambios de esquema: reutiliza Envios, CostosEnvios y Ciudades. Para probar el endpoint en desarrollo, reiniciar el backend actualizado y utilizar un token de sesión. Las pruebas de API registran únicamente en repositorios de prueba; las de SQL usan bases temporales `PruebaTecnica_Pruebas_*`. Los casos verifican titular remitente, contactos y paquete, protección JWT, 404/409, histórico sin costo y preservación de importes y tasas de seis decimales tras cambios SQL.


## HU-05 · Reporte de ventas

GET `/api/reportes/ventas?pagina=1&tamanoPagina=20` requiere JWT y devuelve `Cache-Control: no-store`. Lista todas las ventas mediante páginas ordenadas por guía descendente, con número de guía, ciudades y direcciones de origen/destino, peso, valor declarado y `tieneFactura`. La respuesta incluye `ventas`, `totalRegistros`, `pagina` y `tamanoPagina`. No filtra por operador: el usuario autenticado de la evaluación puede consultar el reporte completo.

`ConsultarReporteVentas` valida la paginación en Aplicacion: página positiva, tamaño de 1 a 100 y desplazamiento dentro de Int32. Las consultas inválidas devuelven HTTP 400 con ProblemDetails; sin JWT válido, HTTP 401. El repositorio proyecta únicamente las columnas necesarias, con orden/paginación en SQL y sin tracking; no consulta tarifas, inserta ventas, cambia costos ni consume guías. Una página posterior al último registro devuelve una lista vacía con el total disponible.

Los históricos sin costo también aparecen y mantienen su guía imprimible; `tieneFactura=false` permite que Angular deshabilite únicamente su factura, sin inventar importes. Si falta una ciudad en el catálogo, el reporte conserva el código guardado en lugar de omitir la venta; la consulta de documentos conserva el error 409 de HU-04.

Reutiliza Envios, CostosEnvios y Ciudades; **no requiere migraciones nuevas**. El endpoint de documentos de HU-04 sigue siendo la fuente de la reimpresión. Para cargar los nuevos controladores, reiniciar el backend desde Visual Studio o mediante los comandos de ejecución habituales.

Las pruebas cubren JWT, valores predeterminados, validación/overflow de paginación, orden, navegación por todas las páginas, columnas completas, históricos sin factura y ausencia de escrituras. La prueba SQL real se ejecuta únicamente en una base temporal PruebaTecnica_Pruebas_* y verifica proyección, integridad del catálogo, ausencia de tracking, costos y consecutivo conservados.
