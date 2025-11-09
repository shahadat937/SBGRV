using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Identity.Services
{

    public class AuditService : IAuditService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task LogAsync(
            string action,
            string tableName,
            string pkValue,
            string modifiedValue,
            string userId,
            string userName,
            string handlerName,
            string actionByApp = "SBGRVApp")
        {
            var audit = new AuditRecord
            {
                TransactionId = Guid.NewGuid(),
                ActionName = action,
                TableName = tableName,
                PKValue = pkValue,
                ModifiedValue = modifiedValue,
                UserId = userId,
                UserName = userName,
                HandlerName = handlerName,
                ActionByApp = actionByApp,
                CreateDate = DateTime.Now
            };

            await _unitOfWork.Repository<AuditRecord>().Add(audit);
            await _unitOfWork.Save();
        }
    }

}
