class ToDo{
    constructor(public userId:number,public id:number,public title:string,public completed:boolean){

    }
    getTodo(){
        return `Todo with id ${this.id} belongs to user with id ${this.userId} has title ${this.title} and is ${this.completed}`
    }
}

export default ToDo;

const todo = new ToDo(1,1,"Fix bugs",true);
console.log(todo.getTodo());