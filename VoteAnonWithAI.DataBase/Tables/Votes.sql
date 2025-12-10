CREATE TABLE votes (
    id INT IDENTITY(1,1) PRIMARY KEY,
    poll_option_id INT NOT NULL,
    CONSTRAINT FK_votes_poll_option FOREIGN KEY (poll_option_id) 
        REFERENCES poll_options(id) ON DELETE CASCADE
);