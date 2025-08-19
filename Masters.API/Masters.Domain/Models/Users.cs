using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Domain.Models
{
    public class Users
    {

        [Key]
        public int UserId { get; set; }


        public string Username { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }



        //Navigation Properties
        public List<UserRoles> userRoles { get; set; }

        [ForeignKey("employment")]
        public int EmploymentTypeId { get; set; }
        public Employment employment { get; set; }

        //public List<Department> depts { get; set; }


        //public List<Occupation> occupations { get; set; }

    }
}
