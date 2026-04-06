/* MASTER SCRIPT: Cinema Database System
   BUE Module: 25COMP061 / 25CPE4302
*/

USE CinemaDB;
GO

-- 1. CLEAN UP (Ensures no PK errors if you run it twice)
DROP TABLE IF EXISTS Ticket;
DROP TABLE IF EXISTS Screening;
DROP TABLE IF EXISTS Rooms;
DROP TABLE IF EXISTS Movies;
DROP TABLE IF EXISTS Cinema;
GO

-- 2. CREATE SCHEMA (5+ Entities & 1 Weak Entity) [cite: 3, 4, 6]
CREATE TABLE Cinema (
    CinemaID INT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    City NVARCHAR(50),
    Street NVARCHAR(100)
);

CREATE TABLE Movies (
    MovieID INT PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Genre NVARCHAR(50),
    Rating NVARCHAR(10)
);

CREATE TABLE Rooms (
    CinemaID INT,
    RoomNumber INT,
    Capacity INT,
    PRIMARY KEY (CinemaID, RoomNumber),
    FOREIGN KEY (CinemaID) REFERENCES Cinema(CinemaID) ON DELETE CASCADE
);

CREATE TABLE Screening (
    ScreeningID INT PRIMARY KEY,
    ShowTime DATETIME NOT NULL,
    MovieID INT NOT NULL,
    CinemaID INT NOT NULL,
    RoomNumber INT NOT NULL,
    FOREIGN KEY (MovieID) REFERENCES Movies(MovieID),
    FOREIGN KEY (CinemaID, RoomNumber) REFERENCES Rooms(CinemaID, RoomNumber)
);

CREATE TABLE Ticket (
    TicketID INT PRIMARY KEY,
    Price DECIMAL(10, 2) NOT NULL,
    ScreeningID INT NOT NULL,
    FOREIGN KEY (ScreeningID) REFERENCES Screening(ScreeningID) ON DELETE CASCADE
);
GO

-- 3. POPULATE DATA (Min 4 rows per table) [cite: 6]
INSERT INTO Cinema VALUES (1, 'Grand Nile', 'Cairo', 'Maadi St'), (2, 'Star City', 'Giza', 'Pyramids Rd'), (3, 'Galaxy Cinema', 'Cairo', 'Heliopolis'), (4, 'Plaza Cinema', 'Alexandria', NULL);
INSERT INTO Movies VALUES (10, 'Inception', 'Sci-Fi', 'PG-13'), (11, 'The Godfather', 'Crime', 'R'), (12, 'Toy Story', 'Animation', 'G'), (13, 'The Dark Knight', 'Action', 'PG-13');
INSERT INTO Rooms VALUES (1, 1, 100), (1, 2, 50), (2, 1, 150), (3, 1, 200);
INSERT INTO Screening VALUES (1001, '2026-04-06 18:00', 10, 1, 1), (1002, '2026-04-06 20:00', 11, 1, 2), (1003, '2026-04-07 15:00', 12, 2, 1), (1004, '2026-04-07 19:00', 13, 3, 1);
INSERT INTO Ticket VALUES (501, 120.00, 1001), (502, 150.00, 1001), (503, 100.00, 1003), (504, 200.00, 1004);
GO

-- 4. ADVANCED QUERIES (Filtering, Sorting, Aggregates, Joins) [cite: 9, 13]
SELECT * FROM Movies WHERE Genre = 'Action' ORDER BY Name ASC; -- Filtering & Sorting
SELECT COUNT(TicketID) AS TotalTickets FROM Ticket; -- Aggregate
SELECT Movies.Name, Screening.ShowTime FROM Movies INNER JOIN Screening ON Movies.MovieID = Screening.MovieID; -- Join
SELECT * FROM Cinema WHERE Street IS NULL; -- Null Handling
GO