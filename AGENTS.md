# Reglas obligatorias del backend

Leer este documento antes de ejecutar cualquier comando o modificar el proyecto. Si existe `../AGENTS.md`, leerlo también.

## Manejo de Git

- No hacer commits ni push sin una solicitud expresa del usuario. Autorizar un commit no autoriza un push.
- Hacer commits únicamente en ramas `feature/hu-XX-descripcion`, con nombre, contenido y mensaje acordes a la historia de usuario trabajada.
- No hacer commits directamente en `dev`, `main` u otras ramas de integración. La única excepción autorizada es el commit inicial en `dev` con la estructura del proyecto solicitado en esta sesión; no constituye autorización para futuros commits.
- Separar cambios de otras historias de usuario y conservarlos sin commit hasta recibir una solicitud expresa.
- Crear las ramas feature desde dev actualizado. Antes de iniciar una HU, comprobar que dev sea ancestro de la feature; no partir directamente de otra feature pendiente de integrar.

## Arquitectura y nombres

- .NET 10, API REST, arquitectura hexagonal estricta con los proyectos `MS.InterLogistico.backend.Dominio`, `MS.InterLogistico.backend.Aplicacion`, `MS.InterLogistico.backend.Infraestructura` y `MS.InterLogistico.backend.Presentacion`, directamente en la raíz del backend, sin carpeta `src`.
- Los archivos `.csproj`, nombres de ensamblados y namespaces de las cuatro capas deben usar el prefijo `MS.InterLogistico.backend.`. En las descripciones siguientes se utilizan los nombres cortos de las capas.
- Todos los nombres propios (variables, parámetros, clases, métodos y carpetas) en español, sin tildes en identificadores. Conservar los nombres obligatorios de contratos y APIs externas, por ejemplo `Program`, `DbContext` y sus miembros sobrescritos.
- Prohibido `var`: todos los tipos C# deben ser explícitos. `args` es el parámetro implícito del punto de entrada de .NET.
- `Dominio` contiene únicamente entidades, contratos y modelos puros: `Entidades`, `Interfaces/CasosDeUso`, `Interfaces/Repositorios`, `Interfaces/Puertos`, `Interfaces/Adaptadores`, `Interfaces/Servicios`, `Dtos`, `Common`, `Enums` y `Ayudantes`. No incluir reglas de negocio, EF Core, HTTP ni adaptadores concretos.
- `Aplicacion` contiene `CasosDeUso`, `Servicios` y `Ayudantes`. Las interfaces de estos casos y servicios permanecen en Dominio. Aquí reside la lógica de negocio por decisión expresa del usuario.
- `Infraestructura` contiene persistencia SQL Server, repositorios y adaptadores de salida hacia Redis, S3 y APIs externas cuando se necesiten; también `Ayudantes`. EF Core no debe escapar de esta capa.
- `Presentacion` contiene controladores y otros adaptadores de entrada (SignalR, workers cuando se requieran), configuración y `Ayudantes`. No contiene lógica de negocio.
- Cada capa tiene `<NombreCapa>Modulo.cs` con un único método público `Configurar`. Presentacion invoca todos los módulos. Dominio solo puede referenciar las abstracciones de DI para cumplir este requisito; esta dependencia se limita a su módulo.
- Dirección: Aplicacion -> Dominio; Infraestructura -> Dominio; Presentacion -> Aplicacion, Infraestructura y Dominio. Ninguna capa interna referencia Presentacion ni Infraestructura.
- Usar Ayudantes para código realmente reutilizable; no crear helpers sin responsabilidad ni mover negocio a ellos.
- SQL Server es el motor inicial. Configurar credenciales por user-secrets o variables de entorno; no añadir credenciales reales al repositorio.

## Calidad y documentación

