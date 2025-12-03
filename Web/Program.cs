using Refit;
using Web.APIs;
using Web.APIs.PeopleAPI;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
IConfigurationManager configuration = builder.Configuration;
SupabaseOptions supabaseOptions = new(configuration);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton(supabaseOptions);
builder.Services
    .AddRefitClient<IPeopleService>()
    .ConfigureHttpClient((s,c) =>
    {
        SupabaseOptions? supabase = s.GetService<SupabaseOptions>();
        c.BaseAddress = new Uri(supabase?.Url ?? "");
        c.DefaultRequestHeaders.Add("apikey", supabase?.ApiKey ?? "");
    });

WebApplication app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.Run();