console.log("Advanced Math Module Started");

export default function advancedMathModuleMessage():string{
    return "I am coming from Advanced math module";
}

export function square(num:number):number{
    return num* num;
}

function squareRoot(num:number):number{
    return Math.sqrt(num);
}
console.log("Advanced Math Module Ended");