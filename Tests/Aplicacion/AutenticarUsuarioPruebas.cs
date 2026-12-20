using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Aplicacion.Servicios;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;
using Tests.Ayudantes;

namespace Tests.Aplicacion;

public sealed class AutenticarUsuarioPruebas
{
    [Fact]
    public async Task Ejecutar_ConsultaNombreNormalizadoYEmiteTokenParaUsuarioActivo()
    {
        RepositorioUsuariosPruebas repositorio = new() { Usuario = DatosAutenticacionPruebas.CrearUsuario() };
        ProtectorPruebas protector = new() { Resultado = true };
        EmisorPruebas emisor = new();
        AutenticarUsuario casoDeUso = new(repositorio, new NormalizadorNombreUsuario(), protector, emisor);
        RespuestaAutenticacionDto respuesta = await casoDeUso.EjecutarAsync(
            new SolicitudAutenticacionDto(" OPERADOR.Prueba ", "contrasena"), CancellationToken.None);

        Assert.Equal("OPERADOR.PRUEBA", repositorio.NombreConsultado);
        Assert.Equal(repositorio.Usuario.HashContrasena, protector.HashRecibido);
        Assert.Equal("contrasena", protector.ContrasenaRecibida);
        Assert.Same(emisor.Respuesta, respuesta);
        Assert.Same(repositorio.Usuario, emisor.UsuarioRecibido);
    }

    [Theory]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public async Task Ejecutar_DevuelveElMismoErrorSinRevelarSiElUsuarioExiste(
        bool existeUsuario, bool usuarioActivo, bool contrasenaValida)
    {
        Usuario? usuario = existeUsuario ? DatosAutenticacionPruebas.CrearUsuario() : null;
        if (usuario is not null) { usuario.Activo = usuarioActivo; }
        RepositorioUsuariosPruebas repositorio = new() { Usuario = usuario };
        ProtectorPruebas protector = new() { Resultado = contrasenaValida };
        EmisorPruebas emisor = new();
        AutenticarUsuario casoDeUso = new(repositorio, new NormalizadorNombreUsuario(), protector, emisor);

        CredencialesInvalidasExcepcion excepcion = await Assert.ThrowsAsync<CredencialesInvalidasExcepcion>(() =>
            casoDeUso.EjecutarAsync(new SolicitudAutenticacionDto("operador.prueba", "incorrecta"), CancellationToken.None));
        Assert.Equal("Las credenciales de acceso no son validas.", excepcion.Message);
        Assert.True(protector.VerificacionInvocada);
        Assert.Null(emisor.UsuarioRecibido);
    }

    [Fact]
    public async Task Ejecutar_PropagaLaCancelacion()
    {
        AutenticarUsuario casoDeUso = new(new RepositorioUsuariosPruebas(), new NormalizadorNombreUsuario(),
            new ProtectorPruebas(), new EmisorPruebas());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => casoDeUso.EjecutarAsync(
            new SolicitudAutenticacionDto("operador.prueba", "contrasena"), new CancellationToken(true)));
    }

    private sealed class ProtectorPruebas : IProtectorContrasenas
    {
        public bool Resultado { get; init; }
        public bool VerificacionInvocada { get; private set; }
        public string? HashRecibido { get; private set; }
        public string? ContrasenaRecibida { get; private set; }
        public string CrearHash(string contrasena) => throw new NotSupportedException();
        public bool Verificar(string? hashContrasena, string contrasena)
        {
            VerificacionInvocada = true;
            HashRecibido = hashContrasena;
            ContrasenaRecibida = contrasena;
            return Resultado;
        }
    }

    private sealed class EmisorPruebas : IEmisorTokenAcceso
    {
        public Usuario? UsuarioRecibido { get; private set; }
        public RespuestaAutenticacionDto Respuesta { get; } = new("token-de-prueba", "Bearer", DateTimeOffset.UtcNow,
            new UsuarioAutenticadoDto(Guid.NewGuid(), "operador.prueba", "Operador"));
        public RespuestaAutenticacionDto Emitir(Usuario usuario)
        {
            UsuarioRecibido = usuario;
            return Respuesta;
        }
    }
}
