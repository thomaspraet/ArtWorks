using ArtWorks.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtWorks.Business.Services.IServices
{
    public interface IProductService
    {
        Task<Product?> GetProductByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllProductsAsync(bool includeTechnic = false, bool includeArtist = false);
        Task<Product> CreateProductAsync(Product product);
        Task EditProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}
