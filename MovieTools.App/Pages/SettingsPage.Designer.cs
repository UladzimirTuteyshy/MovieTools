using MovieTools.App.Controls;

namespace MovieTools.App
{
    partial class SettingsPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutSettings = new TableLayoutPanel();
            groupExcel = new GroupBox();
            panelExcel = new Panel();
            fieldExcel = new Label();
            btnExcel = new FlatIconButton();
            groupPosters = new GroupBox();
            panelPostersFolder = new Panel();
            fieldPostersFolder = new Label();
            btnPostersFolder = new FlatIconButton();
            groupPlaylists = new GroupBox();
            panelPlaylistsFolder = new Panel();
            fieldPlaylistsFolder = new Label();
            btnPlaylistsFolder = new FlatIconButton();
            groupMusic = new GroupBox();
            panelMusicFolder = new Panel();
            fieldMusicFolder = new Label();
            btnMusicFolder = new FlatIconButton();
            groupQuotes = new GroupBox();
            panelQuotesFolder = new Panel();
            fieldQuotesFolder = new Label();
            btnQuotesFolder = new FlatIconButton();
            layoutSettings.SuspendLayout();
            groupExcel.SuspendLayout();
            panelExcel.SuspendLayout();
            groupPosters.SuspendLayout();
            panelPostersFolder.SuspendLayout();
            groupPlaylists.SuspendLayout();
            panelPlaylistsFolder.SuspendLayout();
            groupMusic.SuspendLayout();
            panelMusicFolder.SuspendLayout();
            groupQuotes.SuspendLayout();
            panelQuotesFolder.SuspendLayout();
            SuspendLayout();
            // 
            // layoutSettings
            // 
            layoutSettings.ColumnCount = 1;
            layoutSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutSettings.Controls.Add(groupExcel, 0, 0);
            layoutSettings.Controls.Add(groupPosters, 0, 1);
            layoutSettings.Controls.Add(groupPlaylists, 0, 2);
            layoutSettings.Controls.Add(groupMusic, 0, 3);
            layoutSettings.Controls.Add(groupQuotes, 0, 4);
            layoutSettings.Dock = DockStyle.Fill;
            layoutSettings.Location = new Point(0, 0);
            layoutSettings.Name = "layoutSettings";
            layoutSettings.RowCount = 5;
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutSettings.Size = new Size(470, 250);
            layoutSettings.TabIndex = 0;
            // 
            // groupExcel
            // 
            groupExcel.Controls.Add(panelExcel);
            groupExcel.Dock = DockStyle.Fill;
            groupExcel.Location = new Point(4, 3);
            groupExcel.Margin = new Padding(4, 3, 4, 3);
            groupExcel.Name = "groupExcel";
            groupExcel.Padding = new Padding(6, 3, 6, 3);
            groupExcel.Size = new Size(462, 44);
            groupExcel.TabIndex = 0;
            groupExcel.TabStop = false;
            groupExcel.Text = "Excel";
            // 
            // panelExcel
            // 
            panelExcel.BackColor = Color.White;
            panelExcel.BorderStyle = BorderStyle.FixedSingle;
            panelExcel.Controls.Add(fieldExcel);
            panelExcel.Controls.Add(btnExcel);
            panelExcel.Dock = DockStyle.Top;
            panelExcel.Location = new Point(6, 23);
            panelExcel.Name = "panelExcel";
            panelExcel.Size = new Size(450, 32);
            panelExcel.TabIndex = 0;
            // 
            // fieldExcel
            // 
            fieldExcel.AutoEllipsis = true;
            fieldExcel.Dock = DockStyle.Fill;
            fieldExcel.Location = new Point(30, 0);
            fieldExcel.Name = "fieldExcel";
            fieldExcel.Size = new Size(418, 30);
            fieldExcel.TabIndex = 1;
            fieldExcel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnExcel
            // 
            btnExcel.BackColor = Color.White;
            btnExcel.Cursor = Cursors.Hand;
            btnExcel.Dock = DockStyle.Left;
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.FlatStyle = FlatStyle.Flat;
            btnExcel.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            btnExcel.IconColor = Color.Black;
            btnExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExcel.IconSize = 25;
            btnExcel.Location = new Point(0, 0);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(30, 30);
            btnExcel.TabIndex = 0;
            btnExcel.TabStop = false;
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.Click += BtnExcel_Click;
            // 
            // groupPosters
            // 
            groupPosters.Controls.Add(panelPostersFolder);
            groupPosters.Dock = DockStyle.Fill;
            groupPosters.Location = new Point(4, 53);
            groupPosters.Margin = new Padding(4, 3, 4, 3);
            groupPosters.Name = "groupPosters";
            groupPosters.Padding = new Padding(6, 3, 6, 3);
            groupPosters.Size = new Size(462, 44);
            groupPosters.TabIndex = 1;
            groupPosters.TabStop = false;
            groupPosters.Text = "Posters";
            // 
            // panelPostersFolder
            // 
            panelPostersFolder.BackColor = Color.White;
            panelPostersFolder.BorderStyle = BorderStyle.FixedSingle;
            panelPostersFolder.Controls.Add(fieldPostersFolder);
            panelPostersFolder.Controls.Add(btnPostersFolder);
            panelPostersFolder.Dock = DockStyle.Top;
            panelPostersFolder.Location = new Point(6, 23);
            panelPostersFolder.Name = "panelPostersFolder";
            panelPostersFolder.Size = new Size(450, 32);
            panelPostersFolder.TabIndex = 0;
            // 
            // fieldPostersFolder
            // 
            fieldPostersFolder.AutoEllipsis = true;
            fieldPostersFolder.Dock = DockStyle.Fill;
            fieldPostersFolder.Location = new Point(30, 0);
            fieldPostersFolder.Name = "fieldPostersFolder";
            fieldPostersFolder.Size = new Size(418, 30);
            fieldPostersFolder.TabIndex = 1;
            fieldPostersFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPostersFolder
            // 
            btnPostersFolder.BackColor = Color.White;
            btnPostersFolder.Cursor = Cursors.Hand;
            btnPostersFolder.Dock = DockStyle.Left;
            btnPostersFolder.FlatAppearance.BorderSize = 0;
            btnPostersFolder.FlatStyle = FlatStyle.Flat;
            btnPostersFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnPostersFolder.IconColor = Color.Black;
            btnPostersFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPostersFolder.IconSize = 25;
            btnPostersFolder.Location = new Point(0, 0);
            btnPostersFolder.Name = "btnPostersFolder";
            btnPostersFolder.Size = new Size(30, 30);
            btnPostersFolder.TabIndex = 0;
            btnPostersFolder.TabStop = false;
            btnPostersFolder.UseVisualStyleBackColor = false;
            btnPostersFolder.Click += BtnPostersFolder_Click;
            // 
            // groupPlaylists
            // 
            groupPlaylists.Controls.Add(panelPlaylistsFolder);
            groupPlaylists.Dock = DockStyle.Fill;
            groupPlaylists.Location = new Point(4, 103);
            groupPlaylists.Margin = new Padding(4, 3, 4, 3);
            groupPlaylists.Name = "groupPlaylists";
            groupPlaylists.Padding = new Padding(6, 3, 6, 3);
            groupPlaylists.Size = new Size(462, 44);
            groupPlaylists.TabIndex = 2;
            groupPlaylists.TabStop = false;
            groupPlaylists.Text = "Playlists";
            // 
            // panelPlaylistsFolder
            // 
            panelPlaylistsFolder.BackColor = Color.White;
            panelPlaylistsFolder.BorderStyle = BorderStyle.FixedSingle;
            panelPlaylistsFolder.Controls.Add(fieldPlaylistsFolder);
            panelPlaylistsFolder.Controls.Add(btnPlaylistsFolder);
            panelPlaylistsFolder.Dock = DockStyle.Top;
            panelPlaylistsFolder.Location = new Point(6, 23);
            panelPlaylistsFolder.Name = "panelPlaylistsFolder";
            panelPlaylistsFolder.Size = new Size(450, 32);
            panelPlaylistsFolder.TabIndex = 0;
            // 
            // fieldPlaylistsFolder
            // 
            fieldPlaylistsFolder.AutoEllipsis = true;
            fieldPlaylistsFolder.Dock = DockStyle.Fill;
            fieldPlaylistsFolder.Location = new Point(30, 0);
            fieldPlaylistsFolder.Name = "fieldPlaylistsFolder";
            fieldPlaylistsFolder.Size = new Size(418, 30);
            fieldPlaylistsFolder.TabIndex = 1;
            fieldPlaylistsFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPlaylistsFolder
            // 
            btnPlaylistsFolder.BackColor = Color.White;
            btnPlaylistsFolder.Cursor = Cursors.Hand;
            btnPlaylistsFolder.Dock = DockStyle.Left;
            btnPlaylistsFolder.FlatAppearance.BorderSize = 0;
            btnPlaylistsFolder.FlatStyle = FlatStyle.Flat;
            btnPlaylistsFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnPlaylistsFolder.IconColor = Color.Black;
            btnPlaylistsFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPlaylistsFolder.IconSize = 25;
            btnPlaylistsFolder.Location = new Point(0, 0);
            btnPlaylistsFolder.Name = "btnPlaylistsFolder";
            btnPlaylistsFolder.Size = new Size(30, 30);
            btnPlaylistsFolder.TabIndex = 0;
            btnPlaylistsFolder.TabStop = false;
            btnPlaylistsFolder.UseVisualStyleBackColor = false;
            btnPlaylistsFolder.Click += BtnPlaylistsFolder_Click;
            // 
            // groupMusic
            // 
            groupMusic.Controls.Add(panelMusicFolder);
            groupMusic.Dock = DockStyle.Fill;
            groupMusic.Location = new Point(4, 153);
            groupMusic.Margin = new Padding(4, 3, 4, 3);
            groupMusic.Name = "groupMusic";
            groupMusic.Padding = new Padding(6, 3, 6, 3);
            groupMusic.Size = new Size(462, 44);
            groupMusic.TabIndex = 3;
            groupMusic.TabStop = false;
            groupMusic.Text = "Music";
            // 
            // panelMusicFolder
            // 
            panelMusicFolder.BackColor = Color.White;
            panelMusicFolder.BorderStyle = BorderStyle.FixedSingle;
            panelMusicFolder.Controls.Add(fieldMusicFolder);
            panelMusicFolder.Controls.Add(btnMusicFolder);
            panelMusicFolder.Dock = DockStyle.Top;
            panelMusicFolder.Location = new Point(6, 23);
            panelMusicFolder.Name = "panelMusicFolder";
            panelMusicFolder.Size = new Size(450, 32);
            panelMusicFolder.TabIndex = 0;
            // 
            // fieldMusicFolder
            // 
            fieldMusicFolder.AutoEllipsis = true;
            fieldMusicFolder.Dock = DockStyle.Fill;
            fieldMusicFolder.Location = new Point(30, 0);
            fieldMusicFolder.Name = "fieldMusicFolder";
            fieldMusicFolder.Size = new Size(418, 30);
            fieldMusicFolder.TabIndex = 1;
            fieldMusicFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnMusicFolder
            // 
            btnMusicFolder.BackColor = Color.White;
            btnMusicFolder.Cursor = Cursors.Hand;
            btnMusicFolder.Dock = DockStyle.Left;
            btnMusicFolder.FlatAppearance.BorderSize = 0;
            btnMusicFolder.FlatStyle = FlatStyle.Flat;
            btnMusicFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnMusicFolder.IconColor = Color.Black;
            btnMusicFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnMusicFolder.IconSize = 25;
            btnMusicFolder.Location = new Point(0, 0);
            btnMusicFolder.Name = "btnMusicFolder";
            btnMusicFolder.Size = new Size(30, 30);
            btnMusicFolder.TabIndex = 0;
            btnMusicFolder.TabStop = false;
            btnMusicFolder.UseVisualStyleBackColor = false;
            btnMusicFolder.Click += BtnMusicFolder_Click;
            // 
            // groupQuotes
            // 
            groupQuotes.Controls.Add(panelQuotesFolder);
            groupQuotes.Dock = DockStyle.Fill;
            groupQuotes.Location = new Point(4, 203);
            groupQuotes.Margin = new Padding(4, 3, 4, 3);
            groupQuotes.Name = "groupQuotes";
            groupQuotes.Padding = new Padding(6, 3, 6, 3);
            groupQuotes.Size = new Size(462, 44);
            groupQuotes.TabIndex = 4;
            groupQuotes.TabStop = false;
            groupQuotes.Text = "Quotes";
            // 
            // panelQuotesFolder
            // 
            panelQuotesFolder.BackColor = Color.White;
            panelQuotesFolder.BorderStyle = BorderStyle.FixedSingle;
            panelQuotesFolder.Controls.Add(fieldQuotesFolder);
            panelQuotesFolder.Controls.Add(btnQuotesFolder);
            panelQuotesFolder.Dock = DockStyle.Top;
            panelQuotesFolder.Location = new Point(6, 23);
            panelQuotesFolder.Name = "panelQuotesFolder";
            panelQuotesFolder.Size = new Size(450, 32);
            panelQuotesFolder.TabIndex = 0;
            // 
            // fieldQuotesFolder
            // 
            fieldQuotesFolder.AutoEllipsis = true;
            fieldQuotesFolder.Dock = DockStyle.Fill;
            fieldQuotesFolder.Location = new Point(30, 0);
            fieldQuotesFolder.Name = "fieldQuotesFolder";
            fieldQuotesFolder.Size = new Size(418, 30);
            fieldQuotesFolder.TabIndex = 1;
            fieldQuotesFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnQuotesFolder
            // 
            btnQuotesFolder.BackColor = Color.White;
            btnQuotesFolder.Cursor = Cursors.Hand;
            btnQuotesFolder.Dock = DockStyle.Left;
            btnQuotesFolder.FlatAppearance.BorderSize = 0;
            btnQuotesFolder.FlatStyle = FlatStyle.Flat;
            btnQuotesFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnQuotesFolder.IconColor = Color.Black;
            btnQuotesFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesFolder.IconSize = 25;
            btnQuotesFolder.Location = new Point(0, 0);
            btnQuotesFolder.Name = "btnQuotesFolder";
            btnQuotesFolder.Size = new Size(30, 30);
            btnQuotesFolder.TabIndex = 0;
            btnQuotesFolder.TabStop = false;
            btnQuotesFolder.UseVisualStyleBackColor = false;
            btnQuotesFolder.Click += BtnQuotesFolder_Click;
            // 
            // SettingsPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutSettings);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SettingsPage";
            Size = new Size(470, 250);
            layoutSettings.ResumeLayout(false);
            groupExcel.ResumeLayout(false);
            panelExcel.ResumeLayout(false);
            groupPosters.ResumeLayout(false);
            panelPostersFolder.ResumeLayout(false);
            groupPlaylists.ResumeLayout(false);
            panelPlaylistsFolder.ResumeLayout(false);
            groupMusic.ResumeLayout(false);
            panelMusicFolder.ResumeLayout(false);
            groupQuotes.ResumeLayout(false);
            panelQuotesFolder.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel layoutSettings;
        private GroupBox groupExcel;
        private Panel panelExcel;
        private Label fieldExcel;
        private FlatIconButton btnExcel;
        private GroupBox groupPosters;
        private Panel panelPostersFolder;
        private Label fieldPostersFolder;
        private FlatIconButton btnPostersFolder;
        private GroupBox groupPlaylists;
        private Panel panelPlaylistsFolder;
        private Label fieldPlaylistsFolder;
        private FlatIconButton btnPlaylistsFolder;
        private GroupBox groupMusic;
        private Panel panelMusicFolder;
        private Label fieldMusicFolder;
        private FlatIconButton btnMusicFolder;
        private GroupBox groupQuotes;
        private Panel panelQuotesFolder;
        private Label fieldQuotesFolder;
        private FlatIconButton btnQuotesFolder;
    }
}