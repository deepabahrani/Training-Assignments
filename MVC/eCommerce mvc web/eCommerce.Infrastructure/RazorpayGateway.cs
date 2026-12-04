using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using eCommerce.Application.Contracts;

namespace eCommerce.Infrastructure;

/// <summary>Talks to Razorpay over plain HTTPS (no SDK needed).</summary>
public class RazorpayGateway : IPaymentGateway
{
    private const string OrdersUrl = "https://api.razorpay.com/v1/orders";

    private readonly HttpClient _http;
    private readonly RazorpaySettings _settings;

    public RazorpayGateway(HttpClient http, RazorpaySettings settings)
    {
        _http = http;
        _settings = settings;
    }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_settings.KeyId) &&
        !string.IsNullOrWhiteSpace(_settings.KeySecret) &&
        _settings.KeyId.StartsWith("rzp_", StringComparison.Ordinal);

    public string KeyId => _settings.KeyId;

    public async Task<string> CreateOrderAsync(decimal amountInRupees, string receipt)
    {
        // Razorpay wants the amount in paise (1 rupee = 100 paise).
        var paise = (long)Math.Round(amountInRupees * 100m, MidpointRounding.AwayFromZero);
        var payload = JsonSerializer.Serialize(new { amount = paise, currency = "INR", receipt });

        using var request = new HttpRequestMessage(HttpMethod.Post, OrdersUrl)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.KeyId}:{_settings.KeySecret}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", token);

        using var response = await _http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Razorpay order creation failed ({(int)response.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("id").GetString()
               ?? throw new InvalidOperationException("Razorpay did not return an order id.");
    }

    public bool VerifySignature(string gatewayOrderId, string paymentId, string signature)
    {
        if (!IsConfigured ||
            string.IsNullOrWhiteSpace(gatewayOrderId) ||
            string.IsNullOrWhiteSpace(paymentId) ||
            string.IsNullOrWhiteSpace(signature)) return false;

        // signature = HMAC_SHA256(order_id + "|" + payment_id, key_secret), hex encoded
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.KeySecret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{gatewayOrderId}|{paymentId}"));
        var expected = Encoding.UTF8.GetBytes(Convert.ToHexString(hash).ToLowerInvariant());
        var actual = Encoding.UTF8.GetBytes(signature.Trim().ToLowerInvariant());

        return expected.Length == actual.Length && CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}
