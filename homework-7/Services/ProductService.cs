using homework_7.Models;
using homework_7.Repositories;

namespace homework_7.Services;

public class ProductService(ILogger<ProductService> logger, IProductRepository repository)
{
    public List<Product> ListProducts() => repository.FindAll();
    
    public Product UpdateProduct(Product product)
    {
        if (repository.ExistsById(product.Id))
        {
            return repository.Save(product);
        }
        
        logger.LogWarning("Product with id {ProductId} does not found", product.Id);

        throw new KeyNotFoundException();
    }
}