using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Models.Identity
{
    public class JwtSettings
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public double DurationInMinutes { get; set; }
        public double RememberDurationInMinutes { get; set; }
        public int AccessTokenExpirationTime { get; set; }
        public int RefreshTokenExpirationTime { get; set; } =14;
    }
}
