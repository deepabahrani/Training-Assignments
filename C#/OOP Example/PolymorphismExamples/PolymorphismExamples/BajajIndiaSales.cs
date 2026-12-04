namespace PolymorphismExamples;

// SalesNetProfit = COGS , Expense , Actual Sales , GST 
internal class BajajIndiaSales
{
    /// <summary>
    /// use this method for the internal sales net profit calculation without GST 
    /// </summary>
    /// <param name="cogs">cost of goods and services</param> 
    /// <param name="expense">expense done during the sales period or other costs </param>
    /// <param name="gstPercent">This is field wise GST percentage </param>
    /// <param name="actualSales">net sales returned after deducting all the expenses </param>
    /// <returns></returns>
    // this is only for internal sales 
    public double SalesNetProfit(double cogs, double expense, double actualSales)
    {
        return actualSales - (cogs + expense);
    }
    public double SalesNetProfit(double cogs , double expense , double actualSales, int gstPercentage)
    {
        double getAmount = (actualSales * gstPercentage) / 100;
        return actualSales = actualSales - (cogs + expense + getAmount);
    }
  
}
internal class BajajNriSales : BajajIndiaSales
{
    /// <summary>
    /// use this method for the internal sales net profit calculation without GST 
    /// </summary>
    /// <param name="cogs">cost of goods and services</param> 
    /// <param name="expense">expense done during the sales period or other costs </param>
    /// <param name="gstPercent">This is field wise GST percentage </param>
    /// <param name="actualSales">net sales returned after deducting all the expenses </param>
    /// <returns></returns>
    // this is only for internal sales 
    public double SalesNetProfit(double cogs, double expense, double actualSales)
    {
        return actualSales - (cogs + expense);
    }
    public double SalesNetProfit(double cogs, double expense, double actualSales, int gstPercentage, double nriCharges)
    {
        double getAmount = (actualSales * gstPercentage) / 100;
        double nriShareToGovt = (nriCharges * 20) / 100;
        return  (actualSales + nriCharges) - (cogs + expense + getAmount+ nriShareToGovt);
    }
}