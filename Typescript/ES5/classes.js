
//ES5 - class - Function-As-A-Class

//var keyword - function scoped , IIFE , Namespace- not in js so objects , Clousers- special function used to scope variables ..function returns an output as another function 

// public member declartion is done with this keyword


// function Person(fname,lname,city){

//     this.firstName = fname;
//     this.lastName = lname;
//     this.city = city;
   
//     this.getPersonInfo = function(){
//       return ""+ this.firstName + " " + this.lastName + "lives in the city " + this.city + "!";
//     }
//      var _socialId;
// }

// var person = new Person("Deepa" , "Behrani ","Pune");
// console.log(person.getPersonInfo());
// Syntatic sugar
class Person{
    constructor (fname,lname,city){
        this.firstName = fname;
        this.lastName = lname;
        this.city = city;
    }

    firstName;
    lastName;
    city;
    getPersonInfo(){
        return `${this.firstName} ${this.lastName} lives in ${this.city}`
    }
}
var person = new Person("Deepa" , "Behrani ","Pune");
console.log(person.getPersonInfo());
console.log(typeof(Person)); // returns function .