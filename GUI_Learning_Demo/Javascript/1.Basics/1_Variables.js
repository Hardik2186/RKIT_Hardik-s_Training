// var example
var employeeName = "Hardik";
var employeeName = "Rahul";

console.log("Var:", employeeName);

// let example
let employeeId = 101;
employeeId = 102;

console.log("Let:", employeeId);

// const example
const companyName = "RKIT Software PVT LMT";

console.log("Company:", companyName);

// Variable scope
if (true) {
    let department = "IT";
    const salary = 25000;

    console.log("Department:", department);
    console.log("Salary:", salary);
}

// Template literals
let name = "Hardik";
let departmentName = "IT";

console.log(`Employee ${name} works in ${departmentName}`);