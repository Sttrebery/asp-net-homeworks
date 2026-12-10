namespace homework_8.Routes;

public static class ThemeRoutes
{
    public static void MapThemes(this IEndpointRouteBuilder app)
    {
        const string ThemeCookieName = "user_theme";
        const string DefaultTheme = "light";
        string[] allowedThemes = ["light", "dark"];
        
        CookieOptions BuildThemeCookieOptions(HttpContext context) => new()
        {
            MaxAge = TimeSpan.FromDays(30),
            HttpOnly = false,
            Secure = false,
            SameSite = SameSiteMode.Lax
        };
        
        app.MapGet("/theme", (HttpContext context) =>
        {
            if (context.Request.Cookies.TryGetValue(ThemeCookieName, out var currentTheme))
            {
                var isValid = !string.IsNullOrWhiteSpace(currentTheme) && allowedThemes.Contains(currentTheme);
                var theme = isValid ? currentTheme : DefaultTheme;

                return Results.Ok(new ThemeResponse(theme!, IsDefault: !isValid));
            }
            else
            {
                return Results.Json(new ThemeResponse(DefaultTheme, true));
            }
           
        });
        
        // cохранение темы
        app.MapPost("/theme", (string theme, HttpContext context) =>
        {
            if (string.IsNullOrWhiteSpace(theme) || !allowedThemes.Contains(theme))
            {
                return Results.BadRequest(new
                {
                    error = "Incorrect theme. Available themes: light, dark."
                });
            }

            context.Response.Cookies.Append(
                ThemeCookieName,
                theme,
                BuildThemeCookieOptions(context)
            );

            return Results.Ok(new
            {
                Message = "Theme saved.",
                Theme = theme
            });
        });

        // eдаление cookie и возврат к теме по умолчанию
        app.MapDelete("/theme", (HttpContext context) =>
        {
            context.Response.Cookies.Delete(ThemeCookieName);

            return Results.NoContent();
        });
    }
}

record ThemeResponse(string Theme, bool IsDefault);