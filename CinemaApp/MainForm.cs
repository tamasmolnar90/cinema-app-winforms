using Npgsql;

namespace CinemaApp {
    public partial class MainForm : Form {

        // Database connection settings
        private readonly NpgsqlConnectionStringBuilder connectionStringBuilder = new NpgsqlConnectionStringBuilder {
            Host = "localhost",
            Port = 5432,
            Username = "postgres",
            Password = "YOUR_PASSWORD",
            Database = "cinema_db",
        };

        public MainForm() {
            InitializeComponent();
            Load += MainForm_Load;
            moviesGrid.SelectionChanged += MoviesGrid_SelectionChanged;
        }

        private void MainForm_Load(object? sender, EventArgs e) {
            // Let the columns fill the whole grid width
            moviesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Select full rows when any cell is clicked
            moviesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LoadMovies();
        }

        // Load data from the database into the DataGridView
        private void LoadMovies() {
            try {
                using (var connection = new NpgsqlConnection(connectionStringBuilder.ConnectionString)) {
                    connection.Open();

                    // Query for loading movie and cinema data
                    string query = "SELECT movies.id, movies.title, movies.genre, movies.release_year, cinemas.cinema_name FROM movies INNER JOIN cinemas ON movies.id = cinemas.movie_id";

                    using (var command = new NpgsqlCommand(query, connection))
                    using (var reader = command.ExecuteReader()) {
                        moviesGrid.Rows.Clear();

                        while (reader.Read()) {
                            moviesGrid.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4]);
                        }
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Handle selection changes in the grid
        private void MoviesGrid_SelectionChanged(object? sender, EventArgs e) {
            if (moviesGrid.SelectedRows.Count > 0) {
                var selectedRow = moviesGrid.SelectedRows[0];

                string id = selectedRow.Cells[0].Value?.ToString() ?? "";
                string title = selectedRow.Cells[1].Value?.ToString() ?? "";
                string genre = selectedRow.Cells[2].Value?.ToString() ?? "";
                string releaseYear = selectedRow.Cells[3].Value?.ToString() ?? "";
                string cinemaName = selectedRow.Cells[4].Value?.ToString() ?? "";

                // Show selected row values in text boxes
                selectedMovieIdLabel.Text = $"ID: {id}";
                titleTextBox.Text = title;
                genreTextBox.Text = genre;
                releaseYearTextBox.Text = releaseYear;
                cinemaTextBox.Text = cinemaName;
            }
        }

        private void AddButton_Click(object? sender, EventArgs e) {
            // Check that all fields are filled
            if (string.IsNullOrWhiteSpace(titleTextBox.Text) ||
                string.IsNullOrWhiteSpace(genreTextBox.Text) ||
                string.IsNullOrWhiteSpace(releaseYearTextBox.Text) ||
                string.IsNullOrWhiteSpace(cinemaTextBox.Text)) {

                MessageBox.Show("All fields must be filled in.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try {
                using (var connection = new NpgsqlConnection(connectionStringBuilder.ConnectionString)) {
                    connection.Open();

                    // Insert new movie into the movies table and get the inserted ID
                    string insertFilmQuery = @"INSERT INTO movies (title, genre, release_year) 
                                               VALUES (@title, @genre, @release_year)
                                               RETURNING id;";

                    long newMovieId;
                    using (var command = new NpgsqlCommand(insertFilmQuery, connection)) {
                        command.Parameters.AddWithValue("@title", titleTextBox.Text);
                        command.Parameters.AddWithValue("@genre", genreTextBox.Text);
                        command.Parameters.AddWithValue("@release_year", int.Parse(releaseYearTextBox.Text));

                        newMovieId = Convert.ToInt64(command.ExecuteScalar());
                    }

                    // Insert related cinema row and link it to the movie ID
                    string insertCinemaQuery = "INSERT INTO cinemas (movie_id, cinema_name) VALUES (@movie_id, @cinema_name)";
                    using (var command = new NpgsqlCommand(insertCinemaQuery, connection)) {
                        command.Parameters.AddWithValue("@movie_id", newMovieId);
                        command.Parameters.AddWithValue("@cinema_name", cinemaTextBox.Text);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Movie added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear fields
                    titleTextBox.Clear();
                    genreTextBox.Clear();
                    releaseYearTextBox.Clear();
                    cinemaTextBox.Clear();
                    selectedMovieIdLabel.Text = "";

                    // Refresh grid data
                    LoadMovies();
                }
            } catch (FormatException) {
                MessageBox.Show("Release year must be numeric.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } catch (Exception ex) {
                MessageBox.Show("Error while adding movie: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e) {
            // Check if a row is selected
            if (moviesGrid.SelectedRows.Count == 0) {
                MessageBox.Show("Please select a movie to delete from the list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Selected row ID (column index 0)
            int selectedRow = moviesGrid.SelectedRows[0].Index;
            string? idString = moviesGrid.Rows[selectedRow].Cells[0].Value?.ToString();

            if (string.IsNullOrEmpty(idString) || !int.TryParse(idString, out int movieId)) {
                MessageBox.Show("Error reading movie ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Ask for user confirmation
            var confirmResult = MessageBox.Show("Are you sure you want to delete the selected movie?",
                                     "Confirm Deletion",
                                     MessageBoxButtons.YesNo,
                                     MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes) {
                try {
                    using (var connection = new NpgsqlConnection(connectionStringBuilder.ConnectionString)) {
                        connection.Open();

                        // Deleting from movies is enough due to ON DELETE CASCADE
                        string deleteQuery = "DELETE FROM movies WHERE id = @Id";

                        using (var command = new NpgsqlCommand(deleteQuery, connection)) {
                            command.Parameters.AddWithValue("@Id", movieId);
                            command.ExecuteNonQuery();
                        }

                        // Clear fields and refresh grid after successful delete
                        titleTextBox.Clear();
                        genreTextBox.Clear();
                        releaseYearTextBox.Clear();
                        cinemaTextBox.Clear();
                        selectedMovieIdLabel.Text = "";

                        LoadMovies();

                        MessageBox.Show("Movie deleted successfully.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("Error while deleting movie: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EditButton_Click(object sender, EventArgs e) {
            // Check if a row is selected
            if (moviesGrid.SelectedRows.Count == 0) {
                MessageBox.Show("Please select a movie to update from the list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check that all text boxes are filled
            if (string.IsNullOrWhiteSpace(titleTextBox.Text) ||
                string.IsNullOrWhiteSpace(genreTextBox.Text) ||
                string.IsNullOrWhiteSpace(releaseYearTextBox.Text) ||
                string.IsNullOrWhiteSpace(cinemaTextBox.Text)) {

                MessageBox.Show("All fields must be filled to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Selected row ID
            int selectedRowIndex = moviesGrid.SelectedRows[0].Index;
            string? idString = moviesGrid.Rows[selectedRowIndex].Cells[0].Value?.ToString();

            if (string.IsNullOrEmpty(idString) || !int.TryParse(idString, out int movieId)) {
                MessageBox.Show("Error reading movie ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try {
                using (var connection = new NpgsqlConnection(connectionStringBuilder.ConnectionString)) {
                    connection.Open();

                    // 1. Update movie data in the movies table
                    string updateFilmQuery = @"UPDATE movies 
                                               SET title = @title, 
                                                   genre = @genre, 
                                                   release_year = @release_year 
                                               WHERE id = @Id";

                    using (var command = new NpgsqlCommand(updateFilmQuery, connection)) {
                        command.Parameters.AddWithValue("@title", titleTextBox.Text);
                        command.Parameters.AddWithValue("@genre", genreTextBox.Text);
                        command.Parameters.AddWithValue("@release_year", int.Parse(releaseYearTextBox.Text));
                        command.Parameters.AddWithValue("@Id", movieId);

                        command.ExecuteNonQuery();
                    }

                    // 2. Update cinema data in the cinemas table (linked by movie_id)
                    string updateCinemaQuery = @"UPDATE cinemas 
                                               SET cinema_name = @cinema_name
                                               WHERE movie_id = @movie_id";

                    using (var command = new NpgsqlCommand(updateCinemaQuery, connection)) {
                        command.Parameters.AddWithValue("@cinema_name", cinemaTextBox.Text);
                        command.Parameters.AddWithValue("@movie_id", movieId);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Data updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload data so updates are immediately visible
                    LoadMovies();
                }
            } catch (FormatException) {
                MessageBox.Show("Release year must be numeric.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } catch (Exception ex) {
                MessageBox.Show("Error while updating movie: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}