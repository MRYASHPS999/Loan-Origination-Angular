using Masters.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Application.Interface
{
    public interface IJwtAuthService
    {

        //public LoginAuthDTO UserLogin(LoginDTO loginDto);

        LoginAuthDTO AuthenticateUser(LoginDTO loginDto);

    }

}
