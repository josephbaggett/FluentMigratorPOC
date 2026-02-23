IF EXISTS (SELECT * FROM sys.tables WHERE name = N'Log' AND SCHEMA_NAME(schema_id) = N'Sinergy')
BEGIN
    DROP TABLE [DallasMural].[Log];
    PRINT 'Dropped table [DallasMural].[Log].';
END