namespace Web
{
    public static class Extensions
    {
        public static void AddSupabaseService(this IServiceCollection services, IConfiguration configuration)
        {
            var url = configuration["Supabase:Url"] ?? "";
            var key = configuration["Supabase:Key"] ?? "";
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("Supabase URL or Key is not configured properly.");
            }
            var options = new Supabase.SupabaseOptions
            {
                AutoConnectRealtime = true
            };
            var supabase = new Supabase.Client(url, key, options);
            services.AddSingleton(supabase);
        }
    }
}
