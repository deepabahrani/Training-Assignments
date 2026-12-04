"use strict";
const API_URL = "https://jsonplaceholder.typicode.com";
// POSTS CLASS
class Posts {
    userId;
    id;
    title;
    body;
}
// COMMENTS CLASS
class Comments {
    postId;
    id;
    name;
    email;
    body;
}
// USERS CLASS
class Users {
    id;
    name;
    username;
    email;
    phone;
    website;
}
// TODOS CLASS
class Todos {
    userId;
    id;
    title;
    completed;
}
// GENERIC REPOSITORY CLASS
class CommonApiRepository {
    // Get all records
    getAll(url) {
        return fetch(url)
            .then(response => response.json());
    }
    // Get record by ID
    getDetails(url, id) {
        return fetch(`${url}/${id}`)
            .then(response => response.json());
    }
}
// CREATING POSTS REPOSITORY
const postsCrud = new CommonApiRepository();
postsCrud.getAll(`${API_URL}/posts`)
    .then(posts => console.log("All Posts", posts));
postsCrud.getDetails(`${API_URL}/posts`, 1)
    .then(post => console.log("Single Post", post));
// CREATING COMMENTS REPOSITORY
const commentsCrud = new CommonApiRepository();
commentsCrud.getAll(`${API_URL}/comments`)
    .then(comments => console.log("All Comments", comments));
commentsCrud.getDetails(`${API_URL}/comments`, 1)
    .then(comment => console.log("Single Comment", comment));
// CREATING USERS REPOSITORY
const usersCrud = new CommonApiRepository();
usersCrud.getAll(`${API_URL}/users`)
    .then(users => console.log("All Users", users));
usersCrud.getDetails(`${API_URL}/users`, 1)
    .then(user => console.log("Single User", user));
// CREATING TODOS REPOSITORY
const todosCrud = new CommonApiRepository();
todosCrud.getAll(`${API_URL}/todos`)
    .then(todos => console.log("All Todos", todos));
todosCrud.getDetails(`${API_URL}/todos`, 1)
    .then(todo => console.log("Single Todo", todo));
//# sourceMappingURL=generics.js.map