-- Check if the procedure exists and drop it if it does
IF OBJECT_ID('[DallasMural].[usp_LogMessage]', 'P') IS NOT NULL
BEGIN
    DROP PROCEDURE [DallasMural].[usp_LogMessage];
    PRINT 'Procedure [DallasMural].[usp_LogMessage] has been rolled back (dropped).';
END
GO
