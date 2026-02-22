using System;
using System.Collections.Generic;
using API.Models;

namespace API.DTOs
{
    public class DonorDTOs
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        //public List<String>? MyPresents { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
    }
}
