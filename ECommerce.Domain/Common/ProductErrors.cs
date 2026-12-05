using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Common
{
    public static class ProductErrors
    {
        public static readonly Error NameRequired =
            Error.Validation("Product.NameRequired", "Name is required.");

        public static readonly Error NameTooLong =
            Error.Validation("Product.NameTooLong",
                $"Name cannot exceed {Product.NameMaxLength} characters.");

        public static readonly Error DescriptionRequired =
            Error.Validation("Product.DescriptionRequired", "Description is required.");

        public static readonly Error DescriptionTooLong =
            Error.Validation("Product.DescriptionTooLong",
                $"Description cannot exceed {Product.DescriptionMaxLength} characters.");

        public static readonly Error PictureUrlRequired =
            Error.Validation("Product.PictureUrlRequired", "Picture URL is required.");

        public static readonly Error PictureUrlTooLong =
            Error.Validation("Product.PictureUrlTooLong",
                $"Picture URL cannot exceed {Product.PictureUrlMaxLength} characters.");

        public static readonly Error InvalidPrice =
            Error.Validation("Product.InvalidPrice", "Price must be greater than zero.");

        public static readonly Error BrandRequired =
            Error.Validation("Product.BrandRequired", "Brand is required.");

        public static readonly Error TypeRequired =
            Error.Validation("Product.TypeRequired", "Product type is required.");

        // Not found
        public static Error NotFound(Guid id) =>
            Error.NotFound("Product.NotFound", $"Product with id {id} was not found.");

        public static Error BrandNotFound(Guid id) =>
            Error.NotFound("Product.BrandNotFound", $"Brand with id {id} was not found.");

        public static Error TypeNotFound(Guid id) =>
            Error.NotFound("Product.TypeNotFound", $"Product type with id {id} was not found.");

        // Conflict
        public static Error NameAlreadyExists(string name) =>
            Error.Conflict("Product.NameAlreadyExists", $"A product named '{name}' already exists.");

        // Operation failures
        public static readonly Error CreateFailed =
            Error.Failure("Product.CreateFailed", "Failed to create the product.");

        public static readonly Error UpdateFailed =
            Error.Failure("Product.UpdateFailed", "Failed to update the product.");

        public static readonly Error DeleteFailed =
            Error.Failure("Product.DeleteFailed", "Failed to delete the product.");
    }
}
