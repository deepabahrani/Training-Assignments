namespace eCommerce.Application.Contracts;

public interface IPaymentGateway
{
    /// <summary>False when no real Razorpay keys are configured.</summary>
    bool IsConfigured { get; }

    /// <summary>Public key id - safe to send to the browser.</summary>
    string KeyId { get; }

    /// <summary>Creates a Razorpay order and returns its id (order_xxx).</summary>
    Task<string> CreateOrderAsync(decimal amountInRupees, string receipt);

    /// <summary>Checks the signature Razorpay sent back after a payment.</summary>
    bool VerifySignature(string gatewayOrderId, string paymentId, string signature);
}
