function add(a){
     return a+1000;
}

function add(a,b){
    return a+b;
}

function add(a,b,c){
    return a+b+c;
}

console.log(add(5)); //gives NAN becuase only last function will be considered and the previous functions will be ignored. So it will try to add 5 + undefined + undefined which gives NAN
console.log(add(5, 10)); 
console.log(add(5, 10, 15)); //gives output 30 because the function returns the sum of three numbers

console.log(add(5, 10, 15, 20)); // the last parameter gets ignored because the function is defined to take only three parameters and parameters are optional
// js doesnt suuport the mehtod overloading like java, c# etc. In js the last function will be considered and the previous functions will be ignored.


function add(){
    if(arguments.length == 1){
        return arguments[0] + 1000;
    }
    if(arguments.length == 2){
        return arguments[0] + arguments[1];
    }
    if(arguments.length == 3){
        return arguments[0] + arguments[1] + arguments[2];
    }
}
console.log(add(5)); //gives 1005 because the function checks the number of arguments and returns the sum accordingly
console.log(add(5, 10));    
console.log(add(5, 10, 15)); //gives output 30 because the function checks the number of arguments and returns the sum accordingly
console.log(add(5, 10, 15, 20)); // the last parameter gets ignored because the function is defined to take only three parameters and parameters are optional

var Employee ={
    empId: 1234,
    empName: "Deepa",
    empAge: 25,
    department: "IT",
    city: "India",
    getEmployeeDetails: function(){
        var self = this; // to store the reference of the Employee object in a variable so that it can be used inside the setTimeout function
        setTimeout(function(){
            console.log(self);
            console.log(self.empId +' ' +self.empName + ' ' +self.empAge + ' ' +self.department + ' ' +self.city);
            // console.log(this.empId +' ' +this.empName + ' ' +this.empAge + ' ' +this.department + ' ' +this.city);
        }.bind(this), 2000);
    }
}
Employee.getEmployeeDetails(); // Employee id 1234 with the name Deepa is 25 years old and works in IT department and lives in India

//self is used to store the reference of the Employee object in a variable so that it can be used inside the setTimeout function. Without self, this would refer to the global object and would not be able to access the properties of the Employee object.

//.bind(this) is used to bind the this keyword to the Employee object so that it can access the properties of the Employee object inside the setTimeout function. Without .bind(this), this would refer to the global object and would not be able to access the properties of the Employee object.
// if bind not used it will throw undefined because this will refer to the global object and not the Employee object.

//settimeout owner is window object and not the Employee object. So this will refer to the window object and not the Employee object. So we need to bind the this keyword to the Employee object so that it can access the properties of the Employee object inside the setTimeout function.

//arrow function is used to avoid the use of self variable and .bind(this) because arrow function does not have its own this keyword and it takes the this keyword from the parent scope which is the Employee object in this case. So we can use arrow function to access the properties of the Employee object inside the setTimeout function without using self variable and .bind(this).