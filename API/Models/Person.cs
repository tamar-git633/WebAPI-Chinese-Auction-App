using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    [Index(nameof(UserName), IsUnique = true)]
    //[Index(nameof(Email), IsUnique = true)]
    //[Index(nameof(Phone), IsUnique = true)]
    [Index(nameof(Password), IsUnique = true)]
    public class Person
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(10)]
        public string FirstName { get; set; }
        [MaxLength(10)]
        public string LastName { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string? Password { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, MaxLength(10)]
        public string Phone { get; set; }
        public String Role { get; set; } = "user";

    }
}
