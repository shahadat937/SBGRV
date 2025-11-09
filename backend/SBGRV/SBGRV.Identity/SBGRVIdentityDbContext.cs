using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SBGRV.Identity.Configurations;
using SBGRV.Identity.Models;

namespace SBGRV.Identity
{
    public class SBGRVIdentityDbContext : IdentityDbContext<ApplicationUser>
    {
        public SBGRVIdentityDbContext(DbContextOptions<SBGRVIdentityDbContext> options)
            : base(options)
        {
        }


        public virtual DbSet<RefreshTokenInfo> RefreshTokenInfo { get; set; } = null!;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            //optionsBuilder.ConfigureWarnings(static warnings => warnings.Log(CoreEventId.ModelValidationWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
        }
   
    }
}
