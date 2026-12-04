
class Comments {

    constructor(
        public postId?: number,
        public Id?: number,
        public name?: string,
        public email?: string,
        public body?: string
    ) {

    }

    CommentsDetails(): string {
        return `${this.postId} ${this.Id} ${this.name} ${this.email} ${this.body}`;
    }
}

// Creating an object of Comments class and passing values to constructor.
const comment: Comments = new Comments(
    1,
    1,
    "Deepa",
    "deepa@gmail.com",
    "This is my first comment!"
);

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
