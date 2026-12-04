"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var Payment;
(function (Payment) {
    let COD;
    (function (COD) {
        function makePayment(orderId, customerId, amount) {
            return `Customer Id ${customerId} has paid cash amount of INR ${amount} for an Order Id - ${orderId}!`;
        }
        COD.makePayment = makePayment;
    })(COD = Payment.COD || (Payment.COD = {}));
    let Wallet;
    (function (Wallet) {
        function makePayment(orderId, customerId, amount, walletName) {
            return `Customer Id ${customerId} has paid cash amount of INR ${amount} for an Order Id - ${orderId}!`;
        }
        Wallet.makePayment = makePayment;
    })(Wallet = Payment.Wallet || (Payment.Wallet = {}));
})(Payment || (Payment = {}));
console.log(Payment.COD.makePayment(223, 222, 2344));
console.log(Payment.Wallet.makePayment(223, 222, 2344, "Paytm"));
//# sourceMappingURL=payments.js.map