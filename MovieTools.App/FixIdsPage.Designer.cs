namespace MovieTools.App
{
    partial class FixIdsPage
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
            tableFixes = new DataGridView();
            columnApply = new DataGridViewCheckBoxColumn();
            columnCollection = new DataGridViewTextBoxColumn();
            columnOld = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)tableFixes).BeginInit();
            SuspendLayout();
            // 
            // tableFixes
            // 
            tableFixes.AllowUserToAddRows = false;
            tableFixes.AllowUserToDeleteRows = false;
            tableFixes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableFixes.Columns.AddRange(new DataGridViewColumn[] { columnApply, columnCollection, columnOld });
            tableFixes.Dock = DockStyle.Fill;
            tableFixes.Location = new Point(0, 0);
            tableFixes.MultiSelect = false;
            tableFixes.Name = "tableFixes";
            tableFixes.RowHeadersVisible = false;
            tableFixes.RowHeadersWidth = 51;
            tableFixes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableFixes.Size = new Size(421, 339);
            tableFixes.TabIndex = 0;
            // 
            // columnApply
            // 
            columnApply.HeaderText = "Apply";
            columnApply.MinimumWidth = 6;
            columnApply.Name = "columnApply";
            columnApply.Width = 125;
            // 
            // columnCollection
            // 
            columnCollection.HeaderText = "Collection";
            columnCollection.MinimumWidth = 6;
            columnCollection.Name = "columnCollection";
            columnCollection.Width = 125;
            // 
            // columnOld
            // 
            columnOld.HeaderText = "Current Name";
            columnOld.MinimumWidth = 6;
            columnOld.Name = "columnOld";
            columnOld.Width = 125;
            // 
            // FixIdsPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableFixes);
            Name = "FixIdsPage";
            Size = new Size(421, 339);
            ((System.ComponentModel.ISupportInitialize)tableFixes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView tableFixes;
        private DataGridViewCheckBoxColumn columnApply;
        private DataGridViewTextBoxColumn columnCollection;
        private DataGridViewTextBoxColumn columnOld;
    }
}
