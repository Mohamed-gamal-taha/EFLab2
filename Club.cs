using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFLab2
{
    public enum ClubType
    {
        Sports,
        Music,
        Art,
        Science
    }

    public class Club
    {
        public int ClubId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EnumDataType(typeof(ClubType))]
        public ClubType Type { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
