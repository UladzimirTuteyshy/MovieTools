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
            btnSoundtracksCreate = new FontAwesome.Sharp.IconButton();
            fieldSoundtracksQueueCount = new Label();
            listSoundtracksQueue = new ListBox();
            btnSoundtracksAdd = new FontAwesome.Sharp.IconButton();
            comboSoundtracksIds = new ComboBox();
            checkSoundtracksAll = new CheckBox();
            SuspendLayout();
            // 
            // btnSoundtracksCreate
            // 
            btnSoundtracksCreate.IconChar = FontAwesome.Sharp.IconChar.None;
            btnSoundtracksCreate.IconColor = Color.Black;
            btnSoundtracksCreate.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSoundtracksCreate.Location = new Point(221, 54);
            btnSoundtracksCreate.Name = "btnSoundtracksCreate";
            btnSoundtracksCreate.Size = new Size(94, 29);
            btnSoundtracksCreate.TabIndex = 19;
            btnSoundtracksCreate.TabStop = false;
            btnSoundtracksCreate.Text = "iconButton1";
            btnSoundtracksCreate.UseVisualStyleBackColor = true;
            // 
            // fieldSoundtracksQueueCount
            // 
            fieldSoundtracksQueueCount.AutoSize = true;
            fieldSoundtracksQueueCount.Location = new Point(73, 149);
            fieldSoundtracksQueueCount.Name = "fieldSoundtracksQueueCount";
            fieldSoundtracksQueueCount.Size = new Size(62, 21);
            fieldSoundtracksQueueCount.TabIndex = 18;
            fieldSoundtracksQueueCount.Text = "label1";
            // 
            // listSoundtracksQueue
            // 
            listSoundtracksQueue.FormattingEnabled = true;
            listSoundtracksQueue.Location = new Point(257, 126);
            listSoundtracksQueue.Name = "listSoundtracksQueue";
            listSoundtracksQueue.Size = new Size(150, 109);
            listSoundtracksQueue.TabIndex = 17;
            // 
            // btnSoundtracksAdd
            // 
            btnSoundtracksAdd.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            btnSoundtracksAdd.IconColor = Color.Black;
            btnSoundtracksAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSoundtracksAdd.IconSize = 30;
            btnSoundtracksAdd.Location = new Point(358, 67);
            btnSoundtracksAdd.Name = "btnSoundtracksAdd";
            btnSoundtracksAdd.Size = new Size(94, 29);
            btnSoundtracksAdd.TabIndex = 16;
            btnSoundtracksAdd.TabStop = false;
            btnSoundtracksAdd.Text = "iconButton1";
            btnSoundtracksAdd.UseVisualStyleBackColor = true;
            // 
            // comboSoundtracksIds
            // 
            comboSoundtracksIds.FormattingEnabled = true;
            comboSoundtracksIds.Location = new Point(29, 85);
            comboSoundtracksIds.Name = "comboSoundtracksIds";
            comboSoundtracksIds.Size = new Size(151, 29);
            comboSoundtracksIds.TabIndex = 15;
            comboSoundtracksIds.TabStop = false;
            // 
            // checkSoundtracksAll
            // 
            checkSoundtracksAll.AutoSize = true;
            checkSoundtracksAll.Location = new Point(29, 54);
            checkSoundtracksAll.Name = "checkSoundtracksAll";
            checkSoundtracksAll.Size = new Size(126, 25);
            checkSoundtracksAll.TabIndex = 14;
            checkSoundtracksAll.TabStop = false;
            checkSoundtracksAll.Text = "checkBox1";
            checkSoundtracksAll.UseVisualStyleBackColor = true;
            // 
            // SoundtracksPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnSoundtracksCreate);
            Controls.Add(fieldSoundtracksQueueCount);
            Controls.Add(listSoundtracksQueue);
            Controls.Add(btnSoundtracksAdd);
            Controls.Add(comboSoundtracksIds);
            Controls.Add(checkSoundtracksAll);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SoundtracksPage";
            Size = new Size(470, 250);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FontAwesome.Sharp.IconButton btnSoundtracksCreate;
        private Label fieldSoundtracksQueueCount;
        private ListBox listSoundtracksQueue;
        private FontAwesome.Sharp.IconButton btnSoundtracksAdd;
        private ComboBox comboSoundtracksIds;
        private CheckBox checkSoundtracksAll;
    }
}
