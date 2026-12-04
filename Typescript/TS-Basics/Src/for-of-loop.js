"use strict";
const offices = ["Pune", "Mumbai", "Bangalore", "Chennai", "Hyderabad"];
for (let i = 0; i < offices.length; i++) {
    if (offices[i] === "Hyderabad")
        break;
    console.log(`Bajaj office is in ${offices[i]}`);
}
console.log('');
// offices.forEach((office) => { 
//      if(offices[i] === "Hyderabad") return;
//     console.log(`Bajaj office is in ${office}`);
// });
// to compare the above two loops, the first one is a for loop and the second one is a forEach loop. The forEach loop is more readable and easier to understand. The forEach loop is also more efficient because it does not require an index variable. The forEach loop is also more flexible because it can be used with any array, not just an array of strings.
// return break statement in forEach loop is used to exit the current iteration of the loop and move on to the next iteration. It does not exit the entire loop like the break statement does. The return statement can be used to exit a function or a method, but it cannot be used to exit a loop. The return statement can also be used to return a value from a function or a method, but it cannot be used to return a value from a loop.
console.log('');
// iterator based for-of loop - The for-of loop is a new loop introduced in ES6 that allows you to iterate over the values of an iterable object, such as an array or a string. The for-of loop is more readable and easier to understand than the for loop and the forEach loop. The for-of loop is also more efficient because it does not require an index variable. The for-of loop is also more flexible because it can be used with any iterable object, not just an array of strings.
// for (const office of offices) {
//     if(office === "Hyderabad") break;
//     console.log(`Bajaj office is in ${office}`);
// }
console.log("internal working of for-of-loop!");
let item = offices[Symbol.iterator]();
console.log(item.next()); // { value: 'Pune', done: false }
console.log(item.next());
console.log(item.next());
console.log(item.next());
console.log(item.next());
//# sourceMappingURL=for-of-loop.js.map