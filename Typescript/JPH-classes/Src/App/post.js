"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
class Post {
    userId;
    id;
    title;
    body;
    constructor(userId, id, title, body) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.body = body;
    }
    getPost() {
        return `Post with id ${this.id} belongs to user with id ${this.userId} has title ${this.title} and body ${this.body}`;
    }
}
exports.default = Post;
const post = new Post(1, 1, "Exploring IT", "IT post description");
console.log(post.getPost());
//# sourceMappingURL=post.js.map