using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.UseCases.DTOS.Products;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Profiles
{
    internal class PictureUrlResolver:IValueResolver<Product, ProductDto, string>
    {
        private readonly UrlSettings _urlSettings;

        public PictureUrlResolver(IOptions<UrlSettings> options)
        {
            _urlSettings = options.Value;
        }
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            var baseUrl = _urlSettings.BaseUrl.TrimEnd('/');
            var path = source.PictureUrl.TrimStart('/');
            return $"{baseUrl}/Files/{path}";

        }
    }
    public class UrlSettings
    {
        public string BaseUrl { get; set; }
    }
}
