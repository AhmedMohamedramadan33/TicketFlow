using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.DAL.Entities;
using TicketFlow.DAL.Repositories.Implementation;
using TicketFlow.DAL.Repositories.Interfaces;

namespace TicketFlow.DAL
{
    public static class RegisterationDALServices
    {
        public static IServiceCollection RegisterDALServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;
            })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<AppDbContext>();
         services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
