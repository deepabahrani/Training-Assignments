"use strict";
class toDos {
    userId;
    title;
    completed;
    constructor(userId, title, completed) {
        this.userId = userId;
        this.title = title;
        this.completed = completed;
    }
    toDosDetails() {
        return `${this.userId} ${this.title} ${this.completed}`;
    }
}
// Creating an object of toDos class and passing values to constructor.
const todo = new toDos(1, "Complete TypeScript assignment", true);
// Displaying toDo details.
console.log(todo.toDosDetails());
// We can also assign values individually:
todo.userId = 2;
todo.title = "Learn Angular";
todo.completed = false;
// Displaying updated toDo details.
console.log(todo.toDosDetails());
//# sourceMappingURL=To-Do.js.map