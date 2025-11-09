using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Persistence
{
    public static class PersistenceServicesRegistration
    {
        public static IServiceCollection ConfigurePersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SBGRVDbContext>(options =>
               options.UseSqlServer(
                   configuration.GetConnectionString("SBGRVConnectionString")));


          services.AddScoped(typeof(ISBGRVRepository<>), typeof(SBGRVRepository<>));
          services.AddScoped<IUnitOfWork, UnitOfWork>();



            return services;
        }
    }
}
