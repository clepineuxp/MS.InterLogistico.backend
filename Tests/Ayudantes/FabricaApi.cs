using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests.Ayudantes;

public sealed class FabricaApi : WebApplicationFactory<Program>
{
    public string Entorno { get; set; } = "Development";

    protected override void ConfigureWebHost(IWebHostBuilder constructor)
    {
        constructor.UseEnvironment(Entorno);
    }
}
