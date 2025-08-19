using Masters.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Application.Interface
{
    public interface IRoleService
    {

        void AddRole(RolesDTO roles);

        RolesDTO GetRoleById(int id);
        void UpdateRole(int id, RolesDTO role);
        void DeleteRole(int id);
        List<RolesDTO> GetAllRole();

    }

}
