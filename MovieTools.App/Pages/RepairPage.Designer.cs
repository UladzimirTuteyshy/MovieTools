using MovieTools.App.Controls;

namespace MovieTools.App.Pages
{
    partial class RepairPage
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
            tableFixes = new DataGridView();
            columnApply = new DataGridViewCheckBoxColumn();
            columnCollection = new DataGridViewTextBoxColumn();
            columnCurrentName = new DataGridViewTextBoxColumn();
            columnNewName = new DataGridViewComboBoxColumn();
            panelActions = new Panel();
            fieldStatus = new Label();
            btnUndo = new FlatIconButton();
            btnApply = new FlatIconButton();
            toolTipHints = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)tableFixes).BeginInit();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // tableFixes
            // 
            tableFixes.AllowUserToAddRows = false;
            tableFixes.AllowUserToDeleteRows = false;
            tableFixes.AllowUserToResizeRows = false;
            tableFixes.BackgroundColor = Color.White;
            tableFixes.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Lavender;
            dataGridViewCellStyle1.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.Thistle;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tableFixes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tableFixes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableFixes.Columns.AddRange(new DataGridViewColumn[] { columnApply, columnCollection, columnCurrentName, columnNewName });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tableFixes.DefaultCellStyle = dataGridViewCellStyle2;
            tableFixes.Dock = DockStyle.Fill;
            tableFixes.EnableHeadersVisualStyles = false;
            tableFixes.GridColor = Color.LightSteelBlue;
            tableFixes.Location = new Point(0, 0);
            tableFixes.Margin = new Padding(4, 3, 4, 3);
            tableFixes.MultiSelect = false;
            tableFixes.Name = "tableFixes";
            tableFixes.RowHeadersVisible = false;
            tableFixes.RowHeadersWidth = 51;
            tableFixes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableFixes.Size = new Size(470, 200);
            tableFixes.TabIndex = 0;
            tableFixes.CellValueChanged += TableFixes_CellValueChanged;
            tableFixes.CurrentCellDirtyStateChanged += TableFixes_CurrentCellDirtyStateChanged;
            tableFixes.DataError += TableFixes_DataError;
            // 
            // columnApply
            // 
            columnApply.HeaderText = "Apply";
            columnApply.MinimumWidth = 6;
            columnApply.Name = "columnApply";
            columnApply.Width = 60;
            // 
            // columnCollection
            // 
            columnCollection.HeaderText = "Collection";
            columnCollection.MinimumWidth = 6;
            columnCollection.Name = "columnCollection";
            columnCollection.ReadOnly = true;
            columnCollection.Width = 110;
            // 
            // columnCurrentName
            // 
            columnCurrentName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnCurrentName.HeaderText = "Current name";
            columnCurrentName.MinimumWidth = 6;
            columnCurrentName.Name = "columnCurrentName";
            columnCurrentName.ReadOnly = true;
            // 
            // columnNewName
            // 
            columnNewName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnNewName.HeaderText = "New name";
            columnNewName.MinimumWidth = 6;
            columnNewName.Name = "columnNewName";
            // 
            // panelActions
            // 
            panelActions.Controls.Add(fieldStatus);
            panelActions.Controls.Add(btnUndo);
            panelActions.Controls.Add(btnApply);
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
            // btnUndo
            // 
            btnUndo.Cursor = Cursors.Hand;
            btnUndo.Dock = DockStyle.Right;
            btnUndo.IconChar = FontAwesome.Sharp.IconChar.ArrowRotateLeft;
            btnUndo.IconColor = Color.Black;
            btnUndo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnUndo.IconSize = 25;
            btnUndo.Location = new Point(370, 0);
            btnUndo.Margin = new Padding(4, 3, 4, 3);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(50, 50);
            btnUndo.TabIndex = 3;
            btnUndo.TabStop = false;
            btnUndo.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTipHints.SetToolTip(btnUndo, "Undo the last fix");
            btnUndo.UseVisualStyleBackColor = true;
            btnUndo.Click += BtnUndo_Click;
            // 
            // btnApply
            // 
            btnApply.Cursor = Cursors.Hand;
            btnApply.Dock = DockStyle.Right;
            btnApply.IconChar = FontAwesome.Sharp.IconChar.Check;
            btnApply.IconColor = Color.Black;
            btnApply.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnApply.IconSize = 25;
            btnApply.Location = new Point(420, 0);
            btnApply.Margin = new Padding(4, 3, 4, 3);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(50, 50);
            btnApply.TabIndex = 2;
            btnApply.TabStop = false;
            btnApply.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTipHints.SetToolTip(btnApply, "Apply the ticked renames");
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += BtnApply_Click;
            // 
            // RepairPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableFixes);
            Controls.Add(panelActions);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "RepairPage";
            Size = new Size(470, 250);
            ((System.ComponentModel.ISupportInitialize)tableFixes).EndInit();
            panelActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView tableFixes;
        private Panel panelActions;
        private FlatIconButton btnApply;
        private Label fieldStatus;
        private FlatIconButton btnUndo;
        private DataGridViewCheckBoxColumn columnApply;
        private DataGridViewTextBoxColumn columnCollection;
        private DataGridViewTextBoxColumn columnCurrentName;
        private DataGridViewComboBoxColumn columnNewName;
        private ToolTip toolTipHints;
    }
}
