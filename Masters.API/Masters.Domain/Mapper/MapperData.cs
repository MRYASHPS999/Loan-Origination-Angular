using AutoMapper;
using Masters.Domain.DTO;
using Masters.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Domain.Mapper
{
    public class MapperData : Profile
    {


        public MapperData() 
        {

            CreateMap<Users, UsersDTO>().ReverseMap();

            //For login response
            CreateMap<Users, LoginAuthDTO>().ReverseMap();

            CreateMap<Users, LoginDTO>().ReverseMap();
            //for login response 

            CreateMap<Roles, RolesDTO>().ReverseMap();

            CreateMap<UserRoles, UserRolesDTO>().ReverseMap();

        }
        

    }
}
