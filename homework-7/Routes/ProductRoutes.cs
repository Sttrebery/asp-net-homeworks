using homework_7.Models;

namespace homework_7.Routes;

public static class ProductRoutes
{
    public static void MapProducts(this IEndpointRouteBuilder app)
    {
        // список товаров, которые будем отдавать
        List<Product> products = [
            new(1, "Ноутбук", 50_000m),
            new(2, "Мышь", 25m),
            new (3, "Клавиатура", 1_000m)
        ];
        
        // получение полного списка товаров
        app.MapGet("/products", (HttpContext context, ILogger<Product> logger) =>
        {
            logger.LogTrace("Started getting products: {Method} {Path}",
                context.Request.Method, context.Request.Path);

            logger.LogDebug("Current products count: {Count} on {Method} {Path}",
                products.Count, context.Request.Method, context.Request.Path);

            logger.LogInformation("Returned product list ({Count} items) for {Method} {Path}",
                products.Count, context.Request.Method, context.Request.Path);

            return Microsoft.AspNetCore.Http.Results.Ok(products);
        });

        // получение конкретного товара по ID
        app.MapGet("/products/{id:int}", (int id, HttpContext context, ILogger<Program> logger) =>
        {
            logger.LogDebug("Started getting product {ProductId}: {Method} {Path}",
                id, context.Request.Method, context.Request.Path);

            if (id <= 0)
            {
                logger.LogWarning("Invalid product id: {ProductId}", id);
                return Microsoft.AspNetCore.Http.Results.BadRequest("Invalid product id");
            }

            var product = products.FirstOrDefault(p => p.Id == id);

            if (product is null)
            {
                logger.LogWarning("Product {ProductId} not found", id);
                return Microsoft.AspNetCore.Http.Results.NotFound(new
                {
                    Message = $"No product found with id: {id}"
                });
            }

            logger.LogInformation("Product {ProductId} found", id);
            return Microsoft.AspNetCore.Http.Results.Ok(product);
        });

        // создание нового товара по имени и цене из тела запроса
        app.MapPost("/products", (Product product, HttpContext context, ILogger<Product> logger) =>
        {
            logger.LogTrace("Started creating product with name '{ProductName}' on {Method} {Path}",
                product.Name, context.Request.Method, context.Request.Path);
            
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                errors["Name"] = ["Имя обязательно"];
            }

            if (product.Price <= 0)
            {
                errors["Price"] = ["Цена должна быть положительной"];
            }

            if (errors.Count > 0)
            {
                logger.LogWarning("Invalid product data: {ProductName}, {Price}",
                    product.Name, product.Price);
                return Microsoft.AspNetCore.Http.Results.ValidationProblem(errors);
            }
            
            product = product with
            {
                Id = products.Max(p => p.Id) + 1
            };
            
            products.Add(product);

            logger.LogInformation("Product created with id: {ProductId} ", product.Id);
            return Microsoft.AspNetCore.Http.Results.Created($"/products/{product.Id}", product);
        });

        // удаление конкретного товара по ID
        app.MapDelete("/products/{id:int}", (int id, HttpContext context, ILogger<Product> logger) =>
        {
            logger.LogTrace("Deleting product {ProductId}: {Method} {Path}",
                id, context.Request.Method, context.Request.Path);
            
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product is null)
            {
                logger.LogWarning("Product {ProductId} not found", id);
                return Microsoft.AspNetCore.Http.Results.NotFound(new
                {
                    Message = $"No product found with id: {id}"
                });
            }
            
            products.Remove(product);
            
            logger.LogInformation("Product {ProductId} deleted", id);
            return Microsoft.AspNetCore.Http.Results.NoContent();
        });
    }
}