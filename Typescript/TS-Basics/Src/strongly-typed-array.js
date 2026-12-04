"use strict";
const numbers = [1, 2, 3, 4, 5];
// Create a strongly typed array of numbers
const ids = [1, 2, 3, 4, 5, "Deepa"];
// This will not throw an error because ids is explicitly specified to be of type number and can be assigned a number value.
// this refernece type and it will manipulate the original array and not create a new array.
ids.push(6); // This will not throw an error because ids is explicitly specified to be of type number and can be assigned a number value.
ids.push("Deepa"); // This will not throw an error because ids is explicitly specified to be of type string and can be assigned a string value.
console.log(ids); // This will log [1, 2, 3, 4, 5, 6, "Deepa"] because ids is explicitly specified to be of type number and can be assigned a number value.
// 
//# sourceMappingURL=strongly-typed-array.js.map