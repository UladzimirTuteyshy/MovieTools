namespace MovieTools.App
{
    partial class UnsortedPage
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
            tableFiles = new DataGridView();
            columnFile = new DataGridViewTextBoxColumn();
            panelActions = new Panel();
            btnApply = new FlatIconButton();
            btnAddFiles = new FlatIconButton();
            fieldStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)tableFiles).BeginInit();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // tableFiles
            // 
            tableFiles.AllowUserToAddRows = false;
            tableFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableFiles.Columns.AddRange(new DataGridViewColumn[] { columnFile });
            tableFiles.Dock = DockStyle.Fill;
            tableFiles.Location = new Point(0, 0);
            tableFiles.Margin = new Padding(4, 3, 4, 3);
            tableFiles.Name = "tableFiles";
            tableFiles.RowHeadersWidth = 51;
            tableFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableFiles.Size = new Size(504, 288);
            tableFiles.TabIndex = 0;
            tableFiles.CellValueChanged += TableFiles_CellValueChanged;
            tableFiles.CurrentCellDirtyStateChanged += TableFiles_CurrentCellDirtyStateChanged;
            tableFiles.EditingControlShowing += TableFiles_EditingControlShowing;
            // 
            // columnFile
            // 
            columnFile.HeaderText = "File";
            columnFile.MinimumWidth = 6;
            columnFile.Name = "columnFile";
            columnFile.ReadOnly = true;
            columnFile.Width = 125;
            // 
            // panelActions
            // 
            panelActions.Controls.Add(fieldStatus);
            panelActions.Controls.Add(btnApply);
            panelActions.Controls.Add(btnAddFiles);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 288);
            panelActions.Margin = new Padding(4, 3, 4, 3);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(504, 52);
            panelActions.TabIndex = 1;
            // 
            // btnApply
            // 
            btnApply.Cursor = Cursors.Hand;
            btnApply.Dock = DockStyle.Right;
            btnApply.IconChar = FontAwesome.Sharp.IconChar.Check;
            btnApply.IconColor = Color.Black;
            btnApply.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnApply.IconSize = 25;
            btnApply.Location = new Point(350, 0);
            btnApply.Margin = new Padding(4, 3, 4, 3);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(77, 52);
            btnApply.TabIndex = 3;
            btnApply.TabStop = false;
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += BtnApply_Click;
            // 
            // btnAddFiles
            // 
            btnAddFiles.Cursor = Cursors.Hand;
            btnAddFiles.Dock = DockStyle.Right;
            btnAddFiles.IconChar = FontAwesome.Sharp.IconChar.FileUpload;
            btnAddFiles.IconColor = Color.Black;
            btnAddFiles.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAddFiles.IconSize = 25;
            btnAddFiles.Location = new Point(427, 0);
            btnAddFiles.Margin = new Padding(4, 3, 4, 3);
            btnAddFiles.Name = "btnAddFiles";
            btnAddFiles.Size = new Size(77, 52);
            btnAddFiles.TabIndex = 2;
            btnAddFiles.TabStop = false;
            btnAddFiles.UseVisualStyleBackColor = true;
            btnAddFiles.Click += BtnAddFiles_Click;
            // 
            // fieldStatus
            // 
            fieldStatus.Dock = DockStyle.Fill;
            fieldStatus.Location = new Point(0, 0);
            fieldStatus.Margin = new Padding(4, 0, 4, 0);
            fieldStatus.Name = "fieldStatus";
            fieldStatus.Size = new Size(350, 52);
            fieldStatus.TabIndex = 0;
            fieldStatus.Text = "label1";
            fieldStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UnsortedPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableFiles);
            Controls.Add(panelActions);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "UnsortedPage";
            Size = new Size(504, 340);
            ((System.ComponentModel.ISupportInitialize)tableFiles).EndInit();
            panelActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView tableFiles;
        private DataGridViewTextBoxColumn columnFile;
        private Panel panelActions;
        private FlatIconButton btnApply;
        private FlatIconButton btnAddFiles;
        private Label fieldStatus;
    }
}
