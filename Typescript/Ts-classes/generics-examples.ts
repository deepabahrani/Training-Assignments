
class Employee {
    constructor(
        public employeeId: number,
        public employeeName: string,
        public city: string
    ) {

    }
}

class Order {
    constructor(
        public orderId: number,
        public orderDate: Date,
        public requiredDate: Date,
        public quantity: number
    ) {

    }
}

// Creating Employee objects
const e1: Employee = new Employee(1000, "Deepa Behrani", "Mumbai");
const e2: Employee = new Employee(1001, "Divya Behrani", "Pune");

// Creating Order objects
const o1: Order = new Order(8976, new Date(), new Date(), 100);
const o2: Order = new Order(7887, new Date(), new Date(), 12);


// T = Type

interface CommonCurdOperations<T> {
    getAll(): T[];
    getDetails(id: number): T | undefined;
    insert(item: T): void;
    update(item: T): void;
    delete(id: number): void;
}


class CommonRepository<T> implements CommonCurdOperations<T> {

    private _db: Array<T> = [];

    // Get all records
    getAll(): T[] {
        return this._db;
    }

    // Get record by ID
    getDetails(id: number): T | undefined {
        return this._db.find((item: any) =>
            item.employeeId === id || item.orderId === id
        );
    }

    // Insert record
    insert(item: T): void {
        this._db.push(item);
    }

    // Update record
    update(item: T): void {
        const index = this._db.findIndex((element: any) =>
            element.employeeId === (item as any).employeeId ||
            element.orderId === (item as any).orderId
        );

        if (index !== -1) {
            this._db[index] = item;
        }
    }

    // Delete record
    delete(id: number): void {
        const index = this._db.findIndex((item: any) =>
            item.employeeId === id || item.orderId === id
        );

        if (index !== -1) {
            this._db.splice(index, 1);
        }
    }
}


// Creating Employee CRUD repository
const empCrud: CommonCurdOperations<Employee> =
    new CommonRepository<Employee>();

empCrud.insert(e1);
empCrud.insert(e2);

console.log("All Employees");
console.log(empCrud.getAll());

console.log("Employee Details");
console.log(empCrud.getDetails(e1.employeeId));


// Creating Order CRUD repository
const orderCrud: CommonCurdOperations<Order> =
    new CommonRepository<Order>();

orderCrud.insert(o1);
orderCrud.insert(o2);

console.log("All Orders");
console.log(orderCrud.getAll());

console.log("Order Details");
console.log(orderCrud.getDetails(o1.orderId));
