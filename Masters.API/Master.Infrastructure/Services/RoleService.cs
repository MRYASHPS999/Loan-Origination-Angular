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
    public class RoleService : IRoleService
    {

        private readonly ApplicationDbContext db;
        private readonly IMapper mapper;

        public RoleService(ApplicationDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public void AddRole(RolesDTO roles)
        {
            var userEntity = mapper.Map<Roles>(roles);
            db.roles.Add(userEntity);
            db.SaveChanges();
        }

        public void DeleteRole(int id)
        {
            var data = db.roles.Find(id);
            db.roles.Remove(data);
            db.SaveChanges();

        }

        public List<RolesDTO> GetAllRole()
        {
            var data = db.roles.ToList();
            return mapper.Map<List<RolesDTO>>(data);
        }

        public RolesDTO GetRoleById(int id)
        {
            var data = db.roles.Find(id);
            return mapper.Map<RolesDTO>(data);

        }

        public void UpdateRole(int id, RolesDTO role)
        {
            var userEntity = mapper.Map<Roles>(role);
            db.roles.Update(userEntity);
            db.SaveChanges();

        }

    }
}
