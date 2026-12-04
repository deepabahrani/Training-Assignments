console.log("Basic Math Module Started");

export default function basicMathModuleMesagae(): string {
    return "I am coming from basic math module";
}

function addition(a: number, b: number): number {
    return a + b;
}

function subtraction(a: number, b: number): number {
    return a - b;
}

function multiplication(a: number, b: number): number {
    return a * b;
}

function division(a: number, b: number): number {
    return a / b;
}

function square(a: number): number {
    return a * a;
}
// Import advanced math functions if you have created advanced-math.ts
// Otherwise, comment these two lines.

console.log("Basic Math Module Ended");

export { addition, subtraction, multiplication, division };