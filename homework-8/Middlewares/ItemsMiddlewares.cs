namespace homework_8.Middlewares;

public static class ItemsMiddlewares
{
    public static void UseItemsMiddlewares(this IApplicationBuilder app)
    {
        var loggerFactory = app.ApplicationServices.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger(nameof(ItemsMiddlewares));
        
        // маршрутизация 
        app.Map("/request", appBuilder =>
        {
            // создание идентификатор запроса 
            appBuilder.Use(async (context, next) =>
            {
                DateTime startTime = DateTime.Now;
                logger.LogInformation($"Request started at: {startTime:T}");
            
                context.Items.Add(ContextItemsKeys.RequestGuidItemKey, Guid.NewGuid());
    
                await next(context);
               
                var duration = DateTime.Now - startTime;
                logger.LogInformation($"Request duration: {duration.TotalMilliseconds} ms");
            });
        
            // добавление идентификатора запроса в заголовок ответа 
            appBuilder.Use(async (context, next) =>
            {
                if (context.Items.TryGetValue(ContextItemsKeys.RequestGuidItemKey, out var requestGuid))
                {
                    context.Response.Headers["X-Request-Id"] = requestGuid.ToString();
                }
                await next(context);
            });
            
            appBuilder.Run(async context =>
            {
                var requestGuid = context.Items[ContextItemsKeys.RequestGuidItemKey];
                
                await context.Response.WriteAsync($"Response for the Request with id: {requestGuid}");
            });
        });
    }
}