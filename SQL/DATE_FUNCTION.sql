SELECT
    NOW() AS CurrentDateTime,
    CURDATE() AS CurrentDate,
    CURTIME() AS CurrentTime,

    YEAR(NOW()) AS YearValue,
    MONTH(NOW()) AS MonthValue,
    MONTHNAME(NOW()) AS MonthName,
    DAY(NOW()) AS DayValue,
    DAYNAME(NOW()) AS DayName,
    DAYOFMONTH(NOW()) AS DayOfMonth,
    DAYOFWEEK(NOW()) AS DayOfWeek,
    DAYOFYEAR(NOW()) AS DayOfYear,

    WEEK(NOW()) AS WeekNumber,
    WEEKDAY(NOW()) AS WeekDayNumber,
    QUARTER(NOW()) AS QuarterValue,

    HOUR(NOW()) AS HourValue,
    MINUTE(NOW()) AS MinuteValue,
    SECOND(NOW()) AS SecondValue,
    MICROSECOND(NOW()) AS MicroSeconds,

    DATE(NOW()) AS DateOnly,
    TIME(NOW()) AS TimeOnly,

    LAST_DAY(NOW()) AS LastDayOfMonth,

    DATE_ADD(NOW(), INTERVAL 10 DAY) AS Add10Days,
    DATE_SUB(NOW(), INTERVAL 10 DAY) AS Minus10Days,

    ADDDATE(NOW(), INTERVAL 5 DAY) AS AddDate,
    SUBDATE(NOW(), INTERVAL 5 DAY) AS SubDate,

    DATEDIFF('2026-12-31', CURDATE()) AS DaysDifference,

    TIMESTAMPDIFF(DAY, '2026-01-01', CURDATE()) AS TimestampDiff,

    DATE_FORMAT(NOW(), '%d-%m-%Y') AS FormattedDate,

    STR_TO_DATE('04-08-2026','%d-%m-%Y') AS StringToDate,

    MAKEDATE(2026,150) AS MakeDate, -- 150TH DAY OF 2026

    MAKETIME(12,30,65) AS MakeTime, -- HH:MM:SS (IF WE PUT WRONG TIME THEN IT STORE NULL VALUE IN IT)

    EXTRACT(YEAR FROM NOW()) AS ExtractYear, -- 2026

    TIMESTAMP(CURDATE(), CURTIME()) AS TimeStampValue,

    UNIX_TIMESTAMP() AS UnixTime,

    FROM_UNIXTIME(UNIX_TIMESTAMP()) AS FromUnixTime;
    
SHOW VARIABLES LIKE 'datadir';
    