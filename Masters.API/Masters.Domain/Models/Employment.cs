using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Domain.Models
{
    public class Employment
    {
        [Key]
        public int EmploymentTypeId { get; set; }

        [MaxLength(50)]
        public string TypeCode { get; set; }

        [MaxLength(100)]
        public string TypeName { get; set; }

        [MaxLength(255)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public List<Users> usrs { get; set; }

    }

}
