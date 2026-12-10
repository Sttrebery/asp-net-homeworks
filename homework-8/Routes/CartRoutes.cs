using System.Text.Json;
using homework_8.Session;
using homework_8.Models;

namespace homework_8.Routes;

public static class CartRoutes
{
    public static void MapCarts(this IEndpointRouteBuilder app)
    {
        const string CartIdKey = "CartId";
        const string CartValueKey = "CartItems";
        const string VisitCountKey = "VisitCount";

        static int IncrementVisitCount(ISession session)
        {
            var count = (session.GetInt32(VisitCountKey) ?? 0) + 1;
            session.SetInt32(VisitCountKey, count);
            return count;
        }
        
        static string GetOrCreateCartId(ISession session)
        {
            var cartId = session.GetString(CartIdKey);
            if (string.IsNullOrEmpty(cartId))
            {
                cartId = session.Id;
                var cart = new Cart() { CartId = cartId };
                session.SetString(CartIdKey, cartId);
                session.Set(CartValueKey, cart);
            }
            return cartId;
        }

        static List<Product> GetCartItems(ISession session)
        {
            var cart = session.Get<Cart>(CartValueKey);
            return cart?.Products ?? new List<Product>();
        }

        static void AddCartItem(ISession session, Product item)
        {
            var cart = session.Get<Cart>(CartValueKey);
            cart.Products.Add(item);
            session.Set(CartValueKey, cart);
        }

        // счетчик посещений в рамках сессии
        app.MapGet("/visits", (HttpContext context) => Results.Ok(new
        {
            SessionId = context.Session.Id,
            VisitsInSession = context.Session.GetInt32(VisitCountKey) ?? 0
        }));

        // Добавление товара
        app.MapPost("/cart/items",
            (Product item, HttpContext context) =>
        {
            if (item.Quantity <= 0)
            {
                return Results.BadRequest("Quantity must be a positive number.");
            }

            var cartId = GetOrCreateCartId(context.Session);
            AddCartItem(context.Session, new Product(item.Name, item.Price, item.Quantity));

            return Results.Json(new
            {
                CartId = cartId,
                AddedProduct = item.Name,
                ProductQuantity = item.Quantity,
                Cost = item.Quantity * item.Price
            });
        });

        // Просмотр корзины
        app.MapGet("/cart", (HttpContext context) =>
        {
            var visitCount = IncrementVisitCount(context.Session);
            var cartId = GetOrCreateCartId(context.Session);
            var items = GetCartItems(context.Session);

            return Results.Ok(new
            {
                CartId = cartId,
                Items = items,
                TotalCount = items.Count
            });
        });

        // Очистка корзины
        app.MapDelete("/cart", (HttpContext context) =>
        {
            var cartId = GetOrCreateCartId(context.Session);
            context.Session.Remove(CartValueKey);

            return Results.Ok(new
            {
                CartId = cartId,
                Items = Array.Empty<Product>(),
                TotalCount = 0,
                Message = "Корзина очищена."
            });
        });
    }
}