using AmanMap.Data;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// EF Core + SQLite
builder.Services.AddDbContext<AmanMapDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Identity (تستخدم نفس الـDbContext)
builder.Services.AddDefaultIdentity<Microsoft.AspNetCore.Identity.IdentityUser>(opt =>
{
    opt.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<Microsoft.AspNetCore.Identity.IdentityRole>()
.AddEntityFrameworkStores<AmanMapDbContext>();

// MVC + Localization + SignalR (لو بتحتاجينه لاحقًا)
builder.Services.AddControllersWithViews().AddViewLocalization();
builder.Services.AddSignalR();
builder.Services.Configure<RequestLocalizationOptions>(opt =>
{
    var cultures = new[] { new CultureInfo("en"), new CultureInfo("ar") };
    opt.DefaultRequestCulture = new RequestCulture("en");
    opt.SupportedCultures = cultures;
    opt.SupportedUICultures = cultures;
});

var app = builder.Build();

// مایغریشن + Seed + أدوار أساسية
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AmanMapDbContext>();
    await db.Database.MigrateAsync();

    await AmanMap.Data.Seed.SeedData.EnsureSeedAsync(db);

    var roleMgr = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Microsoft.AspNetCore.Identity.IdentityRole>>();
    foreach (var r in new[] { "Admin","Officer","Responder","Employee" })
        if (!await roleMgr.RoleExistsAsync(r)) await roleMgr.CreateAsync(new(r));
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRequestLocalization(app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<RequestLocalizationOptions>>().Value);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages(); // للـIdentity UI

app.Run();
