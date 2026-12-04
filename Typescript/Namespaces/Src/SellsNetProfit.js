"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var SellsNetProfit;
(function (SellsNetProfit) {
    let Internal;
    (function (Internal) {
        function InternalSellNet(total_sales, cogs, expense, taxes, interest) {
            let total_expenses = cogs + expense + taxes + interest;
            let net_profit = total_sales - total_expenses;
            return `Internal Net Profit is \u20B9${net_profit}`;
        }
        Internal.InternalSellNet = InternalSellNet;
    })(Internal = SellsNetProfit.Internal || (SellsNetProfit.Internal = {}));
    let External;
    (function (External) {
        function ExternalSellNet(total_sales, cogs, expense, taxes, interest, gst) {
            let total_expenses = cogs + expense + taxes + interest + gst;
            let net_profit = total_sales - total_expenses;
            return `External Net Profit is \u20B9${net_profit}`;
        }
        External.ExternalSellNet = ExternalSellNet;
    })(External = SellsNetProfit.External || (SellsNetProfit.External = {}));
})(SellsNetProfit || (SellsNetProfit = {}));
console.log(SellsNetProfit.Internal.InternalSellNet(100000, 30000, 10000, 5000, 2000));
console.log(SellsNetProfit.External.ExternalSellNet(100000, 30000, 10000, 5000, 2000, 18000));
//# sourceMappingURL=SellsNetProfit.js.map