using System;
using Fitcon.Areas.Identity.Data;
using Fitcon.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

[assembly: HostingStartup(typeof(Fitcon.Areas.Identity.IdentityHostingStartup))]
namespace Fitcon.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {

        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
                services.AddDbContext<FitconDBContext>(options =>
                    options.UseSqlServer(
                        context.Configuration.GetConnectionString("FitconDBContextConnection")));

                services.AddDefaultIdentity<ApplicationUser>(options =>
                  options.Password = new PasswordOptions
                  {
                      RequireDigit = false,
                      RequiredLength = 6,
                      RequireLowercase = false,
                      RequireUppercase = false,
                      //RequireNonLetterOrDigit = false,
                      RequireNonAlphanumeric = false,

                  })
                
                
                    //{

                    //    options.SignIn.RequireConfirmedAccount = false;
                    //    options.Password.RequireLowercase = false;
                    //    options.Password.RequireUppercase = false;

                    //})
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<FitconDBContext>();
                   

            });
        }
    }
}