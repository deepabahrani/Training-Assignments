console.log("Main Module Started");

// import basicMathModuleMesagae, {
//     addition,
//     division,
//     multiplication,
//     subtraction
// } from "./app/basic-math";

import basicMathModuleMesagae, * as BajajMath from "./app/basic-math";

import Customer from "./app/customer";

console.log(basicMathModuleMesagae());

console.log(`Addition - ${BajajMath.addition(100, 100)}`);
console.log(`Subtraction - ${BajajMath.subtraction(500, 200)}`);
console.log(`Multiplication - ${BajajMath.multiplication(10, 29)}`);
console.log(`Division - ${BajajMath.division(22, 2)}`);
// console.log(`Square - ${BajajMath.square(2)}`);

const c1 = new Customer("Deepa", "Behrani", "Mumbai");
console.log(c1.getPersonInfo());

const c2 = new Customer("Divya", "Behrani", "Mumbai");
console.log(c2.getPersonInfo());

console.log("Main Module Ended");