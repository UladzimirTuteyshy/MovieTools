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
            components = new System.ComponentModel.Container();
            panelQuotesTop = new TableLayoutPanel();
            comboQuotesIds = new ComboBox();
            btnQuotesAdd = new FlatIconButton();
            btnQuotesAddMissing = new FlatIconButton();
            listQuotesQueue = new ListBox();
            panelQuotesStatus = new TableLayoutPanel();
            fieldQuotesFiles = new Label();
            fieldQuotesToCreate = new Label();
            btnQuotesClear = new FlatIconButton();
            btnQuotesCreate = new FlatIconButton();
            toolTipHints = new ToolTip(components);
            panelQuotesTop.SuspendLayout();
            panelQuotesStatus.SuspendLayout();
            SuspendLayout();
            // 
            // panelQuotesTop
            // 
            panelQuotesTop.BackColor = Color.White;
            panelQuotesTop.ColumnCount = 3;
            panelQuotesTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelQuotesTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelQuotesTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelQuotesTop.Controls.Add(comboQuotesIds, 0, 0);
            panelQuotesTop.Controls.Add(btnQuotesAdd, 1, 0);
            panelQuotesTop.Controls.Add(btnQuotesAddMissing, 2, 0);
            panelQuotesTop.Dock = DockStyle.Top;
            panelQuotesTop.Location = new Point(0, 0);
            panelQuotesTop.Name = "panelQuotesTop";
            panelQuotesTop.RowCount = 1;
            panelQuotesTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelQuotesTop.Size = new Size(470, 34);
            panelQuotesTop.TabIndex = 0;
            // 
            // comboQuotesIds
            // 
            comboQuotesIds.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboQuotesIds.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboQuotesIds.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboQuotesIds.FormattingEnabled = true;
            comboQuotesIds.Location = new Point(4, 3);
            comboQuotesIds.Margin = new Padding(4, 3, 4, 3);
            comboQuotesIds.Name = "comboQuotesIds";
            comboQuotesIds.Size = new Size(382, 29);
            comboQuotesIds.TabIndex = 0;
            comboQuotesIds.TabStop = false;
            comboQuotesIds.KeyDown += ComboQuotesIds_KeyDown;
            // 
            // btnQuotesAdd
            // 
            btnQuotesAdd.BackColor = Color.White;
            btnQuotesAdd.Cursor = Cursors.Hand;
            btnQuotesAdd.Dock = DockStyle.Fill;
            btnQuotesAdd.FlatAppearance.BorderSize = 0;
            btnQuotesAdd.FlatStyle = FlatStyle.Flat;
            btnQuotesAdd.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnQuotesAdd.IconColor = Color.Black;
            btnQuotesAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesAdd.IconSize = 22;
            btnQuotesAdd.Location = new Point(392, 2);
            btnQuotesAdd.Margin = new Padding(2);
            btnQuotesAdd.Name = "btnQuotesAdd";
            btnQuotesAdd.Size = new Size(36, 30);
            btnQuotesAdd.TabIndex = 1;
            btnQuotesAdd.TabStop = false;
            toolTipHints.SetToolTip(btnQuotesAdd, "Add the id to the queue");
            btnQuotesAdd.UseVisualStyleBackColor = false;
            btnQuotesAdd.Click += BtnQuotesAdd_Click;
            // 
            // btnQuotesAddMissing
            // 
            btnQuotesAddMissing.BackColor = Color.White;
            btnQuotesAddMissing.Cursor = Cursors.Hand;
            btnQuotesAddMissing.Dock = DockStyle.Fill;
            btnQuotesAddMissing.FlatAppearance.BorderSize = 0;
            btnQuotesAddMissing.FlatStyle = FlatStyle.Flat;
            btnQuotesAddMissing.IconChar = FontAwesome.Sharp.IconChar.Tasks;
            btnQuotesAddMissing.IconColor = Color.Black;
            btnQuotesAddMissing.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesAddMissing.IconSize = 22;
            btnQuotesAddMissing.Location = new Point(432, 2);
            btnQuotesAddMissing.Margin = new Padding(2);
            btnQuotesAddMissing.Name = "btnQuotesAddMissing";
            btnQuotesAddMissing.Size = new Size(36, 30);
            btnQuotesAddMissing.TabIndex = 2;
            btnQuotesAddMissing.TabStop = false;
            toolTipHints.SetToolTip(btnQuotesAddMissing, "Add all ids without a quote file");
            btnQuotesAddMissing.UseVisualStyleBackColor = false;
            btnQuotesAddMissing.Click += BtnQuotesAddMissing_Click;
            // 
            // listQuotesQueue
            // 
            listQuotesQueue.Dock = DockStyle.Fill;
            listQuotesQueue.FormattingEnabled = true;
            listQuotesQueue.IntegralHeight = false;
            listQuotesQueue.Location = new Point(0, 34);
            listQuotesQueue.Name = "listQuotesQueue";
            listQuotesQueue.SelectionMode = SelectionMode.MultiExtended;
            listQuotesQueue.Size = new Size(470, 186);
            listQuotesQueue.TabIndex = 1;
            listQuotesQueue.KeyDown += ListQuotesQueue_KeyDown;
            // 
            // panelQuotesStatus
            // 
            panelQuotesStatus.BackColor = Color.Gainsboro;
            panelQuotesStatus.ColumnCount = 4;
            panelQuotesStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelQuotesStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelQuotesStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelQuotesStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelQuotesStatus.Controls.Add(fieldQuotesFiles, 0, 0);
            panelQuotesStatus.Controls.Add(fieldQuotesToCreate, 1, 0);
            panelQuotesStatus.Controls.Add(btnQuotesClear, 2, 0);
            panelQuotesStatus.Controls.Add(btnQuotesCreate, 3, 0);
            panelQuotesStatus.Dock = DockStyle.Bottom;
            panelQuotesStatus.Location = new Point(0, 220);
            panelQuotesStatus.Name = "panelQuotesStatus";
            panelQuotesStatus.RowCount = 1;
            panelQuotesStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelQuotesStatus.Size = new Size(470, 30);
            panelQuotesStatus.TabIndex = 2;
            // 
            // fieldQuotesFiles
            // 
            fieldQuotesFiles.AutoEllipsis = true;
            fieldQuotesFiles.Dock = DockStyle.Fill;
            fieldQuotesFiles.Location = new Point(3, 0);
            fieldQuotesFiles.Name = "fieldQuotesFiles";
            fieldQuotesFiles.Size = new Size(189, 30);
            fieldQuotesFiles.TabIndex = 0;
            fieldQuotesFiles.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldQuotesToCreate
            // 
            fieldQuotesToCreate.AutoEllipsis = true;
            fieldQuotesToCreate.Dock = DockStyle.Fill;
            fieldQuotesToCreate.Location = new Point(198, 0);
            fieldQuotesToCreate.Name = "fieldQuotesToCreate";
            fieldQuotesToCreate.Size = new Size(189, 30);
            fieldQuotesToCreate.TabIndex = 1;
            fieldQuotesToCreate.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnQuotesClear
            // 
            btnQuotesClear.BackColor = Color.Gainsboro;
            btnQuotesClear.Cursor = Cursors.Hand;
            btnQuotesClear.Dock = DockStyle.Fill;
            btnQuotesClear.FlatAppearance.BorderSize = 0;
            btnQuotesClear.FlatStyle = FlatStyle.Flat;
            btnQuotesClear.IconChar = FontAwesome.Sharp.IconChar.Eraser;
            btnQuotesClear.IconColor = Color.Black;
            btnQuotesClear.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesClear.IconSize = 22;
            btnQuotesClear.Location = new Point(392, 2);
            btnQuotesClear.Margin = new Padding(2);
            btnQuotesClear.Name = "btnQuotesClear";
            btnQuotesClear.Size = new Size(36, 26);
            btnQuotesClear.TabIndex = 2;
            btnQuotesClear.TabStop = false;
            toolTipHints.SetToolTip(btnQuotesClear, "Clear the queue");
            btnQuotesClear.UseVisualStyleBackColor = false;
            btnQuotesClear.Click += BtnQuotesClear_Click;
            // 
            // btnQuotesCreate
            // 
            btnQuotesCreate.BackColor = Color.Gainsboro;
            btnQuotesCreate.Cursor = Cursors.Hand;
            btnQuotesCreate.Dock = DockStyle.Fill;
            btnQuotesCreate.FlatAppearance.BorderSize = 0;
            btnQuotesCreate.FlatStyle = FlatStyle.Flat;
            btnQuotesCreate.IconChar = FontAwesome.Sharp.IconChar.FileCirclePlus;
            btnQuotesCreate.IconColor = Color.Black;
            btnQuotesCreate.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuotesCreate.IconSize = 22;
            btnQuotesCreate.Location = new Point(432, 2);
            btnQuotesCreate.Margin = new Padding(2);
            btnQuotesCreate.Name = "btnQuotesCreate";
            btnQuotesCreate.Size = new Size(36, 26);
            btnQuotesCreate.TabIndex = 3;
            btnQuotesCreate.TabStop = false;
            toolTipHints.SetToolTip(btnQuotesCreate, "Create files for the queue");
            btnQuotesCreate.UseVisualStyleBackColor = false;
            btnQuotesCreate.Click += BtnQuotesCreate_Click;
            // 
            // QuotesPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(listQuotesQueue);
            Controls.Add(panelQuotesTop);
            Controls.Add(panelQuotesStatus);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "QuotesPage";
            Size = new Size(470, 250);
            panelQuotesTop.ResumeLayout(false);
            panelQuotesStatus.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel panelQuotesTop;
        private ComboBox comboQuotesIds;
        private FlatIconButton btnQuotesAdd;
        private FlatIconButton btnQuotesAddMissing;
        private ListBox listQuotesQueue;
        private TableLayoutPanel panelQuotesStatus;
        private Label fieldQuotesFiles;
        private Label fieldQuotesToCreate;
        private FlatIconButton btnQuotesClear;
        private FlatIconButton btnQuotesCreate;
        private ToolTip toolTipHints;
    }
}