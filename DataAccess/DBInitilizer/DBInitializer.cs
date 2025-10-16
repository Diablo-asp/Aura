using DataAccess.Data;
using DataAccess.IDBInitilizer;
using Entities.Models;
using Entities.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DBInitilizer
{
    public class DBInitializer : IDBInitializer
    {
        private readonly ApplicationDbContext _Context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public DBInitializer(ApplicationDbContext dbContext,RoleManager<IdentityRole> roleManager,UserManager<ApplicationUser> userManager) 
        {
            _Context = dbContext;
            _roleManager = roleManager;
            _userManager = userManager;
        }
        public void Initialize()
        {
            if(_Context.Database.GetPendingMigrations().Any())
            {
                _Context.Database.Migrate();
            }

            if(_roleManager.Roles.IsNullOrEmpty())
            {
                _roleManager.CreateAsync(new(SD.SuperAdmin)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new(SD.Admin)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new(SD.Employee)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new(SD.Customer)).GetAwaiter().GetResult();

                _userManager.CreateAsync(new()
                {
                    FirstName = "Super",
                    LastName = "Admin",
                    UserName = "SuperAdmin",
                    Email = "di0ab0lo0@gmail.com",
                    EmailConfirmed = true,
                }, "Admin123&").GetAwaiter().GetResult();

                var user = _userManager.FindByNameAsync("SuperAdmin").GetAwaiter().GetResult();

                _userManager.AddToRoleAsync(user, SD.SuperAdmin).GetAwaiter().GetResult();

            }
        }
    }
}
