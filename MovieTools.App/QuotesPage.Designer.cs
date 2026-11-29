namespace MovieTools.App
{
    partial class QuotesPage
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
            checkQuotesAll = new CheckBox();
            comboQuotesIds = new ComboBox();
            btnQuotesAdd = new FontAwesome.Sharp.IconButton();
            listQuotesQueue = new ListBox();
            fieldQuotesQueueCount = new Label();
            btnQuotesCreate = new FontAwesome.Sharp.IconButton();
            SuspendLayout();
            // 
            // checkQuotesAll
            // 
            checkQuotesAll.AutoSize = true;
            checkQuotesAll.Location = new Point(18, 54);
            checkQuotesAll.Name = "checkQuotesAll";
            checkQuotesAll.Size = new Size(126, 25);
            checkQuotesAll.TabIndex = 8;
            checkQuotesAll.TabStop = false;
            checkQuotesAll.Text = "checkBox1";
            checkQuotesAll.UseVisualStyleBackColor = true;
            // 
            // comboQuotesIds
            // 
            comboQuotesIds.FormattingEnabled = true;
            comboQuotesIds.Location = new Point(18, 85);
            comboQuotesIds.Name = "comboQuotesIds";
            comboQuotesIds.Size = new Size(151, 29);
            comboQuotesIds.TabIndex = 9;
            comboQuotesIds.TabStop = false;
            // 
            // btnQuotesAdd
            // 
            btnQuotesAdd.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            btnQuotesAdd.IconColor = Color.Black;
            btnQuotesAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesAdd.IconSize = 30;
            btnQuotesAdd.Location = new Point(347, 67);
            btnQuotesAdd.Name = "btnQuotesAdd";
            btnQuotesAdd.Size = new Size(94, 29);
            btnQuotesAdd.TabIndex = 10;
            btnQuotesAdd.TabStop = false;
            btnQuotesAdd.UseVisualStyleBackColor = true;
            // 
            // listQuotesQueue
            // 
            listQuotesQueue.FormattingEnabled = true;
            listQuotesQueue.Location = new Point(175, 89);
            listQuotesQueue.Name = "listQuotesQueue";
            listQuotesQueue.Size = new Size(150, 109);
            listQuotesQueue.TabIndex = 11;
            // 
            // fieldQuotesQueueCount
            // 
            fieldQuotesQueueCount.AutoSize = true;
            fieldQuotesQueueCount.Location = new Point(62, 149);
            fieldQuotesQueueCount.Name = "fieldQuotesQueueCount";
            fieldQuotesQueueCount.Size = new Size(62, 21);
            fieldQuotesQueueCount.TabIndex = 12;
            fieldQuotesQueueCount.Text = "label1";
            // 
            // btnQuotesCreate
            // 
            btnQuotesCreate.IconChar = FontAwesome.Sharp.IconChar.None;
            btnQuotesCreate.IconColor = Color.Black;
            btnQuotesCreate.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesCreate.Location = new Point(210, 54);
            btnQuotesCreate.Name = "btnQuotesCreate";
            btnQuotesCreate.Size = new Size(94, 29);
            btnQuotesCreate.TabIndex = 13;
            btnQuotesCreate.TabStop = false;
            btnQuotesCreate.UseVisualStyleBackColor = true;
            // 
            // QuotesPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnQuotesCreate);
            Controls.Add(fieldQuotesQueueCount);
            Controls.Add(listQuotesQueue);
            Controls.Add(btnQuotesAdd);
            Controls.Add(comboQuotesIds);
            Controls.Add(checkQuotesAll);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "QuotesPage";
            Size = new Size(470, 250);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private CheckBox checkQuotesAll;
        private ComboBox comboQuotesIds;
        private FontAwesome.Sharp.IconButton btnQuotesAdd;
        private ListBox listQuotesQueue;
        private Label fieldQuotesQueueCount;
        private FontAwesome.Sharp.IconButton btnQuotesCreate;
    }
}
