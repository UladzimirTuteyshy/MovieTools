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
            groupBox1 = new GroupBox();
            panelPostersFolder = new Panel();
            fieldPostersFolder = new Label();
            btnPostersFolder = new FontAwesome.Sharp.IconButton();
            groupBox2 = new GroupBox();
            panelQuotesFolder = new Panel();
            fieldQuotesFolder = new Label();
            btnQuotesFolder = new FontAwesome.Sharp.IconButton();
            groupBox3 = new GroupBox();
            panelSoundtracksFolder = new Panel();
            fieldSoundtracksFolder = new Label();
            btnSoundtracksFolder = new FontAwesome.Sharp.IconButton();
            groupBox4 = new GroupBox();
            panelExcel = new Panel();
            fieldExcel = new Label();
            btnExcel = new FontAwesome.Sharp.IconButton();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox1.SuspendLayout();
            panelPostersFolder.SuspendLayout();
            groupBox2.SuspendLayout();
            panelQuotesFolder.SuspendLayout();
            groupBox3.SuspendLayout();
            panelSoundtracksFolder.SuspendLayout();
            groupBox4.SuspendLayout();
            panelExcel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panelPostersFolder);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(4, 65);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(462, 56);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Posters";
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
            groupBox2.Controls.Add(panelQuotesFolder);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(3, 189);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(464, 58);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Quotes";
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
            groupBox3.Controls.Add(panelSoundtracksFolder);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(3, 127);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(464, 56);
            groupBox3.TabIndex = 11;
            groupBox3.TabStop = false;
            groupBox3.Text = "Soundtracks";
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
            groupBox4.Controls.Add(panelExcel);
            groupBox4.Dock = DockStyle.Fill;
            groupBox4.Location = new Point(3, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(464, 56);
            groupBox4.TabIndex = 13;
            groupBox4.TabStop = false;
            groupBox4.Text = "Excel";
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
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(groupBox4, 0, 0);
            tableLayoutPanel1.Controls.Add(groupBox2, 0, 3);
            tableLayoutPanel1.Controls.Add(groupBox3, 0, 2);
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(470, 250);
            tableLayoutPanel1.TabIndex = 14;
            // 
            // SettingsPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SettingsPage";
            Size = new Size(470, 250);
            groupBox1.ResumeLayout(false);
            panelPostersFolder.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            panelQuotesFolder.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            panelSoundtracksFolder.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            panelExcel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Panel panelPostersFolder;
        private Label fieldPostersFolder;
        private FontAwesome.Sharp.IconButton btnPostersFolder;
        private GroupBox groupBox2;
        private Panel panelQuotesFolder;
        private Label fieldQuotesFolder;
        private FontAwesome.Sharp.IconButton btnQuotesFolder;
        private GroupBox groupBox3;
        private Panel panelSoundtracksFolder;
        private Label fieldSoundtracksFolder;
        private FontAwesome.Sharp.IconButton btnSoundtracksFolder;
        private GroupBox groupBox4;
        private Panel panelExcel;
        private Label fieldExcel;
        private FontAwesome.Sharp.IconButton btnExcel;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
