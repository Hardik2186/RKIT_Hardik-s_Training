-- Function — reusable calculation
-- function must contain deterministic or NO SQl or READ SQL DATA

-- DETERMINISTIC Function - same input->same output 
DELIMITER $$

CREATE FUNCTION NetClaim(amount DECIMAL(10,2))
RETURNS DECIMAL(10,2)

DETERMINISTIC

BEGIN

    RETURN amount - (amount * 0.10);

END $$
DELIMITER ;

SELECT
    ClaimID,
    Amount,
    NetClaim(Amount) AS AmountAfterTax
FROM ExpenseClaims;

-- NOT DETERMINISTIC Function - same input can produce different output
DELIMITER $$

CREATE FUNCTION CurrentTimeValue()
RETURNS DATETIME
NOT DETERMINISTIC
NO SQL
BEGIN
    RETURN NOW();
END $$

DELIMITER ;

drop function CurrentTimeValue;

SELECT CurrentTimeValue();

/*
function charactaristic

NO SQL - The function does not read or modify any table.
READ SQL DATA - The function reads data from tables but does not change them.
		DELIMITER $$
		CREATE FUNCTION GetSalary(emp INT)
		RETURNS DECIMAL(10,2)
		READS SQL DATA
		DETERMINISTIC
		BEGIN
			DECLARE sal DECIMAL(10,2);
			SELECT Salary
			INTO sal
			FROM Employee
			WHERE EmpID=emp;
			RETURN sal;
		END $$
		DELIMITER ;
        
        
MODIFIES SQL DATA - The function changes data using
					INSERT
					UPDATE
					DELETE
CONTAINS SQL - The function contains SQL statements, but you don't want to classify it as NO SQL or READS SQL DATA.
			CREATE FUNCTION Demo()
			RETURNS INT
			CONTAINS SQL
			BEGIN
				DECLARE x INT;
				SET x=10;
				RETURN x;
			END;
*/
