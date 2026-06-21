using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GamesApi.DTOs
{
    public class GamesDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Genre { get; set; }

        [Required]
        public decimal Price { get; set; }
    }
}
