using AutoMapper;
using Masters.Application.Interface;
using Masters.Infrastructure.Data;
using Masters.Domain.DTO;
using Masters.Domain.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Infrastructure.Services
{
    public class UserService : IUserService
    {

        private readonly ApplicationDbContext db;
        private readonly IMapper mapper;
        private readonly IPasswordHasher<Users> passwordHasher;

        public UserService(ApplicationDbContext db, IMapper mapper, IPasswordHasher<Users> passwordHasher)
        {
            this.db = db;
            this.mapper = mapper;
            this.passwordHasher = passwordHasher;
        }

        public void AddUser(UsersDTO usr)
        {
            var userEntity = mapper.Map<Users>(usr);

            // Hash password before saving
            userEntity.PasswordHash = passwordHasher.HashPassword(userEntity, usr.PasswordHash);

            db.users.Add(userEntity);
            db.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var data = db.users.Find(id);
            db.users.Remove(data);
            db.SaveChanges();

        }

        public List<UsersDTO> GetAllUsers()
        {
            var data = db.users.ToList();
            return mapper.Map<List<UsersDTO>>(data);
        }

        public UsersDTO GetUserById(int id)
        {
            var data = db.users.Find(id);
            return mapper.Map<UsersDTO>(data);

        }

        public void UpdateUser(int id, UsersDTO user)
        {
            var data = db.users.FirstOrDefault(u => u.UserId == id);
            if (data != null)
            {



                if (user.PasswordHash != null)
                {
                    string newpwdhash = passwordHasher.HashPassword(data, user.PasswordHash);

                    if (data.PasswordHash != newpwdhash)
                    {
                        data.PasswordHash = newpwdhash;
                    }
                }

                mapper.Map(user, data); // Updates the record
                data.CreatedAt = data.CreatedAt; // Keep original CreatedAt column intact(it is for time for first time data insertion) while updating the record

                data.PasswordHash = data.PasswordHash;



                db.SaveChanges();
            }
        }


    }
}
