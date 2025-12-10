-- Users table (ID and email only)
CREATE TABLE users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    email NVARCHAR(255) NOT NULL UNIQUE,
    created_at DATETIME2 DEFAULT GETDATE()
);

-- Polls table
CREATE TABLE polls (
    id INT IDENTITY(1,1) PRIMARY KEY,
    title NVARCHAR(255) NOT NULL,
    description NVARCHAR(MAX),
    created_at DATETIME2 DEFAULT GETDATE(),
    closes_at DATETIME2 NULL,
    is_active BIT DEFAULT 1
);

-- Poll options table
CREATE TABLE poll_options (
    id INT IDENTITY(1,1) PRIMARY KEY,
    poll_id INT NOT NULL,
    option_text NVARCHAR(255) NOT NULL,
    display_order INT DEFAULT 0,
    CONSTRAINT FK_poll_options_poll FOREIGN KEY (poll_id) 
        REFERENCES polls(id) ON DELETE CASCADE
);

-- User poll permissions (links users to polls they can vote on)
CREATE TABLE user_poll_permissions (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    poll_id INT NOT NULL,
    has_voted BIT DEFAULT 0,
    created_at DATETIME2 DEFAULT GETDATE(),
    CONSTRAINT FK_user_poll_permissions_user FOREIGN KEY (user_id) 
        REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT FK_user_poll_permissions_poll FOREIGN KEY (poll_id) 
        REFERENCES polls(id) ON DELETE NO ACTION,
    CONSTRAINT UQ_user_poll UNIQUE (user_id, poll_id)
);

-- Anonymous votes table (no user foreign key for anonymity)
CREATE TABLE votes (
    id INT IDENTITY(1,1) PRIMARY KEY,
    poll_option_id INT NOT NULL,
    CONSTRAINT FK_votes_poll_option FOREIGN KEY (poll_option_id) 
        REFERENCES poll_options(id) ON DELETE CASCADE
);

-- Indexes for better query performance
CREATE NONCLUSTERED INDEX IX_poll_options_poll_id ON poll_options(poll_id);
CREATE NONCLUSTERED INDEX IX_user_poll_permissions_user_id ON user_poll_permissions(user_id);
CREATE NONCLUSTERED INDEX IX_user_poll_permissions_poll_id ON user_poll_permissions(poll_id);
CREATE NONCLUSTERED INDEX IX_votes_poll_option_id ON votes(poll_option_id);

-- View to get poll results
GO
CREATE VIEW poll_results AS
SELECT 
    p.id AS poll_id,
    p.title AS poll_title,
    po.id AS option_id,
    po.option_text,
    COUNT(v.id) AS vote_count
FROM polls p
INNER JOIN poll_options po ON p.id = po.poll_id
LEFT JOIN votes v ON po.id = v.poll_option_id
GROUP BY p.id, p.title, po.id, po.option_text;
GO

-- ============================================================================
-- STORED PROCEDURES FOR POLLS
-- ============================================================================

-- Add a new poll
CREATE PROCEDURE sp_AddPoll
    @title NVARCHAR(255),
    @description NVARCHAR(MAX) = NULL,
    @closes_at DATETIME2 = NULL,
    @is_active BIT = 1,
    @poll_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO polls (title, description, closes_at, is_active)
    VALUES (@title, @description, @closes_at, @is_active);
    
    SET @poll_id = SCOPE_IDENTITY();
END
GO

-- Update an existing poll
CREATE PROCEDURE sp_UpdatePoll
    @poll_id INT,
    @title NVARCHAR(255),
    @description NVARCHAR(MAX) = NULL,
    @closes_at DATETIME2 = NULL,
    @is_active BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE polls
    SET title = @title,
        description = @description,
        closes_at = @closes_at,
        is_active = @is_active
    WHERE id = @poll_id;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Poll not found', 16, 1);
    END
END
GO

-- Delete a poll (will cascade to poll_options and votes)
CREATE PROCEDURE sp_DeletePoll
    @poll_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM polls
    WHERE id = @poll_id;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Poll not found', 16, 1);
    END
END
GO

-- ============================================================================
-- STORED PROCEDURES FOR POLL OPTIONS
-- ============================================================================

-- Add a new poll option
CREATE PROCEDURE sp_AddPollOption
    @poll_id INT,
    @option_text NVARCHAR(255),
    @display_order INT = 0,
    @option_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if poll exists
    IF NOT EXISTS (SELECT 1 FROM polls WHERE id = @poll_id)
    BEGIN
        RAISERROR('Poll not found', 16, 1);
        RETURN;
    END
    
    INSERT INTO poll_options (poll_id, option_text, display_order)
    VALUES (@poll_id, @option_text, @display_order);
    
    SET @option_id = SCOPE_IDENTITY();
