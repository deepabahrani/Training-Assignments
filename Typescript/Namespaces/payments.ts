namespace Payment {
  export namespace COD{ // not export of esm just accessing the contents in the file 
  export function makePayment(orderId:number, customerId:number, amount:number):string{
    return `Customer Id ${customerId} has paid cash amount of INR ${amount} for an Order Id - ${orderId}!`
}

}

export namespace Wallet{

    export function makePayment(orderId:number, customerId:number, amount:number, walletName:string):string{
    return `Customer Id ${customerId} has paid cash amount of INR ${amount} for an Order Id - ${orderId}!`
}
}
}
console.log(Payment.COD.makePayment(223,222,2344));
console.log(Payment.Wallet.makePayment(223,222,2344,"Paytm"));