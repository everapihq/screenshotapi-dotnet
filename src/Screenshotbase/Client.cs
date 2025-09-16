using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Screenshotbase
{
    public class Client
    {
        private readonly string _apiKey;
        private readonly string _baseUrl;
        private readonly HttpClient _http;

        public Client(string apiKey, string baseUrl = "https://api.screenshotbase.com", HttpClient? httpClient = null)
        {
            if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("API key required", nameof(apiKey));
            _apiKey = apiKey;
            _baseUrl = baseUrl.TrimEnd('/');
            _http = httpClient ?? new HttpClient();
            _http.DefaultRequestHeaders.Add("apikey", _apiKey);
        }

        public async Task<string> StatusAsync()
        {
            var url = _baseUrl + "/v1/status";
            using var res = await _http.GetAsync(url).ConfigureAwait(false);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsStringAsync().ConfigureAwait(false);
        }

        public async Task<byte[]> TakeAsync(
            string url,
            string? format = null,
            int? quality = null,
            bool? fullPage = null,
            int? viewportWidth = null,
            int? viewportHeight = null)
        {
            if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("url is required", nameof(url));
            var qb = new StringBuilder();
            void Add(string k, string? v)
            {
                if (!string.IsNullOrWhiteSpace(v))
                {
                    if (qb.Length > 0) qb.Append('&');
                    qb.Append(Uri.EscapeDataString(k)).Append('=').Append(Uri.EscapeDataString(v));
                }
            }
            Add("url", url);
            Add("format", format);
            if (quality.HasValue) Add("quality", quality.Value.ToString());
            if (fullPage.HasValue) Add("full_page", fullPage.Value ? "1" : "0");
            if (viewportWidth.HasValue) Add("viewport_width", viewportWidth.Value.ToString());
            if (viewportHeight.HasValue) Add("viewport_height", viewportHeight.Value.ToString());

            var endpoint = _baseUrl + "/v1/take" + (qb.Length > 0 ? ("?" + qb.ToString()) : string.Empty);
            using var res = await _http.GetAsync(endpoint).ConfigureAwait(false);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
        }
    }
}
