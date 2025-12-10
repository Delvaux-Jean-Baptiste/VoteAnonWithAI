CREATE TABLE polls (
    id INT IDENTITY(1,1) PRIMARY KEY,
    title NVARCHAR(255) NOT NULL,
    description NVARCHAR(MAX),
    created_at DATETIME2 DEFAULT GETDATE(),
    closes_at DATETIME2 NULL,
    is_active BIT DEFAULT 1
);