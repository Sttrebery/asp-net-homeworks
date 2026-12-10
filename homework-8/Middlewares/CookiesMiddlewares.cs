namespace homework_8.Middlewares;

public static class CookiesMiddlewares
{
    private const string NameCookieKey = "name";
    public static void UseCookiesMiddlewares(this IApplicationBuilder app)
    {
        app.Run(async (context) =>
        {
            if (context.Request.Cookies.ContainsKey(NameCookieKey))
            {
                context.Response.Cookies.Delete(NameCookieKey);
                
                await context.Response.WriteAsync("Cookie deleted");
            }
            else
            {
                context.Response.Cookies.Append(NameCookieKey, new string('1', 2_000), new CookieOptions()
                {
                    Secure = true,
                });
                
                await context.Response.WriteAsync("Cookie appended");
            }
        });
    }
}