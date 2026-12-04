
// const API_URL = "https://jsonplaceholder.typicode.com";


// // T = Type

// interface CommonCurdOperations<T> {

//     // Get all records with Pagination and Filtering
//     getAll(
//         url: string,
//         pageNumber: number,
//         pageSize: number,
//         filterBy?: string,
//         filterValue?: string | number | boolean
//     ): Promise<T[]>;

//     // Get record by ID
//     getDetails(url: string, id: number): Promise<T>;
// }


// // GENERIC REPOSITORY CLASS

// class CommonRepository<T> implements CommonCurdOperations<T> {

//     // Get all records with Pagination and Filtering
//     getAll(
//         url: string,
//         pageNumber: number,
//         pageSize: number,
//         filterBy?: string,
//         filterValue?: string | number | boolean
//     ): Promise<T[]> {

//         // Creating URL with Pagination
//         let apiUrl = `${url}?_page=${pageNumber}&_limit=${pageSize}`;

//         // Applying Filtering
//         if (filterBy && filterValue !== undefined) {

//             apiUrl += `&${filterBy}=${encodeURIComponent(filterValue.toString())}`;

//         }

//         // AJAX call using Fetch API
//         return fetch(apiUrl)
//             .then(response => response.json());
//     }


//     // Get record by ID
//     getDetails(url: string, id: number): Promise<T> {

//         return fetch(`${url}/${id}`)
//             .then(response => response.json());
//     }

// }


// // CREATING USERS REPOSITORY

// const usersCrud: CommonCurdOperations<Users> =
//     new CommonRepository<Users>();

// // Get all Users - Page 1, 5 records
// usersCrud.getAll(`${API_URL}/users`, 1, 5)
//     .then(users => console.log("All Users - Page 1", users));

// // Get Users - Page 2, 5 records
// usersCrud.getAll(`${API_URL}/users`, 2, 5)
//     .then(users => console.log("All Users - Page 2", users));

// // Filter Users by username
// usersCrud.getAll(`${API_URL}/users`, 1, 5, "username", "Bret")
//     .then(users => console.log("Filtered Users", users));

// // Get User by ID
// usersCrud.getDetails(`${API_URL}/users`, 1)
//     .then(user => console.log("Single User", user));


// // CREATING POSTS REPOSITORY

// const postsCrud: CommonCurdOperations<Posts> =
//     new CommonRepository<Posts>();

// // Get all Posts - Page 1, 5 records
// postsCrud.getAll(`${API_URL}/posts`, 1, 5)
//     .then(posts => console.log("All Posts - Page 1", posts));

// // Get Posts - Page 2, 5 records
// postsCrud.getAll(`${API_URL}/posts`, 2, 5)
//     .then(posts => console.log("All Posts - Page 2", posts));

// // Filter Posts by userId
// postsCrud.getAll(`${API_URL}/posts`, 1, 5, "userId", 1)
//     .then(posts => console.log("Filtered Posts", posts));

// // Get Post by ID
// postsCrud.getDetails(`${API_URL}/posts`, 1)
//     .then(post => console.log("Single Post", post));


// // CREATING COMMENTS REPOSITORY

// const commentsCrud: CommonCurdOperations<Comments> =
//     new CommonRepository<Comments>();

// // Get all Comments - Page 1, 5 records
// commentsCrud.getAll(`${API_URL}/comments`, 1, 5)
//     .then(comments => console.log("All Comments - Page 1", comments));

// // Get Comments - Page 2, 5 records
// commentsCrud.getAll(`${API_URL}/comments`, 2, 5)
//     .then(comments => console.log("All Comments - Page 2", comments));

// // Filter Comments by postId
// commentsCrud.getAll(`${API_URL}/comments`, 1, 5, "postId", 1)
//     .then(comments => console.log("Filtered Comments", comments));

// // Get Comment by ID
// commentsCrud.getDetails(`${API_URL}/comments`, 1)
//     .then(comment => console.log("Single Comment", comment));


// // CREATING TODOS REPOSITORY

