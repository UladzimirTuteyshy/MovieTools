namespace MovieTools.App
{
    partial class PostersPage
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelPostersFolder = new Panel();
            fieldPostersFolder = new Label();
            btnPostersFolder = new FontAwesome.Sharp.IconButton();
            panelPostersSplitTop = new Panel();
            panelStatistics = new TableLayoutPanel();
            fieldPostersCount = new Label();
            fieldPostersIssues = new Label();
            panelPostersSplitBottom = new Panel();
            groupPosterSize = new GroupBox();
            comboProportions = new ComboBox();
            checkProportion = new CheckBox();
            panelSizeFields = new TableLayoutPanel();
            fieldPostersHeight = new TextBox();
            fieldPostersWidth = new TextBox();
            panelPostersButtons = new TableLayoutPanel();
            btnReorder = new FontAwesome.Sharp.IconButton();
            btnUndo = new FontAwesome.Sharp.IconButton();
            btnNormalize = new FontAwesome.Sharp.IconButton();
            btnClear = new FontAwesome.Sharp.IconButton();
            tableRenamePosters = new DataGridView();
            columnFrom = new DataGridViewTextBoxColumn();
            columnTo = new DataGridViewTextBoxColumn();
            toolTipHints = new ToolTip(components);
            timerSizeScan = new System.Windows.Forms.Timer(components);
            panelPostersFolder.SuspendLayout();
            panelStatistics.SuspendLayout();
            groupPosterSize.SuspendLayout();
            panelSizeFields.SuspendLayout();
            panelPostersButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tableRenamePosters).BeginInit();
            SuspendLayout();
            // 
            // panelPostersFolder
            // 
            panelPostersFolder.Controls.Add(fieldPostersFolder);
            panelPostersFolder.Controls.Add(btnPostersFolder);
            panelPostersFolder.Dock = DockStyle.Top;
            panelPostersFolder.Location = new Point(0, 0);
            panelPostersFolder.Name = "panelPostersFolder";
            panelPostersFolder.Size = new Size(400, 30);
            panelPostersFolder.TabIndex = 5;
            // 
            // fieldPostersFolder
            // 
            fieldPostersFolder.AutoEllipsis = true;
            fieldPostersFolder.BorderStyle = BorderStyle.FixedSingle;
            fieldPostersFolder.Dock = DockStyle.Fill;
            fieldPostersFolder.FlatStyle = FlatStyle.Flat;
            fieldPostersFolder.Location = new Point(30, 0);
            fieldPostersFolder.Name = "fieldPostersFolder";
            fieldPostersFolder.Size = new Size(370, 30);
            fieldPostersFolder.TabIndex = 2;
            fieldPostersFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPostersFolder
            // 
            btnPostersFolder.Dock = DockStyle.Left;
            btnPostersFolder.FlatStyle = FlatStyle.Flat;
            btnPostersFolder.IconChar = FontAwesome.Sharp.IconChar.FolderBlank;
            btnPostersFolder.IconColor = Color.Black;
            btnPostersFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPostersFolder.IconSize = 25;
            btnPostersFolder.Location = new Point(0, 0);
            btnPostersFolder.Margin = new Padding(4, 3, 4, 3);
            btnPostersFolder.Name = "btnPostersFolder";
            btnPostersFolder.Size = new Size(30, 30);
            btnPostersFolder.TabIndex = 1;
            toolTipHints.SetToolTip(btnPostersFolder, "Choose the posters folder");
            btnPostersFolder.UseVisualStyleBackColor = true;
            btnPostersFolder.Click += BtnPostersFolder_Click;
            // 
            // panelPostersSplitTop
            // 
            panelPostersSplitTop.BackColor = Color.FromArgb(64, 64, 64);
            panelPostersSplitTop.Dock = DockStyle.Top;
            panelPostersSplitTop.Location = new Point(0, 30);
            panelPostersSplitTop.Name = "panelPostersSplitTop";
            panelPostersSplitTop.Size = new Size(400, 7);
            panelPostersSplitTop.TabIndex = 7;
            // 
            // panelStatistics
            // 
            panelStatistics.ColumnCount = 2;
            panelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelStatistics.Controls.Add(fieldPostersCount, 0, 0);
            panelStatistics.Controls.Add(fieldPostersIssues, 1, 0);
            panelStatistics.Dock = DockStyle.Bottom;
            panelStatistics.Location = new Point(0, 275);
            panelStatistics.Name = "panelStatistics";
            panelStatistics.RowCount = 1;
            panelStatistics.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelStatistics.Size = new Size(400, 25);
            panelStatistics.TabIndex = 8;
            // 
            // fieldPostersCount
            // 
            fieldPostersCount.AutoEllipsis = true;
            fieldPostersCount.Dock = DockStyle.Fill;
            fieldPostersCount.Location = new Point(3, 0);
            fieldPostersCount.Name = "fieldPostersCount";
            fieldPostersCount.Size = new Size(194, 25);
            fieldPostersCount.TabIndex = 0;
            fieldPostersCount.Text = "Posters: ";
            fieldPostersCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldPostersIssues
            // 
            fieldPostersIssues.AutoEllipsis = true;
            fieldPostersIssues.Dock = DockStyle.Fill;
            fieldPostersIssues.Location = new Point(203, 0);
            fieldPostersIssues.Name = "fieldPostersIssues";
            fieldPostersIssues.Size = new Size(194, 25);
            fieldPostersIssues.TabIndex = 1;
            fieldPostersIssues.Text = "To fix: ";
            fieldPostersIssues.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelPostersSplitBottom
            // 
            panelPostersSplitBottom.BackColor = Color.FromArgb(64, 64, 64);
            panelPostersSplitBottom.Dock = DockStyle.Bottom;
            panelPostersSplitBottom.Location = new Point(0, 268);
            panelPostersSplitBottom.Name = "panelPostersSplitBottom";
            panelPostersSplitBottom.Size = new Size(400, 7);
            panelPostersSplitBottom.TabIndex = 13;
            // 
            // groupPosterSize
            // 
            groupPosterSize.Controls.Add(comboProportions);
            groupPosterSize.Controls.Add(checkProportion);
            groupPosterSize.Controls.Add(panelSizeFields);
            groupPosterSize.Dock = DockStyle.Left;
            groupPosterSize.FlatStyle = FlatStyle.Flat;
            groupPosterSize.Location = new Point(0, 37);
            groupPosterSize.Name = "groupPosterSize";
            groupPosterSize.Size = new Size(151, 231);
            groupPosterSize.TabIndex = 14;
            groupPosterSize.TabStop = false;
            groupPosterSize.Text = "Size, px";
            // 
            // comboProportions
            // 
            comboProportions.Dock = DockStyle.Fill;
            comboProportions.DropDownStyle = ComboBoxStyle.DropDownList;
            comboProportions.FormattingEnabled = true;
            comboProportions.Items.AddRange(new object[] { "2:3", "3:4", "1:1", "4:5", "16:9" });
            comboProportions.Location = new Point(3, 81);
            comboProportions.Name = "comboProportions";
            comboProportions.Size = new Size(145, 29);
            comboProportions.TabIndex = 3;
            comboProportions.SelectedIndexChanged += ComboProportions_SelectedIndexChanged;
            // 
            // checkProportion
            // 
            checkProportion.Dock = DockStyle.Top;
            checkProportion.Location = new Point(3, 53);
            checkProportion.Name = "checkProportion";
            checkProportion.Size = new Size(145, 28);
            checkProportion.TabIndex = 2;
            checkProportion.Text = "Proportion";
            checkProportion.UseVisualStyleBackColor = true;
            checkProportion.CheckedChanged += CheckProportion_CheckedChanged;
            // 
            // panelSizeFields
            // 
            panelSizeFields.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            panelSizeFields.ColumnCount = 2;
            panelSizeFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelSizeFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelSizeFields.Controls.Add(fieldPostersHeight, 1, 0);
            panelSizeFields.Controls.Add(fieldPostersWidth, 0, 0);
            panelSizeFields.Dock = DockStyle.Top;
            panelSizeFields.Location = new Point(3, 23);
            panelSizeFields.Name = "panelSizeFields";
            panelSizeFields.RowCount = 1;
            panelSizeFields.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelSizeFields.Size = new Size(145, 30);
            panelSizeFields.TabIndex = 1;
            // 
            // fieldPostersHeight
            // 
            fieldPostersHeight.BorderStyle = BorderStyle.None;
            fieldPostersHeight.Dock = DockStyle.Top;
            fieldPostersHeight.Location = new Point(76, 4);
            fieldPostersHeight.Name = "fieldPostersHeight";
            fieldPostersHeight.PlaceholderText = "Height";
            fieldPostersHeight.Size = new Size(65, 20);
            fieldPostersHeight.TabIndex = 2;
            fieldPostersHeight.TextChanged += FieldPostersHeight_TextChanged;
            fieldPostersHeight.KeyPress += FieldPostersHeight_KeyPress;
            // 
            // fieldPostersWidth
            // 
            fieldPostersWidth.BorderStyle = BorderStyle.None;
            fieldPostersWidth.Dock = DockStyle.Top;
            fieldPostersWidth.Location = new Point(4, 4);
            fieldPostersWidth.Name = "fieldPostersWidth";
            fieldPostersWidth.PlaceholderText = "Width";
            fieldPostersWidth.Size = new Size(65, 20);
            fieldPostersWidth.TabIndex = 1;
            fieldPostersWidth.TextChanged += FieldPostersWidth_TextChanged;
            fieldPostersWidth.KeyPress += FieldPostersWidth_KeyPress;
            // 
            // panelPostersButtons
            // 
            panelPostersButtons.ColumnCount = 1;
            panelPostersButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelPostersButtons.Controls.Add(btnReorder, 0, 0);
            panelPostersButtons.Controls.Add(btnUndo, 0, 1);
            panelPostersButtons.Controls.Add(btnNormalize, 0, 2);
            panelPostersButtons.Controls.Add(btnClear, 0, 3);
            panelPostersButtons.Dock = DockStyle.Right;
            panelPostersButtons.Location = new Point(340, 37);
            panelPostersButtons.Name = "panelPostersButtons";
            panelPostersButtons.RowCount = 4;
            panelPostersButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            panelPostersButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            panelPostersButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            panelPostersButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            panelPostersButtons.Size = new Size(60, 231);
            panelPostersButtons.TabIndex = 15;
            // 
            // btnReorder
            // 
            btnReorder.Dock = DockStyle.Fill;
            btnReorder.FlatStyle = FlatStyle.Flat;
            btnReorder.IconChar = FontAwesome.Sharp.IconChar.ArrowRightArrowLeft;
            btnReorder.IconColor = Color.Black;
            btnReorder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnReorder.IconSize = 30;
            btnReorder.Location = new Point(4, 3);
            btnReorder.Margin = new Padding(4, 3, 4, 3);
            btnReorder.Name = "btnReorder";
            btnReorder.Size = new Size(52, 51);
            btnReorder.TabIndex = 2;
            toolTipHints.SetToolTip(btnReorder, "Reorder posters as set in the table");
            btnReorder.UseVisualStyleBackColor = true;
            btnReorder.Click += BtnReorder_Click;
            // 
            // btnUndo
            // 
            btnUndo.Dock = DockStyle.Fill;
            btnUndo.FlatStyle = FlatStyle.Flat;
            btnUndo.IconChar = FontAwesome.Sharp.IconChar.ArrowRotateLeft;
            btnUndo.IconColor = Color.Black;
            btnUndo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnUndo.IconSize = 30;
            btnUndo.Location = new Point(4, 60);
            btnUndo.Margin = new Padding(4, 3, 4, 3);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(52, 51);
            btnUndo.TabIndex = 8;
            toolTipHints.SetToolTip(btnUndo, "Undo the last renaming");
            btnUndo.UseVisualStyleBackColor = true;
            btnUndo.Click += BtnUndo_Click;
            // 
            // btnNormalize
            // 
            btnNormalize.Dock = DockStyle.Fill;
            btnNormalize.FlatStyle = FlatStyle.Flat;
            btnNormalize.IconChar = FontAwesome.Sharp.IconChar.WandMagicSparkles;
            btnNormalize.IconColor = Color.Black;
            btnNormalize.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNormalize.IconSize = 30;
            btnNormalize.Location = new Point(4, 117);
            btnNormalize.Margin = new Padding(4, 3, 4, 3);
            btnNormalize.Name = "btnNormalize";
            btnNormalize.Size = new Size(52, 51);
            btnNormalize.TabIndex = 7;
            toolTipHints.SetToolTip(btnNormalize, "Renumber posters and resize them to the set size");
            btnNormalize.UseVisualStyleBackColor = true;
            btnNormalize.Click += BtnNormalize_Click;
            // 
            // btnClear
            // 
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.IconChar = FontAwesome.Sharp.IconChar.Eraser;
            btnClear.IconColor = Color.Black;
            btnClear.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClear.IconSize = 30;
            btnClear.Location = new Point(4, 174);
            btnClear.Margin = new Padding(4, 3, 4, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(52, 54);
            btnClear.TabIndex = 5;
            toolTipHints.SetToolTip(btnClear, "Clear the table");
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            // 
            // tableRenamePosters
            // 
            tableRenamePosters.AllowUserToResizeRows = false;
            tableRenamePosters.BackgroundColor = Color.White;
            tableRenamePosters.BorderStyle = BorderStyle.Fixed3D;
            tableRenamePosters.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableRenamePosters.Columns.AddRange(new DataGridViewColumn[] { columnFrom, columnTo });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tableRenamePosters.DefaultCellStyle = dataGridViewCellStyle2;
            tableRenamePosters.Dock = DockStyle.Fill;
            tableRenamePosters.Location = new Point(151, 37);
            tableRenamePosters.Name = "tableRenamePosters";
            tableRenamePosters.RowHeadersVisible = false;
            tableRenamePosters.RowHeadersWidth = 51;
            tableRenamePosters.ScrollBars = ScrollBars.Vertical;
            tableRenamePosters.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableRenamePosters.Size = new Size(189, 231);
            tableRenamePosters.TabIndex = 16;
            tableRenamePosters.CellEndEdit += TableRenamePosters_CellEndEdit;
            tableRenamePosters.EditingControlShowing += TableRenamePosters_EditingControlShowing;
            tableRenamePosters.UserDeletedRow += TableRenamePosters_UserDeletedRow;
            // 
            // columnFrom
            // 
            columnFrom.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnFrom.HeaderText = "From";
            columnFrom.MinimumWidth = 6;
            columnFrom.Name = "columnFrom";
            // 
            // columnTo
            // 
            columnTo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnTo.HeaderText = "To";
            columnTo.MinimumWidth = 6;
            columnTo.Name = "columnTo";
            // 
            // timerSizeScan
            // 
            timerSizeScan.Interval = 500;
            timerSizeScan.Tick += TimerSizeScan_Tick;
            // 
            // PostersPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableRenamePosters);
            Controls.Add(panelPostersButtons);
            Controls.Add(groupPosterSize);
            Controls.Add(panelPostersSplitBottom);
            Controls.Add(panelStatistics);
            Controls.Add(panelPostersSplitTop);
            Controls.Add(panelPostersFolder);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "PostersPage";
            Size = new Size(400, 300);
            panelPostersFolder.ResumeLayout(false);
            panelStatistics.ResumeLayout(false);
            groupPosterSize.ResumeLayout(false);
            panelSizeFields.ResumeLayout(false);
            panelSizeFields.PerformLayout();
            panelPostersButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tableRenamePosters).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelPostersFolder;
        private Label fieldPostersFolder;
        private FontAwesome.Sharp.IconButton btnPostersFolder;
        private Panel panelPostersSplitTop;
        private TableLayoutPanel panelStatistics;
        private Label fieldPostersCount;
        private Label fieldPostersIssues;
        private Panel panelPostersSplitBottom;
        private GroupBox groupPosterSize;
        private ComboBox comboProportions;
        private CheckBox checkProportion;
        private TableLayoutPanel panelSizeFields;
        private TextBox fieldPostersHeight;
        private TextBox fieldPostersWidth;
        private TableLayoutPanel panelPostersButtons;
        private FontAwesome.Sharp.IconButton btnReorder;
        private FontAwesome.Sharp.IconButton btnUndo;
        private FontAwesome.Sharp.IconButton btnNormalize;
        private FontAwesome.Sharp.IconButton btnClear;
        private DataGridView tableRenamePosters;
        private DataGridViewTextBoxColumn columnFrom;
        private DataGridViewTextBoxColumn columnTo;
        private ToolTip toolTipHints;
        private System.Windows.Forms.Timer timerSizeScan;
    }
}
