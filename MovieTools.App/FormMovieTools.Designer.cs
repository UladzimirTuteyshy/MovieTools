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
            btnExcel = new FontAwesome.Sharp.IconButton();
            panelPages = new Panel();
            panelExcel = new Panel();
            fieldExcel = new Label();
            btnFixIds = new FontAwesome.Sharp.IconButton();
            panelNavigation.SuspendLayout();
            panelExcel.SuspendLayout();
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
            panelNavigation.Location = new Point(0, 303);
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
            btnNavSoundtracks.Location = new Point(182, 4);
            btnNavSoundtracks.Margin = new Padding(4, 3, 4, 3);
            btnNavSoundtracks.Name = "btnNavSoundtracks";
            btnNavSoundtracks.Size = new Size(168, 42);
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
            btnNavPosters.Size = new Size(168, 42);
            btnNavPosters.TabIndex = 0;
            btnNavPosters.TabStop = false;
            btnNavPosters.Text = "Posters";
            btnNavPosters.UseVisualStyleBackColor = true;
            btnNavPosters.Click += BtnNavPosters_Click;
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
            btnExcel.Margin = new Padding(4, 3, 4, 3);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(30, 28);
            btnExcel.TabIndex = 2;
            btnExcel.TabStop = false;
            toolTipHints.SetToolTip(btnExcel, "Choose excel file");
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.Click += BtnExcel_Click;
            // 
            // panelPages
            // 
            panelPages.Dock = DockStyle.Fill;
            panelPages.Location = new Point(0, 30);
            panelPages.Name = "panelPages";
            panelPages.Size = new Size(532, 273);
            panelPages.TabIndex = 5;
            // 
            // panelExcel
            // 
            panelExcel.BorderStyle = BorderStyle.FixedSingle;
            panelExcel.Controls.Add(fieldExcel);
            panelExcel.Controls.Add(btnFixIds);
            panelExcel.Controls.Add(btnExcel);
            panelExcel.Dock = DockStyle.Top;
            panelExcel.Location = new Point(0, 0);
            panelExcel.Name = "panelExcel";
            panelExcel.Size = new Size(532, 30);
            panelExcel.TabIndex = 6;
            // 
            // fieldExcel
            // 
            fieldExcel.AutoEllipsis = true;
            fieldExcel.BackColor = Color.White;
            fieldExcel.Dock = DockStyle.Fill;
            fieldExcel.FlatStyle = FlatStyle.Flat;
            fieldExcel.Location = new Point(30, 0);
            fieldExcel.Name = "fieldExcel";
            fieldExcel.Size = new Size(470, 28);
            fieldExcel.TabIndex = 3;
            fieldExcel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnFixIds
            // 
            btnFixIds.BackColor = Color.White;
            btnFixIds.Cursor = Cursors.Hand;
            btnFixIds.Dock = DockStyle.Right;
            btnFixIds.FlatAppearance.BorderSize = 0;
            btnFixIds.IconChar = FontAwesome.Sharp.IconChar.Wrench;
            btnFixIds.IconColor = Color.Black;
            btnFixIds.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnFixIds.IconSize = 25;
            btnFixIds.Location = new Point(500, 0);
            btnFixIds.Margin = new Padding(4, 3, 4, 3);
            btnFixIds.Name = "btnFixIds";
            btnFixIds.Size = new Size(30, 28);
            btnFixIds.TabIndex = 4;
            btnFixIds.TabStop = false;
            toolTipHints.SetToolTip(btnFixIds, "Fix file names that no longer match the movie log");
            btnFixIds.UseVisualStyleBackColor = false;
            // 
            // FormMovieTools
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(532, 353);
            Controls.Add(panelPages);
            Controls.Add(panelExcel);
            Controls.Add(panelNavigation);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FormMovieTools";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MovieTools";
            Activated += FormMovieTools_Activated;
            FormClosing += FormMovieTools_FormClosing;
            panelNavigation.ResumeLayout(false);
            panelExcel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel panelNavigation;
        private Button btnNavQuotes;
        private Button btnNavSoundtracks;
        private Button btnNavPosters;
        private ToolTip toolTipHints;
        private Panel panelPages;
        private Panel panelExcel;
        private FontAwesome.Sharp.IconButton btnExcel;
        private Label fieldExcel;
        private FontAwesome.Sharp.IconButton btnFixIds;
    }
}
