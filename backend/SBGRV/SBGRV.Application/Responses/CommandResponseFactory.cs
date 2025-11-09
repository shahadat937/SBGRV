using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Responses
{

    public static class CommandResponseFactory
    {
        public static BaseCommandResponse Success(string message, int id)
        {
            return new BaseCommandResponse
            {
                Success = true,
                Message = message,
                Id = id
            };
        }

        public static BaseCommandResponse Failure(string message, List<string> errors = null)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = message,
                Errors = errors ?? new List<string>()
            };
        }
    }

}
