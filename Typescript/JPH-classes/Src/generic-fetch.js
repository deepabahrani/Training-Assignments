"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.CommonApiRepository = void 0;
class CommonApiRepository {
    BASE_URL = "https://jsonplaceholder.typicode.com";
    async getAll(resource) {
        let response = await fetch(`${this.BASE_URL}/${resource}`);
        let data = await response.json();
        return data;
    }
    async getDetails(resource, id) {
        let response = await fetch(`${this.BASE_URL}/${resource}/${id}`);
        let data = await response.json();
        return data;
    }
}
exports.CommonApiRepository = CommonApiRepository;
// User API
//const userService: CommonApiService<User> = new CommonApiRepository<User>();
// // Get all users
// userService.getAll("users").then(data => {
//     console.log("All Users:");
//     console.log(data);
// });
// // Get user by ID
// userService.getDetails("users", 1).then(data => {
//     console.log("User Details:");
//     console.log(data);
// });
//# sourceMappingURL=generic-fetch.js.map