console.log("Customer Module Started");

import BajajPerson from "./person";

class Customer extends BajajPerson {

    constructor(fname: string, lname: string, city: string) {

        super(fname, lname, city);

        console.log(`Customer Class Constructor Executed`);
    }
}

// Single pattern
export default Customer;

console.log("Customer Module Ended");