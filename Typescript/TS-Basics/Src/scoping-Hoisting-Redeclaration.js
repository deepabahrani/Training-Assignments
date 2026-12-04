"use strict";
//Scoped Variable - let and const are block scoped variables. They are not accessible outside the block in which they are defined.
{
    let companyNamee = "Bajaj Finserv";
}
// console.log(companyNamee); // This will throw an error because companyNamee is not accessible outside the block.    
if (true) {
    let i = 100;
    // console.log(i); // This will log 100
}
// console.log(i); // This will throw an error because i is not accessible outside the block.
for (let j = 0; j < 5; j++) {
    // console.log(j); // This will log 0, 1, 2, 3, 4
}
// console.log(j); // This will throw an error because j is not accessible outside the block.
//console.log(myFriend); // This will throw an error because myFriend is not accessible outside the block.
//Hoisting - Hoisting is a JavaScript mechanism where variables and function declarations are moved to the top of their containing scope during the compilation phase. However, only the declarations are hoisted, not the initializations. This means that if you try to access a variable before it is declared, you will get an error.
//hoisted in special way - it is hoisted to the top of the block in which it is defined. This means that if you try to access a variable before it is declared, you will get an error. tdz temporal dead zone - The temporal dead zone (TDZ) is a behavior in JavaScript that occurs when you try to access a variable before it is declared. In the case of let and const, the variable is in a "dead zone" from the start of the block until the declaration is encountered. If you try to access the variable during this period, you will get a ReferenceError.
let myFriend = "Deepa"; // from tdz to actual memory allocation - The variable myFriend is now in the actual memory allocation phase, and it can be accessed and used in the code that follows its declaration. 
console.log(myFriend); // This will log "Deepa" because myFriend is accessible in the current scope.
//# sourceMappingURL=scoping-Hoisting-Redeclaration.js.map