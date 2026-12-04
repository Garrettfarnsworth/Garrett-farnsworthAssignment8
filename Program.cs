using Microsoft.EntityFrameworkCore;
using OnlineBooks.Models;
using OnlineBookStore.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Connection string lives in appsettings.json (ConnectionStrings:BooksConnection)
builder.Services.AddDbContext<OnlineBookStoreDbContext>(options =>
    options.UseSqlite(builder.Configuration["ConnectionStrings:BooksConnection"]));

builder.Services.AddScoped<IBookRespository, EFBookRespository>();
builder.Services.AddRazorPages();

// Session state backs the shopping cart
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddScoped<Cart>(SessionClass.GetCart);
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthorization();

// Pagination + category routes drive the catalog pages
app.MapControllerRoute("catpage",
    "{category}/{pageNum:int}",
    new { Controller = "Home", action = "Index" });

app.MapControllerRoute("page",
    "{pageNum:int}",
    new { Controller = "Home", action = "Index", pageNum = 1 });

app.MapControllerRoute("category",
    "{category}",
    new { Controller = "Home", action = "Index", pageNum = 1 });

app.MapControllerRoute("pagination",
    "P/{pageNum}",
    new { Controller = "Home", action = "Index", pageNum = 1 });

app.MapDefaultControllerRoute();
app.MapRazorPages();

SeedData.EnsurePopulated(app);

app.Run();
