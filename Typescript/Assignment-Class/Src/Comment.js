"use strict";
class Comments {
    postId;
    Id;
    name;
    email;
    body;
    constructor(postId, Id, name, email, body) {
        this.postId = postId;
        this.Id = Id;
        this.name = name;
        this.email = email;
        this.body = body;
    }
    CommentsDetails() {
        return `${this.postId} ${this.Id} ${this.name} ${this.email} ${this.body}`;
    }
}
// Creating an object of Comments class and passing values to constructor.
const comment = new Comments(1, 1, "Deepa", "deepa@gmail.com", "This is my first comment!");
// Displaying comment details.
console.log(comment.CommentsDetails());
// We can also assign values individually:
comment.postId = 2;
comment.Id = 5;
comment.name = "Divya";
comment.email = "divya@gmail.com";
comment.body = "This is my second comment!";
// Displaying updated comment details.
console.log(comment.CommentsDetails());
//# sourceMappingURL=Comment.js.map