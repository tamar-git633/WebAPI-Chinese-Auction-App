using System;
using System.Collections.Generic;
using API.Models;
using System.ComponentModel.DataAnnotations;

namespace API.DTOs
{
    public class PersonDTOs
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "שם פרטי הוא שדה חובה")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "שם משפחה הוא שדה חובה")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "אימייל הוא שדה חובה")]
        [EmailAddress(ErrorMessage = "פורמט האימייל אינו תקין")]
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
    }
}

