using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Identity.Models
{
    public class RefreshTokenInfo
    {
        [Key]
        public int RefreshTokenInfoID { get; set; }
        [Required]
        public string UserID { get; set; }
        [Required]
        public string Token { get; set; }
        [Required]
        public DateTime ExpireAt { get; set; }
        [Required]
        public bool IsRevoked { get; set; }
    }
}
