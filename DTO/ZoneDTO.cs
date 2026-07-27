using System.ComponentModel.DataAnnotations;

namespace TechAir_Backend_API.DTO
{
    // --- GET DTOs ---
    public class CountryBaseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<StatesList> State { get; set; } = new();
    }

    public class StateBaseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CountryId { get; set; }
    }

    public class CityBaseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StateId { get; set; }
    }

    public class StatesList
    {
        public string Name { get; set; } = string.Empty;
    }
    public class StateGetDTO : StateBaseDTO
    {
        public CountryBaseDTO? Country { get; set; }
        public List<CityBaseDTO> Cities { get; set; } = new();
    }
    // -----------------

    public class CreateCountryDTO
    {
        [Required(ErrorMessage = "Input a valid name")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }

    public class CreateStateDTO
    {

        [Required(ErrorMessage = "Input a valid name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int? CountryId { get; set; } // Foreign key to Country
    }

    public class CreateCityDTO
    {

        [Required(ErrorMessage = "Input a valid name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int? StateId { get; set; } // Foreign key to State
    }

    public class CreateZoneDTO
    {

        [Required(ErrorMessage = "Input a valid name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int? CityId { get; set; } // Foreign key to City
    }
}
