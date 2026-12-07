// Arithmetic Operators

let amount = 10000;
let tax = 500;

console.log("Addition:", amount + tax);
console.log("Subtraction:", amount - tax);
console.log("Multiplication:", amount * 2);
console.log("Division:", amount / 2);
console.log("Modulus:", amount % 3000);
console.log("Exponent:", 5 ** 2);


// Assignment Operators

let totalAmount = 1000;
console.log("Initial Amount:", totalAmount);

totalAmount += 500;
console.log("After +=:", totalAmount);

totalAmount -= 200;
console.log("After -=:", totalAmount);

totalAmount *= 2;
console.log("After *=:", totalAmount);

totalAmount /= 2;
console.log("After /=:", totalAmount);

totalAmount %= 300;
console.log("After %=:", totalAmount);


//Comparison Operators
let claimAmount = 5000;

console.log(claimAmount == 5000);
console.log(claimAmount === 5000);
console.log(claimAmount != 3000);
console.log(claimAmount !== "5000");

console.log(claimAmount > 3000);
console.log(claimAmount < 10000);
console.log(claimAmount >= 5000);
console.log(claimAmount <= 5000);


//Logical Operator
let isActive = true;
let isApproved = true;
let isAdmin = false;

// AND
console.log(isActive && isApproved);
// OR
console.log(isActive || isAdmin);
// NOT
console.log(!isActive);


//Increment/Decrement Operator
let a = 5;

//prefix
console.log(a++); // 5
console.log(a);   // 6

let b = 5;

//postfix
console.log(++b); // 6
console.log(b);   // 6



// nullish Coalescing Operator
let managerId = null;

let result = managerId ?? "Not Assigned";
console.log(result);


//truthy and falsy value
let employeeName = "";
if (employeeName) {
    console.log("Employee name exists");
}
else {
    console.log("Employee name is empty");
}