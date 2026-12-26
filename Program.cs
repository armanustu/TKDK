using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using TKDK.Business.Interfaces;
using TKDK.Business.Services;
using TKDK.Business.Services.TKDK.Business.Services;
using TKDK.DataAccess.Context;
using TKDK.DataAccess.Interfaces;
using TKDK.DataAccess.Repositories;
using TKDK.DataAccess.Repositories.TKDK.DataAccess.Concrete;
using TKDK.Helpers;
using Serilog;
using TKDK.Services;

//using TKDK.Helpers.TKDK.Helpers;

var builder = WebApplication.CreateBuilder(args);
// DOSYAYA LOG KAYDI
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            "Logs/tkdk-.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            fileSizeLimitBytes: 10 * 1024 * 1024,
            rollOnFileSizeLimit: true,
            shared: true);
});
// =====================================================
// 1. VERİTABANI BAĞLANTISI
// =====================================================

builder.Services.AddDbContext<TKDKDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// =====================================================
// 20. SQL SERVER BAĞLANTI TESTİ VE LOGLAMA
// =====================================================




// =====================================================
// 2. MVC
// =====================================================

builder.Services.AddControllersWithViews();

// =====================================================
// 3. ASP.NET CORE IDENTITY
// =====================================================


// Giriş ve yetkisiz erişim adresleri
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Basvuru/BireyselGiris";
    options.AccessDeniedPath = "/Basvuru/ErisimEngellendi";

    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 7;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(15);
});


// =====================================================
// 4. DUYURU
// =====================================================

builder.Services.AddScoped<IDuyuruRepository, DuyuruRepository>();
builder.Services.AddScoped<IDuyuruService, DuyuruService>();

// =====================================================
// 5. BAŞKANLIK
// =====================================================

builder.Services.AddScoped<IBaskanlikRepository, BaskanlikRepository>();
builder.Services.AddScoped<IBaskanlikService, BaskanlikService>();

// =====================================================
// 6. YÖNETİM
// =====================================================

builder.Services.AddScoped<IYonetimRepository, YonetimRepository>();
builder.Services.AddScoped<IYonetimService, YonetimService>();

// =====================================================
// 7. BİRİMLER
// =====================================================

builder.Services.AddScoped<IBirimRepository, BirimRepository>();
builder.Services.AddScoped<IBirimService, BirimService>();

// =====================================================
// 8. MEVZUAT
// =====================================================

builder.Services.AddScoped<IMevzuatRepository, MevzuatRepository>();
builder.Services.AddScoped<IMevzuatService, MevzuatService>();

// =====================================================
// 9. TARIMSAL İŞLETME SEKTÖRLERİ
// =====================================================

builder.Services.AddScoped<
    ITarimsalIsletmeSektorRepository,
    TarimsalIsletmeSektorRepository>();

builder.Services.AddScoped<
    ITarimsalIsletmeSektorService,
    TarimsalIsletmeSektorService>();

// =====================================================
// 10. POLİTİKA BELGELERİ
// =====================================================

builder.Services.AddScoped<
    IPolitikaBelgesiRepository,
    PolitikaBelgesiRepository>();

builder.Services.AddScoped<
    IPolitikaBelgesiService,
    PolitikaBelgesiService>();

// =====================================================
// 11. TARIM VE BALIKÇILIK ÜRÜNLERİ
// =====================================================

builder.Services.AddScoped<
    ITarimBalikcilikUrunuRepository,
    TarimBalikcilikUrunuRepository>();

builder.Services.AddScoped<
    ITarimBalikcilikUrunuService,
    TarimBalikcilikUrunuService>();

// =====================================================
// 12. TARIM-ÇEVRE, İKLİM VE ORGANİK TARIM
// =====================================================

builder.Services.AddScoped<
    ITarimCevreIklimOrganikTarimRepository,
    TarimCevreIklimOrganikTarimRepository>();

builder.Services.AddScoped<
    ITarimCevreIklimOrganikTarimService,
    TarimCevreIklimOrganikTarimService>();

// =====================================================
// 13. ÇAĞRI İLANLARI
// =====================================================

builder.Services.AddScoped<ICagriIlaniRepository, CagriIlaniRepository>();
builder.Services.AddScoped<ICagriIlaniService, CagriIlaniManager>();

// =====================================================
// 14. ÇAĞRI REHBERLERİ
// =====================================================

builder.Services.AddScoped<ICagriRehberiRepository, CagriRehberiRepository>();
builder.Services.AddScoped<ICagriRehberiService, CagriRehberiManager>();

// =====================================================
// 15. PROTOKOLLER
// =====================================================

builder.Services.AddScoped<IProtokolRepository, ProtokolRepository>();
builder.Services.AddScoped<IProtokolService, ProtokolService>();

// =====================================================
// 16. BAŞVURULAR
// =====================================================

builder.Services.AddScoped<IBasvuruRepository, BasvuruRepository>();
builder.Services.AddScoped<IBasvuruService, BasvuruService>();


//builder.Services.AddScoped<IUyeBasvuruRepository, UyeBasvuruRepository>();
//builder.Services.AddScoped<IUyeBasvuruService, UyeBasvuruManager>();


builder.Services.AddScoped<
    IUyeBasvuruRepository,
    UyeBasvuruRepository>();

builder.Services.AddScoped<
    IUyeBasvuruService,
    UyeBasvuruService>();


builder.Services.AddScoped<
    IOdemeDokumaniRepository,
    OdemeDokumaniRepository>();

