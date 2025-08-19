using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Domain.DTO
{
    public class LoginAuthDTO
    {

        public int UserId { get; set; }
        public string Username { get; set; }

        //public string Email { get; set; }

        public string Token { get; set; }

    }


}
