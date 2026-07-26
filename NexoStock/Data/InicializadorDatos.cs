using Microsoft.AspNetCore.Identity;
using NexoStock.Models;

namespace NexoStock.Data
{
    public static class InicializadorDatos
    {
        public static async Task InicializarAsync(IServiceProvider servicios)
        {
            using var alcance = servicios.CreateScope();

            var administradorRoles = alcance.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var administradorUsuarios = alcance.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Administrador", "Vendedor" };

            foreach (var rol in roles)
            {
                if (!await administradorRoles.RoleExistsAsync(rol))
                {
                    await administradorRoles.CreateAsync(
                        new IdentityRole(rol));
                }
            }

            const string correoAdministrador = "admin@nexostock.com";
            const string claveAdministrador = "Admin123";

            var administrador = await administradorUsuarios
                .FindByEmailAsync(correoAdministrador);

            if (administrador == null)
            {
                administrador = new ApplicationUser
                {
                    NombreCompleto = "Administrador General",
                    UserName = correoAdministrador,
                    Email = correoAdministrador,
                    EmailConfirmed = true
                };

                var resultado = await administradorUsuarios
                    .CreateAsync(administrador, claveAdministrador);

                if (!resultado.Succeeded)
                {
                    var errores = string.Join(
                        "; ",
                        resultado.Errors.Select(error => error.Description));

                    throw new InvalidOperationException(errores);
                }
            }

            if (!await administradorUsuarios
                .IsInRoleAsync(administrador, "Administrador"))
            {
                await administradorUsuarios.AddToRoleAsync(
                    administrador,
                    "Administrador");
            }

            const string correoVendedor = "vendedor@nexostock.com";
            const string claveVendedor = "Vendedor123";

            var vendedor = await administradorUsuarios
                .FindByEmailAsync(correoVendedor);

            if (vendedor == null)
            {
                vendedor = new ApplicationUser
                {
                    NombreCompleto = "Vendedor de Prueba",
                    UserName = correoVendedor,
                    Email = correoVendedor,
                    EmailConfirmed = true
                };

                var resultadoVendedor = await administradorUsuarios
                    .CreateAsync(vendedor, claveVendedor);

                if (!resultadoVendedor.Succeeded)
                {
                    var errores = string.Join(
                        "; ",
                        resultadoVendedor.Errors.Select(error => error.Description));

                    throw new InvalidOperationException(errores);
                }
            }

            if (!await administradorUsuarios.IsInRoleAsync(vendedor, "Vendedor"))
            {
                await administradorUsuarios.AddToRoleAsync(
                    vendedor,
                    "Vendedor");
            }
        }
    }
}