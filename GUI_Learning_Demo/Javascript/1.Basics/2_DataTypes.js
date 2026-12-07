// Primitive data types

let employeeName = "Hardik";
let employeeId = 101;
let salary = 25000.50;
let isActive = true;
let managerId = null;
let joiningDate;
let largeNumber = 12345678901234567890n;
let uniqueId = Symbol("employee"); // Symbol used to generate unqiue value for same description or value 

// Display values
console.log(employeeName);
console.log(employeeId);
console.log(salary);
console.log(isActive);
console.log(managerId);
console.log(joiningDate);
console.log(largeNumber);
console.log(uniqueId);

// Check data types
console.log(typeof employeeName);
console.log(typeof employeeId);
console.log(typeof salary);
console.log(typeof isActive);
console.log(typeof managerId);
console.log(typeof joiningDate);

// Non-primitive data types

const employee = {
    id: 101,
    name: "Hardik",
    department: "IT"
};

const employees = ["Hardik", "Rahul", "Amit"];

console.log(employee);
console.log(employees);

// Type conversion

let amount = "5000";

let convertedAmount = Number(amount);

console.log(convertedAmount);
console.log(typeof convertedAmount);