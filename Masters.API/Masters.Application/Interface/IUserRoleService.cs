using Masters.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Application.Interface
{
    public interface IUserRoleService
    {

        void AddUserRole(UserRolesDTO userrole);

        UserRolesDTO GetUserRoleById(int id);
        void UpdateUserRole(int id, UserRolesDTO userrole);
        void DeleteUserRole(int id);
        List<UserRolesDTO> GetAllUserRoles();

    }

}
