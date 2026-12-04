// function add(x:number,y:number):number{
//     return x+y;
// }
// // function sub(x:number,y:number,z:number):number{
// //     return x+y+z;
// // }

// console.log(add(5, 10)); // Output: 15 // parameters are compulsory and must be passed in the same order as they are defined in the function signature. If any parameter is missing or passed in a different order, it will result in a compilation error.

// // one function per scope - In TypeScript, you can define multiple functions within the same scope, but each function must have a unique name. If you try to define two functions with the same name in the same scope, it will result in a compilation error. This is because TypeScript uses the function name as an identifier to distinguish between different functions. Therefore, it is important to ensure that each function has a unique name within its scope to avoid naming conflicts and compilation errors.

function salesNetProfit(cogs : number , expense : number, actualSales : number , gst : number): number{
    let gstAmount = (actualSales * gst) / 100;
    return actualSales - (cogs + expense + gstAmount);
}
console.log(`Bajaj Sales Net Profit is : ${salesNetProfit(1000, 500, 2000, 18)}`); // Output: 140

//default parameters - In TypeScript, you can define default values for function parameters. If a parameter is not provided when the function is called, the default value will be used instead. This allows you to create functions that can be called with fewer arguments than the number of parameters defined in the function signature. Default parameters are defined by assigning a value to the parameter in the function signature.
function salesNetProfitWithDefault(cogs : number , expense : number, actualSales : number , gst : number = 18): number{
    let gstAmount = (actualSales * gst) / 100;
    return actualSales - (cogs + expense + gstAmount);
}
//ignore the parameter gst and it will take the default value of 18 and if it came before the default parameter then it will throw an error because default parameters must be at the end of the parameter list.
console.log(`Bajaj Sales Net Profit is : ${salesNetProfitWithDefault(1000, 500, 2000)}`); // Output: 140

//? ia  s optional parameter - In TypeScript, you can define optional parameters in a function by adding a question mark (?) after the parameter name. This indicates that the parameter is not required when calling the function. If the optional parameter is not provided, it will be undefined within the function body. Optional parameters must come after all required parameters in the function signature.

// ? is used to define optional parameters in a function. Optional parameters are parameters that may or may not be provided when calling the function. If an optional parameter is not provided, it will be undefined within the function body. Optional parameters must come after all required parameters in the function signature.
function salesNetProfitWithOptional(cogs : number , expense : number, actualSales : number , gst? : number): number{
    let gstAmount = (actualSales * (gst ?? 18)) / 100; // if gst is undefined then it will take the default value of 18
    return actualSales - (cogs + expense + gstAmount);
}

// default parameters and optional parameters can be used together in a function. If an optional parameter is not provided, the default value will be used instead. However, if a default value is provided for an optional parameter, it will override the default value of the parameter if it is not provided when calling the function. can be used together in a function. If an optional parameter is not provided, the default value will be used instead. However, if a default value is provided for an optional parameter, it will override the default value of the parameter if it is not provided when calling the function.
console.log(`Bajaj Sales Net Profit is : ${salesNetProfitWithOptional(1000, 500, 2000)}`);


// Rest parameters - packs the comma separated values into an array . there can be only one rest parameter in a function and it should be the last parameter in the function

function printBajajOffices(country:string, ...city :string[]):void{
    console.log(`In country - ${country} Bajaj has offices in : ${city}`);
}

//... used to pack the values into an array 

printBajajOffices("India", "Pune", "Mumbai", "Bangalore", "Chennai", "Hyderabad"); // Output: In country - India Bajaj has offices in : Pune,Mumbai,Bangalore,Chennai,Hyderabad
printBajajOffices("USA", "New York", "Los Angeles", "Chicago"); // Output: In country - USA Bajaj has offices in : New York,Los Angeles,Chicago

const usaOffices : string [] = ["New York", "Los Angeles", "Chicago"];
printBajajOffices("USA", ...usaOffices); // Output: In country - USA Bajaj has offices in : New York,Los Angeles,Chicago
//spread operator - used to unpack the values from an array and pass them as individual arguments to a function. The spread operator is represented by three dots (...) followed by the name of the array. When used in a function call, it expands the array into individual arguments, allowing you to pass them to the function as if they were separate values. The spread operator can be used with any iterable object, such as arrays, strings, and sets.

//spread operator with objects 
const PizzaOrder ={
    orderId : 1234,
    oderdate : new Date(),
    orderAmount: 500,
    orderStatus : "Order Placed"
};

const PizzaInOven= {
    ...PizzaOrder,
    orderStatus : "In Oven! Pizza is being prepared"
}
const PizzaOutForDelivery = {
    ...PizzaInOven,
    orderStatus : "Out for Delivery! Pizza is on the way"
}
console.log(PizzaOrder); // Output: { orderId: 1234, oderdate: 2023-03-15T00:00:00.000Z, orderAmount: 500, orderStatus: 'Order Placed' }
console.log(PizzaInOven);   
console.log(PizzaOutForDelivery);


