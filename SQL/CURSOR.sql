-- when we want to process query result row by row

DELIMITER //

CREATE PROCEDURE ReadUsers()
BEGIN

    DECLARE done INT DEFAULT FALSE;

    DECLARE vUserID INT;
    DECLARE vName VARCHAR(100);

    DECLARE user_cursor CURSOR FOR
    SELECT UserID, Name
    FROM Users;

    DECLARE CONTINUE HANDLER
    FOR NOT FOUND
    SET done = TRUE;

    OPEN user_cursor;

    read_loop: LOOP

        FETCH user_cursor
        INTO vUserID, vName;

        IF done THEN
            LEAVE read_loop;
        END IF;

        SELECT
            vUserID,
            vName;

    END LOOP;

    CLOSE user_cursor;

END //

DELIMITER ;

CALL ReadUsers();


-- Find Expensive Claims
DELIMITER //

CREATE PROCEDURE HighValueClaims()
BEGIN

    DECLARE done INT DEFAULT FALSE;

    DECLARE vClaimID INT;
    DECLARE vAmount DECIMAL(10,2);

    DECLARE claim_cursor CURSOR FOR

    SELECT ClaimID, Amount
    FROM ExpenseClaims;

    DECLARE CONTINUE HANDLER
    FOR NOT FOUND
    SET done = TRUE;

    OPEN claim_cursor;

    read_loop: LOOP

        FETCH claim_cursor
        INTO vClaimID, vAmount;

        IF done THEN
            LEAVE read_loop;
        END IF;

        IF vAmount > 1000 THEN

            SELECT
                vClaimID,
                vAmount;

        END IF;

    END LOOP;

    CLOSE claim_cursor;

END //

DELIMITER ;

CALL HighValueClaims();