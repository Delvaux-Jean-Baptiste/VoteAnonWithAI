-- ============================================================================
-- STORED PROCEDURES FOR POLLS
-- ============================================================================

-- Add a new poll
CREATE PROCEDURE sp_AddPoll
    @title NVARCHAR(255),
    @description NVARCHAR(MAX) = NULL,
    @closesat DATETIME2 = NULL,
    @isactive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO polls (title, description, closes_at, is_active)
    VALUES (@title, @description, @closesat, @isactive);
END
GO

-- Update an existing poll
CREATE PROCEDURE sp_UpdatePoll
    @pollid INT,
    @title NVARCHAR(255),
    @description NVARCHAR(MAX) = NULL,
    @closesat DATETIME2 = NULL,
    @isactive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE polls
    SET title = @title,
        description = @description,
        closes_at = @closesat,
        is_active = @isactive
    WHERE id = @pollid;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Poll not found', 16, 1);
    END
END
GO

-- Delete a poll (will cascade to poll_options and votes)
CREATE PROCEDURE sp_DeletePoll
    @pollid INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM polls
    WHERE id = @pollid;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Poll not found', 16, 1);
    END
END
GO