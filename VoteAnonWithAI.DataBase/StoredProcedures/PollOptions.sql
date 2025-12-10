-- ============================================================================
-- STORED PROCEDURES FOR POLL OPTIONS
-- ============================================================================

-- Add a new poll option
CREATE PROCEDURE sp_AddPollOption
    @pollid INT,
    @optiontext NVARCHAR(255),
    @displayorder INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if poll exists
    IF NOT EXISTS (SELECT 1 FROM polls WHERE id = @pollid)
    BEGIN
        RAISERROR('Poll not found', 16, 1);
        RETURN;
    END
    
    INSERT INTO poll_options (poll_id, option_text, display_order)
    VALUES (@pollid, @optiontext, @displayorder);
END
GO

-- Update an existing poll option
CREATE PROCEDURE sp_UpdatePollOption
    @option_id INT,
    @optiontext NVARCHAR(255),
    @displayorder INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE poll_options
    SET option_text = @optiontext,
        display_order = @displayorder
    WHERE id = @option_id;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Poll option not found', 16, 1);
    END
END
GO

-- Delete a poll option (will cascade to votes)
CREATE PROCEDURE sp_DeletePollOption
    @option_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM poll_options
    WHERE id = @option_id;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Poll option not found', 16, 1);
    END
END
GO