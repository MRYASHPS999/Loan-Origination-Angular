using AutoMapper;
using Masters.Application.Interface;
using Masters.Infrastructure.Data;
using Masters.Domain.DTO;
using Masters.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Infrastructure.Services
{
    public class UserRoleService : IUserRoleService
    {

        private readonly ApplicationDbContext db;
        private readonly IMapper mapper;

        public UserRoleService(ApplicationDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public void AddUserRole(UserRolesDTO userrole)
        {
            var userEntity = mapper.Map<UserRoles>(userrole);
            db.userRoles.Add(userEntity);
            db.SaveChanges();
        }

        public void DeleteUserRole(int id)
        {
            var data = db.userRoles.Find(id);
            db.userRoles.Remove(data);
            db.SaveChanges();
        }

        public List<UserRolesDTO> GetAllUserRoles()
        {
            var data = db.userRoles.ToList();
            return mapper.Map<List<UserRolesDTO>>(data);
        }

        public UserRolesDTO GetUserRoleById(int id)
        {
            var data = db.userRoles.Find(id);
            return mapper.Map<UserRolesDTO>(data);
        }

        public void UpdateUserRole(int id, UserRolesDTO userrole)
        {
            var data = db.userRoles.FirstOrDefault(u => u.UserRoleId == id);
            if (data != null)
            {
                mapper.Map(userrole, data); // Updates the record
                data.AssignedAt = data.AssignedAt; // Keep original CreatedAt column intact(it is for time for first time data insertion) while updating the record

                db.SaveChanges();
            }
        }

    }
}
