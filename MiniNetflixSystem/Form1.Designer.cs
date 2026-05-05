namespace MiniNetflixSystem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxMovies = new System.Windows.Forms.GroupBox();
            this.listBoxMovies = new System.Windows.Forms.ListBox();
            this.groupBoxUsers = new System.Windows.Forms.GroupBox();
            this.comboBoxUsers = new System.Windows.Forms.ComboBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.groupBoxWatch = new System.Windows.Forms.GroupBox();
            this.btnWatch = new System.Windows.Forms.Button();
            this.comboBoxWatchMovie = new System.Windows.Forms.ComboBox();
            this.groupBoxRate = new System.Windows.Forms.GroupBox();
            this.comboBoxRateMovie = new System.Windows.Forms.ComboBox();
            this.numericRating = new System.Windows.Forms.NumericUpDown();
            this.btnRate = new System.Windows.Forms.Button();
            this.groupBoxSessions = new System.Windows.Forms.GroupBox();
            this.listBoxSessions = new System.Windows.Forms.ListBox();
            this.lblWatchCount = new System.Windows.Forms.Label();
            this.btnShowHistory = new System.Windows.Forms.Button();
            this.groupBoxMovies.SuspendLayout();
            this.groupBoxUsers.SuspendLayout();
            this.groupBoxWatch.SuspendLayout();
            this.groupBoxRate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericRating)).BeginInit();
            this.groupBoxSessions.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe Print", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(385, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(342, 57);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mini Netflix System";
            // 
            // groupBoxMovies
            // 
            this.groupBoxMovies.Controls.Add(this.listBoxMovies);
            this.groupBoxMovies.Location = new System.Drawing.Point(131, 121);
            this.groupBoxMovies.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxMovies.Name = "groupBoxMovies";
            this.groupBoxMovies.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxMovies.Size = new System.Drawing.Size(450, 167);
            this.groupBoxMovies.TabIndex = 1;
            this.groupBoxMovies.TabStop = false;
            this.groupBoxMovies.Text = "Movies";
            // 
            // listBoxMovies
            // 
            this.listBoxMovies.ForeColor = System.Drawing.Color.DarkBlue;
            this.listBoxMovies.FormattingEnabled = true;
            this.listBoxMovies.ItemHeight = 16;
            this.listBoxMovies.Location = new System.Drawing.Point(23, 20);
            this.listBoxMovies.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxMovies.Name = "listBoxMovies";
            this.listBoxMovies.Size = new System.Drawing.Size(408, 116);
            this.listBoxMovies.TabIndex = 2;
            // 
            // groupBoxUsers
            // 
            this.groupBoxUsers.Controls.Add(this.comboBoxUsers);
            this.groupBoxUsers.Controls.Add(this.txtUserName);
            this.groupBoxUsers.Controls.Add(this.btnAddUser);
            this.groupBoxUsers.Location = new System.Drawing.Point(688, 121);
            this.groupBoxUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxUsers.Name = "groupBoxUsers";
            this.groupBoxUsers.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxUsers.Size = new System.Drawing.Size(415, 167);
            this.groupBoxUsers.TabIndex = 3;
            this.groupBoxUsers.TabStop = false;
            this.groupBoxUsers.Text = "Users";
            // 
            // comboBoxUsers
            // 
            this.comboBoxUsers.ForeColor = System.Drawing.Color.DarkBlue;
            this.comboBoxUsers.FormattingEnabled = true;
            this.comboBoxUsers.Location = new System.Drawing.Point(20, 23);
            this.comboBoxUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxUsers.Name = "comboBoxUsers";
            this.comboBoxUsers.Size = new System.Drawing.Size(372, 24);
            this.comboBoxUsers.TabIndex = 4;
            this.comboBoxUsers.SelectedIndexChanged += new System.EventHandler(this.comboBoxUsers_SelectedIndexChanged);
            // 
            // txtUserName
            // 
            this.txtUserName.ForeColor = System.Drawing.Color.DarkBlue;
            this.txtUserName.Location = new System.Drawing.Point(18, 78);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(374, 23);
            this.txtUserName.TabIndex = 6;
            // 
            // btnAddUser
            // 
            this.btnAddUser.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnAddUser.Location = new System.Drawing.Point(20, 121);
            this.btnAddUser.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(88, 28);
            this.btnAddUser.TabIndex = 5;
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // groupBoxWatch
            // 
            this.groupBoxWatch.Controls.Add(this.btnWatch);
            this.groupBoxWatch.Controls.Add(this.comboBoxWatchMovie);
            this.groupBoxWatch.Location = new System.Drawing.Point(131, 315);
            this.groupBoxWatch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxWatch.Name = "groupBoxWatch";
            this.groupBoxWatch.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxWatch.Size = new System.Drawing.Size(450, 144);
            this.groupBoxWatch.TabIndex = 7;
            this.groupBoxWatch.TabStop = false;
            this.groupBoxWatch.Text = "Watch Movie";
            // 
            // btnWatch
            // 
            this.btnWatch.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnWatch.Location = new System.Drawing.Point(23, 95);
            this.btnWatch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnWatch.Name = "btnWatch";
            this.btnWatch.Size = new System.Drawing.Size(88, 28);
            this.btnWatch.TabIndex = 9;
            this.btnWatch.Text = "Watch";
            this.btnWatch.UseVisualStyleBackColor = true;
            this.btnWatch.Click += new System.EventHandler(this.btnWatch_Click);
            // 
            // comboBoxWatchMovie
            // 
            this.comboBoxWatchMovie.ForeColor = System.Drawing.Color.DarkBlue;
            this.comboBoxWatchMovie.FormattingEnabled = true;
            this.comboBoxWatchMovie.Location = new System.Drawing.Point(23, 39);
            this.comboBoxWatchMovie.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxWatchMovie.Name = "comboBoxWatchMovie";
            this.comboBoxWatchMovie.Size = new System.Drawing.Size(408, 24);
            this.comboBoxWatchMovie.TabIndex = 8;
            // 
            // groupBoxRate
            // 
            this.groupBoxRate.Controls.Add(this.comboBoxRateMovie);
            this.groupBoxRate.Controls.Add(this.numericRating);
            this.groupBoxRate.Controls.Add(this.btnRate);
            this.groupBoxRate.Location = new System.Drawing.Point(688, 315);
            this.groupBoxRate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxRate.Name = "groupBoxRate";
            this.groupBoxRate.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxRate.Size = new System.Drawing.Size(415, 144);
            this.groupBoxRate.TabIndex = 10;
            this.groupBoxRate.TabStop = false;
            this.groupBoxRate.Text = "Rate Movie";
            // 
            // comboBoxRateMovie
            // 
            this.comboBoxRateMovie.ForeColor = System.Drawing.Color.DarkBlue;
            this.comboBoxRateMovie.FormattingEnabled = true;
            this.comboBoxRateMovie.Location = new System.Drawing.Point(7, 23);
            this.comboBoxRateMovie.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxRateMovie.Name = "comboBoxRateMovie";
            this.comboBoxRateMovie.Size = new System.Drawing.Size(384, 24);
            this.comboBoxRateMovie.TabIndex = 11;
            // 
            // numericRating
            // 
            this.numericRating.ForeColor = System.Drawing.Color.DarkBlue;
            this.numericRating.Location = new System.Drawing.Point(8, 57);
            this.numericRating.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numericRating.Name = "numericRating";
            this.numericRating.Size = new System.Drawing.Size(384, 23);
            this.numericRating.TabIndex = 12;
            // 
            // btnRate
            // 
            this.btnRate.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnRate.Location = new System.Drawing.Point(8, 95);
            this.btnRate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRate.Name = "btnRate";
            this.btnRate.Size = new System.Drawing.Size(88, 28);
            this.btnRate.TabIndex = 13;
            this.btnRate.Text = "Rate";
            this.btnRate.UseVisualStyleBackColor = true;
            this.btnRate.Click += new System.EventHandler(this.btnRate_Click);
            // 
            // groupBoxSessions
            // 
            this.groupBoxSessions.Controls.Add(this.listBoxSessions);
            this.groupBoxSessions.Location = new System.Drawing.Point(198, 544);
            this.groupBoxSessions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxSessions.Name = "groupBoxSessions";
            this.groupBoxSessions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBoxSessions.Size = new System.Drawing.Size(786, 151);
            this.groupBoxSessions.TabIndex = 14;
            this.groupBoxSessions.TabStop = false;
            this.groupBoxSessions.Text = "Watch Sessions";
            // 
            // listBoxSessions
            // 
            this.listBoxSessions.ForeColor = System.Drawing.Color.DarkBlue;
            this.listBoxSessions.FormattingEnabled = true;
            this.listBoxSessions.ItemHeight = 16;
            this.listBoxSessions.Location = new System.Drawing.Point(24, 47);
            this.listBoxSessions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxSessions.Name = "listBoxSessions";
            this.listBoxSessions.Size = new System.Drawing.Size(730, 68);
            this.listBoxSessions.TabIndex = 15;
            // 
            // lblWatchCount
            // 
            this.lblWatchCount.AutoSize = true;
            this.lblWatchCount.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblWatchCount.Location = new System.Drawing.Point(209, 735);
            this.lblWatchCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWatchCount.Name = "lblWatchCount";
            this.lblWatchCount.Size = new System.Drawing.Size(96, 16);
            this.lblWatchCount.TabIndex = 16;
            this.lblWatchCount.Text = "Watch Count: 0";
            this.lblWatchCount.Click += new System.EventHandler(this.lblWatchCount_Click);
            // 
            // btnShowHistory
            // 
            this.btnShowHistory.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnShowHistory.Location = new System.Drawing.Point(688, 722);
            this.btnShowHistory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnShowHistory.Name = "btnShowHistory";
            this.btnShowHistory.Size = new System.Drawing.Size(176, 28);
            this.btnShowHistory.TabIndex = 17;
            this.btnShowHistory.Text = "Show Watch History";
            this.btnShowHistory.UseVisualStyleBackColor = true;
            this.btnShowHistory.Click += new System.EventHandler(this.btnShowHistory_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1261, 769);
            this.Controls.Add(this.btnShowHistory);
            this.Controls.Add(this.lblWatchCount);
            this.Controls.Add(this.groupBoxSessions);
            this.Controls.Add(this.groupBoxRate);
            this.Controls.Add(this.groupBoxWatch);
            this.Controls.Add(this.groupBoxUsers);
            this.Controls.Add(this.groupBoxMovies);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Mini Netflix System";
            this.TransparencyKey = System.Drawing.Color.Blue;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxMovies.ResumeLayout(false);
            this.groupBoxUsers.ResumeLayout(false);
            this.groupBoxUsers.PerformLayout();
            this.groupBoxWatch.ResumeLayout(false);
            this.groupBoxRate.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericRating)).EndInit();
            this.groupBoxSessions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxMovies;
        private System.Windows.Forms.ListBox listBoxMovies;
        private System.Windows.Forms.GroupBox groupBoxUsers;
        private System.Windows.Forms.ComboBox comboBoxUsers;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.GroupBox groupBoxWatch;
        private System.Windows.Forms.ComboBox comboBoxWatchMovie;
        private System.Windows.Forms.Button btnWatch;
        private System.Windows.Forms.GroupBox groupBoxRate;
        private System.Windows.Forms.ComboBox comboBoxRateMovie;
        private System.Windows.Forms.NumericUpDown numericRating;
        private System.Windows.Forms.Button btnRate;
        private System.Windows.Forms.GroupBox groupBoxSessions;
        private System.Windows.Forms.ListBox listBoxSessions;
        private System.Windows.Forms.Label lblWatchCount;
        private System.Windows.Forms.Button btnShowHistory;
    }
}