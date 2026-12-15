using MovieTools.App.Controls;

namespace MovieTools.App
{
    partial class FileListPanel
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            fieldFilter = new TextBox();
            tableFiles = new DataGridView();
            columnId = new DataGridViewTextBoxColumn();
            columnCount = new DataGridViewTextBoxColumn();
            panelStatus = new TableLayoutPanel();
            fieldCount = new Label();
            btnOpen = new FlatIconButton();
            btnDelete = new FlatIconButton();
            toolTipHints = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)tableFiles).BeginInit();
            panelStatus.SuspendLayout();
            SuspendLayout();
            // 
            // fieldFilter
            // 
            fieldFilter.BorderStyle = BorderStyle.FixedSingle;
            fieldFilter.Dock = DockStyle.Top;
            fieldFilter.Location = new Point(0, 0);
            fieldFilter.Name = "fieldFilter";
            fieldFilter.PlaceholderText = "Filter";
            fieldFilter.Size = new Size(470, 29);
            fieldFilter.TabIndex = 0;
            fieldFilter.TabStop = false;
            fieldFilter.TextChanged += FieldFilter_TextChanged;
            fieldFilter.KeyDown += FieldFilter_KeyDown;
            // 
            // tableFiles
            // 
            tableFiles.AllowUserToAddRows = false;
            tableFiles.AllowUserToDeleteRows = false;
            tableFiles.AllowUserToResizeColumns = false;
            tableFiles.AllowUserToResizeRows = false;
            tableFiles.BackgroundColor = Color.White;
            tableFiles.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Lavender;
            dataGridViewCellStyle1.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.Thistle;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tableFiles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tableFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableFiles.Columns.AddRange(new DataGridViewColumn[] { columnId, columnCount });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tableFiles.DefaultCellStyle = dataGridViewCellStyle2;
            tableFiles.Dock = DockStyle.Fill;
            tableFiles.EnableHeadersVisualStyles = false;
            tableFiles.GridColor = Color.LightSteelBlue;
            tableFiles.Location = new Point(0, 29);
            tableFiles.MultiSelect = false;
            tableFiles.Name = "tableFiles";
            tableFiles.ReadOnly = true;
            tableFiles.RowHeadersVisible = false;
            tableFiles.RowHeadersWidth = 51;
            tableFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableFiles.Size = new Size(470, 191);
            tableFiles.TabIndex = 1;
            tableFiles.TabStop = false;
            tableFiles.VirtualMode = true;
            tableFiles.CellDoubleClick += TableFiles_CellDoubleClick;
            tableFiles.CellValueNeeded += TableFiles_CellValueNeeded;
            tableFiles.ColumnHeaderMouseClick += TableFiles_ColumnHeaderMouseClick;
            tableFiles.SelectionChanged += TableFiles_SelectionChanged;
            tableFiles.KeyDown += TableFiles_KeyDown;
            // 
            // columnId
            // 
            columnId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnId.HeaderText = "Id";
            columnId.MinimumWidth = 6;
            columnId.Name = "columnId";
            columnId.ReadOnly = true;
            columnId.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // columnCount
            // 
            columnCount.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnCount.DefaultCellStyle = dataGridViewCellStyle3;
            columnCount.HeaderText = "Count";
            columnCount.MinimumWidth = 6;
            columnCount.Name = "columnCount";
            columnCount.ReadOnly = true;
            columnCount.SortMode = DataGridViewColumnSortMode.Programmatic;
            columnCount.Width = 80;
            // 
            // panelStatus
            // 
            panelStatus.BackColor = Color.Gainsboro;
            panelStatus.ColumnCount = 3;
            panelStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelStatus.Controls.Add(fieldCount, 0, 0);
            panelStatus.Controls.Add(btnOpen, 1, 0);
            panelStatus.Controls.Add(btnDelete, 2, 0);
            panelStatus.Dock = DockStyle.Bottom;
            panelStatus.Location = new Point(0, 220);
            panelStatus.Name = "panelStatus";
            panelStatus.RowCount = 1;
            panelStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelStatus.Size = new Size(470, 30);
            panelStatus.TabIndex = 2;
            // 
            // fieldCount
            // 
            fieldCount.AutoEllipsis = true;
            fieldCount.Dock = DockStyle.Fill;
            fieldCount.Location = new Point(3, 0);
            fieldCount.Name = "fieldCount";
            fieldCount.Size = new Size(384, 30);
            fieldCount.TabIndex = 0;
            fieldCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.Gainsboro;
            btnOpen.Cursor = Cursors.Hand;
            btnOpen.Dock = DockStyle.Fill;
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.IconChar = FontAwesome.Sharp.IconChar.ArrowUpRightFromSquare;
            btnOpen.IconColor = Color.Black;
            btnOpen.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnOpen.IconSize = 22;
            btnOpen.Location = new Point(392, 2);
            btnOpen.Margin = new Padding(2);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(36, 26);
            btnOpen.TabIndex = 1;
            btnOpen.TabStop = false;
            toolTipHints.SetToolTip(btnOpen, "Open the file in its program");
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += BtnOpen_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Gainsboro;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.IconChar = FontAwesome.Sharp.IconChar.FileCircleXmark;
            btnDelete.IconColor = Color.Black;
            btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDelete.IconSize = 22;
            btnDelete.Location = new Point(432, 2);
            btnDelete.Margin = new Padding(2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(36, 26);
            btnDelete.TabIndex = 2;
            btnDelete.TabStop = false;
            toolTipHints.SetToolTip(btnDelete, "Move the file to the Recycle Bin");
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // FileListPanel
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableFiles);
            Controls.Add(fieldFilter);
            Controls.Add(panelStatus);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FileListPanel";
            Size = new Size(470, 250);
            ((System.ComponentModel.ISupportInitialize)tableFiles).EndInit();
            panelStatus.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox fieldFilter;
        private DataGridView tableFiles;
        private DataGridViewTextBoxColumn columnId;
        private DataGridViewTextBoxColumn columnCount;
        private TableLayoutPanel panelStatus;
        private Label fieldCount;
        private FlatIconButton btnOpen;
        private FlatIconButton btnDelete;
        private ToolTip toolTipHints;
    }
}