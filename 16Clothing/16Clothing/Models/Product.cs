using _16Clothing.Models.Base;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _16Clothing.Models
{
    public class Product:BaseEntity
    {
        [MaxLength(20)]
        public string Name { get; set; }
        [MaxLength(20)]
        public string Description { get; set; }

        [ValidateNever]
        public string ImageUrl { get; set; }
        []
        public int Price { get; set; }

        [NotMapped]
        public IFormFile? Photo { get; set; }

    }
}
