using System.Text.Json.Serialization;

namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    // ---------------- ROOT EVENT ----------------
    public class RazorpayWebhookEvent
    {
        [JsonPropertyName("event")]
        public string EventType { get; set; }

        [JsonPropertyName("payload")]
        public RazorpayWebhookPayload payload { get; set; }
    }


    // ---------------- PAYLOAD ----------------
    public class RazorpayWebhookPayload
    {
        [JsonPropertyName("payment")]
        public RazorpayPaymentWrapper payment { get; set; }

        [JsonPropertyName("payment_link")]
        public RazorpayPaymentLinkWrapper payment_link { get; set; }
    }


    // ---------------- PAYMENT WRAPPER ----------------
    public class RazorpayPaymentWrapper
    {
        [JsonPropertyName("entity")]
        public RazorpayPayment entity { get; set; }
    }


    // ---------------- PAYMENT ENTITY ----------------
    public class RazorpayPayment
    {
        [JsonPropertyName("id")]
        public string id { get; set; }

        [JsonPropertyName("status")]
        public string status { get; set; }

        [JsonPropertyName("method")]
        public string method { get; set; }

        [JsonPropertyName("order_id")]
        public string order_id { get; set; }

        [JsonPropertyName("link_id")]
        public string link_id { get; set; }

        [JsonPropertyName("amount")]
        public long amount { get; set; }

        [JsonPropertyName("currency")]
        public string currency { get; set; }

        [JsonPropertyName("email")]
        public string email { get; set; }

        [JsonPropertyName("contact")]
        public string contact { get; set; }

        [JsonPropertyName("notes")]
        public Dictionary<string, string> notes { get; set; }
    }


    // ---------------- PAYMENT LINK WRAPPER ----------------
    public class RazorpayPaymentLinkWrapper
    {
        [JsonPropertyName("entity")]
        public RazorpayPaymentLink entity { get; set; }
    }


    // ---------------- PAYMENT LINK ENTITY ----------------
    public class RazorpayPaymentLink
    {
        [JsonPropertyName("id")]
        public string id { get; set; }

        [JsonPropertyName("payments")]
        public RazorpayPayment[] payments { get; set; }
    }


}
