"use strict";
// One class implementing multiple interfaces
class Science {
    biologyMethod() {
        return "Biology Department";
    }
    chemistryMethod() {
        return "Chemistry Department";
    }
    PhysicsMethod() {
        return "Physics Department";
    }
}
// Creating objects using individual interfaces
const physics = new Science();
console.log(physics.PhysicsMethod());
const chemistry = new Science();
console.log(chemistry.chemistryMethod());
const biology = new Science();
console.log(biology.biologyMethod());
// Creating object using combined interface
const allDepts = new Science();
console.log(allDepts.PhysicsMethod());
console.log(allDepts.chemistryMethod());
console.log(allDepts.biologyMethod());
class BajajProduct {
    productId;
    productName;
    unitPrice;
}
function printProduct(product) {
}
const MyProduct = {
    productId: 2345,
    productName: "Apple",
    unitPrice: 123000
};
//duck typing - Duck typing in JavaScript is a programming concept where an object’s suitability is determined by the methods and properties it has at runtime, rather than its explicit class or inheritance chain.
//# sourceMappingURL=interface-examples.js.map