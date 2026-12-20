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
