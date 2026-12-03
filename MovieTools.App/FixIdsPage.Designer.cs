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
            columnNew = new DataGridViewComboBoxColumn();
            columnDiff = new DataGridViewTextBoxColumn();
            panelFixActions = new Panel();
            btnFixUndo = new FlatIconButton();
            btnFixApply = new FontAwesome.Sharp.IconButton();
            btnFixBack = new FontAwesome.Sharp.IconButton();
            fieldFixStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)tableFixes).BeginInit();
            panelFixActions.SuspendLayout();
            SuspendLayout();
            // 
            // tableFixes
            // 
            tableFixes.AllowUserToAddRows = false;
            tableFixes.AllowUserToDeleteRows = false;
            tableFixes.BackgroundColor = Color.White;
            tableFixes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableFixes.Columns.AddRange(new DataGridViewColumn[] { columnApply, columnCollection, columnOld, columnNew, columnDiff });
            tableFixes.Dock = DockStyle.Fill;
            tableFixes.Location = new Point(0, 0);
            tableFixes.MultiSelect = false;
            tableFixes.Name = "tableFixes";
            tableFixes.RowHeadersVisible = false;
            tableFixes.RowHeadersWidth = 51;
            tableFixes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableFixes.Size = new Size(500, 256);
            tableFixes.TabIndex = 0;
            tableFixes.CellValueChanged += TableFixes_CellValueChanged;
            tableFixes.CurrentCellDirtyStateChanged += TableFixes_CurrentCellDirtyStateChanged;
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
            columnCollection.Width = 90;
            // 
            // columnOld
            // 
            columnOld.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnOld.HeaderText = "Current Name";
            columnOld.MinimumWidth = 6;
            columnOld.Name = "columnOld";
            columnOld.ReadOnly = true;
            // 
            // columnNew
            // 
            columnNew.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnNew.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            columnNew.HeaderText = "New name";
            columnNew.MinimumWidth = 6;
            columnNew.Name = "columnNew";
            // 
            // columnDiff
            // 
            columnDiff.HeaderText = "Diff";
            columnDiff.MinimumWidth = 6;
            columnDiff.Name = "columnDiff";
            columnDiff.ReadOnly = true;
            columnDiff.Width = 60;
            // 
            // panelFixActions
            // 
            panelFixActions.Controls.Add(btnFixUndo);
            panelFixActions.Controls.Add(btnFixApply);
            panelFixActions.Controls.Add(btnFixBack);
            panelFixActions.Controls.Add(fieldFixStatus);
            panelFixActions.Dock = DockStyle.Bottom;
            panelFixActions.Location = new Point(0, 256);
            panelFixActions.Name = "panelFixActions";
            panelFixActions.Size = new Size(500, 44);
            panelFixActions.TabIndex = 1;
            // 
            // btnFixUndo
            // 
            btnFixUndo.IconChar = FontAwesome.Sharp.IconChar.None;
            btnFixUndo.IconColor = Color.Black;
            btnFixUndo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnFixUndo.Location = new Point(165, 7);
            btnFixUndo.Name = "btnFixUndo";
            btnFixUndo.Size = new Size(94, 29);
            btnFixUndo.TabIndex = 3;
            btnFixUndo.TabStop = false;
            btnFixUndo.Text = "Undo";
            btnFixUndo.UseVisualStyleBackColor = true;
            btnFixUndo.Click += BtnFixUndo_Click;
            // 
            // btnFixApply
            // 
            btnFixApply.IconChar = FontAwesome.Sharp.IconChar.None;
            btnFixApply.IconColor = Color.Black;
            btnFixApply.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnFixApply.Location = new Point(265, 7);
            btnFixApply.Name = "btnFixApply";
            btnFixApply.Size = new Size(54, 29);
            btnFixApply.TabIndex = 2;
            btnFixApply.Text = "Apply";
            btnFixApply.UseVisualStyleBackColor = true;
            btnFixApply.Click += BtnFixApply_Click;
            // 
            // btnFixBack
            // 
            btnFixBack.IconChar = FontAwesome.Sharp.IconChar.None;
            btnFixBack.IconColor = Color.Black;
            btnFixBack.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnFixBack.Location = new Point(344, 7);
            btnFixBack.Name = "btnFixBack";
            btnFixBack.Size = new Size(54, 29);
            btnFixBack.TabIndex = 1;
            btnFixBack.Text = "Back";
            btnFixBack.UseVisualStyleBackColor = true;
            btnFixBack.Click += BtnFixBack_Click;
            // 
            // fieldFixStatus
            // 
            fieldFixStatus.AutoEllipsis = true;
            fieldFixStatus.Location = new Point(49, 11);
            fieldFixStatus.Name = "fieldFixStatus";
            fieldFixStatus.Size = new Size(158, 25);
            fieldFixStatus.TabIndex = 0;
            fieldFixStatus.Text = "label1";
            // 
            // FixIdsPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableFixes);
            Controls.Add(panelFixActions);
            Name = "FixIdsPage";
            Size = new Size(500, 300);
            ((System.ComponentModel.ISupportInitialize)tableFixes).EndInit();
            panelFixActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView tableFixes;
        private DataGridViewCheckBoxColumn columnApply;
        private DataGridViewTextBoxColumn columnCollection;
        private DataGridViewTextBoxColumn columnOld;
        private DataGridViewComboBoxColumn columnNew;
        private DataGridViewTextBoxColumn columnDiff;
        private Panel panelFixActions;
        private FontAwesome.Sharp.IconButton btnFixApply;
        private FontAwesome.Sharp.IconButton btnFixBack;
        private Label fieldFixStatus;
        private FlatIconButton btnFixUndo;
    }
}
