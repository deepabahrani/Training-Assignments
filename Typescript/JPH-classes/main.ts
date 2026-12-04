import Comments from "./App/comments"
import Post from "./App/post"
import User from "./App/user"
import ToDo from "./App/todo"
import { CommonApiRepository } from "./generic-fetch";

//users

const userService = new CommonApiRepository<User>();

userService.getAll("users").then(data => {
    console.log("All Users:", data);
});

userService.getDetails("users", 1).then(data => {
    console.log("User Details:", data);
});


//posts

const postService = new CommonApiRepository<Post>();

postService.getAll("posts").then(data => {
    console.log("All Posts:", data);
});

postService.getDetails("posts", 1).then(data => {
    console.log("Post Details:", data);
});


//comments

const commentService = new CommonApiRepository<Comments>();

commentService.getAll("comments").then(data => {
    console.log("All Comments:", data);
});

commentService.getDetails("comments", 1).then(data => {
    console.log("Comment Details:", data);
});


//todo 

const todoService = new CommonApiRepository<ToDo>();

todoService.getAll("todos").then(data => {
    console.log("All Todos:", data);
});

todoService.getDetails("todos", 1).then(data => {
    console.log("Todo Details:", data);
});