// const todosCrud: CommonCurdOperations<toDos> =
//     new CommonRepository<toDos>();

// // Get all Todos - Page 1, 5 records
// todosCrud.getAll(`${API_URL}/toDos`, 1, 5)
//     .then(todos => console.log("All Todos - Page 1", todos));

// // Get Todos - Page 2, 5 records
// todosCrud.getAll(`${API_URL}/toDos`, 2, 5)
//     .then(todos => console.log("All Todos - Page 2", todos));

// // Filter Todos by completed status
// todosCrud.getAll(`${API_URL}/todos`, 1, 5, "completed", true)
//     .then(todos => console.log("Filtered Todos", todos));

// // Get Todo by ID
// todosCrud.getDetails(`${API_URL}/toDos`, 1)
//     .then(todo => console.log("Single Todo", todo));


// T = Type

interface CommonCurdOperations<T> {

    getAll(
        pageNumber: number,
        pageSize: number,
        filterBy?: string,
        filterValue?: any
    ): T[];

    getDetails(id: number): T | undefined;

    insert(item: T): void;
}


// GENERIC REPOSITORY CLASS

class CommonRepository<T> implements CommonCurdOperations<T> {

    private _db: Array<T> = [];


    // Insert record
    insert(item: T): void {

        this._db.push(item);

    }


    // Get all records with Pagination and Filtering
    getAll(
        pageNumber: number,
        pageSize: number,
        filterBy?: string,
        filterValue?: any
    ): T[] {

        // Initially, take all records
        let result = this._db;

        // Apply Filtering
        if (filterBy && filterValue !== undefined) {

            result = result.filter((item: any) =>
                item[filterBy] === filterValue
            );

        }

        // Apply Pagination
        let startIndex = (pageNumber - 1) * pageSize;

        let endIndex = startIndex + pageSize;

        return result.slice(startIndex, endIndex);

    }


    // Get record by ID
    getDetails(id: number): T | undefined {

        return this._db.find((item: any) => item.id === id);

    }

}


// CREATING MANUAL COMMENTS OBJECTS

const comment1: Comments = new Comments(
    1,
    1,
    "Deepa",
    "deepa@gmail.com",
    "This is my first comment!"
);

const comment2: Comments = new Comments(
    1,
    2,
    "Divya",
    "divya@gmail.com",
    "This is my second comment!"
);

const comment3: Comments = new Comments(
    2,
    3,
    "Ria",
    "ria@gmail.com",
    "This is my third comment!"
);

const comment4: Comments = new Comments(
    2,
    4,
    "Deepa",
    "deepa@gmail.com",
    "Learning TypeScript Generics!"
);

const comment5: Comments = new Comments(
    1,
    5,
    "Ria",
    "ria@gmail.com",
    "Understanding Pagination!"
);


// CREATING COMMENTS REPOSITORY

const commentCrud: CommonCurdOperations<Comments> =
    new CommonRepository<Comments>();


// INSERTING MANUAL DATA

commentCrud.insert(comment1);
commentCrud.insert(comment2);
commentCrud.insert(comment3);
commentCrud.insert(comment4);
commentCrud.insert(comment5);


// DISPLAY ALL COMMENTS - PAGE 1

console.log("COMMENTS - PAGE 1");

console.log(commentCrud.getAll(1, 2));


// DISPLAY ALL COMMENTS - PAGE 2

console.log("COMMENTS - PAGE 2");

console.log(commentCrud.getAll(2, 2));


// DISPLAY ALL COMMENTS - PAGE 3

console.log("COMMENTS - PAGE 3");

console.log(commentCrud.getAll(3, 2));


// FILTER COMMENTS BY POST ID

console.log("FILTER COMMENTS BY POST ID 1");

console.log(commentCrud.getAll(1, 5, "postId", 1));


// FILTER COMMENTS BY NAME

console.log("FILTER COMMENTS BY NAME DEEPA");

console.log(commentCrud.getAll(1, 5, "name", "Deepa"));


// GET COMMENT BY ID

console.log("COMMENT DETAILS");

console.log(commentCrud.getDetails(1));
