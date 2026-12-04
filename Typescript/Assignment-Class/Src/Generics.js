"use strict";
// const API_URL = "https://jsonplaceholder.typicode.com";
// GENERIC REPOSITORY CLASS
class CommonRepository {
    _db = [];
    // Insert record
    insert(item) {
        this._db.push(item);
    }
    // Get all records with Pagination and Filtering
    getAll(pageNumber, pageSize, filterBy, filterValue) {
        // Initially, take all records
        let result = this._db;
        // Apply Filtering
        if (filterBy && filterValue !== undefined) {
            result = result.filter((item) => item[filterBy] === filterValue);
        }
        // Apply Pagination
        let startIndex = (pageNumber - 1) * pageSize;
        let endIndex = startIndex + pageSize;
        return result.slice(startIndex, endIndex);
    }
    // Get record by ID
    getDetails(id) {
        return this._db.find((item) => item.id === id);
    }
}
// CREATING MANUAL COMMENTS OBJECTS
const comment1 = new Comments(1, 1, "Deepa", "deepa@gmail.com", "This is my first comment!");
const comment2 = new Comments(1, 2, "Divya", "divya@gmail.com", "This is my second comment!");
const comment3 = new Comments(2, 3, "Ria", "ria@gmail.com", "This is my third comment!");
const comment4 = new Comments(2, 4, "Deepa", "deepa@gmail.com", "Learning TypeScript Generics!");
const comment5 = new Comments(1, 5, "Ria", "ria@gmail.com", "Understanding Pagination!");
// CREATING COMMENTS REPOSITORY
const commentCrud = new CommonRepository();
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
//# sourceMappingURL=Generics.js.map