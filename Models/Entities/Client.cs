using System.ComponentModel.DataAnnotations;
using Microsoft.Net.Http.Headers;

namespace TechAir_Backend_API.Models.Entities
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string ServiceAddress { get; set; } = string.Empty;
        public bool IsActive{get; set;} = true;
        public List<Asset> Assets { get; set; } = new List<Asset>();


    }
}