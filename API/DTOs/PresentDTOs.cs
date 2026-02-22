using System;
using System.Collections.Generic;
using API.Models;

namespace API.DTOs
{
    public class PresentDTOs
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Price { get; set; }
        public int? WinnerId { get; set; }
        public string? WinnerName { get; set; }
        //public Person? Winner { get; set; }
        public int DonorId { get; set; }
        public string? PictureUrl { get; set; }
        public int CategoryId { get; set; }
        public int PurchacesAmount { get; set; }
    }
}