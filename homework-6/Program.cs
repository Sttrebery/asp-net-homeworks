var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//при загрузке сайта нам присылается index.html, со всеми сопутсвующими файлами
app.UseDefaultFiles();
app.UseStaticFiles();

//файлы загружаются, но при загрузке сайта нам автоматически не присылается index.html
// app.UseStaticFiles();
// app.UseDefaultFiles();

app.Run();