IF EXISTS (SELECT * FROM sys.schemas WHERE name = 'DatabaseAutomation')
BEGIN
    EXEC('DROP SCHEMA DatabaseAutomation')
END