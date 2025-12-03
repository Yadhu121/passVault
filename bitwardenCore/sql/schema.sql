
CREATE DATABASE bitClone;


USE bitClone;


CREATE TABLE Users(
    userID INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(500) NOT NULL UNIQUE,
    passwordHash NVARCHAR(MAX) NOT NULL
);


CREATE PROCEDURE userProcedure
    @Email NVARCHAR(500),
    @Password NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
    BEGIN
        SELECT -1 AS Status;  -- Email already exists
        RETURN;
    END

    INSERT INTO Users (Email, passwordHash)
    VALUES (@Email, @Password);

    SELECT SCOPE_IDENTITY() AS Status; -- Return new userID
END


CREATE PROCEDURE userlogin
    @Email NVARCHAR(500),
    @passwordHash NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    -- Email not found
    IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
    BEGIN
        SELECT -1 AS Status;
        RETURN;
    END

    -- Wrong password
    IF NOT EXISTS (
        SELECT 1 FROM Users 
        WHERE Email = @Email AND passwordHash = @passwordHash
    )
    BEGIN
        SELECT -2 AS Status;
        RETURN;
    END

    -- Correct login → return userID
    SELECT userID AS Status
    FROM Users
    WHERE Email = @Email AND passwordHash = @passwordHash;
END


CREATE TABLE homecontent(
    passId INT IDENTITY(1,1) PRIMARY KEY,
    userID INT NOT NULL,
    siteName NVARCHAR(100) NOT NULL,
    Username NVARCHAR(100) NOT NULL,
    pass NVARCHAR(MAX) NOT NULL,

    FOREIGN KEY (userID) REFERENCES Users(userID)
);


CREATE PROCEDURE homecontentPro
    @userID INT,
    @siteName NVARCHAR(100),
    @Username NVARCHAR(100),
    @pass NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO homecontent (userID, siteName, Username, pass)
    VALUES (@userID, @siteName, @Username, @pass);
END


CREATE PROCEDURE getHomeContent
    @userID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT passId, siteName, Username, pass
    FROM homecontent
    WHERE userID = @userID;
END
