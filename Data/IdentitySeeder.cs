using Microsoft.AspNetCore.Identity;

  namespace SakilaApp.Data;

  public static class IdentitySeeder
  {
      public static async Task SeedAsync(IServiceProvider serviceProvider)
      {
          var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
          var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

          string[] roles = { "Administrador", "Supervisor", "Operador", "Consulta" };

          foreach (var role in roles)
          {
              if (!await roleManager.RoleExistsAsync(role))
                  await roleManager.CreateAsync(new IdentityRole(role));
          }

          var usuarios = new[]
          {
              (Email: "admin@espe.edu.ec",      Password: "Admin123*",      Rol: "Administrador"),
              (Email: "supervisor@espe.edu.ec", Password: "Supervisor123*", Rol: "Supervisor"),
              (Email: "operador@espe.edu.ec",   Password: "Operador123*",   Rol: "Operador"),
              (Email: "consulta@espe.edu.ec",   Password: "Consulta123*",   Rol: "Consulta"),
          };

          foreach (var (Email, Password, Rol) in usuarios)
          {
              var user = await userManager.FindByEmailAsync(Email);
              if (user == null)
              {
                  user = new IdentityUser { UserName = Email, Email = Email, EmailConfirmed = true };
                  await userManager.CreateAsync(user, Password);
              }
              else
              {
                  if (!user.EmailConfirmed)
                  {
                      user.EmailConfirmed = true;
                      await userManager.UpdateAsync(user);
                  }
                  if (!await userManager.CheckPasswordAsync(user, Password))
                  {
                      var token = await userManager.GeneratePasswordResetTokenAsync(user);
                      await userManager.ResetPasswordAsync(user, token, Password);
                  }
              }

              if (!await userManager.IsInRoleAsync(user, Rol))
                  await userManager.AddToRoleAsync(user, Rol);
          }
      }
  }