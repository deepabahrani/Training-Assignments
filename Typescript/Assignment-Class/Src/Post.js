"use strict";
class Posts {
    postId;
    title;
    completed;
    constructor(postId, title, completed) {
        this.postId = postId;
        this.title = title;
        this.completed = completed;
    }
    PostDetails() {
        return `${this.postId} ${this.title} ${this.completed}`;
    }
}
// Creating an object of Posts class and passing values to constructor.
const post = new Posts(1, "Learning TypeScript", true);
// Displaying post details.
console.log(post.PostDetails());
// We can also assign values individually:
post.postId = 2;
post.title = "Learning JavaScript";
post.completed = false;
// Displaying updated post details.
console.log(post.PostDetails());
//# sourceMappingURL=Post.js.map