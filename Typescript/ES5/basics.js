console.log("This is ES5 basic examples!");


for(var i=0; i<5; i++){
    
}
console.log(i);
console.log(myFriend); // undefined//hoisting - it is declared but not initialized

var myFriend = "Drushti";

var customer = {
    name: "Drushti",
    age: 25,
    address: "India",
    id : 2375

}
// customer id 2375 with the name Drushti is 25 years old and lives in India
console.log("customer id " + customer.id + " with the name " + customer.name + " is " + customer.age + " years old and lives in " + customer.address);
//using template literals
console.log(`customer id ${customer.id} with the name ${customer.name} is ${customer.age} years old and lives in ${customer.address}`);

console.log("Customer name %d with the id %d is %d years old and lives in %s", customer.name, customer.id, customer.age, customer.address); // argumments are passed in the order of placeholders 

// function to get customer details
function getCustomerDetails(customer){
    return ("Customer name %d \t\n with the id %d is %d years old \t\n  and lives in %s", customer.name, customer.id, customer.age, customer.address);
}
console.log(getCustomerDetails(customer)); // undefined because return statement is not correct