namespace _16Clothing.Areas.Admin.ViewModels.Product
{
    public class UpdateProductVM
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
