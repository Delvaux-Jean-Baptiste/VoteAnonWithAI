-- ============================================================================
-- STORED PROCEDURES FOR USER POLL PERMISSIONS
-- ============================================================================

-- Grant a user permission to vote on a poll
CREATE PROCEDURE sp_GrantPollPermission
    @userid INT,
    @pollid INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if user exists
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = @userid)
    BEGIN
        RAISERROR('User not found', 16, 1);
        RETURN;
    END
    
    -- Check if poll exists
    IF NOT EXISTS (SELECT 1 FROM polls WHERE id = @pollid)
    BEGIN
        RAISERROR('Poll not found', 16, 1);
        RETURN;
    END
    
    -- Check if permission already exists
    IF EXISTS (SELECT 1 FROM user_poll_permissions WHERE user_id = @userid AND poll_id = @pollid)
    BEGIN
        RAISERROR('Permission already exists for this user and poll', 16, 1);
        RETURN;
    END
    
    INSERT INTO user_poll_permissions (user_id, poll_id, has_voted)
    VALUES (@userid, @pollid, 0);
END
GO

-- Revoke a user's permission to vote on a poll
CREATE PROCEDURE sp_RevokePollPermission
    @userid INT,
    @pollid INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM user_poll_permissions
    WHERE user_id = @userid AND poll_id = @pollid;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Permission not found', 16, 1);
    END
END
GO

-- Mark that a user has voted on a poll
CREATE PROCEDURE sp_MarkUserAsVoted
    @userid INT,
    @pollid INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE user_poll_permissions
    SET has_voted = 1
    WHERE user_id = @userid AND poll_id = @pollid;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Permission not found', 16, 1);
    END
END
GO

-- Check if a user has permission to vote on a poll
CREATE PROCEDURE sp_CheckVotingEligibility
    @userid INT,
    @pollid INT,
    @can_vote BIT OUTPUT,
    @has_voted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        @can_vote = CASE WHEN COUNT(*) > 0 THEN 1 ELSE 0 END,
        @has_voted = ISNULL(MAX(CAST(has_voted AS INT)), 0)
    FROM user_poll_permissions
    WHERE user_id = @userid AND poll_id = @pollid;
END
GO