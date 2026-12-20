IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219234734_CrearUsuarios'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Identificador] uniqueidentifier NOT NULL,
        [NombreUsuario] nvarchar(100) NOT NULL,
        [NombreUsuarioNormalizado] nvarchar(100) NOT NULL,
        [HashContrasena] nvarchar(512) NOT NULL,
        [Rol] nvarchar(30) NOT NULL,
        [Activo] bit NOT NULL,
        [FechaCreacionUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Identificador])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219234734_CrearUsuarios'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_NombreUsuarioNormalizado] ON [Usuarios] ([NombreUsuarioNormalizado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219234734_CrearUsuarios'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261219234734_CrearUsuarios', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220001944_AgregarParametrosCotizacion'
)
BEGIN
    CREATE TABLE [ParametrosCotizacion] (
        [Identificador] int NOT NULL,
        [TarifaBase] decimal(18,2) NOT NULL,
        [PesoBase] decimal(18,3) NOT NULL,
        [ValorKilogramoAdicional] decimal(18,2) NOT NULL,
        [ValorDeclaradoMaximo] decimal(18,2) NOT NULL,
        [VolumenMaximo] decimal(18,6) NOT NULL,
        [TasaIva] decimal(7,6) NOT NULL,
        CONSTRAINT [PK_ParametrosCotizacion] PRIMARY KEY ([Identificador])
    );
    CREATE TABLE [RangosValorDeclarado] (
        [Identificador] int NOT NULL,
        [ParametrosCotizacionIdentificador] int NOT NULL,
        [DesdeExclusivo] decimal(18,2) NOT NULL,
        [HastaIncluido] decimal(18,2) NOT NULL,
        [Porcentaje] decimal(7,6) NOT NULL,
        CONSTRAINT [PK_RangosValorDeclarado] PRIMARY KEY ([Identificador]),
        CONSTRAINT [FK_RangosValorDeclarado_ParametrosCotizacion_ParametrosCotizacionIdentificador]
            FOREIGN KEY ([ParametrosCotizacionIdentificador]) REFERENCES [ParametrosCotizacion] ([Identificador]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220001944_AgregarParametrosCotizacion'
)
BEGIN
    CREATE INDEX [IX_RangosValorDeclarado_ParametrosCotizacionIdentificador] ON [RangosValorDeclarado] ([ParametrosCotizacionIdentificador]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220001944_AgregarParametrosCotizacion'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261220001944_AgregarParametrosCotizacion', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    CREATE TABLE [ConsecutivosEnvio] (
        [Identificador] int NOT NULL,
        [UltimoNumero] bigint NOT NULL,
        CONSTRAINT [PK_ConsecutivosEnvio] PRIMARY KEY ([Identificador])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Identificador', N'UltimoNumero') AND [object_id] = OBJECT_ID(N'[ConsecutivosEnvio]'))
        SET IDENTITY_INSERT [ConsecutivosEnvio] ON;
    EXEC(N'INSERT INTO [ConsecutivosEnvio] ([Identificador], [UltimoNumero])
    VALUES (1, CAST(1000000 AS bigint))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Identificador', N'UltimoNumero') AND [object_id] = OBJECT_ID(N'[ConsecutivosEnvio]'))
        SET IDENTITY_INSERT [ConsecutivosEnvio] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    CREATE TABLE [Ciudades] (
        [Codigo] varchar(5) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Departamento] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Ciudades] PRIMARY KEY ([Codigo])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    CREATE TABLE [Envios] (
        [Identificador] uniqueidentifier NOT NULL,
        [NumeroGuia] bigint NOT NULL,
        [Liquidacion_CargoValorDeclarado] decimal(18,2) NULL,
        [Liquidacion_Iva] decimal(18,2) NULL,
        [Liquidacion_PesoBase] decimal(18,3) NULL,
        [Liquidacion_PorcentajeIva] decimal(9,6) NULL,
        [Liquidacion_PorcentajeRecargo] decimal(9,6) NULL,
        [Liquidacion_Subtotal] decimal(18,2) NULL,
        [Liquidacion_TarifaBase] decimal(18,2) NULL,
        [Liquidacion_Total] decimal(18,2) NULL,
        [Liquidacion_ValorBruto] decimal(18,2) NULL,
        [Liquidacion_ValorKilogramoAdicional] decimal(18,2) NULL,
        [OperadorIdentificador] uniqueidentifier NOT NULL,
        [FechaRegistroUtc] datetimeoffset NOT NULL,
        [Remitente_TipoDocumento] nvarchar(10) NOT NULL,
        [Remitente_NumeroDocumento] nvarchar(30) NOT NULL,
        [Remitente_PrimerNombre] nvarchar(60) NOT NULL,
        [Remitente_SegundoNombre] nvarchar(60) NOT NULL,
        [Remitente_PrimerApellido] nvarchar(60) NOT NULL,
        [Remitente_SegundoApellido] nvarchar(60) NOT NULL,
        [Remitente_CodigoCiudad] varchar(5) NOT NULL,
        [Remitente_Direccion] nvarchar(200) NOT NULL,
        [Remitente_Telefono] nvarchar(20) NOT NULL,
        [Destinatario_TipoDocumento] nvarchar(10) NOT NULL,
        [Destinatario_NumeroDocumento] nvarchar(30) NOT NULL,
        [Destinatario_PrimerNombre] nvarchar(60) NOT NULL,
        [Destinatario_SegundoNombre] nvarchar(60) NOT NULL,
        [Destinatario_PrimerApellido] nvarchar(60) NOT NULL,
        [Destinatario_SegundoApellido] nvarchar(60) NOT NULL,
        [Destinatario_CodigoCiudad] varchar(5) NOT NULL,
        [Destinatario_Direccion] nvarchar(200) NOT NULL,
        [Destinatario_Telefono] nvarchar(20) NOT NULL,
        [Peso] decimal(18,3) NOT NULL,
        [Largo] decimal(18,3) NOT NULL,
        [Ancho] decimal(18,3) NOT NULL,
        [Alto] decimal(18,3) NOT NULL,
        [Volumen] decimal(18,9) NOT NULL,
        [ValorDeclarado] decimal(18,0) NOT NULL,
        CONSTRAINT [PK_Envios] PRIMARY KEY ([Identificador]),
        CONSTRAINT [CK_Envios_PaquetePositivo] CHECK ([Peso] > 0 AND [Largo] > 0 AND [Ancho] > 0 AND [Alto] > 0 AND [Volumen] > 0 AND [ValorDeclarado] > 0),
        CONSTRAINT [FK_Envios_Ciudades_Destinatario_CodigoCiudad] FOREIGN KEY ([Destinatario_CodigoCiudad]) REFERENCES [Ciudades] ([Codigo]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Envios_Ciudades_Remitente_CodigoCiudad] FOREIGN KEY ([Remitente_CodigoCiudad]) REFERENCES [Ciudades] ([Codigo]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Envios_Usuarios_OperadorIdentificador] FOREIGN KEY ([OperadorIdentificador]) REFERENCES [Usuarios] ([Identificador]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Envios_NumeroGuia] ON [Envios] ([NumeroGuia]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    CREATE INDEX [IX_Envios_Destinatario_CodigoCiudad] ON [Envios] ([Destinatario_CodigoCiudad]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    CREATE INDEX [IX_Envios_OperadorIdentificador] ON [Envios] ([OperadorIdentificador]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    CREATE INDEX [IX_Envios_Remitente_CodigoCiudad] ON [Envios] ([Remitente_CodigoCiudad]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220040334_RegistrarEnviosYCiudades'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261220040334_RegistrarEnviosYCiudades', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220052126_CompatibilizarGuiasYCobros'
)
BEGIN
    IF COL_LENGTH(N'Envios', N'NumeroGuia') IS NULL
    BEGIN
        ALTER TABLE [Envios] ADD [NumeroGuia] bigint NULL;
        EXEC(N';WITH [Ordenados] AS (
            SELECT [Identificador], 1000000 + ROW_NUMBER() OVER (ORDER BY [FechaRegistroUtc], [Identificador]) AS [Numero]
            FROM [Envios]
        ) UPDATE [e] SET [NumeroGuia] = [o].[Numero]
          FROM [Envios] AS [e] INNER JOIN [Ordenados] AS [o] ON [e].[Identificador] = [o].[Identificador];');
        EXEC(N'ALTER TABLE [Envios] ALTER COLUMN [NumeroGuia] bigint NOT NULL;');
    END;
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Envios_NumeroGuia' AND [object_id] = OBJECT_ID(N'Envios'))
        EXEC(N'CREATE UNIQUE INDEX [IX_Envios_NumeroGuia] ON [Envios] ([NumeroGuia]);');
    IF OBJECT_ID(N'ConsecutivosEnvio', N'U') IS NULL
        CREATE TABLE [ConsecutivosEnvio] ([Identificador] int NOT NULL PRIMARY KEY, [UltimoNumero] bigint NOT NULL);
    EXEC(N'IF NOT EXISTS (SELECT 1 FROM [ConsecutivosEnvio] WHERE [Identificador] = 1)
        INSERT INTO [ConsecutivosEnvio] ([Identificador], [UltimoNumero]) SELECT 1, COALESCE(MAX([NumeroGuia]), 1000000) FROM [Envios];
        UPDATE [ConsecutivosEnvio] SET [UltimoNumero] = (SELECT MAX([NumeroGuia]) FROM [Envios])
        WHERE [Identificador] = 1 AND [UltimoNumero] < (SELECT MAX([NumeroGuia]) FROM [Envios]);');
    IF COL_LENGTH(N'Envios', N'Liquidacion_CargoValorDeclarado') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_CargoValorDeclarado] decimal(18,2) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_Iva') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_Iva] decimal(18,2) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_PesoBase') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_PesoBase] decimal(18,3) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_PorcentajeIva') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_PorcentajeIva] decimal(9,6) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_PorcentajeRecargo') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_PorcentajeRecargo] decimal(9,6) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_Subtotal') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_Subtotal] decimal(18,2) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_TarifaBase') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_TarifaBase] decimal(18,2) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_Total') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_Total] decimal(18,2) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_ValorBruto') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_ValorBruto] decimal(18,2) NULL;
    IF COL_LENGTH(N'Envios', N'Liquidacion_ValorKilogramoAdicional') IS NULL
        ALTER TABLE [Envios] ADD [Liquidacion_ValorKilogramoAdicional] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220052126_CompatibilizarGuiasYCobros'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261220052126_CompatibilizarGuiasYCobros', N'10.0.16');
END;

COMMIT;
GO
