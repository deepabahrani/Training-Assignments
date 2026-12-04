namespace BajajCalculation;

public class ForeignSales : Sales
{
   public double SalesNetProfit(double cogs, double expense, double actualSales, int gst , double nriCharges)
    {
        double gstAmount = (actualSales * gst) / 100;
        double nriChargesAmount = nriCharges*20 / 100;
        double netProfit = actualSales - (cogs + expense + gstAmount + nriChargesAmount);
        return netProfit;
    }
}
