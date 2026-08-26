# CinemaApp - .NET Windows Forms & PostgreSQL Movie Manager

A cross-platform .NET Windows Forms desktop application for managing movies and cinema locations, backed by a PostgreSQL database.

## Features

- **CRUD Operations**: Add, view, edit, and delete movie entries with associated cinema names.
- **Database Integration**: Asynchronous PostgreSQL operations using `Npgsql`.
- **Dynamic UI**: Responsive UI bound to an `ObservableCollection` with automatic form population on item selection.

## Tech Stack

- **Framework**: .NET 10.0 / .NET Windows Forms
- **Language**: C#
- **Database**: PostgreSQL
- **DB Client**: Npgsql

## Database Setup

Before running the application, make sure PostgreSQL is running locally and set up the schema using the following SQL script:

```sql
CREATE DATABASE cinema_db ENCODING 'UTF8';

\c cinema_db

CREATE TABLE IF NOT EXISTS movies (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title VARCHAR(50) NOT NULL,
    genre VARCHAR(50) NOT NULL,
    release_year INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS cinemas (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    cinema_name VARCHAR(50) NOT NULL,
    movie_id INTEGER NOT NULL
);

ALTER TABLE cinemas
ADD CONSTRAINT fk_cinemas_movies
FOREIGN KEY (movie_id)
REFERENCES movies(id)
ON DELETE CASCADE
ON UPDATE CASCADE;

INSERT INTO movies (title, genre, release_year) VALUES
('Interstellar', 'Sci-Fi', 2014),
('Avatar', 'Sci-Fi', 2009),
('Matrix', 'Sci-Fi', 1999),
('Jurassic Park', 'Adventure', 1993),
('Forrest Gump', 'Drama', 1994),
('The Lord of the Rings', 'Fantasy', 2001),
('Alien', 'Horror', 1979),
('Back to the Future', 'Sci-Fi', 1985);

INSERT INTO cinemas (cinema_name, movie_id) VALUES
('AMC Theatres 25', 1),
('AMC Theatres 25', 2),
('Regal Cinemas', 3),
('Regal Cinemas', 4),
('Cinemark Theatres', 5),
('Cinemark Theatres', 6),
('Marcus Theatres', 7),
('Marcus Theatres', 8);
```

## Configuration

Update the database connection string in MainForm.cs if your local PostgreSQL settings differ:

```c#
private readonly NpgsqlConnectionStringBuilder connectionStringBuilder = new NpgsqlConnectionStringBuilder {
Host = "localhost",
Port = 5432,
Username = "postgres",
Password = "YOUR_PASSWORD",
Database = "cinema_db",
};
```
