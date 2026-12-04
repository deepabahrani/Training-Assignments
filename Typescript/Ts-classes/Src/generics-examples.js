"use strict";
class Employee {
    employeeId;
    employeeName;
    city;
    constructor(employeeId, employeeName, city) {
        this.employeeId = employeeId;
        this.employeeName = employeeName;
        this.city = city;
    }
}
class Order {
    orderId;
    orderDate;
    requiredDate;
    quantity;
    constructor(orderId, orderDate, requiredDate, quantity) {
        this.orderId = orderId;
        this.orderDate = orderDate;
        this.requiredDate = requiredDate;
        this.quantity = quantity;
    }
}
// Creating Employee objects
const e1 = new Employee(1000, "Deepa Behrani", "Mumbai");
const e2 = new Employee(1001, "Divya Behrani", "Pune");
// Creating Order objects
const o1 = new Order(8976, new Date(), new Date(), 100);
const o2 = new Order(7887, new Date(), new Date(), 12);
class CommonRepository {
    _db = [];
    // Get all records
    getAll() {
        return this._db;
    }
    // Get record by ID
    getDetails(id) {
        return this._db.find((item) => item.employeeId === id || item.orderId === id);
    }
    // Insert record
    insert(item) {
        this._db.push(item);
    }
    // Update record
    update(item) {
        const index = this._db.findIndex((element) => element.employeeId === item.employeeId ||
            element.orderId === item.orderId);
        if (index !== -1) {
            this._db[index] = item;
        }
    }
    // Delete record
    delete(id) {
        const index = this._db.findIndex((item) => item.employeeId === id || item.orderId === id);
        if (index !== -1) {
            this._db.splice(index, 1);
        }
    }
}
// Creating Employee CRUD repository
const empCrud = new CommonRepository();
empCrud.insert(e1);
empCrud.insert(e2);
console.log("All Employees");
console.log(empCrud.getAll());
console.log("Employee Details");
console.log(empCrud.getDetails(e1.employeeId));
// Creating Order CRUD repository
const orderCrud = new CommonRepository();
orderCrud.insert(o1);
orderCrud.insert(o2);
console.log("All Orders");
console.log(orderCrud.getAll());
console.log("Order Details");
console.log(orderCrud.getDetails(o1.orderId));
//# sourceMappingURL=generics-examples.js.map