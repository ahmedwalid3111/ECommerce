namespace ECommerce.Domain.Entities
{
    public class Product : BaseEntity
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 1000;
        public const int PictureUrlMaxLength = 500;

        public string Name { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public string PictureUrl { get; private set; } = null!;
        public decimal Price { get; private set; }

        public Guid BrandId { get; private set; }
        public ProductBrand Brand { get; private set; } = default!;

        public Guid ProductTypeId { get; private set; }
        public ProductType ProductType { get; private set; } = default!;

        // Used by EF Core when loading from the database
        private Product() { }

        public static Product Create(
            string name,
            string description,
            string pictureUrl,
            decimal price,
            Guid brandId,
            Guid productTypeId)
        {
            var product = new Product();

            product.ChangeName(name);
            product.ChangeDescription(description);
            product.ChangePicture(pictureUrl);
            product.ChangePrice(price);
            product.ChangeBrand(brandId);
            product.ChangeProductType(productTypeId);

            return product;
        }

        public void ChangeName(string name) =>
            Name = RequireText(name, nameof(Name), NameMaxLength);

        public void ChangeDescription(string description) =>
            Description = RequireText(description, nameof(Description), DescriptionMaxLength);

        public void ChangePicture(string pictureUrl) =>
            PictureUrl = RequireText(pictureUrl, nameof(PictureUrl), PictureUrlMaxLength);

        public void ChangePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new InvalidOperationException("Price must be greater than zero.");

            Price = newPrice;
        }

        public void ChangeBrand(Guid brandId)
        {
            if (brandId == Guid.Empty)
                throw new InvalidOperationException("Brand is required.");

            BrandId = brandId;
        }

        public void ChangeProductType(Guid productTypeId)
        {
            if (productTypeId == Guid.Empty)
                throw new InvalidOperationException("Product type is required.");

            ProductTypeId = productTypeId;
        }

        private static string RequireText(string value, string field, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"{field} is required.");

            var trimmed = value.Trim();

            if (trimmed.Length > maxLength)
                throw new InvalidOperationException($"{field} cannot exceed {maxLength} characters.");

            return trimmed;
        }

    }
}