- Mantener `Tests` con pruebas unitarias, de arquitectura e integración según corresponda. Cobertura de líneas y ramas >= 91% (estrictamente mayor al 90%). No excluir código de negocio ni módulos para elevarla.
- Mantener `.editorconfig` para impedir tipos implícitos y ejecutar `dotnet format --verify-no-changes`, compilación y pruebas antes de entregar.
- `README.md` explica arquitectura, preparación de SQL Server, configuración, arranque, pruebas y funcionalidades efectivamente implementadas.
- La base no crea tablas ficticias ni introduce entidades ajenas a la prueba. Añadir migraciones cuando exista el primer modelo de negocio.
- Autenticación implementada: JWT Bearer, usuario inicial con hash Identity y carga solo-inserción, sesión protegida, ProblemDetails, límite de intentos y Swagger Bearer. Mantener las interfaces en Dominio, el caso de uso en Aplicacion, los adaptadores en Infraestructura y la configuración/entrada en Presentacion.
- La clave de firma JWT se obtiene de user-secrets o variables de entorno, nunca del código. Validar firma, algoritmo permitido, emisor, audiencia y expiración. La autorización global requiere autenticación; solo marcar `[AllowAnonymous]` en endpoints deliberadamente públicos.
- El usuario de prueba y su contraseña pública se documentan en README para esta evaluación; la contraseña inicial se configura externamente y en SQL Server solo se almacena su hash. No confundir estas credenciales públicas de prueba con secretos de producción.
- La carga inicial usa `UseSeeding` y `UseAsyncSeeding` bajo el bloqueo de migración de EF Core. Insertar únicamente si no existe el identificador estable ni el nombre normalizado. No sobrescribir hash, nombre, estado, rol ni fechas existentes; no utilizar HasData para contraseñas.
- Instancia local: `.\SQLEXPRESS`. Mantener `Encrypt=true`. Por autorización expresa del usuario, `TrustServerCertificate=true` se permite únicamente en la configuración de desarrollo; fuera de ella conservar la validación del certificado. No modificar permisos o certificados del equipo para sortear errores de conexión.
- Las pruebas reales de SQL Server solo crean y eliminan bases temporales con prefijo `PruebaTecnica_Pruebas_`; no realizar pruebas destructivas sobre `PruebaTecnica` ni otras bases existentes.
- Cotización rápida implementada: GET público de parámetros y POST público para estimar peso, recargo e IVA, sin registrar ventas. Tarifas y rangos se consultan de SQL Server por solicitud; su seeding es solo-inserción por identificador y conserva cambios del operador. Esta excepción pública no modifica la protección de futuras operaciones de registro de envíos y reportes.
- HU-02 implementada: GET /api/ciudades y POST /api/envios requieren JWT. Registrar remitente, destinatario y paquete antes de la venta, con operador tomado del token; validar contratos, documentos, ciudades y límites vigentes en Aplicacion. Las ciudades se cargan solo si su código DIVIPOLA no existe.
- Los contactos son modelos puros en Dominio/Common; las configuraciones owned de EF y sus claves foráneas pertenecen a Infraestructura. No introducir reglas de negocio en Dominio.
- Por solicitud expresa se adelanta parte de HU-04 en HU-02: POST /api/envios asigna numeroGuia consecutivo SQL desde 1000001 y conserva la liquidación confirmada. Contador e inserción comparten transacción; errores no consumen números. Conservar el índice único y el histórico de tarifas e importes.
- Conservar la migración histórica original de Envios con el consecutivo y el cobro y su migración de compatibilidad. La migración posterior SepararCostosEnvios traslada el cobro a CostosEnvios; no reescribir las migraciones aplicadas ni ejecutar el SQL aislado de compatibilidad sobre el esquema final. No borrar datos ni inventar cobros históricos. Actualizar con la API anterior detenida. Documentar el adelanto de HU-04 en el próximo commit expresamente solicitado.
- HU-05 implementada: reporte protegido y paginado de ventas, con acceso a reimpresión desde Angular. El GUID es técnico; numeroGuia es el consecutivo visible. HU-04 ofrece consulta protegida de documentos y formatos imprimibles en Angular.

- HU-03: conservar la consulta de parámetros SQL por solicitud, sin caché ni restauración de valores existentes. La liquidación de Aplicacion es común a cotización y registro y sigue siendo la fuente del cobro definitivo. Verificar cambios SQL sin reconstruir los casos de uso y redondeo de medios centavos equivalente al frontend.
- Mantener finales de línea LF en archivos de texto mediante .gitattributes y .editorconfig.

- Cierre de HU-03: conservar las seis posiciones decimales de las tasas SQL al exponer parámetros y liquidaciones; validar su persistencia/cálculo con SQL Server temporal. El usuario aceptó expresamente el refresco de interfaz cada cinco segundos como criterio de actualización.

- Refinamiento de paquete: FactorVolumetrico en ParametrosCotizacion es un divisor positivo configurable en cm³/kg, inicialmente 6000. Exponerlo en el DTO público sin constantes en Angular y conservar ediciones SQL mediante carga solo-inserción. La migración adicional no debe borrar registros ni reiniciar guías. El parámetro sirve para sugerir entradas faltantes; mantener las reglas de cobro y validación de la prueba.

- Costos de envíos: guardar el cobro confirmado en CostosEnvios (entidad pura CostoEnvio). Identificador comparte el GUID del envío como PK; NumeroGuia es obligatorio y único. Mantener FK compuesta a Envios para evitar parejas identificador/guía inconsistentes y guardar envío, costo y contador en una única transacción. Copiar cobros existentes antes de retirar columnas, conservar ausencia de cobros antiguos, detener migración ante liquidación parcialmente nula y permitir reversión sin pérdida. Mantener el contrato HTTP y las precisiones de importes/tasas.

- HU-04: GET /api/envios/{numeroGuia}/documentos requiere JWT y no-store. ConsultarDocumentosEnvio vive en Aplicacion, DTO e interfaz en Dominio, lectura SQL sin tracking en Infraestructura y controlador/errores HTTP en Presentacion. Facturar siempre al remitente con los importes de CostosEnvios, sin consultar tarifas actuales ni insertar ventas/consumir guías. Histórico sin costo conserva remesa y factura null; no inventar cobros. Conservar 404 para guía inexistente y 409 controlado si faltan ciudades. Formatos de impresión son responsabilidad de Angular.

- HU-05: GET /api/reportes/ventas exige JWT y no-store; parámetros pagina=1 y tamanoPagina=20, con tamaño permitido de 1 a 100 y protección de desbordamiento del desplazamiento. ConsultaReporteInvalidaExcepcion se convierte en HTTP 400; entradas no numéricas también son 400. ConsultarReporteVentas valida en Aplicacion; IConsultarReporteVentas/IRepositorioReporteVentas y DTO puros en Dominio; RepositorioReporteVentas proyecta en SQL y no devuelve entidades EF ni modifica datos. Ordenar por NumeroGuia descendente y permitir consultar todas las páginas, incluidos históricos sin costo. Si falta ciudad, conservar su código en el reporte sin ocultar ventas; los documentos mantienen su 409 controlado. No filtrar ventas por operador ni inventar un rol adicional no exigido por el enunciado. HU-05 no requiere migraciones; no hacer commits ni push hasta nueva solicitud expresa.
