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
            groupPosters = new GroupBox();
            panelPostersFolder = new Panel();
            fieldPostersFolder = new Label();
            btnPostersFolder = new FontAwesome.Sharp.IconButton();
            groupQuotes = new GroupBox();
            panelQuotesFolder = new Panel();
            fieldQuotesFolder = new Label();
            btnQuotesFolder = new FontAwesome.Sharp.IconButton();
            groupSoundtracks = new GroupBox();
            panelSoundtracksFolder = new Panel();
            fieldSoundtracksFolder = new Label();
            btnSoundtracksFolder = new FontAwesome.Sharp.IconButton();
            groupExcel = new GroupBox();
            panelExcel = new Panel();
            fieldExcel = new Label();
            btnExcel = new FontAwesome.Sharp.IconButton();
            layoutSettings = new TableLayoutPanel();
            groupPosters.SuspendLayout();
            panelPostersFolder.SuspendLayout();
            groupQuotes.SuspendLayout();
            panelQuotesFolder.SuspendLayout();
            groupSoundtracks.SuspendLayout();
            panelSoundtracksFolder.SuspendLayout();
            groupExcel.SuspendLayout();
            panelExcel.SuspendLayout();
            layoutSettings.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupPosters.Controls.Add(panelPostersFolder);
            groupPosters.Dock = DockStyle.Fill;
            groupPosters.Location = new Point(4, 65);
            groupPosters.Margin = new Padding(4, 3, 4, 3);
            groupPosters.Name = "groupBox1";
            groupPosters.Padding = new Padding(4, 3, 4, 3);
            groupPosters.Size = new Size(462, 56);
            groupPosters.TabIndex = 7;
            groupPosters.TabStop = false;
            groupPosters.Text = "Posters";
            // 
            // panelPostersFolder
            // 
            panelPostersFolder.BorderStyle = BorderStyle.FixedSingle;
            panelPostersFolder.Controls.Add(fieldPostersFolder);
            panelPostersFolder.Controls.Add(btnPostersFolder);
            panelPostersFolder.Dock = DockStyle.Top;
            panelPostersFolder.Location = new Point(4, 23);
            panelPostersFolder.Margin = new Padding(4, 3, 4, 3);
            panelPostersFolder.Name = "panelPostersFolder";
            panelPostersFolder.Size = new Size(454, 32);
            panelPostersFolder.TabIndex = 7;
            // 
            // fieldPostersFolder
            // 
            fieldPostersFolder.AutoEllipsis = true;
            fieldPostersFolder.BackColor = Color.White;
            fieldPostersFolder.Dock = DockStyle.Fill;
            fieldPostersFolder.FlatStyle = FlatStyle.Flat;
            fieldPostersFolder.Location = new Point(30, 0);
            fieldPostersFolder.Margin = new Padding(4, 0, 4, 0);
            fieldPostersFolder.Name = "fieldPostersFolder";
            fieldPostersFolder.Size = new Size(422, 30);
            fieldPostersFolder.TabIndex = 2;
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
            btnPostersFolder.Margin = new Padding(6, 3, 6, 3);
            btnPostersFolder.Name = "btnPostersFolder";
            btnPostersFolder.Size = new Size(30, 30);
            btnPostersFolder.TabIndex = 1;
            btnPostersFolder.TabStop = false;
            btnPostersFolder.UseVisualStyleBackColor = false;
            btnPostersFolder.Click += BtnPostersFolder_Click;
            // 
            // groupBox2
            // 
            groupQuotes.Controls.Add(panelQuotesFolder);
            groupQuotes.Dock = DockStyle.Fill;
            groupQuotes.Location = new Point(3, 189);
            groupQuotes.Name = "groupBox2";
            groupQuotes.Size = new Size(464, 58);
            groupQuotes.TabIndex = 9;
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
            panelQuotesFolder.Location = new Point(3, 23);
            panelQuotesFolder.Name = "panelQuotesFolder";
            panelQuotesFolder.Size = new Size(458, 32);
            panelQuotesFolder.TabIndex = 9;
            // 
            // fieldQuotesFolder
            // 
            fieldQuotesFolder.AutoEllipsis = true;
            fieldQuotesFolder.Dock = DockStyle.Fill;
            fieldQuotesFolder.FlatStyle = FlatStyle.Flat;
            fieldQuotesFolder.Location = new Point(30, 0);
            fieldQuotesFolder.Name = "fieldQuotesFolder";
            fieldQuotesFolder.Size = new Size(426, 30);
            fieldQuotesFolder.TabIndex = 2;
            fieldQuotesFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnQuotesFolder
            // 
            btnQuotesFolder.Cursor = Cursors.Hand;
            btnQuotesFolder.Dock = DockStyle.Left;
            btnQuotesFolder.FlatAppearance.BorderSize = 0;
            btnQuotesFolder.FlatStyle = FlatStyle.Flat;
            btnQuotesFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnQuotesFolder.IconColor = Color.Black;
            btnQuotesFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesFolder.IconSize = 25;
            btnQuotesFolder.Location = new Point(0, 0);
            btnQuotesFolder.Margin = new Padding(4, 3, 4, 3);
            btnQuotesFolder.Name = "btnQuotesFolder";
            btnQuotesFolder.Size = new Size(30, 30);
            btnQuotesFolder.TabIndex = 1;
            btnQuotesFolder.TabStop = false;
            btnQuotesFolder.UseVisualStyleBackColor = true;
            btnQuotesFolder.Click += BtnQuotesFolder_Click;
            // 
            // groupBox3
            // 
            groupSoundtracks.Controls.Add(panelSoundtracksFolder);
            groupSoundtracks.Dock = DockStyle.Fill;
            groupSoundtracks.Location = new Point(3, 127);
            groupSoundtracks.Name = "groupBox3";
            groupSoundtracks.Size = new Size(464, 56);
            groupSoundtracks.TabIndex = 11;
            groupSoundtracks.TabStop = false;
            groupSoundtracks.Text = "Soundtracks";
            // 
            // panelSoundtracksFolder
            // 
            panelSoundtracksFolder.BackColor = Color.White;
            panelSoundtracksFolder.BorderStyle = BorderStyle.FixedSingle;
            panelSoundtracksFolder.Controls.Add(fieldSoundtracksFolder);
            panelSoundtracksFolder.Controls.Add(btnSoundtracksFolder);
            panelSoundtracksFolder.Dock = DockStyle.Top;
            panelSoundtracksFolder.Location = new Point(3, 23);
            panelSoundtracksFolder.Name = "panelSoundtracksFolder";
            panelSoundtracksFolder.Size = new Size(458, 32);
            panelSoundtracksFolder.TabIndex = 11;
            // 
            // fieldSoundtracksFolder
            // 
            fieldSoundtracksFolder.AutoEllipsis = true;
            fieldSoundtracksFolder.Dock = DockStyle.Fill;
            fieldSoundtracksFolder.FlatStyle = FlatStyle.Flat;
            fieldSoundtracksFolder.Location = new Point(30, 0);
            fieldSoundtracksFolder.Name = "fieldSoundtracksFolder";
            fieldSoundtracksFolder.Size = new Size(426, 30);
            fieldSoundtracksFolder.TabIndex = 2;
            fieldSoundtracksFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSoundtracksFolder
            // 
            btnSoundtracksFolder.Cursor = Cursors.Hand;
            btnSoundtracksFolder.Dock = DockStyle.Left;
            btnSoundtracksFolder.FlatAppearance.BorderSize = 0;
            btnSoundtracksFolder.FlatStyle = FlatStyle.Flat;
            btnSoundtracksFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnSoundtracksFolder.IconColor = Color.Black;
            btnSoundtracksFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSoundtracksFolder.IconSize = 25;
            btnSoundtracksFolder.Location = new Point(0, 0);
            btnSoundtracksFolder.Margin = new Padding(4, 3, 4, 3);
            btnSoundtracksFolder.Name = "btnSoundtracksFolder";
            btnSoundtracksFolder.Size = new Size(30, 30);
            btnSoundtracksFolder.TabIndex = 1;
            btnSoundtracksFolder.TabStop = false;
            btnSoundtracksFolder.UseVisualStyleBackColor = true;
            btnSoundtracksFolder.Click += BtnSoundtracksFolder_Click;
            // 
            // groupBox4
            // 
            groupExcel.Controls.Add(panelExcel);
            groupExcel.Dock = DockStyle.Fill;
            groupExcel.Location = new Point(3, 3);
            groupExcel.Name = "groupBox4";
            groupExcel.Size = new Size(464, 56);
            groupExcel.TabIndex = 13;
            groupExcel.TabStop = false;
            groupExcel.Text = "Excel";
            // 
            // panelExcel
            // 
            panelExcel.BorderStyle = BorderStyle.FixedSingle;
            panelExcel.Controls.Add(fieldExcel);
            panelExcel.Controls.Add(btnExcel);
            panelExcel.Dock = DockStyle.Top;
            panelExcel.Location = new Point(3, 23);
            panelExcel.Name = "panelExcel";
            panelExcel.Size = new Size(458, 32);
            panelExcel.TabIndex = 13;
            // 
            // fieldExcel
            // 
            fieldExcel.AutoEllipsis = true;
            fieldExcel.BackColor = Color.White;
            fieldExcel.Dock = DockStyle.Fill;
            fieldExcel.FlatStyle = FlatStyle.Flat;
            fieldExcel.Location = new Point(30, 0);
            fieldExcel.Name = "fieldExcel";
            fieldExcel.Size = new Size(426, 30);
            fieldExcel.TabIndex = 3;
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
            btnExcel.Margin = new Padding(4, 3, 4, 3);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(30, 30);
            btnExcel.TabIndex = 2;
            btnExcel.TabStop = false;
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.Click += BtnExcel_Click;
            // 
            // tableLayoutPanel1
            // 
            layoutSettings.ColumnCount = 1;
            layoutSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutSettings.Controls.Add(groupExcel, 0, 0);
            layoutSettings.Controls.Add(groupQuotes, 0, 3);
            layoutSettings.Controls.Add(groupSoundtracks, 0, 2);
            layoutSettings.Controls.Add(groupPosters, 0, 1);
            layoutSettings.Dock = DockStyle.Fill;
            layoutSettings.Location = new Point(0, 0);
            layoutSettings.Name = "tableLayoutPanel1";
            layoutSettings.RowCount = 4;
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            layoutSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            layoutSettings.Size = new Size(470, 250);
            layoutSettings.TabIndex = 14;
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
            groupPosters.ResumeLayout(false);
            panelPostersFolder.ResumeLayout(false);
            groupQuotes.ResumeLayout(false);
            panelQuotesFolder.ResumeLayout(false);
            groupSoundtracks.ResumeLayout(false);
            panelSoundtracksFolder.ResumeLayout(false);
            groupExcel.ResumeLayout(false);
            panelExcel.ResumeLayout(false);
            layoutSettings.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupPosters;
        private Panel panelPostersFolder;
        private Label fieldPostersFolder;
        private FontAwesome.Sharp.IconButton btnPostersFolder;
        private GroupBox groupQuotes;
        private Panel panelQuotesFolder;
        private Label fieldQuotesFolder;
        private FontAwesome.Sharp.IconButton btnQuotesFolder;
        private GroupBox groupSoundtracks;
        private Panel panelSoundtracksFolder;
        private Label fieldSoundtracksFolder;
        private FontAwesome.Sharp.IconButton btnSoundtracksFolder;
        private GroupBox groupExcel;
        private Panel panelExcel;
        private Label fieldExcel;
        private FontAwesome.Sharp.IconButton btnExcel;
        private TableLayoutPanel layoutSettings;
    }
}
