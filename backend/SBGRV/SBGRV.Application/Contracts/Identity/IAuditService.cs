using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Contracts.Identity
{
    public interface IAuditService
    {
       // Task LogAsync(string action, string tableName, string pkValue, string modifiedValue, string userId, string userName, string actionByApp = "SBGRVApp");
        Task LogAsync(string action, string tableName, string pkValue, string modifiedValue, string userId, string userName, string handlerName, string actionByApp = "SBGRVApp");
    }
}
