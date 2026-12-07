//Function Declaration
greetEmployee();    //Funcction Hoisting - Javascript allows function call before it's declaration

function greetEmployee() {
    console.log("Welcome to Expense Management System");
}


//Parameter Function Declaration
function displayEmployee(employeeId, employeeName, department) {
    console.log("Employee ID: " + employeeId);
    console.log("Employee Name: " + employeeName);
    console.log("Department: " + department);
}

displayEmployee(101, "Hardik", "IT");


//Return Statement
function calculateTotal(amount, tax) {
    return amount + tax;
}

let total = calculateTotal(5000, 500);

console.log("Total Amount: " + total);


//Anonymous Function - function without name
const calculateReimbursement = function(amount) {
    return amount;
};

let result = calculateReimbursement(4500);
console.log(result);


//Arrow Function
const calculateTotal1 = (amount, tax) => {
    return amount + tax;
};

console.log(calculateTotal1(5000, 500));


//Rest Parameter
function calculateTotal2(...amounts) {
    let total = 0;
    for (let amount of amounts) {
        total = total + amount;
    }
    return total;
}

console.log(calculateTotal2(1000, 2000, 3000));
console.log(calculateTotal2(500, 700));


//Callback & Function
function processClaim(amount, callback) {
    console.log("Processing claim...");

    return callback(amount); //Higher-Order function
}

function displayClaim(amount) { //Callback function
    console.log("Claim Amount: " + amount);
}

console.log(processClaim(5000, displayClaim));