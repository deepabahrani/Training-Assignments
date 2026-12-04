import Geo from "./geo";
class Address{
    constructor(public street:string,public suite:string,public city:string,public zipcode:string,public geo:Geo){

    }
}

export default Address;
