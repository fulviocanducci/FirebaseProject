namespace Web.APIs
{
    public static class BaseAPI
    {
        public const string Url = "/rest/v1/{0}";
        public static string Create(string source)
        {
            return string.Format(Url, source);
        }
    }
}
