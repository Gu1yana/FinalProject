using FinalProject.DataAccesLayer;
using FinalProject.Extensions;
using FinalProject.Interceptors;
using FinalProject.Localizers;
using FinalProject.Services;
using FinalProject.Settings;
using FinalProject.UIServices;
using FinalProject.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Razor;

namespace FinalProject;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        builder.Services.AddScoped<CloudinaryService>();
       // builder.Services.AddScoped<HomeLocalizer>(); 
        builder.Services.AddScoped<SeedService>();
        builder.Services.AddScoped<PaymentService>();
        builder.Services.AddScoped<BaseAuditableInterceptor>();
        builder.Services.AddScoped<ILayoutService,LayoutService>();
        builder.Services.AddScoped<IEmailSender, EmailSender>();
        builder.Services.AddScoped<IAccountService, AccountService>();

        builder.Services.AddHostedService<SoftDeleteCleanerService>();

        builder.Services.AddHttpClient();
        builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
        builder.Services.AddControllersWithViews().AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix).AddDataAnnotationsLocalization();



        builder.Services.AddControllersWithViews();

        builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));
        Stripe.StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];


        builder.Services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseSqlServer(builder.Configuration.GetConnectionString("MSSQL"));
        });

        builder.Services.AddIdentity<AppUser, IdentityRole>(x =>
        {
            x.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_";
            x.Password.RequireUppercase = true;
            x.Password.RequireNonAlphanumeric = false;
            x.User.RequireUniqueEmail = true;
            x.Password.RequiredLength = 8;
            x.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
        }).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

        builder.Services.AddAutoMapper(typeof(Program));
        builder.Services.AddAuthorization();


        builder.Services.AddValidatorsFromAssemblyContaining<RegisterValidator>();
        builder.Services.AddFluentValidationAutoValidation();
        builder.Services.AddFluentValidationClientsideAdapters();

        // Add services to the container.


        var app = builder.Build();

		if (!app.Environment.IsDevelopment())
			app.UseMiddleware<GlobalExceptionHandler>();

		var supportedCultures = new[] { "az", "en", "ru" };

        var localizationOptions = new RequestLocalizationOptions()
                                                        .SetDefaultCulture(supportedCultures[0])
                                                        .AddSupportedCultures(supportedCultures)
                                                        .AddSupportedUICultures(supportedCultures);


        localizationOptions.RequestCultureProviders.Insert(0, new CustomRequestCultureProvider(async context =>
        {
            var cultureCookie = context.Request.Cookies[".AspNetCore.Culture"];

            if (!string.IsNullOrEmpty(cultureCookie))
            {
                return new ProviderCultureResult(cultureCookie);
            }

            return new ProviderCultureResult("az", "az");
        }));


        using (var scope = app.Services.CreateScope())
        {
            var seedService = scope.ServiceProvider.GetRequiredService<SeedService>();

            await seedService.SeedAsync();
        }
        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseRequestLocalization(localizationOptions);


        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
      );
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        await app.RunAsync();
    }
}