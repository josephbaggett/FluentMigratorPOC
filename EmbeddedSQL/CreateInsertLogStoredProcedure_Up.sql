-- Check if the procedure already exists, drop it if it does
IF OBJECT_ID('[DallasMural].[usp_LogMessage]', 'P') IS NOT NULL
BEGIN
    DROP PROCEDURE [DallasMural].[usp_LogMessage];
    PRINT 'Procedure [DallasMural].[usp_LogMessage] has been dropped.';
END
GO

-- Create the procedure
CREATE PROCEDURE [DallasMural].[usp_LogMessage]
    @Message NVARCHAR(MAX) = 'NA',
    @MessageTemplate NVARCHAR(MAX) ='NA',
    @Level NVARCHAR(MAX) = 'Information',
    @TimeStamp DATETIME = NULL,  -- Default to current time if not provided
    @Exception NVARCHAR(MAX) = NULL,
    @Properties NVARCHAR(MAX) = NULL
AS
BEGIN
    -- Set default TimeStamp to current time if it's NULL
    IF @TimeStamp IS NULL
    BEGIN
        SET @TimeStamp = GETDATE();
    END

    -- Insert the log message into the Sinergy.Log table
    INSERT INTO [DallasMural].[Log] (
        [Message],
        [MessageTemplate],
        [Level],
        [TimeStamp],
        [Exception],
        [Properties]
    )
    VALUES (
        @Message,
        @MessageTemplate,
        @Level,
        @TimeStamp,
        @Exception,
        @Properties
    );

    -- Optionally, you can return the ID of the inserted log entry
    SELECT SCOPE_IDENTITY() AS NewLogId;
END;


GO
