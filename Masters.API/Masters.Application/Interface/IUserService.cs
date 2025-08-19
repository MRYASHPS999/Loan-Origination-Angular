using Masters.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Application.Interface
{
    public interface IUserService
    {

        void AddUser(UsersDTO users);

        UsersDTO GetUserById(int id);
        void UpdateUser(int id, UsersDTO user);
        void DeleteUser(int id);
        List<UsersDTO> GetAllUsers();


    }

}
