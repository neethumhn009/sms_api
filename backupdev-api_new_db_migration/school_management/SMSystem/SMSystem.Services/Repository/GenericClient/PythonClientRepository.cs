using System;
using System.Text;
using SMSystem.Entity.Common;
using SMSystem.Services.Interfaces.IGenericClient;
using System.Net.Http.Headers;
using System.Net.Mime;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;

namespace SMSystem.Services.Repository.GenericClient
{
    public class PythonClientRepository : IPythonClientRepository
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;
        public PythonClientRepository(IHttpClientFactory client, IConfiguration configuration)
        {
            _client = client.CreateClient("DjangoAPI");
            _configuration = configuration;
        }

        public async Task<ApiResult<T>> PostDataAsync<T>(string endpoint, object payload)
        {
            try
            {
                var token = await GetToken();

                var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
                request.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
                request.Headers.Authorization = new AuthenticationHeaderValue("token", token);

                var jsonContent = JsonConvert.SerializeObject(payload);
                request.Content = new StringContent(jsonContent, Encoding.UTF8, MediaTypeNames.Application.Json);

                using (var response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead))
                {
                    var responseContent = await response.Content.ReadAsStringAsync();

                    var apiResult = JsonConvert.DeserializeObject<ApiResult<T>>(responseContent);

                    if (apiResult == null)
                    {
                        return new ApiResult<T>
                        {
                            Success = false,
                            Message = "Invalid response format from Django",
                            Errors = responseContent,
                            StatusCode = response.StatusCode.ToString()
                        };
                    }
                    apiResult.StatusCode = response.StatusCode.ToString();
                    return apiResult;
                }
            }
            catch (HttpRequestException ex)
            {
                return new ApiResult<T>
                {
                    Success = false,
                    Message = $"Network error: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<T>
                {
                    Success = false,
                    Message = $"Unexpected error: {ex.Message}"
                };
            }
        }


        public async Task<string> GetToken()
        {
            string userName = _configuration["ApiConfiguration:ClientId"] ?? "admin";
            string password = _configuration["ApiConfiguration:ClientKey"] ?? "admin";

            Dictionary<string, string> dicRequest = new Dictionary<string, string>();
            dicRequest.Add("username", userName);
            dicRequest.Add("password", password);

            var request = new HttpRequestMessage(HttpMethod.Post, "api/api-token-auth/");
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
            request.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));

            request.Content = new StringContent(JsonConvert.SerializeObject(dicRequest));
            request.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Json);

            using (var response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead))
            {
                var result = await response.Content.ReadAsStringAsync();

                var tokenObj = JsonConvert.DeserializeObject<TokenResponse>(result);
                return tokenObj?.Token ?? string.Empty;
            }
        }

        // Private class 
        private static T? TryDeserialize<T>(string json)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch
            {
                return default;
            }
        }

        private class TokenResponse
        {
            [JsonProperty("token")]
            public string Token { get; set; }
        }
    }
}