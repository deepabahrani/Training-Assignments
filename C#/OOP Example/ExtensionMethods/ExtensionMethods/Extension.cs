namespace ExtensionMethods;

internal static class Extension
{
    public static double MySalesNetProfit(this Sales sales, double cogs, double expense, double getAmount , double actualSales, int gstPercentage)
    {
        double gstAmount = (actualSales * gstPercentage) / 100;
        return actualSales - (cogs + expense + getAmount);
    }

}