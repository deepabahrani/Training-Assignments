const ProcductsInventory = [
    {
        productId: 1,
        productName: "Macbook Pro",
        productPrice: 153000,
        quantity: 5,
        companyName: "Apple"
    },
    {
        productId: 2,
        productName: "Macbook Air",
        productPrice: 140000,
        quantity: 2,
        companyName: "Apple"
    },
    {
        productId: 3,
        productName: "Iphone 14 Pro Max",
        productPrice: 53000,
        quantity: 3,
        companyName: "Apple"
    },
    {
        productId: 4,
        productName: "Iphone 18 pro max",
        productPrice: 153000,
        quantity: 2,
        companyName: "Apple"
    },
    {
        productId: 6,
        productName: "Samsung Galaxy S26 Ultra",
        productPrice: 153000,
        quantity: 9,
        companyName: "Samsung"
    }
];
new Date();
function searchProducts(stock:number):string[];
function searchProducts(companyName:string):string[];
function searchProducts(parameter:number|string):string[]{
    const products = [...ProcductsInventory];
    const foundProducts: string[] = [];
    if(typeof(parameter)=='number'){
        for (const product of products) {
            if(product.quantity>=parameter){
                foundProducts.push(product.productName);
            }
        }
    }
    else{
         for (const product of products) {
            if(product.companyName===parameter){
                foundProducts.push(product.productName);
            }
        }
    }
    return foundProducts;
}

console.log(searchProducts(5));
console.log(searchProducts("Apple"));