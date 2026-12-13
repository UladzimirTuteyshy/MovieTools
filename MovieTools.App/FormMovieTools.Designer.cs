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
            btnNavSettings = new Button();
            btnNavQuotes = new Button();
            btnNavSoundtracks = new Button();
            btnNavPosters = new Button();
            toolTipHints = new ToolTip(components);
            btnFixIds = new FlatIconButton();
            btnUnsorted = new FlatIconButton();
            panelPages = new Panel();
            panelTop = new Panel();
            panelNavigation.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelNavigation
            // 
            panelNavigation.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            panelNavigation.ColumnCount = 4;
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelNavigation.Controls.Add(btnNavSettings, 3, 0);
            panelNavigation.Controls.Add(btnNavQuotes, 2, 0);
            panelNavigation.Controls.Add(btnNavSoundtracks, 1, 0);
            panelNavigation.Controls.Add(btnNavPosters, 0, 0);
            panelNavigation.Dock = DockStyle.Bottom;
            panelNavigation.Location = new Point(0, 363);
            panelNavigation.Margin = new Padding(4, 3, 4, 3);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.RowCount = 1;
            panelNavigation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelNavigation.Size = new Size(742, 50);
            panelNavigation.TabIndex = 4;
            // 
            // btnNavSettings
            // 
            btnNavSettings.Cursor = Cursors.Hand;
            btnNavSettings.Dock = DockStyle.Fill;
            btnNavSettings.FlatAppearance.BorderSize = 0;
            btnNavSettings.FlatStyle = FlatStyle.Flat;
            btnNavSettings.Location = new Point(560, 4);
            btnNavSettings.Margin = new Padding(4, 3, 4, 3);
            btnNavSettings.Name = "btnNavSettings";
            btnNavSettings.Size = new Size(177, 42);
            btnNavSettings.TabIndex = 3;
            btnNavSettings.TabStop = false;
            btnNavSettings.Text = "Settings";
            btnNavSettings.UseVisualStyleBackColor = true;
            btnNavSettings.Click += BtnNavSettings_Click;
            // 
            // btnNavQuotes
            // 
            btnNavQuotes.Cursor = Cursors.Hand;
            btnNavQuotes.Dock = DockStyle.Fill;
            btnNavQuotes.FlatAppearance.BorderSize = 0;
            btnNavQuotes.FlatStyle = FlatStyle.Flat;
            btnNavQuotes.Location = new Point(375, 4);
            btnNavQuotes.Margin = new Padding(4, 3, 4, 3);
            btnNavQuotes.Name = "btnNavQuotes";
            btnNavQuotes.Size = new Size(176, 42);
            btnNavQuotes.TabIndex = 2;
            btnNavQuotes.TabStop = false;
            btnNavQuotes.Text = "Quotes";
            btnNavQuotes.UseVisualStyleBackColor = true;
            btnNavQuotes.Click += BtnNavQuotes_Click;
            // 
            // btnNavSoundtracks
            // 
            btnNavSoundtracks.Cursor = Cursors.Hand;
            btnNavSoundtracks.Dock = DockStyle.Fill;
            btnNavSoundtracks.FlatAppearance.BorderSize = 0;
            btnNavSoundtracks.FlatStyle = FlatStyle.Flat;
            btnNavSoundtracks.Location = new Point(190, 4);
            btnNavSoundtracks.Margin = new Padding(4, 3, 4, 3);
            btnNavSoundtracks.Name = "btnNavSoundtracks";
            btnNavSoundtracks.Size = new Size(176, 42);
            btnNavSoundtracks.TabIndex = 1;
            btnNavSoundtracks.TabStop = false;
            btnNavSoundtracks.Text = "Soundtracks";
            btnNavSoundtracks.UseVisualStyleBackColor = true;
            btnNavSoundtracks.Click += BtnNavSoundtracks_Click;
            // 
            // btnNavPosters
            // 
            btnNavPosters.Cursor = Cursors.Hand;
            btnNavPosters.Dock = DockStyle.Fill;
            btnNavPosters.FlatAppearance.BorderSize = 0;
            btnNavPosters.FlatStyle = FlatStyle.Flat;
            btnNavPosters.Location = new Point(5, 4);
            btnNavPosters.Margin = new Padding(4, 3, 4, 3);
            btnNavPosters.Name = "btnNavPosters";
            btnNavPosters.Size = new Size(176, 42);
            btnNavPosters.TabIndex = 0;
            btnNavPosters.TabStop = false;
            btnNavPosters.Text = "Posters";
            btnNavPosters.UseVisualStyleBackColor = true;
            btnNavPosters.Click += BtnNavPosters_Click;
            // 
            // btnFixIds
            // 
            btnFixIds.BackColor = Color.White;
            btnFixIds.Cursor = Cursors.Hand;
            btnFixIds.Dock = DockStyle.Right;
            btnFixIds.IconChar = FontAwesome.Sharp.IconChar.Wrench;
            btnFixIds.IconColor = Color.Black;
            btnFixIds.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnFixIds.IconSize = 25;
            btnFixIds.Location = new Point(712, 0);
            btnFixIds.Name = "btnFixIds";
            btnFixIds.Size = new Size(30, 30);
            btnFixIds.TabIndex = 0;
            btnFixIds.TabStop = false;
            toolTipHints.SetToolTip(btnFixIds, "Fix file names that no longer match the movie log");
            btnFixIds.UseVisualStyleBackColor = false;
            btnFixIds.Click += BtnFixIds_Click;
            // 
            // btnUnsorted
            // 
            btnUnsorted.BackColor = Color.White;
            btnUnsorted.Cursor = Cursors.Hand;
            btnUnsorted.Dock = DockStyle.Right;
            btnUnsorted.IconChar = FontAwesome.Sharp.IconChar.FileCircleQuestion;
            btnUnsorted.IconColor = Color.Black;
            btnUnsorted.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnUnsorted.IconSize = 25;
            btnUnsorted.Location = new Point(682, 0);
            btnUnsorted.Name = "btnUnsorted";
            btnUnsorted.Size = new Size(30, 30);
            btnUnsorted.TabIndex = 1;
            btnUnsorted.TabStop = false;
            toolTipHints.SetToolTip(btnUnsorted, "Give ids to files without a match");
            btnUnsorted.UseVisualStyleBackColor = false;
            btnUnsorted.Click += BtnUnsorted_Click;
            // 
            // panelPages
            // 
            panelPages.Dock = DockStyle.Fill;
            panelPages.Location = new Point(0, 30);
            panelPages.Name = "panelPages";
            panelPages.Size = new Size(742, 333);
            panelPages.TabIndex = 5;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnUnsorted);
            panelTop.Controls.Add(btnFixIds);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(742, 30);
            panelTop.TabIndex = 8;
            // 
            // FormMovieTools
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 413);
            Controls.Add(panelPages);
            Controls.Add(panelTop);
            Controls.Add(panelNavigation);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FormMovieTools";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MovieTools";
            Activated += FormMovieTools_Activated;
            FormClosing += FormMovieTools_FormClosing;
            panelNavigation.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel panelNavigation;
        private Button btnNavQuotes;
        private Button btnNavSoundtracks;
        private Button btnNavPosters;
        private ToolTip toolTipHints;
        private Panel panelPages;
        private Button btnNavSettings;
        private Panel panelTop;
        private FlatIconButton btnFixIds;
        private FlatIconButton btnUnsorted;
    }
}
