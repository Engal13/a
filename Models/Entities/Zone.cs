using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechAir_Backend_API.Models.Entities
{
    public class Country
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public List<State>? States { get; set; }
    }

    public class State
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int CountryId { get; set; }

        [ForeignKey("CountryId")]
        public Country? Country { get; set; }

        public List<City>? Cities { get; set; }
    }

    public class City
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int StateId { get; set; }

        [ForeignKey("StateId")]

        public State? States { get; set; }

        public List<Zone>? Zones { get; set; }
    }

    public class Zone
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int CityId { get; set; }

        [ForeignKey("CityId")]
        public City? City { get; set; }
    }
}


