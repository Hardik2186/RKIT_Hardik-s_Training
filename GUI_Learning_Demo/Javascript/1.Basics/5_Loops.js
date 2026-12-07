//for loop
for (let i = 1; i <= 5; i++) {
    console.log(i);
}

//while
let count = 1;

while (count <= 5) {
    console.log(count);
    count++;
}


//do-while
count = 1;

do {
    console.log(count);
    count++;
} while (count <= 5);

//for...of
let employeeName = "Hardik";

for (let character of employeeName) {
    console.log(character);
}

//for...in
const employee = {
    employeeId: 101,
    employeeName: "Hardik",
    department: "IT",
    role: "Employee"
};

for (let key in employee) {
    console.log(key);
}

//break & continue
for (let i = 1; i <= 10; i++) {
    if (i === 3) {
        continue;
    }
    if (i === 5) {
        break;
    }
    console.log(i);
}