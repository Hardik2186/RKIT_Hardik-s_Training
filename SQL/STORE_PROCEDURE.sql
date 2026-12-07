-- It is similer to function but we can not use it in select.
-- It is function of programming language

-- Get all employees
DELIMITER //

CREATE PROCEDURE GetAllUsers()
BEGIN
SELECT *
FROM Users;
END //
DELIMITER ;

CALL GetAllUsers();


-- Pending Claims
DELIMITER //
CREATE PROCEDURE PendingClaims()
BEGIN
SELECT *
FROM ExpenseClaims
WHERE currentStatus='Pending HR';
END //
DELIMITER ;

drop procedure pendingClaims;

CALL PendingClaims();


/*
Parameters
Procedures can receive values.
Three parameter types exist.
IN
OUT
INOUT
*/

-- IN parameter(Default type)
DELIMITER //

CREATE PROCEDURE GetUserByID(
IN p_UserID INT
)
BEGIN

SELECT *
FROM Users
WHERE UserID=p_UserID;
END //
DELIMITER ;
CALL GetUserByID(5);

-- OUT parameter(it return value)
DELIMITER //

CREATE PROCEDURE TotalPending(
OUT Total INT
)
BEGIN

SELECT COUNT(*)
INTO Total
FROM ExpenseClaims
WHERE currentStatus='Pending Manager';

END //
DELIMITER ;

CALL TotalPending(@Count);
SELECT @Count;


-- INOUT parameter
DELIMITER //
CREATE PROCEDURE IncreaseValue(
INOUT Number INT
)
BEGIN
SET Number = Number + 100;
END //
DELIMITER ;

SET @Num=50;
CALL IncreaseValue(@Num);
SELECT @Num;



-- Proper Example of it
DELIMITER //

CREATE PROCEDURE CheckClaim(
IN p_ClaimID INT
)
BEGIN
	DECLARE StatusText VARCHAR(20);
    
	SELECT CurrentStatus
	INTO StatusText
	FROM ExpenseClaims
	WHERE ClaimID=p_ClaimID;
	IF StatusText='Approved' THEN
	SELECT 'Already Approved';
	ELSE
	SELECT 'Not Approved';
	END IF;
END //
DELIMITER ;

CALL CheckClaim(1);