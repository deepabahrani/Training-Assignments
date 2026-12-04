
class Posts {

    constructor(
        public postId?: number,
        public title?: string,
        public completed?: boolean
    ) {

    }

    PostDetails(): string {
        return `${this.postId} ${this.title} ${this.completed}`;
    }
}

// Creating an object of Posts class and passing values to constructor.
const post: Posts = new Posts(
    1,
    "Learning TypeScript",
    true
);

// Displaying post details.
console.log(post.PostDetails());

// We can also assign values individually:
post.postId = 2;
post.title = "Learning JavaScript";
post.completed = false;

// Displaying updated post details.
console.log(post.PostDetails());
