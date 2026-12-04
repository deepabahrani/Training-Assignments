# Serein – ASP.NET Core footwear store (.NET 10)

Shop + **login / sign-up (ASP.NET Core Identity)** + **Razorpay payments** + **invoice page and PDF download**.

## Run
1. Open `eCommerce.slnx` in Visual Studio, set `eCommerce.Mvc.UI` as the startup project.
2. Check the connection string in `eCommerce.Mvc.UI/appsettings.json` (`ECommerceConStr`).
3. Press F5. The database, Identity tables, 4 categories and 32 products are created automatically.
   *In Development, if an older/out-of-date database is found it is dropped and recreated automatically.*

## Razorpay (test mode)
1. Create a free account at razorpay.com, switch to **Test Mode**, then Settings -> API Keys -> Generate.
2. Put the keys in `eCommerce.Mvc.UI/appsettings.Development.json`:
   ```json
   "Razorpay": { "KeyId": "rzp_test_xxxxxxxx", "KeySecret": "xxxxxxxxxxxxxxxx" }
   ```
   (Do not commit the secret to GitHub. Better: `dotnet user-secrets set "Razorpay:KeySecret" "..."`.)
3. Test card: `4111 1111 1111 1111`, any future expiry, any CVV, any OTP. UPI test: `success@razorpay`.

Without keys, in Development a **"Simulate payment"** button appears so you can still test the invoice/PDF flow.

## The flow
Add to bag -> Bag -> Proceed to checkout (login required) -> delivery details -> `Checkout/Place` (order saved as *Pending*,
Razorpay order created) -> `Checkout/Pay` (Razorpay popup) -> `Checkout/Verify` (**server checks the HMAC signature**, marks *Paid*,
reduces stock, empties bag) -> `Orders/Invoice` -> `Orders/DownloadInvoice` (PDF via QuestPDF).

## Projects
Domain (entities) -> Dal (EF Core + Identity DbContext) -> Application (services + interfaces) -> Infrastructure (repositories, Razorpay) -> Mvc.UI.
