
namespace ECommerce.Domain.Entities
{
    public class Product: BaseEntity
    {
        public string Name { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public string PictureUrl { get; private set; } = null!;
        public decimal Price { get; private set; }

        public Guid BrandId { get; set; }
        public ProductBrand Brand { get; private set; } = null!;


        public Guid ProductTypeId { get; set; }
        public ProductType ProductType { get; private set; } = null!;

    }
}