END
GO

-- Update an existing poll option
CREATE PROCEDURE sp_UpdatePollOption
    @option_id INT,
    @option_text NVARCHAR(255),
    @display_order INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE poll_options
    SET option_text = @option_text,
        display_order = @display_order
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

-- ============================================================================
-- STORED PROCEDURES FOR USERS
-- ============================================================================

-- Add a new user
CREATE PROCEDURE sp_AddUser
    @email NVARCHAR(255),
    @user_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if email already exists
    IF EXISTS (SELECT 1 FROM users WHERE email = @email)
    BEGIN
        RAISERROR('Email already exists', 16, 1);
        RETURN;
    END
    
    INSERT INTO users (email)
    VALUES (@email);
    
    SET @user_id = SCOPE_IDENTITY();
END
GO

-- Update a user's email
CREATE PROCEDURE sp_UpdateUser
    @user_id INT,
    @email NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if new email already exists for a different user
    IF EXISTS (SELECT 1 FROM users WHERE email = @email AND id != @user_id)
    BEGIN
        RAISERROR('Email already exists', 16, 1);
        RETURN;
    END
    
    UPDATE users
    SET email = @email
    WHERE id = @user_id;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('User not found', 16, 1);
    END
END
GO

-- Delete a user (will cascade to user_poll_permissions)
CREATE PROCEDURE sp_DeleteUser
    @user_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM users
    WHERE id = @user_id;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('User not found', 16, 1);
    END
END
GO

-- ============================================================================
-- STORED PROCEDURES FOR USER POLL PERMISSIONS
-- ============================================================================

-- Grant a user permission to vote on a poll
CREATE PROCEDURE sp_GrantPollPermission
    @user_id INT,
    @poll_id INT,
    @permission_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if user exists
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = @user_id)
    BEGIN
        RAISERROR('User not found', 16, 1);
        RETURN;
    END
    
    -- Check if poll exists
    IF NOT EXISTS (SELECT 1 FROM polls WHERE id = @poll_id)
    BEGIN
        RAISERROR('Poll not found', 16, 1);
        RETURN;
    END
    
    -- Check if permission already exists
    IF EXISTS (SELECT 1 FROM user_poll_permissions WHERE user_id = @user_id AND poll_id = @poll_id)
    BEGIN
        RAISERROR('Permission already exists for this user and poll', 16, 1);
        RETURN;
    END
    
    INSERT INTO user_poll_permissions (user_id, poll_id, has_voted)
    VALUES (@user_id, @poll_id, 0);
    
    SET @permission_id = SCOPE_IDENTITY();
END
GO

-- Revoke a user's permission to vote on a poll
CREATE PROCEDURE sp_RevokePollPermission
    @user_id INT,
    @poll_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM user_poll_permissions
    WHERE user_id = @user_id AND poll_id = @poll_id;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Permission not found', 16, 1);
    END
END
GO

-- Mark that a user has voted on a poll
CREATE PROCEDURE sp_MarkUserAsVoted
    @user_id INT,
    @poll_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE user_poll_permissions
    SET has_voted = 1
    WHERE user_id = @user_id AND poll_id = @poll_id;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Permission not found', 16, 1);
    END
END
GO

-- Check if a user has permission to vote on a poll
CREATE PROCEDURE sp_CheckVotingEligibility
    @user_id INT,
    @poll_id INT,
    @can_vote BIT OUTPUT,
    @has_voted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        @can_vote = CASE WHEN COUNT(*) > 0 THEN 1 ELSE 0 END,
        @has_voted = ISNULL(MAX(CAST(has_voted AS INT)), 0)
    FROM user_poll_permissions
    WHERE user_id = @user_id AND poll_id = @poll_id;
END
GO

-- ============================================================================
-- STORED PROCEDURES FOR VOTES
-- ============================================================================

-- Cast a vote (includes full validation and permission checking)
CREATE PROCEDURE sp_CastVote
    @user_id INT,
    @poll_option_id INT,
    @vote_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Get the poll_id for this option
        DECLARE @poll_id INT;
        SELECT @poll_id = poll_id 
        FROM poll_options 
        WHERE id = @poll_option_id;
        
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
        WHERE user_id = @user_id AND poll_id = @poll_id;
        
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
        VALUES (@poll_option_id);
        
        SET @vote_id = SCOPE_IDENTITY();
        
        -- Mark user as voted
        UPDATE user_poll_permissions
        SET has_voted = 1
        WHERE user_id = @user_id AND poll_id = @poll_id;
        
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
    @vote_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM votes
    WHERE id = @vote_id;
    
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