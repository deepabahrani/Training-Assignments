"use strict";
// abstract class Person {
//     // constructor(fname?: string, lname?: string, city?: string) {
//     //     // ? means optional parameter.
//     //     // We can pass values or leave them empty.
//     //     // If no value is passed, it will be undefined.
//     //     this.firstName = fname;
//     //     this.lastName = lname;
//     //     this.city = city;
//     // }
//     //  console.log("Person class Constructor executed!");
//     //constructor Properties Syntax 
//     // public automatically creates class properties and initializes them.
//     // So we don't need to declare firstName, lastName and city separately.
//     constructor(public firstName?:string, public lastName?:string, public city?:string){
//     }
//     // private means this property can only be accessed directly inside this class.
//     // _address is a naming convention used for private properties.
//     // Initializing with "" avoids the strict property initialization error.
//     private _address:string = "";
//     get address():string{
//         console.log(`Address getter is Executed`);
//         return this._address;
//     }
//     // Setter is used to assign or update the value of a private property.
//     // It gets executed whenever we assign a value using person.address.
//     set address(value:string){
//         console.log(`Address setter is Executed`);
//         this._address = value;
//     }
//     getPersonInfo(): string {
//         // ${} is used for string interpolation.
//         // It inserts the value of variables/properties into a string.
//         // We use backticks (`) instead of double quotes.
//         return `${this.firstName} ${this.lastName} lives in city ${this.city}!`;
//     }
//     // firstName: string | undefined;
//     // // If we don't initialize the property, TypeScript compiler
//     // // will complain because strict property initialization is enabled.
//     // // So we allow string OR undefined.
//     // lastName: string | undefined;
//     // city: string | undefined;
//     abstract changeAddress(oldAddress:string, newAddress:string):boolean;
// }
// //IS-A Relationship 
// class Customer extends Person {
//     customerId!: number;
//     changeAddress(oldAddress:string, newAddress:string):boolean{
//         throw new Error("Method not Implemented");
//     }
// }
// const customer = new Customer();
// customer.address = "B-1006"
// console.log(customer.address);
// // Creating an object of Person class and passing values to constructor.
// // const person: Person = new Person("Deepa", "Behrani", "Mumbai");
// // We can also assign values individually:
// // person.firstName = "Deepa";
// // person.lastName = "Behrani";
// // person.city = "Mumbai";
// // console.log(person.getPersonInfo());
// //# sourceMappingURL=class-example
// console.log("Executing address setter");
// // Setting address (Setter will be executed).
// customer.address="A/1004";
// // Reading address (Getter will be executed).
// console.log(customer.address);
// class Counter{
//     static Count: number=1;
//     static increamentCounter():number{
//         return this.Count++;
//     }
// }
// console.log(Counter.increamentCounter());
// console.log(Counter.increamentCounter());
// console.log(Counter.increamentCounter());
// const counter :Counter=new Counter();
// class Child extends Parent {
// }
// class GrandChild extends Child {
// }
//# sourceMappingURL=class-examples.js.map