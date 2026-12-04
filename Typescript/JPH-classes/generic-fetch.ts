import User from "./App/user";

export interface CommonApiService<T> {

    getAll(resource: string): Promise<T[]>;

    getDetails(resource: string, id: number): Promise<T>;
}

export class CommonApiRepository<T> implements CommonApiService<T> {

    private BASE_URL = "https://jsonplaceholder.typicode.com";

    async getAll(resource: string): Promise<T[]> {

        let response = await fetch(`${this.BASE_URL}/${resource}`);

        let data: T[] = await response.json();

        return data;
    }

    async getDetails(resource: string, id: number): Promise<T> {

        let response = await fetch(`${this.BASE_URL}/${resource}/${id}`);

        let data: T = await response.json();

        return data;
    }
}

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