using System;
using System.Linq;
using System.Threading.Tasks;
using ContactosApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ContactosApi.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Apply migrations
            await context.Database.MigrateAsync();

            // Seed default usuario if none exists
            if (!context.Usuarios.Any())
            {
                context.Usuarios.Add(new Usuario
                {
                    Username = "contactos",
                    Password = "contactos"
                });

                await context.SaveChangesAsync();
            }
        }
    }
}
