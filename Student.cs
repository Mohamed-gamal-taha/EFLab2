using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFLab2
{
  
    public class Student
    {
        public int StudentId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int Level { get; set; }

        public ICollection<Club> Clubs { get; set; } = new List<Club>();
    }
}
