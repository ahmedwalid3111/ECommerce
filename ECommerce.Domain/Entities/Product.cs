using ECommerce.Domain.Common;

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
        public ProductBrand Brand { get; private set; } = null!;

        public Guid ProductTypeId { get; private set; }
        public ProductType ProductType { get; private set; } = null!;

        // Used by EF Core when loading from the database
        private Product() { }

        public static Result<Product> Create(
            string name,
            string description,
            string pictureUrl,
            decimal price,
            Guid brandId,
            Guid productTypeId)
        {
            var product = new Product();

            // Each step runs only if the previous one succeeded
            var result = product.ChangeName(name);
            if (result.IsSuccess) result = product.ChangeDescription(description);
            if (result.IsSuccess) result = product.ChangePicture(pictureUrl);
            if (result.IsSuccess) result = product.ChangePrice(price);
            if (result.IsSuccess) result = product.ChangeBrand(brandId);
            if (result.IsSuccess) result = product.ChangeProductType(productTypeId);

            return result.IsSuccess
                ? Result<Product>.Success(product)
                : Result<Product>.Failure(result.Error!);
        }

        public Result ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result.Failure(ProductErrors.NameRequired);

            var trimmed = name.Trim();

            if (trimmed.Length > NameMaxLength)
                return Result.Failure(ProductErrors.NameTooLong);

            Name = trimmed;
            return Result.Success();
        }

        public Result ChangeDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return Result.Failure(ProductErrors.DescriptionRequired);

            var trimmed = description.Trim();

            if (trimmed.Length > DescriptionMaxLength)
                return Result.Failure(ProductErrors.DescriptionTooLong);

            Description = trimmed;
            return Result.Success();
        }

        public Result ChangePicture(string pictureUrl)
        {
            if (string.IsNullOrWhiteSpace(pictureUrl))
                return Result.Failure(ProductErrors.PictureUrlRequired);

            var trimmed = pictureUrl.Trim();

            if (trimmed.Length > PictureUrlMaxLength)
                return Result.Failure(ProductErrors.PictureUrlTooLong);

            PictureUrl = trimmed;
            return Result.Success();
        }

        public Result ChangePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                return Result.Failure(ProductErrors.InvalidPrice);

            Price = newPrice;
            return Result.Success();
        }

        public Result ChangeBrand(Guid brandId)
        {
            if (brandId == Guid.Empty)
                return Result.Failure(ProductErrors.BrandRequired);

            BrandId = brandId;
            return Result.Success();
        }

        public Result ChangeProductType(Guid productTypeId)
        {
            if (productTypeId == Guid.Empty)
                return Result.Failure(ProductErrors.TypeRequired);

            ProductTypeId = productTypeId;
            return Result.Success();
        }
    }
}