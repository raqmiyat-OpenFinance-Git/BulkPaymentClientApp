using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkPaymentClientApp
{
    public class PaymentApiClient
    {
        private readonly HttpClient _httpClient;

        public PaymentApiClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://localhost:7194"),
                Timeout = TimeSpan.FromSeconds(60)
            };
            //_httpClient = new HttpClient
            //{
            //    BaseAddress = new Uri("https://localhost:7194"),
            //    Timeout = TimeSpan.FromSeconds(60)
            //};
        }

        public async Task<bool> CreateConsentAsync(string consentId, string fileName, string hash, int count, decimal amount, string runningId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/payment-consents");

            AddHeaders(request, consentId, runningId);

            var body = new
            {
                consentId = consentId,
                request = new
                {
                    fileType = "CSV",
                    fileHash = hash,
                    fileReference = fileName,
                    numberOfTransactions = count,
                    controlSum = amount,// "100000.50",
                    requestedExecutionDate = DateTime.UtcNow
                }
            };

            request.Content = new StringContent(
                JsonConvert.SerializeObject(body),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UploadBulkFileAsync(string consentId, string base64Csv, string runningId)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"/payment-consents/{consentId}/file");

            AddHeaders(request, consentId, runningId);

            request.Content = new StringContent(
                $"\"{base64Csv}\"",
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        private void AddHeaders(HttpRequestMessage request, string consentId, string runningId)
        {
            request.Headers.Add("o3-provider-id", runningId);
            request.Headers.Add("o3-aspsp-id", runningId);
            request.Headers.Add("o3-caller-org-id", runningId);
            request.Headers.Add("o3-caller-client-id", runningId);
            request.Headers.Add("o3-caller-software-statement-id", runningId);
            request.Headers.TryAddWithoutValidation(
    "o3-api-uri",
     request.RequestUri!.ToString()
);
            request.Headers.TryAddWithoutValidation(
     "o3-api-operation",
     request.Method.Method
 );
            request.Headers.Add("o3-consent-id", consentId);
            request.Headers.Add("o3-caller-interaction-id", Guid.NewGuid().ToString());
            request.Headers.Add("o3-ozone-interaction-id", Guid.NewGuid().ToString());
            request.Headers.Add("o3-psu-identifier", runningId);
        }
        
    }
}
