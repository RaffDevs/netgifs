using Cortex.Mediator.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NetGifs.Application.Features.Gifs.Queries.SearchGifs;
using NetGifs.Infra.Persistence.Context;
using NetGifs.Infra.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<NetGifsDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("netgifs-db"));
});

Console.WriteLine($"DB - {builder.Configuration.GetConnectionString("netgifs-db")}");
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 0;
}).AddEntityFrameworkStores<NetGifsDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

builder.Services
    .AddControllersWithViews()
    .AddRazorRuntimeCompilation()
    .AddRazorOptions(options =>
    {
        options.ViewLocationFormats.Add("/Views/Pages/{1}/{0}.cshtml");
        options.ViewLocationFormats.Add("/Views/Partials/{0}.cshtml");
        options.ViewLocationFormats.Add("/Views/Layouts/{0}.cshtml");
    });

builder.Services.AddHttpClient("Giphy", client => { 
        client.BaseAddress = new Uri(builder.Configuration["Giphy:Uri"] ?? 
        throw new ArgumentNullException("Giphy:Uri")); 
    }
);

builder.Services.AddScoped<GiphyService>();

builder.Services.AddCortexMediator(
    configuration: builder.Configuration,
    handlerAssemblyMarkerTypes: [typeof(SearchGifsQueryHandler)],
    configure: options => { options.AddDefaultBehaviors(); }
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Gifs}/{action=Index}/{id?}");

app.Run();
