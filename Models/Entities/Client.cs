using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.Models.Entities
{
    public class Client : AuditableEntity
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;
        public bool IsActive{get; set;} = true;
        public List<Asset> Assets { get; set; } = new List<Asset>();


    }
}