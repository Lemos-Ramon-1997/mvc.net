
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class User : BaseEntity
    {
        [StringLength(255)]
        public string Username { get; set; }
        [StringLength(255)]
        public string Email { get; set; }

        public bool IsAdmin { get; set; }

        [StringLength(255)]
        public string Password { get; set; }

    }

}