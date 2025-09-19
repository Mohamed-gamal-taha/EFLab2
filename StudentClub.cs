using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFLab2
{
 
    public class StudentClub
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int ClubId { get; set; }
        public Club Club { get; set; } = null!;
    }
}
