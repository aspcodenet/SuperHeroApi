using System.ComponentModel.DataAnnotations;

namespace SuperHeroApi.Models
{
    public class NewSuperHero
    {
        [MinLength(2)]
        public string Name { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string SurName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
    }

}
