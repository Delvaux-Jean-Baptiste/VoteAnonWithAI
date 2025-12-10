CREATE TABLE poll_options (
    id INT IDENTITY(1,1) PRIMARY KEY,
    poll_id INT NOT NULL,
    option_text NVARCHAR(255) NOT NULL,
    display_order INT DEFAULT 0,
    CONSTRAINT FK_poll_options_poll FOREIGN KEY (poll_id) 
        REFERENCES polls(id) ON DELETE CASCADE
);