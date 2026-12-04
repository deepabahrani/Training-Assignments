"use strict";
// // type inference - typescript automatically infers the type of a variable based on the value assigned to it.
// let x="100"; // x is inferred to be of type string
// x = "Deepa"; // This will throw an error because x is inferred to be of type number and cannot be assigned a string value.
// x= true; // This will throw an error because x is inferred to be of type number and cannot be assigned a boolean value.
// let y; // y is inferred to be of type any
// y = 100;    
// y = "Deepa"; // This will not throw an error because y is inferred to be of type any and can be assigned any value.
// y = true; // This will not throw an error because y is inferred to be of type any and can be assigned any value.
// // any type is not recommended to use because it defeats the purpose of using typescript and its features. It is better to use specific types for variables to take advantage of typescript's type checking and error detection features.
// // Type annotation - typescript allows you to explicitly specify the type of a variable using type annotations.
// let y : number | boolean = 1000 // y is explicitly specified to be of type number and can be assigned a number value.
// // let z: number;
// let  z : number|boolean; // z is piped to be of type number or boolean
// z = 100; // This will not throw an error because z is explicitly specified to be of type number and can be assigned a number value.
// z = true; // This will not throw an error because z is explicitly specified to be of type boolean and can be assigned a boolean value.
// z = "Deepa"; // This will throw an error because z is explicitly specified to be of type number and cannot be assigned a string value.
// z = []; // This will throw an error because z is explicitly specified to be of type number and cannot be assigned an array value.
// function add(a: number, b: number): number { // a and b are explicitly specified to be of type number and the return type of the function is also explicitly specified to be of type number.
//     return a + b; // This will not throw an error because the return type of the function is explicitly specified to be of type number and the return value is also of type number.
// }
// function HrMessage (message: string): void { // message is explicitly specified to be of type string and the return type of the function is also explicitly specified to be of type void.
//     console.log(message); // This will not throw an error because the return type of the function is explicitly specified to be of type void and the return value is also of type void.
// }
//# sourceMappingURL=type-interference-type-annnotation.js.map