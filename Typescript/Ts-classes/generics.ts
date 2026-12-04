
const API_URL = "https://jsonplaceholder.typicode.com";


// POSTS CLASS
class Posts {
    userId?: number;
    id?: number;
    title?: string;
    body?: string;
}


// COMMENTS CLASS
class Comments {
    postId?: number;
    id?: number;
    name?: string;
    email?: string;
    body?: string;
}


// USERS CLASS
class Users {
    id?: number;
    name?: string;
    username?: string;
    email?: string;
    phone?: string;
    website?: string;
}


// TODOS CLASS
class Todos {
    userId?: number;
    id?: number;
    title?: string;
    completed?: boolean;
}


// T = Type

interface CommonApiOperations<T> {

    getAll(url: string): Promise<T[]>;

    getDetails(url: string, id: number): Promise<T>;
}


// GENERIC REPOSITORY CLASS

class CommonApiRepository<T> implements CommonApiOperations<T> {

    // Get all records
    getAll(url: string): Promise<T[]> {

        return fetch(url)
            .then(response => response.json());
    }

    // Get record by ID
    getDetails(url: string, id: number): Promise<T> {

        return fetch(`${url}/${id}`)
            .then(response => response.json());
    }
}


// CREATING POSTS REPOSITORY

const postsCrud: CommonApiOperations<Posts> =
    new CommonApiRepository<Posts>();

postsCrud.getAll(`${API_URL}/posts`)
    .then(posts => console.log("All Posts", posts));

postsCrud.getDetails(`${API_URL}/posts`, 1)
    .then(post => console.log("Single Post", post));


// CREATING COMMENTS REPOSITORY

const commentsCrud: CommonApiOperations<Comments> =
    new CommonApiRepository<Comments>();

commentsCrud.getAll(`${API_URL}/comments`)
    .then(comments => console.log("All Comments", comments));

commentsCrud.getDetails(`${API_URL}/comments`, 1)
    .then(comment => console.log("Single Comment", comment));


// CREATING USERS REPOSITORY

const usersCrud: CommonApiOperations<Users> =
    new CommonApiRepository<Users>();

usersCrud.getAll(`${API_URL}/users`)
    .then(users => console.log("All Users", users));

usersCrud.getDetails(`${API_URL}/users`, 1)
    .then(user => console.log("Single User", user));


// CREATING TODOS REPOSITORY

const todosCrud: CommonApiOperations<Todos> =
    new CommonApiRepository<Todos>();

todosCrud.getAll(`${API_URL}/todos`)
    .then(todos => console.log("All Todos", todos));

todosCrud.getDetails(`${API_URL}/todos`, 1)
    .then(todo => console.log("Single Todo", todo));
