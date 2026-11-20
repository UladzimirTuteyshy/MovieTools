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
            btnNavQuotes = new Button();
            btnNavSoundtracks = new Button();
            btnNavPosters = new Button();
            toolTipHints = new ToolTip(components);
            panelPages = new Panel();
            panelNavigation.SuspendLayout();
            SuspendLayout();
            // 
            // panelNavigation
            // 
            panelNavigation.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            panelNavigation.ColumnCount = 3;
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelNavigation.Controls.Add(btnNavQuotes, 2, 0);
            panelNavigation.Controls.Add(btnNavSoundtracks, 1, 0);
            panelNavigation.Controls.Add(btnNavPosters, 0, 0);
            panelNavigation.Dock = DockStyle.Bottom;
            panelNavigation.Location = new Point(0, 253);
            panelNavigation.Margin = new Padding(4, 3, 4, 3);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.RowCount = 1;
            panelNavigation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelNavigation.Size = new Size(532, 50);
            panelNavigation.TabIndex = 4;
            // 
            // btnNavQuotes
            // 
            btnNavQuotes.Cursor = Cursors.Hand;
            btnNavQuotes.Dock = DockStyle.Fill;
            btnNavQuotes.FlatAppearance.BorderSize = 0;
            btnNavQuotes.FlatStyle = FlatStyle.Flat;
            btnNavQuotes.Location = new Point(359, 4);
            btnNavQuotes.Margin = new Padding(4, 3, 4, 3);
            btnNavQuotes.Name = "btnNavQuotes";
            btnNavQuotes.Size = new Size(168, 42);
            btnNavQuotes.TabIndex = 2;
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
            btnNavSoundtracks.Location = new Point(182, 4);
            btnNavSoundtracks.Margin = new Padding(4, 3, 4, 3);
            btnNavSoundtracks.Name = "btnNavSoundtracks";
            btnNavSoundtracks.Size = new Size(168, 42);
            btnNavSoundtracks.TabIndex = 1;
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
            btnNavPosters.Size = new Size(168, 42);
            btnNavPosters.TabIndex = 0;
            btnNavPosters.Text = "Posters";
            btnNavPosters.UseVisualStyleBackColor = true;
            btnNavPosters.Click += BtnNavPosters_Click;
            // 
            // panelPages
            // 
            panelPages.Dock = DockStyle.Fill;
            panelPages.Location = new Point(0, 0);
            panelPages.Name = "panelPages";
            panelPages.Size = new Size(532, 253);
            panelPages.TabIndex = 5;
            // 
            // FormMovieTools
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(532, 303);
            Controls.Add(panelPages);
            Controls.Add(panelNavigation);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FormMovieTools";
            Text = "MovieTools";
            Activated += FormMovieTools_Activated;
            FormClosing += FormMovieTools_FormClosing;
            panelNavigation.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel panelNavigation;
        private Button btnNavQuotes;
        private Button btnNavSoundtracks;
        private Button btnNavPosters;
        private ToolTip toolTipHints;
        private Panel panelPages;
    }
}
