using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "public"
});
var app = builder.Build();

// Задание 1
//// при загрузке сайта нам присылается index.html, со всеми сопутсвующими файлами
// app.UseDefaultFiles();
// app.UseStaticFiles();

////файлы загружаются, но при загрузке сайта нам автоматически не присылается index.html
// app.UseStaticFiles();
// app.UseDefaultFiles();

// Задание 2
//app.MapStaticAssets();

/*
 * Сравните подходы MapStaticAssets и UseStaticFiles:
 * MapStaticAssets не работает в runtime, в отличие от UseStaticFiles,
 * и MapStaticAssets не работает с UseDefaultFiles() 
 */

// Задание 3
// в папке shared лежат файлы index.html, wishlist.json и readme.txt
string sharedPath = @"D:\SharedFiles";

app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(sharedPath),
    RequestPath = "/shared"
});
app.Run();