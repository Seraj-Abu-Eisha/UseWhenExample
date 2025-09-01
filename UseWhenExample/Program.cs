var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseWhen(
    context => context.Request.Query.ContainsKey("username"), async app =>
    {
        app.Use(async(context, next) =>{
        await context.Response.WriteAsync("Hello From Middleware bracnh");
        await next();
    });
    });
app.Run(async context =>
{
    await context.Response.WriteAsync("hello from middleware at main chain");
});

app.Run();
