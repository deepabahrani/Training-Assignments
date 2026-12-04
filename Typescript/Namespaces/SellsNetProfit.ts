namespace SellsNetProfit {

    export namespace Internal {

        export function InternalSellNet(
            total_sales: number,
            cogs: number,
            expense: number,
            taxes: number,
            interest: number
        ): string {

            let total_expenses = cogs + expense + taxes + interest;
            let net_profit = total_sales - total_expenses;

            return `Internal Net Profit is \u20B9${net_profit}`;
        }
    }

    export namespace External {

        export function ExternalSellNet(
            total_sales: number,
            cogs: number,
            expense: number,
            taxes: number,
            interest: number,
            gst: number
        ): string {

            let total_expenses = cogs + expense + taxes + interest + gst;
            let net_profit = total_sales - total_expenses;

            return `External Net Profit is \u20B9${net_profit}`;
        }
    }
}

console.log(SellsNetProfit.Internal.InternalSellNet(100000, 30000, 10000, 5000, 2000));

console.log(SellsNetProfit.External.ExternalSellNet(100000, 30000, 10000, 5000, 2000, 18000));