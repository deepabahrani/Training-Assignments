class Comments{
    constructor(public postId:number,public id:number,public name:string,public email:string,public body:string){

    }
    getComment(){
        return `Comment with id ${this.id} belongs to post with id ${this.postId} belongs to ${this.name} with mail ${this.email} with ${this.body}`
    }
}

export default Comments;

const comment = new Comments(1,1,"Deepa","Deepa@gmail.com","Comment Body");
console.log(comment.getComment());