builder.Services.AddScoped<
    IOdemeDokumaniService,
    OdemeDokumaniService>();

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<TKDKDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<
    ISozlesmeDokumaniRepository,
    SozlesmeDokumaniRepository>();

builder.Services.AddScoped<
    ISozlesmeDokumaniService,
    SozlesmeDokumaniService>();
builder.Services.AddScoped<IHaberRepository, HaberRepository>();
builder.Services.AddScoped<IHaberService, HaberService>();


builder.Services.AddScoped<IIlKoordinatorluguRepository, IlKoordinatorluguRepository>();
builder.Services.AddScoped<IIlKoordinatorluguService, IlKoordinatorluguService>();

builder.Services.AddScoped<IIrtibatOfisiRepository, IrtibatOfisiRepository>();

builder.Services.AddScoped<IIrtibatOfisiService, IrtibatOfisiManager>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();

builder.Services.AddScoped<IDokumanDosyaService, DokumanDosyaService>();


// Dosya işlemleri
builder.Services.AddScoped<IDosyaIslemService, PdfDosyaService>();

// Dosya servislerini seçen Factory
builder.Services.AddScoped<IDosyaIslemServiceFactory, DosyaIslemServiceFactory>();

builder.Services.AddScoped<IDosyaIslemService, ExcelDosyaService>();
// =====================================================
// 3.1. YETKİLENDİRME POLİTİKALARI
// =====================================================

//Kullanıcılara yapabilecekleri yetkiledirmleri veriyoruz.Okuma işlemi hepsi görür.güncelleme işlemini sadece Admin ve Editor yapabilir.silme işlemini yanlızca Admin yapabilir
builder.Services.AddAuthorization(options =>
{
    // Admin, Editor ve Okuyucu sayfaları görebilir.
    options.AddPolicy("Read", policy =>
        policy.RequireRole("Admin", "Editor", "Okuyucu"));//Eğer "OKUYUCU"giriş yaptığı
   //diğer optionları da kontrol edersen olarak giriş yaptığında IlKoordinatorlukleri listeleme                                                       sayfasında okuyucu sadece  detay sayfasını görebilir.Çünkü diğer optionlar da okuyucu için                                                       Write,Delete kullanılmadığı için silme güncelleme ekleme butonlarını göremezsin ayrıca Razor sayfasında                                                 tabi aşağıdaki kod olmuş olmalı
    //@if((await AuthorizationService.AuthorizeAsync(User,"Read")).Succeeded)
                                                          //{
                                                          //< a asp - area = "Admin"
                                                          //asp - controller = "Iletisim"
                                                          //asp - action = "IlKoordinatorluguDetay"
                                                          //asp - route - id = "@item.Id"
                                                          //class= "ild-btn ild-detail" >
                                                          //Detay
                                                          //</ a >
                                                          //}

    // Admin ve Editor ekleme ve güncelleme yapabilir.
    options.AddPolicy("Write", policy =>
        policy.RequireRole("Admin", "Editor"));

    // Sadece Admin silebilir.
    options.AddPolicy("Delete", policy =>
        policy.RequireRole("Admin"));

    // Kullanıcı yönetimini sadece Admin yapabilir.
    options.AddPolicy("ManageUsers", policy =>
        policy.RequireRole("Admin"));
});










// =====================================================
// 17. UYGULAMAYI OLUŞTUR
// =====================================================

var app = builder.Build();
app.UseSerilogRequestLogging();





// =====================================================
// 17.1. ROLLERİ OLUŞTUR
// =====================================================




using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    // Rolleri oluştur
    var roleManager = services
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles =
    {
        "Admin",
        "Editor",
        "Okuyucu",
        "Uye"
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Admin hesabını oluştur
    await AdminSeed.CreateAdminAsync(
        services,
        builder.Configuration);

    // Editor ve Okuyucu hesaplarını oluştur
    var userManager = services
        .GetRequiredService<UserManager<IdentityUser>>();

    await PersonelSeed.CreateUserAsync(
        userManager,
        "editor",
        "editor@tkdk.gov.tr",
        "Editor",
        builder.Configuration["PersonelSeed:EditorPassword"]);

    await PersonelSeed.CreateUserAsync(
        userManager,
        "okuyucu",
        "okuyucu@tkdk.gov.tr",
        "Okuyucu",
        builder.Configuration["PersonelSeed:OkuyucuPassword"]);
}




// =====================================================
// 18. HATA YÖNETİMİ
// =====================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// =====================================================
// 19. MIDDLEWARE SIRALAMASI
// =====================================================

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// =====================================================
// 20. GEÇİCİ SQL SERVER BAĞLANTI TESTİ
// =====================================================

// =====================================================
// 20. SQL SERVER BAĞLANTI TESTİ VE LOGLAMA
// =====================================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

try
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();

    app.Logger.LogInformation(
        "SQL Server bağlantısı başarılı.");

    Console.WriteLine("SQL SERVER BAĞLANTISI BAŞARILI!");
}
catch (Exception ex)
{
    app.Logger.LogError(
        ex,
        "SQL Server bağlantısı sırasında hata oluştu.");
}

// =====================================================
// 21. GEÇİCİ TEST KULLANICISI
// Test tamamlanınca bu bölümü kaldır.
// =====================================================


// =====================================================
// 22. AREA ROTASI
// =====================================================

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// =====================================================
// 23. VARSAYILAN ROTА
// =====================================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// =====================================================
// 24. UYGULAMAYI BAŞLAT
// =====================================================

app.Run();
