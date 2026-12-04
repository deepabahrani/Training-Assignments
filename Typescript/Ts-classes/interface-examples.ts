
interface Physics {
    PhysicsMethod(): string;
}

interface Chemistry {
    chemistryMethod(): string;
}

interface Biology {
    biologyMethod(): string;
}

// Combining multiple interfaces
interface ScienceDivisions extends Physics, Chemistry, Biology {

}

// One class implementing multiple interfaces
class Science implements Physics, Chemistry, Biology {

    biologyMethod(): string {
        return "Biology Department";
    }

    chemistryMethod(): string {
        return "Chemistry Department";
    }

    PhysicsMethod(): string {
        return "Physics Department";
    }

}

// Creating objects using individual interfaces

const physics: Physics = new Science();
console.log(physics.PhysicsMethod());

const chemistry: Chemistry = new Science();
console.log(chemistry.chemistryMethod());

const biology: Biology = new Science();
console.log(biology.biologyMethod());

// Creating object using combined interface
const allDepts: ScienceDivisions = new Science();

console.log(allDepts.PhysicsMethod());
console.log(allDepts.chemistryMethod());
console.log(allDepts.biologyMethod());


interface Product{
    productId : number;
    productName : string;
    unitPrice: number;
    isBlackList?: boolean;
}
class BajajProduct implements Product{
    productId:number;
    productName : string;
    unitPrice: number;
}
function printProduct(product :Product):void{

}
const MyProduct : Product ={
    productId:2345,
    productName:"Apple",
    unitPrice : 123000
}
//duck typing - Duck typing in JavaScript is a programming concept where an object’s suitability is determined by the methods and properties it has at runtime, rather than its explicit class or inheritance chain.