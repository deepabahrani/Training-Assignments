"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
class Comments {
    postId;
    id;
    name;
    email;
    body;
    constructor(postId, id, name, email, body) {
        this.postId = postId;
        this.id = id;
        this.name = name;
        this.email = email;
        this.body = body;
    }
    getComment() {
        return `Comment with id ${this.id} belongs to post with id ${this.postId} belongs to ${this.name} with mail ${this.email} with ${this.body}`;
    }
}
exports.default = Comments;
const comment = new Comments(1, 1, "Deepa", "Deepa@gmail.com", "Comment Body");
console.log(comment.getComment());
//# sourceMappingURL=comments.js.map