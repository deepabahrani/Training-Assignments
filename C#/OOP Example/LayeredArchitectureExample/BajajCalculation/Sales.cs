namespace BajajCalculation;

public class Sales
{
    public int GstPercentage { get; set; }

    public double SalesNetProfit(double cogs, double expense, double actualSales)
    {
        double netProfit = actualSales - (cogs + expense);
        return netProfit;
    }
    public double SalesNetProfit(double cogs, double expense, double actualSales, int gst)
    {
        double gstAmount = (actualSales * gst) / 100;
        double netProfit = actualSales - (cogs + expense + gstAmount)   ;
        return netProfit;
    }
}
