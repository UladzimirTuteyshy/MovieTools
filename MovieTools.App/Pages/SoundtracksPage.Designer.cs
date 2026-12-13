using MovieTools.App.Controls;

namespace MovieTools.App
{
    partial class SoundtracksPage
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
            tabSoundtracks = new TabControl();
            tabTracks = new TabPage();
            splitTracks = new SplitContainer();
            listPlaylists = new ListBox();
            tableTracks = new DataGridView();
            columnTrackNumber = new DataGridViewTextBoxColumn();
            columnTrackName = new DataGridViewTextBoxColumn();
            columnTrackFolder = new DataGridViewTextBoxColumn();
            panelTracksStatus = new TableLayoutPanel();
            fieldTracksCount = new Label();
            fieldTracksState = new Label();
            btnTracksAdd = new FlatIconButton();
            btnTracksRemove = new FlatIconButton();
            btnTracksUp = new FlatIconButton();
            btnTracksDown = new FlatIconButton();
            btnTracksSave = new FlatIconButton();
            tabCreate = new TabPage();
            toolTipHints = new ToolTip(components);
            tabSoundtracks.SuspendLayout();
            tabTracks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitTracks).BeginInit();
            splitTracks.Panel1.SuspendLayout();
            splitTracks.Panel2.SuspendLayout();
            splitTracks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tableTracks).BeginInit();
            panelTracksStatus.SuspendLayout();
            SuspendLayout();
            // 
            // tabSoundtracks
            // 
            tabSoundtracks.Controls.Add(tabTracks);
            tabSoundtracks.Controls.Add(tabCreate);
            tabSoundtracks.Dock = DockStyle.Fill;
            tabSoundtracks.Location = new Point(0, 0);
            tabSoundtracks.Name = "tabSoundtracks";
            tabSoundtracks.SelectedIndex = 0;
            tabSoundtracks.Size = new Size(470, 250);
            tabSoundtracks.TabIndex = 0;
            tabSoundtracks.SelectedIndexChanged += TabSoundtracks_SelectedIndexChanged;
            // 
            // tabTracks
            // 
            tabTracks.Controls.Add(splitTracks);
            tabTracks.Controls.Add(panelTracksStatus);
            tabTracks.Location = new Point(4, 30);
            tabTracks.Name = "tabTracks";
            tabTracks.Size = new Size(462, 216);
            tabTracks.TabIndex = 0;
            tabTracks.Text = "Tracks";
            tabTracks.UseVisualStyleBackColor = true;
            // 
            // splitTracks
            // 
            splitTracks.Dock = DockStyle.Fill;
            splitTracks.FixedPanel = FixedPanel.Panel1;
            splitTracks.Location = new Point(0, 0);
            splitTracks.Name = "splitTracks";
            // 
            // splitTracks.Panel1
            // 
            splitTracks.Panel1.Controls.Add(listPlaylists);
            splitTracks.Panel1MinSize = 120;
            // 
            // splitTracks.Panel2
            // 
            splitTracks.Panel2.Controls.Add(tableTracks);
            splitTracks.Panel2MinSize = 200;
            splitTracks.Size = new Size(462, 186);
            splitTracks.SplitterDistance = 190;
            splitTracks.SplitterWidth = 6;
            splitTracks.TabIndex = 0;
            // 
            // listPlaylists
            // 
            listPlaylists.Dock = DockStyle.Fill;
            listPlaylists.FormattingEnabled = true;
            listPlaylists.IntegralHeight = false;
            listPlaylists.Location = new Point(0, 0);
            listPlaylists.Name = "listPlaylists";
            listPlaylists.Size = new Size(190, 186);
            listPlaylists.TabIndex = 0;
            listPlaylists.SelectedIndexChanged += ListPlaylists_SelectedIndexChanged;
            // 
            // tableTracks
            // 
            tableTracks.AllowUserToAddRows = false;
            tableTracks.AllowUserToDeleteRows = false;
            tableTracks.AllowUserToResizeRows = false;
            tableTracks.BackgroundColor = Color.White;
            tableTracks.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Lavender;
            dataGridViewCellStyle1.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.Thistle;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tableTracks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tableTracks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableTracks.Columns.AddRange(new DataGridViewColumn[] { columnTrackNumber, columnTrackName, columnTrackFolder });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tableTracks.DefaultCellStyle = dataGridViewCellStyle2;
            tableTracks.Dock = DockStyle.Fill;
            tableTracks.EnableHeadersVisualStyles = false;
            tableTracks.GridColor = Color.LightSteelBlue;
            tableTracks.Location = new Point(0, 0);
            tableTracks.Name = "tableTracks";
            tableTracks.ReadOnly = true;
            tableTracks.RowHeadersVisible = false;
            tableTracks.RowHeadersWidth = 51;
            tableTracks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableTracks.Size = new Size(266, 186);
            tableTracks.TabIndex = 0;
            tableTracks.KeyDown += TableTracks_KeyDown;
            // 
            // columnTrackNumber
            // 
            columnTrackNumber.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnTrackNumber.DefaultCellStyle = dataGridViewCellStyle3;
            columnTrackNumber.HeaderText = "#";
            columnTrackNumber.MinimumWidth = 6;
            columnTrackNumber.Name = "columnTrackNumber";
            columnTrackNumber.ReadOnly = true;
            columnTrackNumber.Resizable = DataGridViewTriState.False;
            columnTrackNumber.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnTrackNumber.Width = 50;
            // 
            // columnTrackName
            // 
            columnTrackName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnTrackName.FillWeight = 60F;
            columnTrackName.HeaderText = "Track";
            columnTrackName.MinimumWidth = 6;
            columnTrackName.Name = "columnTrackName";
            columnTrackName.ReadOnly = true;
            columnTrackName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // columnTrackFolder
            // 
            columnTrackFolder.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnTrackFolder.FillWeight = 40F;
            columnTrackFolder.HeaderText = "Folder";
            columnTrackFolder.MinimumWidth = 6;
            columnTrackFolder.Name = "columnTrackFolder";
            columnTrackFolder.ReadOnly = true;
            columnTrackFolder.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // panelTracksStatus
            // 
            panelTracksStatus.BackColor = Color.Gainsboro;
            panelTracksStatus.ColumnCount = 7;
            panelTracksStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelTracksStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelTracksStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelTracksStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelTracksStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelTracksStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelTracksStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panelTracksStatus.Controls.Add(fieldTracksCount, 0, 0);
            panelTracksStatus.Controls.Add(fieldTracksState, 1, 0);
            panelTracksStatus.Controls.Add(btnTracksAdd, 2, 0);
            panelTracksStatus.Controls.Add(btnTracksRemove, 3, 0);
            panelTracksStatus.Controls.Add(btnTracksUp, 4, 0);
            panelTracksStatus.Controls.Add(btnTracksDown, 5, 0);
            panelTracksStatus.Controls.Add(btnTracksSave, 6, 0);
            panelTracksStatus.Dock = DockStyle.Bottom;
            panelTracksStatus.Location = new Point(0, 186);
            panelTracksStatus.Name = "panelTracksStatus";
            panelTracksStatus.RowCount = 1;
            panelTracksStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelTracksStatus.Size = new Size(462, 30);
            panelTracksStatus.TabIndex = 1;
            // 
            // fieldTracksCount
            // 
            fieldTracksCount.AutoEllipsis = true;
            fieldTracksCount.Dock = DockStyle.Fill;
            fieldTracksCount.Location = new Point(3, 0);
            fieldTracksCount.Name = "fieldTracksCount";
            fieldTracksCount.Size = new Size(104, 30);
            fieldTracksCount.TabIndex = 0;
            fieldTracksCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldTracksState
            // 
            fieldTracksState.AutoEllipsis = true;
            fieldTracksState.Dock = DockStyle.Fill;
            fieldTracksState.Location = new Point(113, 0);
            fieldTracksState.Name = "fieldTracksState";
            fieldTracksState.Size = new Size(104, 30);
            fieldTracksState.TabIndex = 1;
            fieldTracksState.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTracksAdd
            // 
            btnTracksAdd.BackColor = Color.Gainsboro;
            btnTracksAdd.Cursor = Cursors.Hand;
            btnTracksAdd.Dock = DockStyle.Fill;
            btnTracksAdd.FlatAppearance.BorderSize = 0;
            btnTracksAdd.FlatStyle = FlatStyle.Flat;
            btnTracksAdd.IconChar = FontAwesome.Sharp.IconChar.FileAudio;
            btnTracksAdd.IconColor = Color.Black;
            btnTracksAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTracksAdd.IconSize = 22;
            btnTracksAdd.Location = new Point(222, 2);
            btnTracksAdd.Margin = new Padding(2);
            btnTracksAdd.Name = "btnTracksAdd";
            btnTracksAdd.Size = new Size(36, 26);
            btnTracksAdd.TabIndex = 2;
            btnTracksAdd.TabStop = false;
            toolTipHints.SetToolTip(btnTracksAdd, "Add tracks");
            btnTracksAdd.UseVisualStyleBackColor = false;
            btnTracksAdd.Click += BtnTracksAdd_Click;
            // 
            // btnTracksRemove
            // 
            btnTracksRemove.BackColor = Color.Gainsboro;
            btnTracksRemove.Cursor = Cursors.Hand;
            btnTracksRemove.Dock = DockStyle.Fill;
            btnTracksRemove.FlatAppearance.BorderSize = 0;
            btnTracksRemove.FlatStyle = FlatStyle.Flat;
            btnTracksRemove.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnTracksRemove.IconColor = Color.Black;
            btnTracksRemove.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTracksRemove.IconSize = 22;
            btnTracksRemove.Location = new Point(262, 2);
            btnTracksRemove.Margin = new Padding(2);
            btnTracksRemove.Name = "btnTracksRemove";
            btnTracksRemove.Size = new Size(36, 26);
            btnTracksRemove.TabIndex = 3;
            btnTracksRemove.TabStop = false;
            toolTipHints.SetToolTip(btnTracksRemove, "Remove the selected tracks from the playlist");
            btnTracksRemove.UseVisualStyleBackColor = false;
            btnTracksRemove.Click += BtnTracksRemove_Click;
            // 
            // btnTracksUp
            // 
            btnTracksUp.BackColor = Color.Gainsboro;
            btnTracksUp.Cursor = Cursors.Hand;
            btnTracksUp.Dock = DockStyle.Fill;
            btnTracksUp.FlatAppearance.BorderSize = 0;
            btnTracksUp.FlatStyle = FlatStyle.Flat;
            btnTracksUp.IconChar = FontAwesome.Sharp.IconChar.ArrowUp;
            btnTracksUp.IconColor = Color.Black;
            btnTracksUp.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTracksUp.IconSize = 22;
            btnTracksUp.Location = new Point(302, 2);
            btnTracksUp.Margin = new Padding(2);
            btnTracksUp.Name = "btnTracksUp";
            btnTracksUp.Size = new Size(36, 26);
            btnTracksUp.TabIndex = 4;
            btnTracksUp.TabStop = false;
            toolTipHints.SetToolTip(btnTracksUp, "Move up");
            btnTracksUp.UseVisualStyleBackColor = false;
            btnTracksUp.Click += BtnTracksUp_Click;
            // 
            // btnTracksDown
            // 
            btnTracksDown.BackColor = Color.Gainsboro;
            btnTracksDown.Cursor = Cursors.Hand;
            btnTracksDown.Dock = DockStyle.Fill;
            btnTracksDown.FlatAppearance.BorderSize = 0;
            btnTracksDown.FlatStyle = FlatStyle.Flat;
            btnTracksDown.IconChar = FontAwesome.Sharp.IconChar.ArrowDown;
            btnTracksDown.IconColor = Color.Black;
            btnTracksDown.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTracksDown.IconSize = 22;
            btnTracksDown.Location = new Point(342, 2);
            btnTracksDown.Margin = new Padding(2);
            btnTracksDown.Name = "btnTracksDown";
            btnTracksDown.Size = new Size(36, 26);
            btnTracksDown.TabIndex = 5;
            btnTracksDown.TabStop = false;
            toolTipHints.SetToolTip(btnTracksDown, "Move down");
            btnTracksDown.UseVisualStyleBackColor = false;
            btnTracksDown.Click += BtnTracksDown_Click;
            // 
            // btnTracksSave
            // 
            btnTracksSave.BackColor = Color.Gainsboro;
            btnTracksSave.Cursor = Cursors.Hand;
            btnTracksSave.Dock = DockStyle.Fill;
            btnTracksSave.FlatAppearance.BorderSize = 0;
            btnTracksSave.FlatStyle = FlatStyle.Flat;
            btnTracksSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            btnTracksSave.IconColor = Color.Black;
            btnTracksSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTracksSave.IconSize = 22;
            btnTracksSave.Location = new Point(382, 2);
            btnTracksSave.Margin = new Padding(2);
            btnTracksSave.Name = "btnTracksSave";
            btnTracksSave.Size = new Size(36, 26);
            btnTracksSave.TabIndex = 6;
            btnTracksSave.TabStop = false;
            toolTipHints.SetToolTip(btnTracksSave, "Save the playlist");
            btnTracksSave.UseVisualStyleBackColor = false;
            btnTracksSave.Click += BtnTracksSave_Click;
            // 
            // tabCreate
            // 
            tabCreate.Location = new Point(4, 30);
            tabCreate.Name = "tabCreate";
            tabCreate.Size = new Size(462, 216);
            tabCreate.TabIndex = 1;
            tabCreate.Text = "Create";
            tabCreate.UseVisualStyleBackColor = true;
            // 
            // SoundtracksPage
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabSoundtracks);
            Font = new Font("Bookman Old Style", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SoundtracksPage";
            Size = new Size(470, 250);
            tabSoundtracks.ResumeLayout(false);
            tabTracks.ResumeLayout(false);
            splitTracks.Panel1.ResumeLayout(false);
            splitTracks.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitTracks).EndInit();
            splitTracks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tableTracks).EndInit();
            panelTracksStatus.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabSoundtracks;
        private TabPage tabTracks;
        private SplitContainer splitTracks;
        private ListBox listPlaylists;
        private DataGridView tableTracks;
        private DataGridViewTextBoxColumn columnTrackNumber;
        private DataGridViewTextBoxColumn columnTrackName;
        private DataGridViewTextBoxColumn columnTrackFolder;
        private TableLayoutPanel panelTracksStatus;
        private Label fieldTracksCount;
        private Label fieldTracksState;
        private FlatIconButton btnTracksAdd;
        private FlatIconButton btnTracksRemove;
        private FlatIconButton btnTracksUp;
        private FlatIconButton btnTracksDown;
        private FlatIconButton btnTracksSave;
        private TabPage tabCreate;
        private ToolTip toolTipHints;
    }
}