# Serein – ASP.NET Core footwear storefront

Layered solution (.NET 10): `Domain` → `Dal` (EF Core + SQL Server) → `Application` (services/contracts) → `Infrastructure` (repositories) → `Mvc.UI`.

## Run it

1. Edit `eCommerce.Mvc.UI/appsettings.json` → `ConnectionStrings:ECommerceConStr` for your SQL Server.
2. **If you used the earlier version, drop the old database first** (the migration was rebuilt):
   ```powershell
   dotnet ef database drop --project eCommerce.Dal --startup-project eCommerce.Mvc.UI
   ```
3. Run:
   ```powershell
   dotnet run --project eCommerce.Mvc.UI
   ```
   On startup the app applies the migration and seeds 4 categories and 32 products (using the images in `wwwroot/Images`) when the database is empty.

## Features
- Home, category browsing, product listing with search / category / gender / sort filters
- Product details with related products, stock handling and INR pricing
- Server-side shopping bag (session): add, change quantity, remove, clear. Checkout/payment is intentionally not included.

## Change the model later
```powershell
dotnet ef migrations add <Name> --project eCommerce.Dal --startup-project eCommerce.Mvc.UI
```
