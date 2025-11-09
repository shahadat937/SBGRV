using MediatR;
using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.Responses;
using SBGRV.Application.Attributes;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Behaviors
{
    public class AuditBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
         where TRequest : IRequest<TResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IAuthService _authService;
        string userId;
        string userName;
        public AuditBehavior(IUnitOfWork unitOfWork, IAuditService auditService, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _authService = authService;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            var response = await next();

            if (response is BaseCommandResponse cmdResponse && cmdResponse.Success && cmdResponse.Id.HasValue)
            {
                string action = request.GetType().Name.Contains("Create") ? "INSERT" :
                                request.GetType().Name.Contains("Update") ? "UPDATE" :
                                request.GetType().Name.Contains("Delete") ? "DELETE" : "UNKNOWN";

                // Get table name from attribute
                var tableAttr = request.GetType()
                                       .GetCustomAttributes(typeof(AuditTableAttribute), false)
                                       .FirstOrDefault() as AuditTableAttribute;

                string tableName = tableAttr?.TableName ?? request.GetType().Name.Replace("Command", "");

                // Get handler name (request type name)
                string handlerName = request.GetType().Name;

                string pkValue = cmdResponse.Id.Value.ToString();
                string modifiedValue = request.ToString();

             

                // ✅ Use actual user context from AuthService
                 userId = _authService.UserId;
                 userName = _authService.UserName;


                await _auditService.LogAsync(
                    action,
                    tableName,
                    pkValue,
                    modifiedValue,
                    userId,
                    userName,
                    handlerName,
                    actionByApp: "SBGRVApp"
                );
            }

            return response;
        }
    }
}