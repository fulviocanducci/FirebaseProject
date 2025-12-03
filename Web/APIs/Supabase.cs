namespace Web.APIs
{
    public class SupabaseOptions
    {
        public SupabaseOptions() { }
        public SupabaseOptions(string url, string apiKey)
        {
            Url = url;
            ApiKey = apiKey;
        }
        public SupabaseOptions(IConfigurationManager? configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            Url = configuration["Supabase:Url"] ?? "";
            ApiKey = configuration["Supabase:ApiKey"] ?? "";
        }

        public string Url { get; set; } = null!;
        public string ApiKey { get; set; } = null!;
    }
}
