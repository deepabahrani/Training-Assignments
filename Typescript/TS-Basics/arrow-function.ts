
const Employee ={
    empId: 1234,
    empName: "Deepa",
    empAge: 25,
    department: "IT",
    city: "India",
    getEmployeeDetails: function(){
        // var self = this; // to store the reference of the Employee object in a variable so that it can be used inside the setTimeout function
        setTimeout(()=>{
            // console.log(self);
            // console.log(self.empId +' ' +self.empName + ' ' +self.empAge + ' ' +self.department + ' ' +self.city);
            console.log(this.empId +' ' +this.empName + ' ' +this.empAge + ' ' +this.department + ' ' +this.city);
        }, 2000);
    }
}
Employee.getEmployeeDetails(); // Output: 1234 Deepa 25 IT India

//arrow function is not the replacement of normal function. It is just a shorthand syntax for writing functions. It is not recommended to use arrow functions for methods in objects because it does not have its own this context and it will refer to the this context of the enclosing scope. It is better to use normal functions for methods in objects because they have their own this context and it will refer to the object itself.


// use arrow function to define a function that takes two numbers as parameters and returns their sum. The arrow function should be assigned to a variable named addNumbers.
// simplest syntax for arrow function is to use the arrow operator (=>) followed by the function body. If the function body contains only a single expression, you can omit the curly braces and the return keyword. The value of the expression will be returned automatically.

const logger = (num:number) : number => num * num; // arrow function with single parameter and single expression
console.log(`Square of 5 is : ${logger(5)}`); // Output: Square of 5 is : 25

const bajajPuneSalesNetProfit = (cogs : number , expense : number, actualSales : number , gst : number = 18): number => {
    const gstAmount = (actualSales * gst) / 100;
    return actualSales - (cogs + expense + gstAmount);
}

console.log(`Bajaj Pune Sales Net Profit is : ${bajajPuneSalesNetProfit(1000, 500, 2000)}`); // Output: Bajaj Pune Sales Net Profit is : 140

