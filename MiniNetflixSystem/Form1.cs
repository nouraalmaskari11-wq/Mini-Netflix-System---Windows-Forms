using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MiniNetflixSystem
{
    public partial class Form1 : Form
    {
        private List<Movie> movies;
        private List<User> users;
        private List<WatchSession> watchSessions;

        public Form1()
        {
            InitializeComponent();
            InitializeData();
            RefreshUI();
        }

        private void InitializeData()
        {
            movies = new List<Movie>
            {
                new Movie("Inception", "Sci-Fi", 9),
                new Movie("The Dark Knight", "Action", 10),
                new Movie("Interstellar", "Sci-Fi", 8),
                new Movie("The Matrix", "Action", 9),
                new Movie("Pulp Fiction", "Crime", 8)
            };

            users = new List<User>
            {
                new User("Ali"),
                new User("Sara")
            };

            watchSessions = new List<WatchSession>();
        }

        private void RefreshUI()
        {
            listBoxMovies.Items.Clear();
            foreach (Movie movie in movies)
            {
                listBoxMovies.Items.Add(movie.ToString());
            }

            comboBoxUsers.Items.Clear();
            comboBoxWatchMovie.Items.Clear();
            comboBoxRateMovie.Items.Clear();

            foreach (User user in users)
            {
                comboBoxUsers.Items.Add(user.ToString());
            }

            foreach (Movie movie in movies)
            {
                comboBoxWatchMovie.Items.Add(movie.Title);
                comboBoxRateMovie.Items.Add(movie.Title);
            }

            if (comboBoxUsers.Items.Count > 0)
                comboBoxUsers.SelectedIndex = 0;
            if (comboBoxWatchMovie.Items.Count > 0)
                comboBoxWatchMovie.SelectedIndex = 0;
            if (comboBoxRateMovie.Items.Count > 0)
                comboBoxRateMovie.SelectedIndex = 0;

            numericRating.Minimum = 1;
            numericRating.Maximum = 10;
            numericRating.Value = 5;

            if (comboBoxUsers.SelectedIndex != -1 && comboBoxUsers.SelectedIndex < users.Count)
            {
                User selectedUser = users[comboBoxUsers.SelectedIndex];
                lblWatchCount.Text = $"Watch Count: {selectedUser.WatchCount}";
            }

            RefreshWatchSessionsList();
        }

        private void RefreshWatchSessionsList()
        {
            listBoxSessions.Items.Clear();
            foreach (WatchSession session in watchSessions)
            {
                listBoxSessions.Items.Add(session.ToString());
            }
        }

        // ============================================
        // Event Handlers 
        // ============================================

        //  Form1_Load -
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        //  btnAddUser_Click - 
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();

            if (string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("Please enter a user name!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (User user in users)
            {
                if (user.Name.Equals(userName, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("User already exists!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            users.Add(new User(userName));
            txtUserName.Clear();
            RefreshUI();

            MessageBox.Show($"User '{userName}' added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // btnWatch_Click - 
        private void btnWatch_Click(object sender, EventArgs e)
        {
            if (comboBoxUsers.SelectedIndex == -1 || comboBoxUsers.SelectedIndex >= users.Count)
            {
                MessageBox.Show("Please select a valid user!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxWatchMovie.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a movie!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User selectedUser = users[comboBoxUsers.SelectedIndex];
            string movieTitle = comboBoxWatchMovie.SelectedItem.ToString();
            Movie selectedMovie = movies.Find(m => m.Title == movieTitle);

            if (selectedMovie == null)
            {
                MessageBox.Show("Movie not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedUser.WatchMovie(selectedMovie);
            WatchSession session = new WatchSession(selectedUser.Name, movieTitle);
            watchSessions.Add(session);
            RefreshUI();

            MessageBox.Show($"{selectedUser.Name} is watching {movieTitle}",
                "Watching", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // btnRate_Click -
        private void btnRate_Click(object sender, EventArgs e)
        {
            if (comboBoxUsers.SelectedIndex == -1 || comboBoxUsers.SelectedIndex >= users.Count)
            {
                MessageBox.Show("Please select a valid user!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxRateMovie.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a movie!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User selectedUser = users[comboBoxUsers.SelectedIndex];
            string movieTitle = comboBoxRateMovie.SelectedItem.ToString();
            Movie selectedMovie = movies.Find(m => m.Title == movieTitle);
            int rating = (int)numericRating.Value;

            if (selectedMovie == null)
            {
                MessageBox.Show("Movie not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                selectedUser.RateMovie(selectedMovie, rating);
                RefreshUI();

                MessageBox.Show($"{selectedUser.Name} rated '{movieTitle}' {rating}/10",
                    "Rating", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //  btnShowHistory_Click - 
        private void btnShowHistory_Click(object sender, EventArgs e)
        {
            if (comboBoxUsers.SelectedIndex == -1 || comboBoxUsers.SelectedIndex >= users.Count)
            {
                MessageBox.Show("Please select a valid user!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User selectedUser = users[comboBoxUsers.SelectedIndex];

            if (selectedUser.WatchHistory.Count == 0)
            {
                MessageBox.Show($"{selectedUser.Name} hasn't watched any movies yet!",
                    "Watch History", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string history = $"=== {selectedUser.Name}'s Watch History ===\n\n";
            foreach (string record in selectedUser.WatchHistory)
            {
                history += $"• {record}\n";
            }

            MessageBox.Show(history, "Watch History",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // comboBoxUsers_SelectedIndexChanged - 
        private void comboBoxUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxUsers.SelectedIndex != -1 && comboBoxUsers.SelectedIndex < users.Count)
            {
                User selectedUser = users[comboBoxUsers.SelectedIndex];
                lblWatchCount.Text = $"Watch Count: {selectedUser.WatchCount}";
            }
        }

        private void lblWatchCount_Click(object sender, EventArgs e)
        {

        }
    }
}