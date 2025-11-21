using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Newtonsoft.Json;
using SMSystem.Entity.Models;
using Microsoft.Extensions.Options;



namespace SMSystem.Services.Service.pushnotificationservices
{
    public class PushNotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly OneSignalSettings _settings;
        private readonly TeacherOneSignalSettings _teacher;


        public PushNotificationService(HttpClient httpClient, IOptions<OneSignalSettings> settings,IOptions<TeacherOneSignalSettings> teacher)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _teacher = teacher.Value;

        }

        public async Task SendPushNotificationAsync(string title, string message, List<string> playerIds)
        {
            if (playerIds == null || !playerIds.Any()) 
             
            return;
            Console.WriteLine($"📤 Preparing to send push notification to {playerIds.Count} device(s):");
            foreach (var id in playerIds)
            {
                Console.WriteLine($"   🔗 Device ID: {id}");
            }

            var payload = new
            {
                app_id = _settings.AppId,
                headings = new { en = title },
                contents = new { en = message },
                include_player_ids = playerIds
            };

            var json = System.Text.Json.JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", _settings.ApiKey);

            var response = await _httpClient.PostAsync("https://onesignal.com/api/v1/notifications", content);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Push failed: " + error);
            }
            else
            {
                Console.WriteLine("\n✅ Push notification sent successfully.");
                Console.WriteLine("📬 OneSignal Response: " + responseText);
                Console.WriteLine($"📨 Devices that received the notification: {string.Join(", ", playerIds)}\n");
            }
        }

        public async Task SendPushNotificationTeacherAsync(string title, string message, List<string> playerIds)
        {
            if (playerIds == null || !playerIds.Any())

                return;
            Console.WriteLine($"📤 Preparing to send push notification to teacher {playerIds.Count} device(s):");
            foreach (var id in playerIds)
            {
                Console.WriteLine($"   🔗 Device ID: {id}");
            }

            var payload = new
            {
                app_id = _teacher.AppId,
                headings = new { en = title },
                contents = new { en = message },
                include_player_ids = playerIds
            };

            var json = System.Text.Json.JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", _teacher.ApiKey);

            var response = await _httpClient.PostAsync("https://onesignal.com/api/v1/notifications", content);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Push failed: " + error);
            }
            else
            {
                Console.WriteLine("\n✅ Push notification sent successfully.");
                Console.WriteLine("📬 OneSignal Response: " + responseText);
                Console.WriteLine($"📨 Devices that received the notification: {string.Join(", ", playerIds)}\n");
            }
        }

    }

}
