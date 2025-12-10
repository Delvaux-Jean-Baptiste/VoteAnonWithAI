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