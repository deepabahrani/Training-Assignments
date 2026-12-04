using System.Text.Json;

namespace eCommerce.Mvc.UI.Services;

/// <summary>Stores the shopping bag in server-side session as { productId: quantity }.</summary>
public static class CartSession
{
    private const string Key = "serein.bag";

    public static Dictionary<int, int> GetCart(this ISession session)
    {
        var json = session.GetString(Key);
        if (string.IsNullOrWhiteSpace(json)) return new Dictionary<int, int>();

        try { return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>(); }
        catch (JsonException) { return new Dictionary<int, int>(); }
    }

    public static void SaveCart(this ISession session, Dictionary<int, int> cart) =>
        session.SetString(Key, JsonSerializer.Serialize(cart));

    public static int CartCount(this ISession session) => session.GetCart().Values.Sum();
}
