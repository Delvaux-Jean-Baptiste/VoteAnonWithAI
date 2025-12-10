-- ============================================================================
-- STORED PROCEDURES FOR USERS
-- ============================================================================

-- Add a new user
CREATE PROCEDURE vsp_AddUser
    @email NVARCHAR(255)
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
END
GO

-- Update a user's email
CREATE PROCEDURE vsp_UpdateUser
    @userid INT,
    @email NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if new email already exists for a different user
    IF EXISTS (SELECT 1 FROM users WHERE email = @email AND id != @userid)
    BEGIN
        RAISERROR('Email already exists', 16, 1);
        RETURN;
    END
    
    UPDATE users
    SET email = @email
    WHERE id = @userid;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('User not found', 16, 1);
    END
END
GO

-- Delete a user (will cascade to user_poll_permissions)
CREATE PROCEDURE vsp_DeleteUser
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
