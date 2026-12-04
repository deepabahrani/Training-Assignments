"use strict";
var FoodMenu;
(function (FoodMenu) {
    FoodMenu[FoodMenu["Indian"] = 1] = "Indian";
    FoodMenu[FoodMenu["Italian"] = 2] = "Italian";
    FoodMenu[FoodMenu["American"] = 3] = "American";
    FoodMenu[FoodMenu["Japanese"] = 4] = "Japanese";
})(FoodMenu || (FoodMenu = {}));
// enum will act as a type 
// let CustomerFoodChoice: FoodMenu= 1
// 1 can be found in foodmenu and hence the data is fetched
let CustomerFoodChoice = FoodMenu.American;
//+ is used to typecast
switch (+CustomerFoodChoice) {
    case 1:
        console.log("Customer made Indian food choice");
        break;
    case 2:
        console.log("Customer made Italian food choice");
        break;
    case 3:
        console.log("Customer made American food choice");
        break;
    case 4:
        console.log("Customer made Japanese food choice");
        break;
    default:
        console.log("Sorry , We dont serve this cuisine! Please choose from the menu.Thank you");
        break;
}
//# sourceMappingURL=menu-enum.js.map