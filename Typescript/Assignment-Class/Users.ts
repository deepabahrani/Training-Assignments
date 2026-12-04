
class Users {

    public name: string;
    public username: string;
    public email: string;
    public Company?: Company;
    public Address?: Address;

    // Constructor Overloading

    // 1. Passing both Company and Address
    constructor(name: string, username: string, email: string, company: Company, address: Address);

    // 2. Passing only Company
    constructor(name: string, username: string, email: string, company: Company);

    // 3. Passing only Address
    constructor(name: string, username: string, email: string, address: Address);


    // Actual constructor implementation
    constructor(
        name: string,
        username: string,
        email: string,
        companyOrAddress?: Company | Address,
        address?: Address
    ) {

        this.name = name;
        this.username = username;
        this.email = email;

        // instanceof checks whether an object belongs to a particular class.

        // If the fourth parameter is a Company object.
        if (companyOrAddress instanceof Company) {
            this.Company = companyOrAddress;
        }

        // If the fourth parameter is an Address object.
        if (companyOrAddress instanceof Address) {
            this.Address = companyOrAddress;
        }

        // If the fifth parameter contains an Address object.
        if (address) {
            this.Address = address;
        }
    }

    userDetails(): string {
        return `${this.name} ${this.username} ${this.email}`;
    }
}


// HAS-A Relationship
class Address {

    constructor(
        public street?: string,
        public suite?: string,
        public city?: string,
        public zipcode?: number,
        public geo?: Geo
    ) {

    }

}


// HAS-A Relationship
class Geo {

    constructor(
        public lat?: number,
        public lng?: number
    ) {

    }

}


// HAS-A Relationship
class Company {

    constructor(
        public name?: string,
        public catchPhrase?: string,
        public bs?: string
    ) {

    }

}


// Creating Geo object
const geo = new Geo(19.0760, 72.8777);


// Creating Address object
const address = new Address(
    "MG Road",
    "Apt. 101",
    "Mumbai",
    400001,
    geo
);


// Creating Company object
const company = new Company(
    "Bajaj Finserv",
    "Making technology simple",
    "innovative solutions"
);


// 1. Creating Users object with Company and Address

const user1 = new Users(
    "Deepa Behrani",
    "deepa123",
    "deepa@gmail.com",
    company,
    address
);

console.log("USER 1 DETAILS");
console.log(user1.userDetails());
console.log(user1);


// 2. Creating Users object with Company only

const user2 = new Users(
    "Ria Behrani",
    "Ria12345",
    "Ria@gmail.com",
    company
);

console.log("USER 2 DETAILS");
console.log(user2.userDetails());
console.log(user2);


// 3. Creating Users object with Address only

const user3 = new Users(
    "Divya Behrani",
    "Divya12345",
    "Divya@gmail.com",
    address
);

console.log("USER 3 DETAILS");
console.log(user3.userDetails());
console.log(user3);


// Accessing nested object properties

console.log("COMPANY DETAILS");
console.log(user1.Company?.name);
console.log(user1.Company?.catchPhrase);
console.log(user1.Company?.bs);

console.log("ADDRESS DETAILS");
console.log(user1.Address?.street);
console.log(user1.Address?.suite);
console.log(user1.Address?.city);
console.log(user1.Address?.zipcode);

console.log("GEO DETAILS");
console.log(user1.Address?.geo?.lat);
console.log(user1.Address?.geo?.lng);
