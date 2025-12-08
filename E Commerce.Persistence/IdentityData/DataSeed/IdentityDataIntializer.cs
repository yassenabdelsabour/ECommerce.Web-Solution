using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Identity_Module;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.IdentityData.DataSeed
{
    public class IdentityDataIntializer : IDataIntializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataIntializer> Logger;
        public IdentityDataIntializer(UserManager<ApplicationUser> userManager ,
           RoleManager<IdentityRole> roleManager,ILogger<IdentityDataIntializer> logger )
        {
            _userManager = userManager;
            _roleManager = roleManager;

        }
        public async Task IntializeAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));

                }
                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser()
                    {
                        DisplayName = "Mohmed Tarek",
                        UserName= "MohmedTarek",
                        Email = "MohmedTarek@gmail.com",
                        PhoneNumber= "01000000000"
                    };
                    var user02 = new ApplicationUser()
                    {
                        DisplayName = "Salma Tarek",
                        UserName = "SalmaTarek",
                        Email = "SalmaTarek@gmail.com",
                        PhoneNumber = "01200000000"
                    };
                    await _userManager.CreateAsync(user01,"P@ssw0rd");
                    await _userManager.CreateAsync(user02, "P@ssw0rd");
                    await _userManager.AddToRoleAsync(user01, "Admin");
                    await _userManager.AddToRoleAsync(user02, "SuperAdmin");
                }
                }
            catch (Exception ex)
            {
               Logger.LogError("Error occured while seeding identity data");
            }
        }
    }
}
