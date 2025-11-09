using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Constants;
using SBGRV.Application.Helpers;
using SBGRV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Persistence
{
    public abstract class AuditableDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditableDbContext(DbContextOptions options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            {
            var userId = "SYSTEM";
            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext?.User?.Identity?.IsAuthenticated == true)
            {
                userId = httpContext.User.FindFirst(CustomClaimTypes.Uid)?.Value
                         ?? httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? "SYSTEM";
            }

            // Use localized time instead of DateTime.Now
            var localizedTime = DateTimeHelper.GetLocalizedTime("Asia/Dhaka");


            foreach (var entry in ChangeTracker.Entries<BaseDomainEntity>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified))
            {
                entry.Entity.LastModifiedDate = localizedTime;
                entry.Entity.LastModifiedBy = userId;

                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DateCreated = localizedTime;
                    entry.Entity.CreatedBy = userId;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }


    }
}
