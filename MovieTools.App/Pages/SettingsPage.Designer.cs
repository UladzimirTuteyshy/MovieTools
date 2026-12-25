using MovieTools.App.Controls;

namespace MovieTools.App.Pages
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
            captionExcel = new Label();
            panelExcel = new Panel();
            fieldExcel = new Label();
            btnExcel = new FlatIconButton();
            captionPosters = new Label();
            panelPostersFolder = new Panel();
            fieldPostersFolder = new Label();
            btnPostersFolder = new FlatIconButton();
            captionPlaylists = new Label();
            panelPlaylistsFolder = new Panel();
            fieldPlaylistsFolder = new Label();
            btnPlaylistsFolder = new FlatIconButton();
            captionMusic = new Label();
            panelMusicFolder = new Panel();
            fieldMusicFolder = new Label();
            btnMusicFolder = new FlatIconButton();
            captionQuotes = new Label();
            panelQuotesFolder = new Panel();
            fieldQuotesFolder = new Label();
            btnQuotesFolder = new FlatIconButton();
            layoutSettings.SuspendLayout();
            panelExcel.SuspendLayout();
            panelPostersFolder.SuspendLayout();
            panelPlaylistsFolder.SuspendLayout();
            panelMusicFolder.SuspendLayout();
            panelQuotesFolder.SuspendLayout();
            SuspendLayout();
            // 
            // layoutSettings
            // 
            layoutSettings.AutoSize = true;
            layoutSettings.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layoutSettings.ColumnCount = 2;
            layoutSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            layoutSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutSettings.Controls.Add(captionExcel, 0, 0);
            layoutSettings.Controls.Add(panelExcel, 1, 0);
            layoutSettings.Controls.Add(captionPosters, 0, 1);
            layoutSettings.Controls.Add(panelPostersFolder, 1, 1);
            layoutSettings.Controls.Add(captionPlaylists, 0, 2);
            layoutSettings.Controls.Add(panelPlaylistsFolder, 1, 2);
            layoutSettings.Controls.Add(captionMusic, 0, 3);
            layoutSettings.Controls.Add(panelMusicFolder, 1, 3);
            layoutSettings.Controls.Add(captionQuotes, 0, 4);
            layoutSettings.Controls.Add(panelQuotesFolder, 1, 4);
            layoutSettings.Dock = DockStyle.Top;
            layoutSettings.Location = new Point(0, 0);
            layoutSettings.Name = "layoutSettings";
            layoutSettings.Padding = new Padding(8, 8, 8, 0);
            layoutSettings.RowCount = 5;
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutSettings.Size = new Size(470, 208);
            layoutSettings.TabIndex = 0;
            // 
            // captionExcel
            // 
            captionExcel.Dock = DockStyle.Fill;
            captionExcel.Name = "captionExcel";
            captionExcel.TabIndex = 0;
            captionExcel.Text = "Excel";
            captionExcel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelExcel
            // 
            panelExcel.BackColor = Color.White;
            panelExcel.BorderStyle = BorderStyle.FixedSingle;
            panelExcel.Controls.Add(fieldExcel);
            panelExcel.Controls.Add(btnExcel);
            panelExcel.Dock = DockStyle.Fill;
            panelExcel.Margin = new Padding(3, 4, 3, 4);
            panelExcel.Name = "panelExcel";
            panelExcel.TabIndex = 1;
            // 
            // fieldExcel
            // 
            fieldExcel.AutoEllipsis = true;
            fieldExcel.Cursor = Cursors.Hand;
            fieldExcel.Click += BtnExcel_Click;
            fieldExcel.Dock = DockStyle.Fill;
            fieldExcel.Name = "fieldExcel";
            fieldExcel.TabIndex = 1;
            fieldExcel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnExcel
            // 
            btnExcel.BackColor = Color.White;
            btnExcel.Cursor = Cursors.Hand;
            btnExcel.Dock = DockStyle.Right;
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.FlatStyle = FlatStyle.Flat;
            btnExcel.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            btnExcel.IconColor = Color.Black;
            btnExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExcel.IconSize = 25;
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(30, 30);
            btnExcel.TabIndex = 0;
            btnExcel.TabStop = false;
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.Click += BtnExcel_Click;
            // 
            // captionPosters
            // 
            captionPosters.Dock = DockStyle.Fill;
            captionPosters.Name = "captionPosters";
            captionPosters.TabIndex = 2;
            captionPosters.Text = "Posters";
            captionPosters.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelPostersFolder
            // 
            panelPostersFolder.BackColor = Color.White;
            panelPostersFolder.BorderStyle = BorderStyle.FixedSingle;
            panelPostersFolder.Controls.Add(fieldPostersFolder);
            panelPostersFolder.Controls.Add(btnPostersFolder);
            panelPostersFolder.Dock = DockStyle.Fill;
            panelPostersFolder.Margin = new Padding(3, 4, 3, 4);
            panelPostersFolder.Name = "panelPostersFolder";
            panelPostersFolder.TabIndex = 3;
            // 
            // fieldPostersFolder
            // 
            fieldPostersFolder.AutoEllipsis = true;
            fieldPostersFolder.Cursor = Cursors.Hand;
            fieldPostersFolder.Click += BtnPostersFolder_Click;
            fieldPostersFolder.Dock = DockStyle.Fill;
            fieldPostersFolder.Name = "fieldPostersFolder";
            fieldPostersFolder.TabIndex = 1;
            fieldPostersFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPostersFolder
            // 
            btnPostersFolder.BackColor = Color.White;
            btnPostersFolder.Cursor = Cursors.Hand;
            btnPostersFolder.Dock = DockStyle.Right;
            btnPostersFolder.FlatAppearance.BorderSize = 0;
            btnPostersFolder.FlatStyle = FlatStyle.Flat;
            btnPostersFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnPostersFolder.IconColor = Color.Black;
            btnPostersFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPostersFolder.IconSize = 25;
            btnPostersFolder.Name = "btnPostersFolder";
            btnPostersFolder.Size = new Size(30, 30);
            btnPostersFolder.TabIndex = 0;
            btnPostersFolder.TabStop = false;
            btnPostersFolder.UseVisualStyleBackColor = false;
            btnPostersFolder.Click += BtnPostersFolder_Click;
            // 
            // captionPlaylists
            // 
            captionPlaylists.Dock = DockStyle.Fill;
            captionPlaylists.Name = "captionPlaylists";
            captionPlaylists.TabIndex = 4;
            captionPlaylists.Text = "Playlists";
            captionPlaylists.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelPlaylistsFolder
            // 
            panelPlaylistsFolder.BackColor = Color.White;
            panelPlaylistsFolder.BorderStyle = BorderStyle.FixedSingle;
            panelPlaylistsFolder.Controls.Add(fieldPlaylistsFolder);
            panelPlaylistsFolder.Controls.Add(btnPlaylistsFolder);
            panelPlaylistsFolder.Dock = DockStyle.Fill;
            panelPlaylistsFolder.Margin = new Padding(3, 4, 3, 4);
            panelPlaylistsFolder.Name = "panelPlaylistsFolder";
            panelPlaylistsFolder.TabIndex = 5;
            // 
            // fieldPlaylistsFolder
            // 
            fieldPlaylistsFolder.AutoEllipsis = true;
            fieldPlaylistsFolder.Cursor = Cursors.Hand;
            fieldPlaylistsFolder.Click += BtnPlaylistsFolder_Click;
            fieldPlaylistsFolder.Dock = DockStyle.Fill;
            fieldPlaylistsFolder.Name = "fieldPlaylistsFolder";
            fieldPlaylistsFolder.TabIndex = 1;
            fieldPlaylistsFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPlaylistsFolder
            // 
            btnPlaylistsFolder.BackColor = Color.White;
            btnPlaylistsFolder.Cursor = Cursors.Hand;
            btnPlaylistsFolder.Dock = DockStyle.Right;
            btnPlaylistsFolder.FlatAppearance.BorderSize = 0;
            btnPlaylistsFolder.FlatStyle = FlatStyle.Flat;
            btnPlaylistsFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnPlaylistsFolder.IconColor = Color.Black;
            btnPlaylistsFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPlaylistsFolder.IconSize = 25;
            btnPlaylistsFolder.Name = "btnPlaylistsFolder";
            btnPlaylistsFolder.Size = new Size(30, 30);
            btnPlaylistsFolder.TabIndex = 0;
            btnPlaylistsFolder.TabStop = false;
            btnPlaylistsFolder.UseVisualStyleBackColor = false;
            btnPlaylistsFolder.Click += BtnPlaylistsFolder_Click;
            // 
            // captionMusic
            // 
            captionMusic.Dock = DockStyle.Fill;
            captionMusic.Name = "captionMusic";
            captionMusic.TabIndex = 6;
            captionMusic.Text = "Music";
            captionMusic.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelMusicFolder
            // 
            panelMusicFolder.BackColor = Color.White;
            panelMusicFolder.BorderStyle = BorderStyle.FixedSingle;
            panelMusicFolder.Controls.Add(fieldMusicFolder);
            panelMusicFolder.Controls.Add(btnMusicFolder);
            panelMusicFolder.Dock = DockStyle.Fill;
            panelMusicFolder.Margin = new Padding(3, 4, 3, 4);
            panelMusicFolder.Name = "panelMusicFolder";
            panelMusicFolder.TabIndex = 7;
            // 
            // fieldMusicFolder
            // 
            fieldMusicFolder.AutoEllipsis = true;
            fieldMusicFolder.Cursor = Cursors.Hand;
            fieldMusicFolder.Click += BtnMusicFolder_Click;
            fieldMusicFolder.Dock = DockStyle.Fill;
            fieldMusicFolder.Name = "fieldMusicFolder";
            fieldMusicFolder.TabIndex = 1;
            fieldMusicFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnMusicFolder
            // 
            btnMusicFolder.BackColor = Color.White;
            btnMusicFolder.Cursor = Cursors.Hand;
            btnMusicFolder.Dock = DockStyle.Right;
            btnMusicFolder.FlatAppearance.BorderSize = 0;
            btnMusicFolder.FlatStyle = FlatStyle.Flat;
            btnMusicFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnMusicFolder.IconColor = Color.Black;
            btnMusicFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnMusicFolder.IconSize = 25;
            btnMusicFolder.Name = "btnMusicFolder";
            btnMusicFolder.Size = new Size(30, 30);
            btnMusicFolder.TabIndex = 0;
            btnMusicFolder.TabStop = false;
            btnMusicFolder.UseVisualStyleBackColor = false;
            btnMusicFolder.Click += BtnMusicFolder_Click;
            // 
            // captionQuotes
            // 
            captionQuotes.Dock = DockStyle.Fill;
            captionQuotes.Name = "captionQuotes";
            captionQuotes.TabIndex = 8;
            captionQuotes.Text = "Quotes";
            captionQuotes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelQuotesFolder
            // 
            panelQuotesFolder.BackColor = Color.White;
            panelQuotesFolder.BorderStyle = BorderStyle.FixedSingle;
            panelQuotesFolder.Controls.Add(fieldQuotesFolder);
            panelQuotesFolder.Controls.Add(btnQuotesFolder);
            panelQuotesFolder.Dock = DockStyle.Fill;
            panelQuotesFolder.Margin = new Padding(3, 4, 3, 4);
            panelQuotesFolder.Name = "panelQuotesFolder";
            panelQuotesFolder.TabIndex = 9;
            // 
            // fieldQuotesFolder
            // 
            fieldQuotesFolder.AutoEllipsis = true;
            fieldQuotesFolder.Cursor = Cursors.Hand;
            fieldQuotesFolder.Click += BtnQuotesFolder_Click;
            fieldQuotesFolder.Dock = DockStyle.Fill;
            fieldQuotesFolder.Name = "fieldQuotesFolder";
            fieldQuotesFolder.TabIndex = 1;
            fieldQuotesFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnQuotesFolder
            // 
            btnQuotesFolder.BackColor = Color.White;
            btnQuotesFolder.Cursor = Cursors.Hand;
            btnQuotesFolder.Dock = DockStyle.Right;
            btnQuotesFolder.FlatAppearance.BorderSize = 0;
            btnQuotesFolder.FlatStyle = FlatStyle.Flat;
            btnQuotesFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnQuotesFolder.IconColor = Color.Black;
            btnQuotesFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesFolder.IconSize = 25;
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
            AutoScroll = true;
            Controls.Add(layoutSettings);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SettingsPage";
            Size = new Size(470, 250);
            layoutSettings.ResumeLayout(false);
            panelExcel.ResumeLayout(false);
            panelPostersFolder.ResumeLayout(false);
            panelPlaylistsFolder.ResumeLayout(false);
            panelMusicFolder.ResumeLayout(false);
            panelQuotesFolder.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TableLayoutPanel layoutSettings;
        private Label captionExcel;
        private Panel panelExcel;
        private Label fieldExcel;
        private FlatIconButton btnExcel;
        private Label captionPosters;
        private Panel panelPostersFolder;
        private Label fieldPostersFolder;
        private FlatIconButton btnPostersFolder;
        private Label captionPlaylists;
        private Panel panelPlaylistsFolder;
        private Label fieldPlaylistsFolder;
        private FlatIconButton btnPlaylistsFolder;
        private Label captionMusic;
        private Panel panelMusicFolder;
        private Label fieldMusicFolder;
        private FlatIconButton btnMusicFolder;
        private Label captionQuotes;
        private Panel panelQuotesFolder;
        private Label fieldQuotesFolder;
        private FlatIconButton btnQuotesFolder;
    }
}