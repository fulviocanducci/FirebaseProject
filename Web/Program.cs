using Web.APIs;
using Web.APIs.PeopleAPI;
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
IConfigurationManager configuration = builder.Configuration;
SupabaseOptions supabaseOptions = new(configuration);
builder.Services.AddScoped<DalPeopleImpl, DalPeople>();
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton(supabaseOptions);
builder.Services.AddSingleton(sp =>
{   
    SupabaseOptions? supabase = 
        sp.GetService<SupabaseOptions>() ?? 
        throw new InvalidOperationException("Supabase options not configured.");
    Supabase.SupabaseOptions options = new()
    {
        AutoConnectRealtime = true,
    };
    Supabase.Client client = new(supabase.Url, supabase.ApiKey, options);
    client.InitializeAsync().Wait();
    return client;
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