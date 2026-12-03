using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data
{
    [Index(nameof(UserName), IsUnique = true)]
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(25)]
        public string UserName { get; set; }

        // PBKDF2 räsi koos soolaga on base64 kujul 64 märki
        [Required]
        [StringLength(100)]
        public string PasswordHash { get; set; }

        public bool IsAdmin { get; set; }

        public IList<Order> Orders { get; set; }

        public User()
        {
            Orders = new List<Order>();
        }
    }
}
