"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
class ToDo {
    userId;
    id;
    title;
    completed;
    constructor(userId, id, title, completed) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.completed = completed;
    }
    getTodo() {
        return `Todo with id ${this.id} belongs to user with id ${this.userId} has title ${this.title} and is ${this.completed}`;
    }
}
exports.default = ToDo;
const todo = new ToDo(1, 1, "Fix bugs", true);
console.log(todo.getTodo());
//# sourceMappingURL=todo.js.map