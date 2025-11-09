namespace WebAPI_Test.Models
{
    public class ExternalApiResponse
    {
        public string Url { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public object? Response { get; set; }
    }
}
