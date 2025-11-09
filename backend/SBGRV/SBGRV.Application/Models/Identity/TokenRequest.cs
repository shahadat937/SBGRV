using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Models.Identity
{
    public class TokenRequest
    {
        public string PreviousToken { get; set; }
        public string? RefreshToken { get; set; }
    }
}
