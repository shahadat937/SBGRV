using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.DTOS.User
{
    public class PasswordChangeDto
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }


        public string ConfirmPassword { get; set; }
        public string UserId { get; set; }
        public int? TraineeId { get; set; }



    }
}
