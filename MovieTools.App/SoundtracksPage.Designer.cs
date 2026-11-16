namespace MovieTools.App
{
    partial class SoundtracksPage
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
            panelSoundtracksFolder = new Panel();
            fieldSoundtracksFolder = new Label();
            btnSoundtracksFolder = new FontAwesome.Sharp.IconButton();
            panelSoundtracksFolder.SuspendLayout();
            SuspendLayout();
            // 
            // panelSoundtracksFolder
            // 
            panelSoundtracksFolder.Controls.Add(fieldSoundtracksFolder);
            panelSoundtracksFolder.Controls.Add(btnSoundtracksFolder);
            panelSoundtracksFolder.Dock = DockStyle.Top;
            panelSoundtracksFolder.Location = new Point(0, 0);
            panelSoundtracksFolder.Name = "panelSoundtracksFolder";
            panelSoundtracksFolder.Size = new Size(400, 30);
            panelSoundtracksFolder.TabIndex = 6;
            // 
            // fieldSoundtracksFolder
            // 
            fieldSoundtracksFolder.AutoEllipsis = true;
            fieldSoundtracksFolder.BorderStyle = BorderStyle.FixedSingle;
            fieldSoundtracksFolder.Dock = DockStyle.Fill;
            fieldSoundtracksFolder.FlatStyle = FlatStyle.Flat;
            fieldSoundtracksFolder.Location = new Point(30, 0);
            fieldSoundtracksFolder.Name = "fieldSoundtracksFolder";
            fieldSoundtracksFolder.Size = new Size(370, 30);
            fieldSoundtracksFolder.TabIndex = 2;
            fieldSoundtracksFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSoundtracksFolder
            // 
            btnSoundtracksFolder.Dock = DockStyle.Left;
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
            btnSoundtracksFolder.UseVisualStyleBackColor = true;
            // 
            // SoundtracksPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelSoundtracksFolder);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SoundtracksPage";
            Size = new Size(400, 300);
            panelSoundtracksFolder.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSoundtracksFolder;
        private Label fieldSoundtracksFolder;
        private FontAwesome.Sharp.IconButton btnSoundtracksFolder;
    }
}
