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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tableFiles = new DataGridView();
            panelActions = new Panel();
            fieldStatus = new Label();
            btnApply = new FlatIconButton();
            btnAddFiles = new FlatIconButton();
            toolTipHints = new ToolTip(components);
            columnFile = new DataGridViewTextBoxColumn();
            columnCollection = new DataGridViewTextBoxColumn();
            columnId = new DataGridViewComboBoxColumn();
            columnNumber = new DataGridViewTextBoxColumn();
            columnNewName = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)tableFiles).BeginInit();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // tableFiles
            // 
            tableFiles.AllowUserToAddRows = false;
            tableFiles.AllowUserToResizeColumns = false;
            tableFiles.BackgroundColor = Color.White;
            tableFiles.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Lavender;
            dataGridViewCellStyle1.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tableFiles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tableFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableFiles.Columns.AddRange(new DataGridViewColumn[] { columnFile, columnCollection, columnId, columnNumber, columnNewName });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            tableFiles.DefaultCellStyle = dataGridViewCellStyle3;
            tableFiles.Dock = DockStyle.Fill;
            tableFiles.EnableHeadersVisualStyles = false;
            tableFiles.GridColor = Color.LightSteelBlue;
            tableFiles.Location = new Point(0, 0);
            tableFiles.Margin = new Padding(4, 3, 4, 3);
            tableFiles.MultiSelect = false;
            tableFiles.Name = "tableFiles";
            tableFiles.RowHeadersVisible = false;
            tableFiles.RowHeadersWidth = 51;
            tableFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableFiles.Size = new Size(470, 200);
            tableFiles.TabIndex = 0;
            tableFiles.CellValueChanged += TableFiles_CellValueChanged;
            tableFiles.CurrentCellDirtyStateChanged += TableFiles_CurrentCellDirtyStateChanged;
            tableFiles.EditingControlShowing += TableFiles_EditingControlShowing;
            // 
            // panelActions
            // 
            panelActions.Controls.Add(fieldStatus);
            panelActions.Controls.Add(btnApply);
            panelActions.Controls.Add(btnAddFiles);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 200);
            panelActions.Margin = new Padding(4, 3, 4, 3);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(470, 50);
            panelActions.TabIndex = 1;
            // 
            // fieldStatus
            // 
            fieldStatus.AutoEllipsis = true;
            fieldStatus.BackColor = Color.Gainsboro;
            fieldStatus.Dock = DockStyle.Fill;
            fieldStatus.Location = new Point(0, 0);
            fieldStatus.Margin = new Padding(4, 0, 4, 0);
            fieldStatus.Name = "fieldStatus";
            fieldStatus.Padding = new Padding(11, 0, 0, 0);
            fieldStatus.Size = new Size(370, 50);
            fieldStatus.TabIndex = 0;
            fieldStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnApply
            // 
            btnApply.Cursor = Cursors.Hand;
            btnApply.Dock = DockStyle.Right;
            btnApply.FlatAppearance.BorderSize = 0;
            btnApply.IconChar = FontAwesome.Sharp.IconChar.Check;
            btnApply.IconColor = Color.Black;
            btnApply.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnApply.IconSize = 25;
            btnApply.Location = new Point(370, 0);
            btnApply.Margin = new Padding(4, 3, 4, 3);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(50, 50);
            btnApply.TabIndex = 3;
            btnApply.TabStop = false;
            toolTipHints.SetToolTip(btnApply, "Apply");
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += BtnApply_Click;
            // 
            // btnAddFiles
            // 
            btnAddFiles.Cursor = Cursors.Hand;
            btnAddFiles.Dock = DockStyle.Right;
            btnAddFiles.FlatAppearance.BorderSize = 0;
            btnAddFiles.IconChar = FontAwesome.Sharp.IconChar.FileUpload;
            btnAddFiles.IconColor = Color.Black;
            btnAddFiles.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAddFiles.IconSize = 25;
            btnAddFiles.Location = new Point(420, 0);
            btnAddFiles.Margin = new Padding(4, 3, 4, 3);
            btnAddFiles.Name = "btnAddFiles";
            btnAddFiles.Size = new Size(50, 50);
            btnAddFiles.TabIndex = 2;
            btnAddFiles.TabStop = false;
            toolTipHints.SetToolTip(btnAddFiles, "Add files from another folder");
            btnAddFiles.UseVisualStyleBackColor = true;
            btnAddFiles.Click += BtnAddFiles_Click;
            // 
            // columnFile
            // 
            columnFile.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnFile.HeaderText = "File";
            columnFile.MinimumWidth = 6;
            columnFile.Name = "columnFile";
            columnFile.ReadOnly = true;
            columnFile.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnCollection
            // 
            columnCollection.HeaderText = "Collection";
            columnCollection.MinimumWidth = 6;
            columnCollection.Name = "columnCollection";
            columnCollection.ReadOnly = true;
            columnCollection.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnCollection.Width = 110;
            // 
            // columnId
            // 
            columnId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnId.HeaderText = "Id";
            columnId.MinimumWidth = 6;
            columnId.Name = "columnId";
            columnId.Resizable = DataGridViewTriState.True;
            // 
            // columnNumber
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnNumber.DefaultCellStyle = dataGridViewCellStyle2;
            columnNumber.HeaderText = "#";
            columnNumber.MinimumWidth = 6;
            columnNumber.Name = "columnNumber";
            columnNumber.ReadOnly = true;
            columnNumber.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnNumber.Width = 60;
            // 
            // columnNewName
            // 
            columnNewName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnNewName.HeaderText = "New name";
            columnNewName.MinimumWidth = 6;
            columnNewName.Name = "columnNewName";
            columnNewName.ReadOnly = true;
            columnNewName.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            Size = new Size(470, 250);
            ((System.ComponentModel.ISupportInitialize)tableFiles).EndInit();
            panelActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView tableFiles;
        private Panel panelActions;
        private FlatIconButton btnApply;
        private FlatIconButton btnAddFiles;
        private Label fieldStatus;
        private ToolTip toolTipHints;
        private DataGridViewTextBoxColumn columnFile;
        private DataGridViewTextBoxColumn columnCollection;
        private DataGridViewComboBoxColumn columnId;
        private DataGridViewTextBoxColumn columnNumber;
        private DataGridViewTextBoxColumn columnNewName;
    }
}
