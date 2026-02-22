using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Present
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        public string? Description { get; set; }
        [Required]
        public int Price { get; set; }
        public int? WinnerId { get; set; }
        public Person? Winner { get; set; }
        public int DonorId { get; set; }
        public string? PictureUrl { get; set; }
        public int Category { get; set; }
        public int PurchacesAmount { get; set; }
    }
}
