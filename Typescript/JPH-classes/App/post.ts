class Post{
    constructor(public userId:number,public id:number,public title:string,public body:string){

    }
    getPost(){
        return `Post with id ${this.id} belongs to user with id ${this.userId} has title ${this.title} and body ${this.body}`
    }

}

export default Post;

const post = new Post(1,1,"Exploring IT","IT post description");
console.log(post.getPost());
