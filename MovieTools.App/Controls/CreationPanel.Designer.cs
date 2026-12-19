using MovieTools.App.Controls;

namespace MovieTools.App
{
    partial class CreationPanel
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
            panelCreateTop = new TableLayoutPanel();
            comboCreateIds = new ComboBox();
            btnCreateAdd = new FlatIconButton();
            btnCreateAddMissing = new FlatIconButton();
            listCreateQueue = new ListBox();
            panelCreateStatus = new TableLayoutPanel();
            fieldCreateFiles = new Label();
            fieldCreateCount = new Label();
            btnCreateClear = new FlatIconButton();
            btnCreateRun = new FlatIconButton();
            toolTipHints = new ToolTip(components);
            panelCreateTop.SuspendLayout();
            panelCreateStatus.SuspendLayout();
            SuspendLayout();
            // 
            // panelCreateTop
            // 
            panelCreateTop.BackColor = Color.White;
            panelCreateTop.ColumnCount = 3;
            panelCreateTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelCreateTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelCreateTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelCreateTop.Controls.Add(comboCreateIds, 0, 0);
            panelCreateTop.Controls.Add(btnCreateAdd, 1, 0);
            panelCreateTop.Controls.Add(btnCreateAddMissing, 2, 0);
            panelCreateTop.Dock = DockStyle.Top;
            panelCreateTop.Location = new Point(0, 0);
            panelCreateTop.Name = "panelCreateTop";
            panelCreateTop.RowCount = 1;
            panelCreateTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelCreateTop.Size = new Size(470, 34);
            panelCreateTop.TabIndex = 0;
            // 
            // comboCreateIds
            // 
            comboCreateIds.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboCreateIds.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboCreateIds.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboCreateIds.FormattingEnabled = true;
            comboCreateIds.Location = new Point(4, 3);
            comboCreateIds.Margin = new Padding(4, 3, 4, 3);
            comboCreateIds.Name = "comboCreateIds";
            comboCreateIds.Size = new Size(382, 29);
            comboCreateIds.TabIndex = 0;
            comboCreateIds.TabStop = false;
            comboCreateIds.KeyDown += ComboCreateIds_KeyDown;
            // 
            // btnCreateAdd
            // 
            btnCreateAdd.BackColor = Color.White;
            btnCreateAdd.Cursor = Cursors.Hand;
            btnCreateAdd.Dock = DockStyle.Fill;
            btnCreateAdd.FlatAppearance.BorderSize = 0;
            btnCreateAdd.FlatStyle = FlatStyle.Flat;
            btnCreateAdd.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnCreateAdd.IconColor = Color.Black;
            btnCreateAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCreateAdd.IconSize = 22;
            btnCreateAdd.Location = new Point(392, 2);
            btnCreateAdd.Margin = new Padding(2);
            btnCreateAdd.Name = "btnCreateAdd";
            btnCreateAdd.Size = new Size(36, 30);
            btnCreateAdd.TabIndex = 1;
            btnCreateAdd.TabStop = false;
            toolTipHints.SetToolTip(btnCreateAdd, "Add the id to the queue");
            btnCreateAdd.UseVisualStyleBackColor = false;
            btnCreateAdd.Click += BtnCreateAdd_Click;
            // 
            // btnCreateAddMissing
            // 
            btnCreateAddMissing.BackColor = Color.White;
            btnCreateAddMissing.Cursor = Cursors.Hand;
            btnCreateAddMissing.Dock = DockStyle.Fill;
            btnCreateAddMissing.FlatAppearance.BorderSize = 0;
            btnCreateAddMissing.FlatStyle = FlatStyle.Flat;
            btnCreateAddMissing.IconChar = FontAwesome.Sharp.IconChar.Tasks;
            btnCreateAddMissing.IconColor = Color.Black;
            btnCreateAddMissing.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCreateAddMissing.IconSize = 22;
            btnCreateAddMissing.Location = new Point(432, 2);
            btnCreateAddMissing.Margin = new Padding(2);
            btnCreateAddMissing.Name = "btnCreateAddMissing";
            btnCreateAddMissing.Size = new Size(36, 30);
            btnCreateAddMissing.TabIndex = 2;
            btnCreateAddMissing.TabStop = false;
            toolTipHints.SetToolTip(btnCreateAddMissing, "Add all ids without a file");
            btnCreateAddMissing.UseVisualStyleBackColor = false;
            btnCreateAddMissing.Click += BtnCreateAddMissing_Click;
            // 
            // listCreateQueue
            // 
            listCreateQueue.Dock = DockStyle.Fill;
            listCreateQueue.FormattingEnabled = true;
            listCreateQueue.IntegralHeight = false;
            listCreateQueue.Location = new Point(0, 34);
            listCreateQueue.Name = "listCreateQueue";
            listCreateQueue.SelectionMode = SelectionMode.MultiExtended;
            listCreateQueue.Size = new Size(470, 186);
            listCreateQueue.TabIndex = 1;
            listCreateQueue.KeyDown += ListCreateQueue_KeyDown;
            // 
            // panelCreateStatus
            // 
            panelCreateStatus.BackColor = Color.Gainsboro;
            panelCreateStatus.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            panelCreateStatus.ColumnCount = 4;
            panelCreateStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelCreateStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelCreateStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelCreateStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelCreateStatus.Controls.Add(fieldCreateFiles, 0, 0);
            panelCreateStatus.Controls.Add(fieldCreateCount, 1, 0);
            panelCreateStatus.Controls.Add(btnCreateClear, 2, 0);
            panelCreateStatus.Controls.Add(btnCreateRun, 3, 0);
            panelCreateStatus.Dock = DockStyle.Bottom;
            panelCreateStatus.Location = new Point(0, 220);
            panelCreateStatus.Name = "panelCreateStatus";
            panelCreateStatus.RowCount = 1;
            panelCreateStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelCreateStatus.Size = new Size(470, 30);
            panelCreateStatus.TabIndex = 2;
            // 
            // fieldCreateFiles
            // 
            fieldCreateFiles.AutoEllipsis = true;
            fieldCreateFiles.Dock = DockStyle.Fill;
            fieldCreateFiles.Location = new Point(3, 0);
            fieldCreateFiles.Name = "fieldCreateFiles";
            fieldCreateFiles.Size = new Size(189, 30);
            fieldCreateFiles.TabIndex = 0;
            fieldCreateFiles.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldCreateCount
            // 
            fieldCreateCount.AutoEllipsis = true;
            fieldCreateCount.Dock = DockStyle.Fill;
            fieldCreateCount.Location = new Point(198, 0);
            fieldCreateCount.Name = "fieldCreateCount";
            fieldCreateCount.Size = new Size(189, 30);
            fieldCreateCount.TabIndex = 1;
            fieldCreateCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCreateClear
            // 
            btnCreateClear.BackColor = SystemColors.Control;
            btnCreateClear.Cursor = Cursors.Hand;
            btnCreateClear.Dock = DockStyle.Fill;
            btnCreateClear.FlatAppearance.BorderSize = 0;
            btnCreateClear.FlatStyle = FlatStyle.Flat;
            btnCreateClear.IconChar = FontAwesome.Sharp.IconChar.Eraser;
            btnCreateClear.IconColor = Color.Black;
            btnCreateClear.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCreateClear.IconSize = 22;
            btnCreateClear.Location = new Point(392, 2);
            btnCreateClear.Margin = new Padding(2);
            btnCreateClear.Name = "btnCreateClear";
            btnCreateClear.Size = new Size(36, 26);
            btnCreateClear.TabIndex = 2;
            btnCreateClear.TabStop = false;
            toolTipHints.SetToolTip(btnCreateClear, "Clear the queue");
            btnCreateClear.UseVisualStyleBackColor = false;
            btnCreateClear.Click += BtnCreateClear_Click;
            // 
            // btnCreateRun
            // 
            btnCreateRun.BackColor = SystemColors.Control;
            btnCreateRun.Cursor = Cursors.Hand;
            btnCreateRun.Dock = DockStyle.Fill;
            btnCreateRun.FlatAppearance.BorderSize = 0;
            btnCreateRun.FlatStyle = FlatStyle.Flat;
            btnCreateRun.IconChar = FontAwesome.Sharp.IconChar.FileCirclePlus;
            btnCreateRun.IconColor = Color.Black;
            btnCreateRun.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCreateRun.IconSize = 22;
            btnCreateRun.Location = new Point(432, 2);
            btnCreateRun.Margin = new Padding(2);
            btnCreateRun.Name = "btnCreateRun";
            btnCreateRun.Size = new Size(36, 26);
            btnCreateRun.TabIndex = 3;
            btnCreateRun.TabStop = false;
            toolTipHints.SetToolTip(btnCreateRun, "Create files for the queue");
            btnCreateRun.UseVisualStyleBackColor = false;
            btnCreateRun.Click += BtnCreateRun_Click;
            // 
            // CreationPanel
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(listCreateQueue);
            Controls.Add(panelCreateTop);
            Controls.Add(panelCreateStatus);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "CreationPanel";
            Size = new Size(470, 250);
            panelCreateTop.ResumeLayout(false);
            panelCreateStatus.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel panelCreateTop;
        private ComboBox comboCreateIds;
        private FlatIconButton btnCreateAdd;
        private FlatIconButton btnCreateAddMissing;
        private ListBox listCreateQueue;
        private TableLayoutPanel panelCreateStatus;
        private Label fieldCreateFiles;
        private Label fieldCreateCount;
        private FlatIconButton btnCreateClear;
        private FlatIconButton btnCreateRun;
        private ToolTip toolTipHints;
    }
}