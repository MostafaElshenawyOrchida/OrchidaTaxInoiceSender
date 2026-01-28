using OrchidaTaxInoiceSender.Interfaces;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OrchidaTaxInoiceSender.Services
{
    public class InvoiceApiClient : IInvoiceApiClient
    {
        private readonly HttpClient _http;
        private readonly string _apiUrl = "http://192.168.88.212:25550/api/InvGenerateQr?Format=eg_test_focus";

        public InvoiceApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> SendInvoiceAsync(string jsonContent)
        {
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(_apiUrl, content);

            // Always read the body
            var responseBody = await response.Content.ReadAsStringAsync();

            // Return both status code and body
            return $"Status Code: {(int)response.StatusCode} ({response.StatusCode})\n{responseBody}";
        }

    }
}
