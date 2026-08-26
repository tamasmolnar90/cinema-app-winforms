using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace CinemaApp {
    partial class MainForm {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            moviesGrid = new DataGridView();
            idColumn = new DataGridViewTextBoxColumn();
            titleColumn = new DataGridViewTextBoxColumn();
            genreColumn = new DataGridViewTextBoxColumn();
            releaseYearColumn = new DataGridViewTextBoxColumn();
            cinemaColumn = new DataGridViewTextBoxColumn();
            cinemaLabel = new Label();
            titleLabel = new Label();
            genreLabel = new Label();
            releaseYearLabel = new Label();
            cinemaTextBox = new TextBox();
            titleTextBox = new TextBox();
            genreTextBox = new TextBox();
            releaseYearTextBox = new TextBox();
            addButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            selectedMovieIdLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)moviesGrid).BeginInit();
            SuspendLayout();
            // 
            // moviesGrid
            // 
            moviesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            moviesGrid.Columns.AddRange(new DataGridViewColumn[] { idColumn, titleColumn, genreColumn, releaseYearColumn, cinemaColumn });
            moviesGrid.Location = new Point(12, 12);
            moviesGrid.Name = "moviesGrid";
            moviesGrid.Size = new Size(860, 360);
            moviesGrid.TabIndex = 0;
            // 
            // idColumn
            // 
            idColumn.HeaderText = "ID";
            idColumn.Name = "idColumn";
            idColumn.ReadOnly = true;
            // 
            // titleColumn
            // 
            titleColumn.HeaderText = "Title";
            titleColumn.Name = "titleColumn";
            titleColumn.ReadOnly = true;
            // 
            // genreColumn
            // 
            genreColumn.HeaderText = "Genre";
            genreColumn.Name = "genreColumn";
            genreColumn.ReadOnly = true;
            // 
            // releaseYearColumn
            // 
            releaseYearColumn.HeaderText = "Release Year";
            releaseYearColumn.Name = "releaseYearColumn";
            releaseYearColumn.ReadOnly = true;
            // 
            // cinemaColumn
            // 
            cinemaColumn.HeaderText = "Cinema";
            cinemaColumn.Name = "cinemaColumn";
            cinemaColumn.ReadOnly = true;
            // 
            // cinemaLabel
            // 
            cinemaLabel.AutoSize = true;
            cinemaLabel.Location = new Point(266, 501);
            cinemaLabel.Name = "cinemaLabel";
            cinemaLabel.Size = new Size(48, 15);
            cinemaLabel.TabIndex = 1;
            cinemaLabel.Text = "Cinema";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(284, 414);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(30, 15);
            titleLabel.TabIndex = 2;
            titleLabel.Text = "Title";
            // 
            // genreLabel
            // 
            genreLabel.AutoSize = true;
            genreLabel.Location = new Point(276, 443);
            genreLabel.Name = "genreLabel";
            genreLabel.Size = new Size(38, 15);
            genreLabel.TabIndex = 3;
            genreLabel.Text = "Genre";
            // 
            // releaseYearLabel
            // 
            releaseYearLabel.AutoSize = true;
            releaseYearLabel.Location = new Point(243, 472);
            releaseYearLabel.Name = "releaseYearLabel";
            releaseYearLabel.Size = new Size(71, 15);
            releaseYearLabel.TabIndex = 4;
            releaseYearLabel.Text = "Release Year";
            // 
            // cinemaTextBox
            // 
            cinemaTextBox.Location = new Point(320, 498);
            cinemaTextBox.Name = "cinemaTextBox";
            cinemaTextBox.Size = new Size(237, 23);
            cinemaTextBox.TabIndex = 5;
            // 
            // titleTextBox
            // 
            titleTextBox.Location = new Point(320, 411);
            titleTextBox.Name = "titleTextBox";
            titleTextBox.Size = new Size(237, 23);
            titleTextBox.TabIndex = 6;
            // 
            // genreTextBox
            // 
            genreTextBox.Location = new Point(320, 440);
            genreTextBox.Name = "genreTextBox";
            genreTextBox.Size = new Size(237, 23);
            genreTextBox.TabIndex = 7;
            // 
            // releaseYearTextBox
            // 
            releaseYearTextBox.Location = new Point(320, 469);
            releaseYearTextBox.Name = "releaseYearTextBox";
            releaseYearTextBox.Size = new Size(237, 23);
            releaseYearTextBox.TabIndex = 8;
            // 
            // addButton
            // 
            addButton.Location = new Point(318, 552);
            addButton.Name = "addButton";
            addButton.Size = new Size(75, 23);
            addButton.TabIndex = 9;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += AddButton_Click;
            // 
            // editButton
            // 
            editButton.Location = new Point(399, 552);
            editButton.Name = "editButton";
            editButton.Size = new Size(75, 23);
            editButton.TabIndex = 10;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += EditButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(480, 552);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(75, 23);
            deleteButton.TabIndex = 11;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += DeleteButton_Click;
            // 
            // selectedMovieIdLabel
            // 
            selectedMovieIdLabel.AutoSize = true;
            selectedMovieIdLabel.Location = new Point(320, 393);
            selectedMovieIdLabel.Name = "selectedMovieIdLabel";
            selectedMovieIdLabel.Size = new Size(0, 15);
            selectedMovieIdLabel.TabIndex = 12;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 611);
            Controls.Add(selectedMovieIdLabel);
            Controls.Add(deleteButton);
            Controls.Add(editButton);
            Controls.Add(addButton);
            Controls.Add(releaseYearTextBox);
            Controls.Add(genreTextBox);
            Controls.Add(titleTextBox);
            Controls.Add(cinemaTextBox);
            Controls.Add(releaseYearLabel);
            Controls.Add(genreLabel);
            Controls.Add(titleLabel);
            Controls.Add(cinemaLabel);
            Controls.Add(moviesGrid);
            Name = "MainForm";
            Text = "Cinema Manager";
            ((System.ComponentModel.ISupportInitialize)moviesGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView moviesGrid;
        private Label cinemaLabel;
        private Label titleLabel;
        private Label genreLabel;
        private Label releaseYearLabel;
        private TextBox cinemaTextBox;
        private TextBox titleTextBox;
        private TextBox genreTextBox;
        private TextBox releaseYearTextBox;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private DataGridViewTextBoxColumn idColumn;
        private DataGridViewTextBoxColumn titleColumn;
        private DataGridViewTextBoxColumn genreColumn;
        private DataGridViewTextBoxColumn releaseYearColumn;
        private DataGridViewTextBoxColumn cinemaColumn;
        private Label selectedMovieIdLabel;
    }
}
