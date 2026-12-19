using MovieTools.App.Controls;

namespace MovieTools.App
{
    partial class FormMovieTools
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelNavigation = new TableLayoutPanel();
            btnNavPosters = new FlatIconButton();
            btnNavPlaylists = new FlatIconButton();
            btnNavQuotes = new FlatIconButton();
            btnNavSettings = new FlatIconButton();
            btnNavUnknown = new FlatIconButton();
            btnNavRepair = new FlatIconButton();
            panelPages = new Panel();
            toolTipHints = new ToolTip(components);
            panelNavigation.SuspendLayout();
            SuspendLayout();
            // 
            // panelNavigation
            // 
            panelNavigation.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            panelNavigation.ColumnCount = 6;
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            panelNavigation.Controls.Add(btnNavPosters, 0, 0);
            panelNavigation.Controls.Add(btnNavPlaylists, 1, 0);
            panelNavigation.Controls.Add(btnNavQuotes, 2, 0);
            panelNavigation.Controls.Add(btnNavSettings, 3, 0);
            panelNavigation.Controls.Add(btnNavUnknown, 4, 0);
            panelNavigation.Controls.Add(btnNavRepair, 5, 0);
            panelNavigation.Dock = DockStyle.Bottom;
            panelNavigation.Location = new Point(0, 353);
            panelNavigation.Margin = new Padding(4, 3, 4, 3);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.RowCount = 1;
            panelNavigation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelNavigation.Size = new Size(742, 60);
            panelNavigation.TabIndex = 1;
            // 
            // btnNavPosters
            // 
            btnNavPosters.Cursor = Cursors.Hand;
            btnNavPosters.Dock = DockStyle.Fill;
            btnNavPosters.FlatAppearance.BorderSize = 0;
            btnNavPosters.FlatStyle = FlatStyle.Flat;
            btnNavPosters.IconChar = FontAwesome.Sharp.IconChar.Image;
            btnNavPosters.IconColor = Color.Black;
            btnNavPosters.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNavPosters.IconSize = 24;
            btnNavPosters.Location = new Point(5, 4);
            btnNavPosters.Margin = new Padding(4, 3, 4, 3);
            btnNavPosters.Name = "btnNavPosters";
            btnNavPosters.Size = new Size(117, 52);
            btnNavPosters.TabIndex = 0;
            btnNavPosters.TabStop = false;
            btnNavPosters.Text = "Posters";
            btnNavPosters.TextAlign = ContentAlignment.MiddleCenter;
            btnNavPosters.TextImageRelation = TextImageRelation.ImageAboveText;
            btnNavPosters.UseVisualStyleBackColor = true;
            btnNavPosters.Click += BtnNavPosters_Click;
            // 
            // btnNavSoundtracks
            // 
            btnNavPlaylists.Cursor = Cursors.Hand;
            btnNavPlaylists.Dock = DockStyle.Fill;
            btnNavPlaylists.FlatAppearance.BorderSize = 0;
            btnNavPlaylists.FlatStyle = FlatStyle.Flat;
            btnNavPlaylists.IconChar = FontAwesome.Sharp.IconChar.CompactDisc;
            btnNavPlaylists.IconColor = Color.Black;
            btnNavPlaylists.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNavPlaylists.IconSize = 24;
            btnNavPlaylists.Location = new Point(130, 4);
            btnNavPlaylists.Margin = new Padding(4, 3, 4, 3);
            btnNavPlaylists.Name = "btnNavSoundtracks";
            btnNavPlaylists.Size = new Size(117, 52);
            btnNavPlaylists.TabIndex = 1;
            btnNavPlaylists.TabStop = false;
            btnNavPlaylists.Text = "Playlists";
            btnNavPlaylists.TextAlign = ContentAlignment.MiddleCenter;
            btnNavPlaylists.TextImageRelation = TextImageRelation.ImageAboveText;
            btnNavPlaylists.UseVisualStyleBackColor = true;
            btnNavPlaylists.Click += BtnNavPlaylists_Click;
            // 
            // btnNavQuotes
            // 
            btnNavQuotes.Cursor = Cursors.Hand;
            btnNavQuotes.Dock = DockStyle.Fill;
            btnNavQuotes.FlatAppearance.BorderSize = 0;
            btnNavQuotes.FlatStyle = FlatStyle.Flat;
            btnNavQuotes.IconChar = FontAwesome.Sharp.IconChar.Comment;
            btnNavQuotes.IconColor = Color.Black;
            btnNavQuotes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNavQuotes.IconSize = 24;
            btnNavQuotes.Location = new Point(255, 4);
            btnNavQuotes.Margin = new Padding(4, 3, 4, 3);
            btnNavQuotes.Name = "btnNavQuotes";
            btnNavQuotes.Size = new Size(117, 52);
            btnNavQuotes.TabIndex = 2;
            btnNavQuotes.TabStop = false;
            btnNavQuotes.Text = "Quotes";
            btnNavQuotes.TextAlign = ContentAlignment.MiddleCenter;
            btnNavQuotes.TextImageRelation = TextImageRelation.ImageAboveText;
            btnNavQuotes.UseVisualStyleBackColor = true;
            btnNavQuotes.Click += BtnNavQuotes_Click;
            // 
            // btnNavSettings
            // 
            btnNavSettings.Cursor = Cursors.Hand;
            btnNavSettings.Dock = DockStyle.Fill;
            btnNavSettings.FlatAppearance.BorderSize = 0;
            btnNavSettings.FlatStyle = FlatStyle.Flat;
            btnNavSettings.IconChar = FontAwesome.Sharp.IconChar.Gear;
            btnNavSettings.IconColor = Color.Black;
            btnNavSettings.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNavSettings.IconSize = 24;
            btnNavSettings.Location = new Point(380, 4);
            btnNavSettings.Margin = new Padding(4, 3, 4, 3);
            btnNavSettings.Name = "btnNavSettings";
            btnNavSettings.Size = new Size(117, 52);
            btnNavSettings.TabIndex = 3;
            btnNavSettings.TabStop = false;
            btnNavSettings.Text = "Settings";
            btnNavSettings.TextAlign = ContentAlignment.MiddleCenter;
            btnNavSettings.TextImageRelation = TextImageRelation.ImageAboveText;
            btnNavSettings.UseVisualStyleBackColor = true;
            btnNavSettings.Click += BtnNavSettings_Click;
            // 
            // btnUnsorted
            // 
            btnNavUnknown.Cursor = Cursors.Hand;
            btnNavUnknown.Dock = DockStyle.Fill;
            btnNavUnknown.FlatAppearance.BorderSize = 0;
            btnNavUnknown.FlatStyle = FlatStyle.Flat;
            btnNavUnknown.IconChar = FontAwesome.Sharp.IconChar.FileCircleQuestion;
            btnNavUnknown.IconColor = Color.Black;
            btnNavUnknown.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNavUnknown.IconSize = 24;
            btnNavUnknown.Location = new Point(505, 4);
            btnNavUnknown.Margin = new Padding(4, 3, 4, 3);
            btnNavUnknown.Name = "btnUnsorted";
            btnNavUnknown.Size = new Size(117, 52);
            btnNavUnknown.TabIndex = 4;
            btnNavUnknown.TabStop = false;
            btnNavUnknown.Text = "Unknown";
            btnNavUnknown.TextAlign = ContentAlignment.MiddleCenter;
            btnNavUnknown.TextImageRelation = TextImageRelation.ImageAboveText;
            toolTipHints.SetToolTip(btnNavUnknown, "Give ids to files without a match");
            btnNavUnknown.UseVisualStyleBackColor = true;
            btnNavUnknown.Click += BtnNavUnknown_Click;
            // 
            // btnFixIds
            // 
            btnNavRepair.Cursor = Cursors.Hand;
            btnNavRepair.Dock = DockStyle.Fill;
            btnNavRepair.FlatAppearance.BorderSize = 0;
            btnNavRepair.FlatStyle = FlatStyle.Flat;
            btnNavRepair.IconChar = FontAwesome.Sharp.IconChar.Wrench;
            btnNavRepair.IconColor = Color.Black;
            btnNavRepair.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNavRepair.IconSize = 24;
            btnNavRepair.Location = new Point(630, 4);
            btnNavRepair.Margin = new Padding(4, 3, 4, 3);
            btnNavRepair.Name = "btnFixIds";
            btnNavRepair.Size = new Size(117, 52);
            btnNavRepair.TabIndex = 5;
            btnNavRepair.TabStop = false;
            btnNavRepair.Text = "Repair";
            btnNavRepair.TextAlign = ContentAlignment.MiddleCenter;
            btnNavRepair.TextImageRelation = TextImageRelation.ImageAboveText;
            toolTipHints.SetToolTip(btnNavRepair, "Fix file names that no longer match the movie log");
            btnNavRepair.UseVisualStyleBackColor = true;
            btnNavRepair.Click += BtnNavRepair_Click;
            // 
            // panelPages
            // 
            panelPages.Dock = DockStyle.Fill;
            panelPages.Location = new Point(0, 0);
            panelPages.Name = "panelPages";
            panelPages.Size = new Size(742, 353);
            panelPages.TabIndex = 0;
            // 
            // FormMovieTools
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 413);
            Controls.Add(panelPages);
            Controls.Add(panelNavigation);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(640, 450);
            Name = "FormMovieTools";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MovieTools";
            Activated += FormMovieTools_Activated;
            FormClosing += FormMovieTools_FormClosing;
            panelNavigation.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel panelNavigation;
        private FlatIconButton btnNavPosters;
        private FlatIconButton btnNavPlaylists;
        private FlatIconButton btnNavQuotes;
        private FlatIconButton btnNavSettings;
        private FlatIconButton btnNavUnknown;
        private FlatIconButton btnNavRepair;
        private Panel panelPages;
        private ToolTip toolTipHints;
    }
}