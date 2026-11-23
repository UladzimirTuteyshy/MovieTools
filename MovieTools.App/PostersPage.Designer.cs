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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panelPostersFolder = new Panel();
            fieldPostersFolder = new Label();
            btnPostersFolder = new FontAwesome.Sharp.IconButton();
            panelPostersSplitTop = new Panel();
            panelStatistics = new TableLayoutPanel();
            fieldPostersToResize = new Label();
            fieldPostersCount = new Label();
            fieldPostersToRenumber = new Label();
            panelPostersSplitBottom = new Panel();
            groupPosterSize = new GroupBox();
            comboProportions = new ComboBox();
            checkProportion = new CheckBox();
            panelSizeFields = new TableLayoutPanel();
            fieldPostersHeight = new TextBox();
            fieldPostersWidth = new TextBox();
            panelPostersButtons = new TableLayoutPanel();
            btnReorder = new FontAwesome.Sharp.IconButton();
            btnNormalize = new FontAwesome.Sharp.IconButton();
            btnClear = new FontAwesome.Sharp.IconButton();
            tableRenamePosters = new DataGridView();
            columnPoster = new DataGridViewTextBoxColumn();
            columnBefore = new DataGridViewTextBoxColumn();
            columnAfter = new DataGridViewTextBoxColumn();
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
            panelPostersFolder.BorderStyle = BorderStyle.FixedSingle;
            panelPostersFolder.Controls.Add(fieldPostersFolder);
            panelPostersFolder.Controls.Add(btnPostersFolder);
            panelPostersFolder.Dock = DockStyle.Top;
            panelPostersFolder.Location = new Point(0, 0);
            panelPostersFolder.Name = "panelPostersFolder";
            panelPostersFolder.Size = new Size(470, 30);
            panelPostersFolder.TabIndex = 5;
            // 
            // fieldPostersFolder
            // 
            fieldPostersFolder.AutoEllipsis = true;
            fieldPostersFolder.BackColor = Color.White;
            fieldPostersFolder.Dock = DockStyle.Fill;
            fieldPostersFolder.FlatStyle = FlatStyle.Flat;
            fieldPostersFolder.Location = new Point(30, 0);
            fieldPostersFolder.Name = "fieldPostersFolder";
            fieldPostersFolder.Size = new Size(438, 28);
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
            btnPostersFolder.Margin = new Padding(4, 3, 4, 3);
            btnPostersFolder.Name = "btnPostersFolder";
            btnPostersFolder.Size = new Size(30, 28);
            btnPostersFolder.TabIndex = 1;
            btnPostersFolder.TabStop = false;
            toolTipHints.SetToolTip(btnPostersFolder, "Choose the posters folder");
            btnPostersFolder.UseVisualStyleBackColor = false;
            btnPostersFolder.Click += BtnPostersFolder_Click;
            // 
            // panelPostersSplitTop
            // 
            panelPostersSplitTop.BackColor = Color.FromArgb(64, 64, 64);
            panelPostersSplitTop.Dock = DockStyle.Top;
            panelPostersSplitTop.Location = new Point(0, 30);
            panelPostersSplitTop.Name = "panelPostersSplitTop";
            panelPostersSplitTop.Size = new Size(470, 7);
            panelPostersSplitTop.TabIndex = 7;
            // 
            // panelStatistics
            // 
            panelStatistics.ColumnCount = 3;
            panelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            panelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            panelStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            panelStatistics.Controls.Add(fieldPostersToResize, 1, 0);
            panelStatistics.Controls.Add(fieldPostersCount, 0, 0);
            panelStatistics.Controls.Add(fieldPostersToRenumber, 2, 0);
            panelStatistics.Dock = DockStyle.Bottom;
            panelStatistics.Location = new Point(0, 225);
            panelStatistics.Name = "panelStatistics";
            panelStatistics.RowCount = 1;
            panelStatistics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelStatistics.Size = new Size(470, 25);
            panelStatistics.TabIndex = 8;
            // 
            // fieldPostersToResize
            // 
            fieldPostersToResize.AutoEllipsis = true;
            fieldPostersToResize.Dock = DockStyle.Fill;
            fieldPostersToResize.Location = new Point(159, 0);
            fieldPostersToResize.Name = "fieldPostersToResize";
            fieldPostersToResize.Size = new Size(150, 25);
            fieldPostersToResize.TabIndex = 2;
            fieldPostersToResize.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fieldPostersCount
            // 
            fieldPostersCount.AutoEllipsis = true;
            fieldPostersCount.Dock = DockStyle.Fill;
            fieldPostersCount.Location = new Point(3, 0);
            fieldPostersCount.Name = "fieldPostersCount";
            fieldPostersCount.Size = new Size(150, 25);
            fieldPostersCount.TabIndex = 0;
            fieldPostersCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldPostersToRenumber
            // 
            fieldPostersToRenumber.AutoEllipsis = true;
            fieldPostersToRenumber.Dock = DockStyle.Fill;
            fieldPostersToRenumber.Location = new Point(315, 0);
            fieldPostersToRenumber.Name = "fieldPostersToRenumber";
            fieldPostersToRenumber.Size = new Size(152, 25);
            fieldPostersToRenumber.TabIndex = 1;
            fieldPostersToRenumber.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelPostersSplitBottom
            // 
            panelPostersSplitBottom.BackColor = Color.FromArgb(64, 64, 64);
            panelPostersSplitBottom.Dock = DockStyle.Bottom;
            panelPostersSplitBottom.Location = new Point(0, 218);
            panelPostersSplitBottom.Name = "panelPostersSplitBottom";
            panelPostersSplitBottom.Size = new Size(470, 7);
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
            groupPosterSize.Size = new Size(151, 181);
            groupPosterSize.TabIndex = 14;
            groupPosterSize.TabStop = false;
            groupPosterSize.Text = "Size, px";
            // 
            // comboProportions
            // 
            comboProportions.Cursor = Cursors.Hand;
            comboProportions.Dock = DockStyle.Fill;
            comboProportions.DropDownStyle = ComboBoxStyle.DropDownList;
            comboProportions.FormattingEnabled = true;
            comboProportions.Items.AddRange(new object[] { "2:3", "3:4", "1:1", "4:5", "16:9" });
            comboProportions.Location = new Point(3, 81);
            comboProportions.Name = "comboProportions";
            comboProportions.Size = new Size(145, 29);
            comboProportions.TabIndex = 3;
            comboProportions.TabStop = false;
            comboProportions.SelectedIndexChanged += ComboProportions_SelectedIndexChanged;
            // 
            // checkProportion
            // 
            checkProportion.Cursor = Cursors.Hand;
            checkProportion.Dock = DockStyle.Top;
            checkProportion.Location = new Point(3, 53);
            checkProportion.Name = "checkProportion";
            checkProportion.Size = new Size(145, 28);
            checkProportion.TabIndex = 2;
            checkProportion.TabStop = false;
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
            panelPostersButtons.BackColor = Color.White;
            panelPostersButtons.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            panelPostersButtons.ColumnCount = 1;
            panelPostersButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelPostersButtons.Controls.Add(btnReorder, 0, 0);
            panelPostersButtons.Controls.Add(btnNormalize, 0, 1);
            panelPostersButtons.Controls.Add(btnClear, 0, 2);
            panelPostersButtons.Dock = DockStyle.Right;
            panelPostersButtons.Location = new Point(408, 37);
            panelPostersButtons.Name = "panelPostersButtons";
            panelPostersButtons.RowCount = 3;
            panelPostersButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            panelPostersButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            panelPostersButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            panelPostersButtons.Size = new Size(62, 181);
            panelPostersButtons.TabIndex = 15;
            // 
            // btnReorder
            // 
            btnReorder.BackColor = Color.White;
            btnReorder.Cursor = Cursors.Hand;
            btnReorder.Dock = DockStyle.Fill;
            btnReorder.FlatAppearance.BorderSize = 0;
            btnReorder.FlatStyle = FlatStyle.Flat;
            btnReorder.IconChar = FontAwesome.Sharp.IconChar.ArrowRightArrowLeft;
            btnReorder.IconColor = Color.Black;
            btnReorder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnReorder.IconSize = 30;
            btnReorder.Location = new Point(5, 4);
            btnReorder.Margin = new Padding(4, 3, 4, 3);
            btnReorder.Name = "btnReorder";
            btnReorder.Size = new Size(52, 53);
            btnReorder.TabIndex = 2;
            btnReorder.TabStop = false;
            toolTipHints.SetToolTip(btnReorder, "Reorder posters as set in the table");
            btnReorder.UseVisualStyleBackColor = false;
            btnReorder.Click += BtnReorder_Click;
            // 
            // btnNormalize
            // 
            btnNormalize.BackColor = Color.White;
            btnNormalize.Cursor = Cursors.Hand;
            btnNormalize.Dock = DockStyle.Fill;
            btnNormalize.FlatAppearance.BorderSize = 0;
            btnNormalize.FlatStyle = FlatStyle.Flat;
            btnNormalize.IconChar = FontAwesome.Sharp.IconChar.WandMagicSparkles;
            btnNormalize.IconColor = Color.Black;
            btnNormalize.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNormalize.IconSize = 30;
            btnNormalize.Location = new Point(5, 64);
            btnNormalize.Margin = new Padding(4, 3, 4, 3);
            btnNormalize.Name = "btnNormalize";
            btnNormalize.Size = new Size(52, 53);
            btnNormalize.TabIndex = 7;
            btnNormalize.TabStop = false;
            toolTipHints.SetToolTip(btnNormalize, "Renumber posters and resize them to the set size");
            btnNormalize.UseVisualStyleBackColor = false;
            btnNormalize.Click += BtnNormalize_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.IconChar = FontAwesome.Sharp.IconChar.Eraser;
            btnClear.IconColor = Color.Black;
            btnClear.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClear.IconSize = 30;
            btnClear.Location = new Point(5, 124);
            btnClear.Margin = new Padding(4, 3, 4, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(52, 53);
            btnClear.TabIndex = 5;
            btnClear.TabStop = false;
            toolTipHints.SetToolTip(btnClear, "Clear the table");
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += BtnClear_Click;
            // 
            // tableRenamePosters
            // 
            tableRenamePosters.AllowUserToResizeRows = false;
            tableRenamePosters.BackgroundColor = Color.White;
            tableRenamePosters.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Lavender;
            dataGridViewCellStyle1.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.Thistle;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tableRenamePosters.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tableRenamePosters.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableRenamePosters.Columns.AddRange(new DataGridViewColumn[] { columnPoster, columnBefore, columnAfter });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            tableRenamePosters.DefaultCellStyle = dataGridViewCellStyle5;
            tableRenamePosters.Dock = DockStyle.Fill;
            tableRenamePosters.EnableHeadersVisualStyles = false;
            tableRenamePosters.GridColor = Color.LightSteelBlue;
            tableRenamePosters.Location = new Point(151, 37);
            tableRenamePosters.Name = "tableRenamePosters";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.Lavender;
            dataGridViewCellStyle6.Font = new Font("Bookman Old Style", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.Thistle;
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            tableRenamePosters.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            tableRenamePosters.RowHeadersWidth = 40;
            tableRenamePosters.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            tableRenamePosters.ScrollBars = ScrollBars.Vertical;
            tableRenamePosters.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableRenamePosters.Size = new Size(257, 181);
            tableRenamePosters.TabIndex = 16;
            tableRenamePosters.CellEndEdit += TableRenamePosters_CellEndEdit;
            tableRenamePosters.EditingControlShowing += TableRenamePosters_EditingControlShowing;
            tableRenamePosters.RowPostPaint += TableRenamePosters_RowPostPaint;
            tableRenamePosters.UserDeletedRow += TableRenamePosters_UserDeletedRow;
            // 
            // columnPoster
            // 
            columnPoster.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnPoster.DefaultCellStyle = dataGridViewCellStyle2;
            columnPoster.HeaderText = "Poster";
            columnPoster.MinimumWidth = 6;
            columnPoster.Name = "columnPoster";
            columnPoster.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnBefore
            // 
            columnBefore.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnBefore.DefaultCellStyle = dataGridViewCellStyle3;
            columnBefore.HeaderText = "Before";
            columnBefore.MinimumWidth = 6;
            columnBefore.Name = "columnBefore";
            columnBefore.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnAfter
            // 
            columnAfter.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnAfter.DefaultCellStyle = dataGridViewCellStyle4;
            columnAfter.HeaderText = "After";
            columnAfter.MinimumWidth = 6;
            columnAfter.Name = "columnAfter";
            columnAfter.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            Size = new Size(470, 250);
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
        private Label fieldPostersToRenumber;
        private Panel panelPostersSplitBottom;
        private GroupBox groupPosterSize;
        private ComboBox comboProportions;
        private CheckBox checkProportion;
        private TableLayoutPanel panelSizeFields;
        private TextBox fieldPostersHeight;
        private TextBox fieldPostersWidth;
        private TableLayoutPanel panelPostersButtons;
        private FontAwesome.Sharp.IconButton btnReorder;
        private FontAwesome.Sharp.IconButton btnNormalize;
        private FontAwesome.Sharp.IconButton btnClear;
        private DataGridView tableRenamePosters;
        private ToolTip toolTipHints;
        private System.Windows.Forms.Timer timerSizeScan;
        private Label fieldPostersToResize;
        private DataGridViewTextBoxColumn columnPoster;
        private DataGridViewTextBoxColumn columnBefore;
        private DataGridViewTextBoxColumn columnAfter;
    }
}
