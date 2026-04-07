// Problem 11 Həll: Hardcoded credentials silindi, IConfiguration ilə appsettings.json-dan okunur
//
// Əvvəl: password = "Mirfarid_2025!@0_"  ← birbaşa kodda
// İndiki: config.GetValue<string>("Seed:AdminPassword")  ← appsettings.json-dan

using Entities.TableModels.Membership;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Seeds
{
    public static class AdminSeed
    {
        public static async Task SeedAsync(
    UserManager<AppUser> userManager,
    RoleManager<AppRole> roleManager,
    IConfiguration configuration)
        {
            var adminEmail = configuration["Admin:Email"];
            var adminPassword = configuration["Admin:Password"];
            // 1. Admin role
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new AppRole { Name = "Admin" });
            }

            // 2. Admin user
           

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "System Admin"
                };

                await userManager.CreateAsync(adminUser, adminPassword);
            }
            else
            {
                adminUser.Email = adminEmail;
                adminUser.UserName = adminEmail;
                await userManager.UpdateAsync(adminUser);
                // 🔴 ƏSAS HƏLL BURADIR — PAROLU YENİLƏ
                var token = await userManager.GeneratePasswordResetTokenAsync(adminUser);
                await userManager.ResetPasswordAsync(adminUser, token, adminPassword);
            }

            // 3. ROLE VERİLİR (ƏSAS HİSSƏ)
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }


        // ─── Role Seed ───────────────────────────────────
        private static async Task SeedRoleAsync(
            RoleManager<AppRole> roleManager,
            string roleName)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                Console.WriteLine($"[Seed] '{roleName}' role already exists.");
                return;
            }

            var result = await roleManager.CreateAsync(new AppRole { Name = roleName });

            if (result.Succeeded)
                Console.WriteLine($"[Seed] '{roleName}' role created successfully.");
            else
                Console.WriteLine($"[Seed] Role creation failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        // ─── User Seed ───────────────────────────────────
        private static async Task<AppUser?> SeedUserAsync(
            UserManager<AppUser> userManager,
            string email,
            string userName,
            string password,
            string firstName,
            string lastName)
        {
            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                Console.WriteLine($"[Seed] User '{email}' already exists.");
                return existingUser;
            }

            var user = new AppUser
            {
                FirstName = firstName,
                LastName = lastName,
                UserName = userName,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                Console.WriteLine($"[Seed] User '{userName}' created successfully.");
                return user;
            }

            Console.WriteLine($"[Seed] User creation failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            return null;
        }

        // ─── Role Assignment ─────────────────────────────
        private static async Task AssignRoleAsync(
            UserManager<AppUser> userManager,
            AppUser user,
            string roleName)
        {
            if (await userManager.IsInRoleAsync(user, roleName))
            {
                Console.WriteLine($"[Seed] User '{user.UserName}' already has '{roleName}' role.");
                return;
            }

            var result = await userManager.AddToRoleAsync(user, roleName);

            if (result.Succeeded)
                Console.WriteLine($"[Seed] '{roleName}' role assigned to '{user.UserName}'.");
            else
                Console.WriteLine($"[Seed] Role assignment failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }
}
//using Entities.TableModels.Membership;
//using Microsoft.AspNetCore.Identity;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DAL.Seeds
//{

//    public static class AdminSeed
//    {
//        public static async Task SeedAsync(
//            UserManager<AppUser> userManager,
//            RoleManager<AppRole> roleManager)
//        {
//            string roleName = "SuperAdmin";
//            string email = "info@mirfarid.com";
//            string userName = "Mirfarid";
//            string password = "Mirfarid_2025!@0_";

//            await SeedRoleAsync(roleManager, roleName);
//            var user = await SeedUserAsync(userManager, email, userName, password);

//            if (user != null)
//                await AssignRoleAsync(userManager, user, roleName);
//        }

//        // ─── Role Seed ───────────────────────────────────
//        private static async Task SeedRoleAsync(
//            RoleManager<AppRole> roleManager,
//            string roleName)
//        {
//            if (await roleManager.RoleExistsAsync(roleName))
//            {
//                Console.WriteLine($"[Seed] '{roleName}' role already exists.");
//                return;
//            }

//            var result = await roleManager.CreateAsync(new AppRole { Name = roleName });

//            if (result.Succeeded)
//                Console.WriteLine($"[Seed] '{roleName}' role created successfully.");
//            else
//                Console.WriteLine($"[Seed] Role creation failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
//        }

//        // ─── User Seed ───────────────────────────────────
//        private static async Task<AppUser?> SeedUserAsync(
//            UserManager<AppUser> userManager,
//            string email,
//            string userName,
//            string password)
//        {
//            var existingUser = await userManager.FindByEmailAsync(email);

//            if (existingUser != null)
//            {
//                Console.WriteLine($"[Seed] User '{email}' already exists.");
//                return existingUser;
//            }

//            var user = new AppUser
//            {
//                FirstName = "Mirfarid",
//                LastName = "Aghalarov",
//                UserName = userName,
//                Email = email,
//                EmailConfirmed = true
//            };

//            var result = await userManager.CreateAsync(user, password);

//            if (result.Succeeded)
//            {
//                Console.WriteLine($"[Seed] User '{userName}' created successfully.");
//                return user;
//            }

//            Console.WriteLine($"[Seed] User creation failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
//            return null;
//        }

//        // ─── Role Assignment ─────────────────────────────
//        private static async Task AssignRoleAsync(
//            UserManager<AppUser> userManager,
//            AppUser user,
//            string roleName)
//        {
//            if (await userManager.IsInRoleAsync(user, roleName))
//            {
//                Console.WriteLine($"[Seed] User '{user.UserName}' already has '{roleName}' role.");
//                return;
//            }

//            var result = await userManager.AddToRoleAsync(user, roleName);

//            if (result.Succeeded)
//                Console.WriteLine($"[Seed] '{roleName}' role assigned to '{user.UserName}'.");
//            else
//                Console.WriteLine($"[Seed] Role assignment failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
//        }
//    }

    //public static class AdminSeed
    //{
    //    public static async Task SeedAsync(
    //        UserManager<AppUser> userManager,
    //        RoleManager<AppRole> roleManager)
    //    {
    //        if (!await roleManager.RoleExistsAsync("Admin"))
    //            await roleManager.CreateAsync(new AppRole { Name = "Admin" });

    //        var admin = await userManager.FindByEmailAsync("admin@site.com");
    //        if (admin == null)
    //        {
    //            admin = new AppUser
    //            {
    //                UserName = "admin@site.com",
    //                Email = "admin@site.com",
    //                FullName = "System Admin"
    //            };

    //            await userManager.CreateAsync(admin, "Admin123!");
    //            await userManager.AddToRoleAsync(admin, "Admin");
    //        }
    //    }
    //}

