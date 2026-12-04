const Customer={
    name:"Deepa",
    age:22,
    address:"Pune"
}

console.log(`Customer name is ${Customer.name}, age is ${Customer.age}, and address is ${Customer.address}`);

///works with function also
function getCustomerInfo(): string{
    return `Customer name is ${Customer.name}, age is ${Customer.age}, and address is ${Customer.address}`;
}