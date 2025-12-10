-- ============================================================================
-- STORED PROCEDURES FOR VOTES
-- ============================================================================

-- Cast a vote (includes full validation and permission checking)
CREATE PROCEDURE sp_CastVote
    @userid INT,
    @polloptionid INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Get the poll_id for this option
        DECLARE @poll_id INT;
        SELECT @poll_id = poll_id 
        FROM poll_options 
        WHERE id = @polloptionid;
        
        IF @poll_id IS NULL
        BEGIN
            RAISERROR('Poll option not found', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Check if poll is active
        DECLARE @is_active BIT, @closes_at DATETIME2;
        SELECT @is_active = is_active, @closes_at = closes_at
        FROM polls
        WHERE id = @poll_id;
        
        IF @is_active = 0
        BEGIN
            RAISERROR('Poll is not active', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @closes_at IS NOT NULL AND @closes_at < GETDATE()
        BEGIN
            RAISERROR('Poll has closed', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Check if user has permission and hasn't voted yet
        DECLARE @permission_exists BIT, @has_voted BIT;
        SELECT @permission_exists = 1, @has_voted = has_voted
        FROM user_poll_permissions
        WHERE user_id = @userid AND poll_id = @poll_id;
        
        IF @permission_exists IS NULL
        BEGIN
            RAISERROR('User does not have permission to vote on this poll', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @has_voted = 1
        BEGIN
            RAISERROR('User has already voted on this poll', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Insert the anonymous vote
        INSERT INTO votes (poll_option_id)
        VALUES (@polloptionid);
        
        -- Mark user as voted
        UPDATE user_poll_permissions
        SET has_voted = 1
        WHERE user_id = @userid AND poll_id = @poll_id;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END
GO

-- Delete a vote by ID (admin function)
CREATE PROCEDURE sp_DeleteVote
    @voteid INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM votes
    WHERE id = @voteid;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Vote not found', 16, 1);
    END
END
GO

-- Delete all votes for a specific poll option (admin function)
CREATE PROCEDURE sp_DeleteVotesByOption
    @poll_option_id INT,
    @deleted_count INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM votes
    WHERE poll_option_id = @poll_option_id;
    
    SET @deleted_count = @@ROWCOUNT;
END
GO

-- Get vote count for a specific poll
CREATE PROCEDURE sp_GetPollResults
    @poll_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        po.id AS option_id,
        po.option_text,
        po.display_order,
        COUNT(v.id) AS vote_count
    FROM poll_options po
    LEFT JOIN votes v ON po.id = v.poll_option_id
    WHERE po.poll_id = @poll_id
    GROUP BY po.id, po.option_text, po.display_order
    ORDER BY po.display_order, po.id;
END
GO

-- Get total vote count for a poll
CREATE PROCEDURE sp_GetPollTotalVotes
    @poll_id INT,
    @total_votes INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT @total_votes = COUNT(v.id)
    FROM poll_options po
    LEFT JOIN votes v ON po.id = v.poll_option_id
    WHERE po.poll_id = @poll_id;
END
GO