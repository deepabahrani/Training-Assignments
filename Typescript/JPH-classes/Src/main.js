"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const generic_fetch_1 = require("./generic-fetch");
//users
const userService = new generic_fetch_1.CommonApiRepository();
userService.getAll("users").then(data => {
    console.log("All Users:", data);
});
userService.getDetails("users", 1).then(data => {
    console.log("User Details:", data);
});
//posts
const postService = new generic_fetch_1.CommonApiRepository();
postService.getAll("posts").then(data => {
    console.log("All Posts:", data);
});
postService.getDetails("posts", 1).then(data => {
    console.log("Post Details:", data);
});
//comments
const commentService = new generic_fetch_1.CommonApiRepository();
commentService.getAll("comments").then(data => {
    console.log("All Comments:", data);
});
commentService.getDetails("comments", 1).then(data => {
    console.log("Comment Details:", data);
});
//todo 
const todoService = new generic_fetch_1.CommonApiRepository();
todoService.getAll("todos").then(data => {
    console.log("All Todos:", data);
});
todoService.getDetails("todos", 1).then(data => {
    console.log("Todo Details:", data);
});
//# sourceMappingURL=main.js.map