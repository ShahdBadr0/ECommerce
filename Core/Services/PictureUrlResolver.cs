using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PictureUrlResolver(IConfiguration configurations) : IValueResolver<Product, ProductResultDto, string>
    {
        public string Resolve(Product source, ProductResultDto destination, string destMember, ResolutionContext context)
        {
            // BaseUrl + pictureUrl
            if(string.IsNullOrWhiteSpace(source.PictureUrl)) 
                return string.Empty;
            return $"{configurations["BaseUrl"]}{source.PictureUrl}";
        }
    }
}


// images/products/PastaSalad.png
// BaseUrl/images/products/PastaSalad.png