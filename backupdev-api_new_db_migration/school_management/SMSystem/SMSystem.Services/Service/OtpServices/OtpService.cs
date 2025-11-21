using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service.OtpServices
{
    using System;
    using System.Net.Http;
    using System.Threading.Tasks;

    public class OtpService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "Ls6NeH5iDYHb7OFo";
        private readonly string _senderId = "EDSHIP";

        public OtpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> SendOtpAsync(string mobileNumber, string otp)
        {
            string message = $"Your OTP for School App login is {otp}. Do not share this code with anyone. -Edship Technologies";

            string url = $"https://text.draft4sms.com/vb/apikey.php" +
                         $"?apikey={_apiKey}" +
                         $"&senderid={_senderId}" +
                         $"&number={mobileNumber}" +
                         $"&message={Uri.EscapeDataString(message)}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            // Draft4SMS will return a string response like "Message Sent" or error code
            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Draft4SMS Response: " + result);


            return response.IsSuccessStatusCode;
        }

        public async Task<bool> SendSmsAsync(string mobileNumber, string message)
        {
            string url = $"https://text.draft4sms.com/vb/apikey.php" +
                         $"?apikey={_apiKey}" +
                         $"&senderid={_senderId}" +
                         $"&number={mobileNumber}" +
                         $"&message={Uri.EscapeDataString(message)}" /* + "&templateid=XXXX&peid=YYYY" if required */;

            var response = await _httpClient.GetAsync(url);
            var result = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Draft4SMS Response ({response.StatusCode}): {result}");

            // TODO: check 'result' string for success token per Draft4SMS docs
            return response.IsSuccessStatusCode && result.Contains("success", StringComparison.OrdinalIgnoreCase);
        }



        public string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString(); // 6-digit OTP
        }
    }

}
