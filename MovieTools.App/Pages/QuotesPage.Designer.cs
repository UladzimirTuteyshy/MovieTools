namespace MovieTools.App.Pages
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
            tabQuotes = new TabControl();
            tabQuotesFiles = new TabPage();
            tabQuotesCreate = new TabPage();
            tabQuotes.SuspendLayout();
            SuspendLayout();
            // 
            // tabQuotes
            // 
            tabQuotes.Controls.Add(tabQuotesFiles);
            tabQuotes.Controls.Add(tabQuotesCreate);
            tabQuotes.Dock = DockStyle.Fill;
            tabQuotes.Location = new Point(0, 0);
            tabQuotes.Name = "tabQuotes";
            tabQuotes.SelectedIndex = 0;
            tabQuotes.Size = new Size(470, 250);
            tabQuotes.TabIndex = 0;
            tabQuotes.TabStop = false;
            tabQuotes.SelectedIndexChanged += TabQuotes_SelectedIndexChanged;
            // 
            // tabQuotesFiles
            // 
            tabQuotesFiles.Location = new Point(4, 30);
            tabQuotesFiles.Name = "tabQuotesFiles";
            tabQuotesFiles.Size = new Size(462, 216);
            tabQuotesFiles.TabIndex = 0;
            tabQuotesFiles.Text = "Files";
            tabQuotesFiles.UseVisualStyleBackColor = true;
            // 
            // tabQuotesCreate
            // 
            tabQuotesCreate.Location = new Point(4, 30);
            tabQuotesCreate.Name = "tabQuotesCreate";
            tabQuotesCreate.Size = new Size(462, 216);
            tabQuotesCreate.TabIndex = 1;
            tabQuotesCreate.Text = "Create";
            tabQuotesCreate.UseVisualStyleBackColor = true;
            // 
            // QuotesPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabQuotes);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "QuotesPage";
            Size = new Size(470, 250);
            tabQuotes.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabQuotes;
        private TabPage tabQuotesFiles;
        private TabPage tabQuotesCreate;
    }
}