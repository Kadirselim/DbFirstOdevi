using Aradf.Models;
var builder = WebApplication.CreateBuilder(args);

using (var context = new OkuldContext())
{
    var yeniOgrenci = new Ogrencid()
    {
        Ad = "gfhd",
        Soyad = "fghgfd"
    };

    context.Ogrencids.Add(yeniOgrenci);

    context.SaveChanges();

    Console.WriteLine("Öğrenci veritabanına başarıyla eklendi, ödev tamam!");
}
// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
