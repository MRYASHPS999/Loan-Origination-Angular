using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Domain.Models
{
    public class UserRoles
    {

        [Key]
        public int UserRoleId { get; set; }


        //navigation Property
        [ForeignKey("users")]
        public int UserId { get; set; }
        public Users users { get; set; }


        [ForeignKey("roles")]
        public int RoleId { get; set; }
        public Roles roles { get; set; }

        //navigation propert ends



        public DateTime AssignedAt { get; set; }


    }
}
