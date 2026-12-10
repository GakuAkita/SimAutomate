namespace SimAutomate
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// <para>デザイナーで必要な変数です。</para>
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// <para>使用中のリソースをすべてクリーンアップします。</para>
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.<para>マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</para></param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// <para>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </para>
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Set variable");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Variables", new System.Windows.Forms.TreeNode[] {
            treeNode1});
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("If");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Conditionals", new System.Windows.Forms.TreeNode[] {
            treeNode3});
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("For");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("While");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Break");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Continue");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Loops", new System.Windows.Forms.TreeNode[] {
            treeNode5,
            treeNode6,
            treeNode7,
            treeNode8});
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Log");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("Show message");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("Output", new System.Windows.Forms.TreeNode[] {
            treeNode10,
            treeNode11});
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Wait");
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("Flow control", new System.Windows.Forms.TreeNode[] {
            treeNode13});
            this.tsMain = new System.Windows.Forms.ToolStrip();
            this.btnNew = new System.Windows.Forms.ToolStripButton();
            this.btnOpen = new System.Windows.Forms.ToolStripButton();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveAs = new System.Windows.Forms.ToolStripButton();
            this.btnImport = new System.Windows.Forms.ToolStripButton();
            this.btnExport = new System.Windows.Forms.ToolStripButton();
            this.sepFile = new System.Windows.Forms.ToolStripSeparator();
            this.btnUndo = new System.Windows.Forms.ToolStripButton();
            this.btnRedo = new System.Windows.Forms.ToolStripButton();
            this.sepEdit = new System.Windows.Forms.ToolStripSeparator();
            this.btnRun = new System.Windows.Forms.ToolStripButton();
            this.btnStop = new System.Windows.Forms.ToolStripButton();
            this.lblDelay = new System.Windows.Forms.ToolStripLabel();
            this.cmbDelay = new System.Windows.Forms.ToolStripComboBox();
            this.sepRun = new System.Windows.Forms.ToolStripSeparator();
            this.btnUp = new System.Windows.Forms.ToolStripButton();
            this.btnDown = new System.Windows.Forms.ToolStripButton();
            this.btnDuplicate = new System.Windows.Forms.ToolStripButton();
            this.btnToggle = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnLanguage = new System.Windows.Forms.ToolStripDropDownButton();
            this.mnuLangEnglish = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLangJapanese = new System.Windows.Forms.ToolStripMenuItem();
            this.btnHelp = new System.Windows.Forms.ToolStripButton();
            this.btnLogout = new System.Windows.Forms.ToolStripButton();
            this.ssMain = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.splitTop = new System.Windows.Forms.SplitContainer();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.tvActions = new System.Windows.Forms.TreeView();
            this.lblActionsTitle = new System.Windows.Forms.Label();
            this.splitCenter = new System.Windows.Forms.SplitContainer();
            this.pnlFlow = new System.Windows.Forms.Panel();
            this.tvFlow = new System.Windows.Forms.TreeView();
            this.cmsFlow = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAddSetVariableStep = new System.Windows.Forms.ToolStripMenuItem();
            this.sepAdd1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAddIfStep = new System.Windows.Forms.ToolStripMenuItem();
            this.sepAdd2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAddForStep = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAddWhileStep = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAddBreakStep = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAddContinueStep = new System.Windows.Forms.ToolStripMenuItem();
            this.sepAdd3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAddLogStep = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAddMessageStep = new System.Windows.Forms.ToolStripMenuItem();
            this.sepAdd4 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAddWaitStep = new System.Windows.Forms.ToolStripMenuItem();
            this.sepFlow1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToggle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.lblFlowTitle = new System.Windows.Forms.Label();
            this.pnlProps = new System.Windows.Forms.Panel();
            this.pgProps = new System.Windows.Forms.PropertyGrid();
            this.lblPropsHint = new System.Windows.Forms.Label();
            this.lblPropsTitle = new System.Windows.Forms.Label();
            this.splitBottom = new System.Windows.Forms.SplitContainer();
            this.pnlOutput = new System.Windows.Forms.Panel();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.cmsLog = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuClearLog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCopyLog = new System.Windows.Forms.ToolStripMenuItem();
            this.lblOutputTitle = new System.Windows.Forms.Label();
            this.pnlVars = new System.Windows.Forms.Panel();
            this.lvVars = new System.Windows.Forms.ListView();
            this.colVarName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colVarValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colVarType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblVarsTitle = new System.Windows.Forms.Label();
            this.tmrRun = new System.Windows.Forms.Timer(this.components);
            this.tsMain.SuspendLayout();
            this.ssMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitTop)).BeginInit();
            this.splitTop.Panel1.SuspendLayout();
            this.splitTop.Panel2.SuspendLayout();
            this.splitTop.SuspendLayout();
            this.pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitCenter)).BeginInit();
            this.splitCenter.Panel1.SuspendLayout();
            this.splitCenter.Panel2.SuspendLayout();
            this.splitCenter.SuspendLayout();
            this.pnlFlow.SuspendLayout();
            this.cmsFlow.SuspendLayout();
            this.pnlProps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitBottom)).BeginInit();
            this.splitBottom.Panel1.SuspendLayout();
            this.splitBottom.Panel2.SuspendLayout();
            this.splitBottom.SuspendLayout();
            this.pnlOutput.SuspendLayout();
            this.cmsLog.SuspendLayout();
            this.pnlVars.SuspendLayout();
            this.SuspendLayout();
            //
            // tsMain
            //
            this.tsMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnNew,
            this.btnOpen,
            this.btnSave,
            this.btnSaveAs,
            this.btnImport,
            this.btnExport,
            this.sepFile,
            this.btnUndo,
            this.btnRedo,
            this.sepEdit,
            this.btnRun,
            this.btnStop,
            this.lblDelay,
            this.cmbDelay,
            this.sepRun,
            this.btnUp,
            this.btnDown,
            this.btnDuplicate,
            this.btnToggle,
            this.btnDelete,
            this.btnLanguage,
            this.btnHelp,
            this.btnLogout});
            this.tsMain.Location = new System.Drawing.Point(0, 0);
            this.tsMain.Name = "tsMain";
            this.tsMain.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tsMain.Size = new System.Drawing.Size(1280, 27);
            this.tsMain.TabIndex = 0;
            //
            // btnNew
            //
            this.btnNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(35, 20);
            this.btnNew.Text = "New";
            this.btnNew.ToolTipText = "New flow (Ctrl+N)";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // btnOpen
            //
            this.btnOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(49, 20);
            this.btnOpen.Text = "Open…";
            this.btnOpen.ToolTipText = "Open a flow (Ctrl+O)";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            //
            // btnSave
            //
            this.btnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(35, 20);
            this.btnSave.Text = "Save";
            this.btnSave.ToolTipText = "Save (Ctrl+S)";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnSaveAs
            //
            this.btnSaveAs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.Size = new System.Drawing.Size(58, 20);
            this.btnSaveAs.Text = "Save as…";
            this.btnSaveAs.ToolTipText = "Save under a new name (Ctrl+Shift+S)";
            this.btnSaveAs.Click += new System.EventHandler(this.btnSaveAs_Click);
            //
            // btnImport
            //
            this.btnImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(55, 20);
            this.btnImport.Text = "Import…";
            this.btnImport.ToolTipText = "Add a flow file shared by someone else to your flows";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            //
            // btnExport
            //
            this.btnExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(53, 20);
            this.btnExport.Text = "Export…";
            this.btnExport.ToolTipText = "Save a copy of this flow to share with others";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // sepFile
            //
            this.sepFile.Name = "sepFile";
            this.sepFile.Size = new System.Drawing.Size(6, 23);
            //
            // btnUndo
            //
            this.btnUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(50, 20);
            this.btnUndo.Text = "↶ Undo";
            this.btnUndo.ToolTipText = "Undo (Ctrl+Z)";
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            //
            // btnRedo
            //
            this.btnRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(48, 20);
            this.btnRedo.Text = "↷ Redo";
            this.btnRedo.ToolTipText = "Redo (Ctrl+Y)";
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            //
            // sepEdit
            //
            this.sepEdit.Name = "sepEdit";
            this.sepEdit.Size = new System.Drawing.Size(6, 23);
            //
            // btnRun
            //
            this.btnRun.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRun.ForeColor = System.Drawing.Color.FromArgb(0, 128, 0);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(42, 20);
            this.btnRun.Text = "▶ Run";
            this.btnRun.ToolTipText = "Run the flow (F5)";
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            //
            // btnStop
            //
            this.btnStop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnStop.ForeColor = System.Drawing.Color.FromArgb(190, 0, 0);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(45, 20);
            this.btnStop.Text = "■ Stop";
            this.btnStop.ToolTipText = "Stop the running flow (Shift+F5)";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // lblDelay
            //
            this.lblDelay.Name = "lblDelay";
            this.lblDelay.Size = new System.Drawing.Size(67, 20);
            this.lblDelay.Text = "Step delay:";
            //
            // cmbDelay
            //
            this.cmbDelay.AutoSize = false;
            this.cmbDelay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDelay.Items.AddRange(new object[] {
            "No delay",
            "100 ms",
            "250 ms",
            "500 ms",
            "1 s"});
            this.cmbDelay.Name = "cmbDelay";
            this.cmbDelay.Size = new System.Drawing.Size(95, 23);
            this.cmbDelay.ToolTipText = "Pause between steps so you can watch the flow run";
            this.cmbDelay.SelectedIndexChanged += new System.EventHandler(this.cmbDelay_SelectedIndexChanged);
            //
            // sepRun
            //
            this.sepRun.Name = "sepRun";
            this.sepRun.Size = new System.Drawing.Size(6, 23);
            //
            // btnUp
            //
            this.btnUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(23, 20);
            this.btnUp.Text = "▲";
            this.btnUp.ToolTipText = "Move the step up (Alt+Up)";
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            //
            // btnDown
            //
            this.btnDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(23, 20);
            this.btnDown.Text = "▼";
            this.btnDown.ToolTipText = "Move the step down (Alt+Down)";
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            //
            // btnDuplicate
            //
            this.btnDuplicate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDuplicate.Name = "btnDuplicate";
            this.btnDuplicate.Size = new System.Drawing.Size(61, 20);
            this.btnDuplicate.Text = "Duplicate";
            this.btnDuplicate.ToolTipText = "Duplicate the step (Ctrl+D)";
            this.btnDuplicate.Click += new System.EventHandler(this.btnDuplicate_Click);
            //
            // btnToggle
            //
            this.btnToggle.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(88, 20);
            this.btnToggle.Text = "Enable/Disable";
            this.btnToggle.ToolTipText = "Skip this step when running (Ctrl+E)";
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
            //
            // btnDelete
            //
            this.btnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(56, 20);
            this.btnDelete.Text = "✕ Delete";
            this.btnDelete.ToolTipText = "Delete the step (Del)";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnLanguage
            //
            this.btnLanguage.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnLanguage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLanguage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLangEnglish,
            this.mnuLangJapanese});
            this.btnLanguage.Name = "btnLanguage";
            this.btnLanguage.Size = new System.Drawing.Size(105, 20);
            this.btnLanguage.Text = "Language / 言語";
            this.btnLanguage.ToolTipText = "Switch the display language";
            //
            // mnuLangEnglish
            //
            this.mnuLangEnglish.Name = "mnuLangEnglish";
            this.mnuLangEnglish.Size = new System.Drawing.Size(180, 22);
            this.mnuLangEnglish.Tag = "en";
            this.mnuLangEnglish.Text = "English";
            this.mnuLangEnglish.Click += new System.EventHandler(this.mnuLanguage_Click);
            //
            // mnuLangJapanese
            //
            this.mnuLangJapanese.Name = "mnuLangJapanese";
            this.mnuLangJapanese.Size = new System.Drawing.Size(180, 22);
            this.mnuLangJapanese.Tag = "ja";
            this.mnuLangJapanese.Text = "日本語";
            this.mnuLangJapanese.Click += new System.EventHandler(this.mnuLanguage_Click);
            //
            // btnHelp
            //
            this.btnHelp.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(80, 20);
            this.btnHelp.Text = "? Expressions";
            this.btnHelp.ToolTipText = "How to write conditions and values";
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            //
            // btnLogout
            //
            this.btnLogout.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnLogout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(53, 20);
            this.btnLogout.Text = "Log out";
            this.btnLogout.ToolTipText = "Log out and sign in as another user";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // ssMain
            //
            this.ssMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblUser});
            this.ssMain.Location = new System.Drawing.Point(0, 778);
            this.ssMain.Name = "ssMain";
            this.ssMain.Size = new System.Drawing.Size(1280, 22);
            this.ssMain.TabIndex = 2;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1232, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Ready";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblUser
            //
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(33, 17);
            this.lblUser.Text = "User:";
            //
            // splitMain
            //
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitMain.Location = new System.Drawing.Point(0, 27);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitMain.Panel1
            //
            this.splitMain.Panel1.Controls.Add(this.splitTop);
            //
            // splitMain.Panel2
            //
            this.splitMain.Panel2.Controls.Add(this.splitBottom);
            this.splitMain.Size = new System.Drawing.Size(1280, 751);
            this.splitMain.SplitterDistance = 510;
            this.splitMain.TabIndex = 1;
            //
            // splitTop
            //
            this.splitTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitTop.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitTop.Location = new System.Drawing.Point(0, 0);
            this.splitTop.Name = "splitTop";
            //
            // splitTop.Panel1
            //
            this.splitTop.Panel1.Controls.Add(this.pnlActions);
            //
            // splitTop.Panel2
            //
            this.splitTop.Panel2.Controls.Add(this.splitCenter);
            this.splitTop.Size = new System.Drawing.Size(1280, 510);
            this.splitTop.SplitterDistance = 190;
            this.splitTop.TabIndex = 0;
            //
            // pnlActions
            //
            this.pnlActions.BackColor = System.Drawing.Color.White;
            this.pnlActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActions.Controls.Add(this.tvActions);
            this.pnlActions.Controls.Add(this.lblActionsTitle);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActions.Location = new System.Drawing.Point(0, 0);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(190, 510);
            this.pnlActions.TabIndex = 0;
            //
            // tvActions
            //
            this.tvActions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tvActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvActions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tvActions.FullRowSelect = true;
            this.tvActions.HideSelection = false;
            this.tvActions.ItemHeight = 24;
            this.tvActions.Location = new System.Drawing.Point(0, 26);
            this.tvActions.Name = "tvActions";
            treeNode1.ForeColor = System.Drawing.Color.FromArgb(0, 90, 180);
            treeNode1.Name = "SetVariableStep";
            treeNode1.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode1.Text = "Set variable";
            treeNode2.ForeColor = System.Drawing.Color.DimGray;
            treeNode2.Name = "catVariables";
            treeNode2.Text = "Variables";
            treeNode3.ForeColor = System.Drawing.Color.FromArgb(150, 60, 160);
            treeNode3.Name = "IfStep";
            treeNode3.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode3.Text = "If";
            treeNode4.ForeColor = System.Drawing.Color.DimGray;
            treeNode4.Name = "catConditionals";
            treeNode4.Text = "Conditionals";
            treeNode5.ForeColor = System.Drawing.Color.FromArgb(0, 128, 70);
            treeNode5.Name = "ForStep";
            treeNode5.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode5.Text = "For";
            treeNode6.ForeColor = System.Drawing.Color.FromArgb(0, 128, 70);
            treeNode6.Name = "WhileStep";
            treeNode6.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode6.Text = "While";
            treeNode7.ForeColor = System.Drawing.Color.FromArgb(0, 128, 70);
            treeNode7.Name = "BreakStep";
            treeNode7.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode7.Text = "Break";
            treeNode8.ForeColor = System.Drawing.Color.FromArgb(0, 128, 70);
            treeNode8.Name = "ContinueStep";
            treeNode8.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode8.Text = "Continue";
            treeNode9.ForeColor = System.Drawing.Color.DimGray;
            treeNode9.Name = "catLoops";
            treeNode9.Text = "Loops";
            treeNode10.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            treeNode10.Name = "LogStep";
            treeNode10.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode10.Text = "Log";
            treeNode11.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            treeNode11.Name = "MessageStep";
            treeNode11.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode11.Text = "Show message";
            treeNode12.ForeColor = System.Drawing.Color.DimGray;
            treeNode12.Name = "catOutput";
            treeNode12.Text = "Output";
            treeNode13.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            treeNode13.Name = "WaitStep";
            treeNode13.NodeFont = new System.Drawing.Font("Segoe UI", 9.5F);
            treeNode13.Text = "Wait";
            treeNode14.ForeColor = System.Drawing.Color.DimGray;
            treeNode14.Name = "catFlowControl";
            treeNode14.Text = "Flow control";
            this.tvActions.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode2,
            treeNode4,
            treeNode9,
            treeNode12,
            treeNode14});
            this.tvActions.ShowLines = false;
            this.tvActions.ShowNodeToolTips = true;
            this.tvActions.ShowPlusMinus = false;
            this.tvActions.ShowRootLines = false;
            this.tvActions.Size = new System.Drawing.Size(188, 482);
            this.tvActions.TabIndex = 1;
            this.tvActions.BeforeCollapse += new System.Windows.Forms.TreeViewCancelEventHandler(this.tvActions_BeforeCollapse);
            this.tvActions.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.tvActions_ItemDrag);
            this.tvActions.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tvActions_NodeMouseDoubleClick);
            this.tvActions.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tvActions_KeyDown);
            //
            // lblActionsTitle
            //
            this.lblActionsTitle.BackColor = System.Drawing.Color.FromArgb(235, 238, 244);
            this.lblActionsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActionsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActionsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblActionsTitle.Name = "lblActionsTitle";
            this.lblActionsTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblActionsTitle.Size = new System.Drawing.Size(188, 26);
            this.lblActionsTitle.TabIndex = 0;
            this.lblActionsTitle.Text = "Actions";
            this.lblActionsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // splitCenter
            //
            this.splitCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitCenter.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitCenter.Location = new System.Drawing.Point(0, 0);
            this.splitCenter.Name = "splitCenter";
            //
            // splitCenter.Panel1
            //
            this.splitCenter.Panel1.Controls.Add(this.pnlFlow);
            //
            // splitCenter.Panel2
            //
            this.splitCenter.Panel2.Controls.Add(this.pnlProps);
            this.splitCenter.Size = new System.Drawing.Size(1086, 510);
            this.splitCenter.SplitterDistance = 742;
            this.splitCenter.TabIndex = 0;
            //
            // pnlFlow
            //
            this.pnlFlow.BackColor = System.Drawing.Color.White;
            this.pnlFlow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFlow.Controls.Add(this.tvFlow);
            this.pnlFlow.Controls.Add(this.lblFlowTitle);
            this.pnlFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFlow.Location = new System.Drawing.Point(0, 0);
            this.pnlFlow.Name = "pnlFlow";
            this.pnlFlow.Size = new System.Drawing.Size(742, 510);
            this.pnlFlow.TabIndex = 0;
            //
            // tvFlow
            //
            this.tvFlow.AllowDrop = true;
            this.tvFlow.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tvFlow.ContextMenuStrip = this.cmsFlow;
            this.tvFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvFlow.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tvFlow.HideSelection = false;
            this.tvFlow.Indent = 22;
            this.tvFlow.ItemHeight = 24;
            this.tvFlow.Location = new System.Drawing.Point(0, 26);
            this.tvFlow.Name = "tvFlow";
            this.tvFlow.ShowNodeToolTips = true;
            this.tvFlow.Size = new System.Drawing.Size(740, 482);
            this.tvFlow.TabIndex = 1;
            this.tvFlow.AfterCollapse += new System.Windows.Forms.TreeViewEventHandler(this.tvFlow_AfterCollapse);
            this.tvFlow.AfterExpand += new System.Windows.Forms.TreeViewEventHandler(this.tvFlow_AfterExpand);
            this.tvFlow.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.tvFlow_ItemDrag);
            this.tvFlow.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvFlow_AfterSelect);
            this.tvFlow.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tvFlow_NodeMouseDoubleClick);
            this.tvFlow.DragDrop += new System.Windows.Forms.DragEventHandler(this.tvFlow_DragDrop);
            this.tvFlow.DragOver += new System.Windows.Forms.DragEventHandler(this.tvFlow_DragOver);
            this.tvFlow.DragLeave += new System.EventHandler(this.tvFlow_DragLeave);
            this.tvFlow.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tvFlow_MouseDown);
            //
            // cmsFlow
            //
            this.cmsFlow.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAdd,
            this.sepFlow1,
            this.mnuMoveUp,
            this.mnuMoveDown,
            this.mnuDuplicate,
            this.mnuToggle,
            this.mnuDelete});
            this.cmsFlow.Name = "cmsFlow";
            this.cmsFlow.Size = new System.Drawing.Size(181, 142);
            this.cmsFlow.Opening += new System.ComponentModel.CancelEventHandler(this.cmsFlow_Opening);
            //
            // mnuAdd
            //
            this.mnuAdd.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAddSetVariableStep,
            this.sepAdd1,
            this.mnuAddIfStep,
            this.sepAdd2,
            this.mnuAddForStep,
            this.mnuAddWhileStep,
            this.mnuAddBreakStep,
            this.mnuAddContinueStep,
            this.sepAdd3,
            this.mnuAddLogStep,
            this.mnuAddMessageStep,
            this.sepAdd4,
            this.mnuAddWaitStep});
            this.mnuAdd.Name = "mnuAdd";
            this.mnuAdd.Size = new System.Drawing.Size(180, 22);
            this.mnuAdd.Text = "Add";
            //
            // mnuAddSetVariableStep
            //
            this.mnuAddSetVariableStep.Name = "mnuAddSetVariableStep";
            this.mnuAddSetVariableStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddSetVariableStep.Text = "Set variable";
            this.mnuAddSetVariableStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // sepAdd1
            //
            this.sepAdd1.Name = "sepAdd1";
            this.sepAdd1.Size = new System.Drawing.Size(177, 6);
            //
            // mnuAddIfStep
            //
            this.mnuAddIfStep.Name = "mnuAddIfStep";
            this.mnuAddIfStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddIfStep.Text = "If";
            this.mnuAddIfStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // sepAdd2
            //
            this.sepAdd2.Name = "sepAdd2";
            this.sepAdd2.Size = new System.Drawing.Size(177, 6);
            //
            // mnuAddForStep
            //
            this.mnuAddForStep.Name = "mnuAddForStep";
            this.mnuAddForStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddForStep.Text = "For";
            this.mnuAddForStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // mnuAddWhileStep
            //
            this.mnuAddWhileStep.Name = "mnuAddWhileStep";
            this.mnuAddWhileStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddWhileStep.Text = "While";
            this.mnuAddWhileStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // mnuAddBreakStep
            //
            this.mnuAddBreakStep.Name = "mnuAddBreakStep";
            this.mnuAddBreakStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddBreakStep.Text = "Break";
            this.mnuAddBreakStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // mnuAddContinueStep
            //
            this.mnuAddContinueStep.Name = "mnuAddContinueStep";
            this.mnuAddContinueStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddContinueStep.Text = "Continue";
            this.mnuAddContinueStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // sepAdd3
            //
            this.sepAdd3.Name = "sepAdd3";
            this.sepAdd3.Size = new System.Drawing.Size(177, 6);
            //
            // mnuAddLogStep
            //
            this.mnuAddLogStep.Name = "mnuAddLogStep";
            this.mnuAddLogStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddLogStep.Text = "Log";
            this.mnuAddLogStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // mnuAddMessageStep
            //
            this.mnuAddMessageStep.Name = "mnuAddMessageStep";
            this.mnuAddMessageStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddMessageStep.Text = "Show message";
            this.mnuAddMessageStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // sepAdd4
            //
            this.sepAdd4.Name = "sepAdd4";
            this.sepAdd4.Size = new System.Drawing.Size(177, 6);
            //
            // mnuAddWaitStep
            //
            this.mnuAddWaitStep.Name = "mnuAddWaitStep";
            this.mnuAddWaitStep.Size = new System.Drawing.Size(180, 22);
            this.mnuAddWaitStep.Text = "Wait";
            this.mnuAddWaitStep.Click += new System.EventHandler(this.mnuAddAction_Click);
            //
            // sepFlow1
            //
            this.sepFlow1.Name = "sepFlow1";
            this.sepFlow1.Size = new System.Drawing.Size(177, 6);
            //
            // mnuMoveUp
            //
            this.mnuMoveUp.Name = "mnuMoveUp";
            this.mnuMoveUp.Size = new System.Drawing.Size(180, 22);
            this.mnuMoveUp.Text = "Move up";
            this.mnuMoveUp.Click += new System.EventHandler(this.btnUp_Click);
            //
            // mnuMoveDown
            //
            this.mnuMoveDown.Name = "mnuMoveDown";
            this.mnuMoveDown.Size = new System.Drawing.Size(180, 22);
            this.mnuMoveDown.Text = "Move down";
            this.mnuMoveDown.Click += new System.EventHandler(this.btnDown_Click);
            //
            // mnuDuplicate
            //
            this.mnuDuplicate.Name = "mnuDuplicate";
            this.mnuDuplicate.Size = new System.Drawing.Size(180, 22);
            this.mnuDuplicate.Text = "Duplicate";
            this.mnuDuplicate.Click += new System.EventHandler(this.btnDuplicate_Click);
            //
            // mnuToggle
            //
            this.mnuToggle.Name = "mnuToggle";
            this.mnuToggle.Size = new System.Drawing.Size(180, 22);
            this.mnuToggle.Text = "Enable / disable";
            this.mnuToggle.Click += new System.EventHandler(this.btnToggle_Click);
            //
            // mnuDelete
            //
            this.mnuDelete.Name = "mnuDelete";
            this.mnuDelete.Size = new System.Drawing.Size(180, 22);
            this.mnuDelete.Text = "Delete";
            this.mnuDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // lblFlowTitle
            //
            this.lblFlowTitle.BackColor = System.Drawing.Color.FromArgb(235, 238, 244);
            this.lblFlowTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFlowTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFlowTitle.Location = new System.Drawing.Point(0, 0);
            this.lblFlowTitle.Name = "lblFlowTitle";
            this.lblFlowTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblFlowTitle.Size = new System.Drawing.Size(740, 26);
            this.lblFlowTitle.TabIndex = 0;
            this.lblFlowTitle.Text = "Flow";
            this.lblFlowTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlProps
            //
            this.pnlProps.BackColor = System.Drawing.Color.White;
            this.pnlProps.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProps.Controls.Add(this.pgProps);
            this.pnlProps.Controls.Add(this.lblPropsHint);
            this.pnlProps.Controls.Add(this.lblPropsTitle);
            this.pnlProps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProps.Location = new System.Drawing.Point(0, 0);
            this.pnlProps.Name = "pnlProps";
            this.pnlProps.Size = new System.Drawing.Size(340, 510);
            this.pnlProps.TabIndex = 0;
            //
            // pgProps
            //
            this.pgProps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pgProps.Location = new System.Drawing.Point(0, 90);
            this.pgProps.Name = "pgProps";
            this.pgProps.Size = new System.Drawing.Size(338, 418);
            this.pgProps.TabIndex = 2;
            this.pgProps.ToolbarVisible = false;
            this.pgProps.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.pgProps_PropertyValueChanged);
            //
            // lblPropsHint
            //
            this.lblPropsHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPropsHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblPropsHint.Location = new System.Drawing.Point(0, 26);
            this.lblPropsHint.Name = "lblPropsHint";
            this.lblPropsHint.Padding = new System.Windows.Forms.Padding(6);
            this.lblPropsHint.Size = new System.Drawing.Size(338, 64);
            this.lblPropsHint.TabIndex = 1;
            this.lblPropsHint.Text = "Select a step in the flow to edit it.";
            //
            // lblPropsTitle
            //
            this.lblPropsTitle.BackColor = System.Drawing.Color.FromArgb(235, 238, 244);
            this.lblPropsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPropsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPropsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPropsTitle.Name = "lblPropsTitle";
            this.lblPropsTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblPropsTitle.Size = new System.Drawing.Size(338, 26);
            this.lblPropsTitle.TabIndex = 0;
            this.lblPropsTitle.Text = "Properties";
            this.lblPropsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // splitBottom
            //
            this.splitBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitBottom.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitBottom.Location = new System.Drawing.Point(0, 0);
            this.splitBottom.Name = "splitBottom";
            //
            // splitBottom.Panel1
            //
            this.splitBottom.Panel1.Controls.Add(this.pnlOutput);
            //
            // splitBottom.Panel2
            //
            this.splitBottom.Panel2.Controls.Add(this.pnlVars);
            this.splitBottom.Size = new System.Drawing.Size(1280, 237);
            this.splitBottom.SplitterDistance = 846;
            this.splitBottom.TabIndex = 0;
            //
            // pnlOutput
            //
            this.pnlOutput.BackColor = System.Drawing.Color.White;
            this.pnlOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOutput.Controls.Add(this.rtbLog);
            this.pnlOutput.Controls.Add(this.lblOutputTitle);
            this.pnlOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOutput.Location = new System.Drawing.Point(0, 0);
            this.pnlOutput.Name = "pnlOutput";
            this.pnlOutput.Size = new System.Drawing.Size(846, 237);
            this.pnlOutput.TabIndex = 0;
            //
            // rtbLog
            //
            this.rtbLog.BackColor = System.Drawing.Color.White;
            this.rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbLog.ContextMenuStrip = this.cmsLog;
            this.rtbLog.DetectUrls = false;
            this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbLog.Location = new System.Drawing.Point(0, 26);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(844, 209);
            this.rtbLog.TabIndex = 1;
            this.rtbLog.Text = "";
            this.rtbLog.WordWrap = false;
            //
            // cmsLog
            //
            this.cmsLog.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClearLog,
            this.mnuCopyLog});
            this.cmsLog.Name = "cmsLog";
            this.cmsLog.Size = new System.Drawing.Size(150, 48);
            //
            // mnuClearLog
            //
            this.mnuClearLog.Name = "mnuClearLog";
            this.mnuClearLog.Size = new System.Drawing.Size(149, 22);
            this.mnuClearLog.Text = "Clear output";
            this.mnuClearLog.Click += new System.EventHandler(this.mnuClearLog_Click);
            //
            // mnuCopyLog
            //
            this.mnuCopyLog.Name = "mnuCopyLog";
            this.mnuCopyLog.Size = new System.Drawing.Size(149, 22);
            this.mnuCopyLog.Text = "Copy all";
            this.mnuCopyLog.Click += new System.EventHandler(this.mnuCopyLog_Click);
            //
            // lblOutputTitle
            //
            this.lblOutputTitle.BackColor = System.Drawing.Color.FromArgb(235, 238, 244);
            this.lblOutputTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOutputTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutputTitle.Location = new System.Drawing.Point(0, 0);
            this.lblOutputTitle.Name = "lblOutputTitle";
            this.lblOutputTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblOutputTitle.Size = new System.Drawing.Size(844, 26);
            this.lblOutputTitle.TabIndex = 0;
            this.lblOutputTitle.Text = "Output";
            this.lblOutputTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlVars
            //
            this.pnlVars.BackColor = System.Drawing.Color.White;
            this.pnlVars.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVars.Controls.Add(this.lvVars);
            this.pnlVars.Controls.Add(this.lblVarsTitle);
            this.pnlVars.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVars.Location = new System.Drawing.Point(0, 0);
            this.pnlVars.Name = "pnlVars";
            this.pnlVars.Size = new System.Drawing.Size(430, 237);
            this.pnlVars.TabIndex = 0;
            //
            // lvVars
            //
            this.lvVars.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvVars.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colVarName,
            this.colVarValue,
            this.colVarType});
            this.lvVars.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvVars.FullRowSelect = true;
            this.lvVars.GridLines = true;
            this.lvVars.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvVars.HideSelection = false;
            this.lvVars.Location = new System.Drawing.Point(0, 26);
            this.lvVars.Name = "lvVars";
            this.lvVars.Size = new System.Drawing.Size(428, 209);
            this.lvVars.TabIndex = 1;
            this.lvVars.UseCompatibleStateImageBehavior = false;
            this.lvVars.View = System.Windows.Forms.View.Details;
            //
            // colVarName
            //
            this.colVarName.Text = "Name";
            this.colVarName.Width = 120;
            //
            // colVarValue
            //
            this.colVarValue.Text = "Value";
            this.colVarValue.Width = 220;
            //
            // colVarType
            //
            this.colVarType.Text = "Type";
            this.colVarType.Width = 70;
            //
            // lblVarsTitle
            //
            this.lblVarsTitle.BackColor = System.Drawing.Color.FromArgb(235, 238, 244);
            this.lblVarsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblVarsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVarsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblVarsTitle.Name = "lblVarsTitle";
            this.lblVarsTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblVarsTitle.Size = new System.Drawing.Size(428, 26);
            this.lblVarsTitle.TabIndex = 0;
            this.lblVarsTitle.Text = "Variables";
            this.lblVarsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tmrRun
            //
            this.tmrRun.Interval = 150;
            this.tmrRun.Tick += new System.EventHandler(this.tmrRun_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.ssMain);
            this.Controls.Add(this.tsMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SimAutomate";
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.tsMain.ResumeLayout(false);
            this.tsMain.PerformLayout();
            this.ssMain.ResumeLayout(false);
            this.ssMain.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitTop.Panel1.ResumeLayout(false);
            this.splitTop.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitTop)).EndInit();
            this.splitTop.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.splitCenter.Panel1.ResumeLayout(false);
            this.splitCenter.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitCenter)).EndInit();
            this.splitCenter.ResumeLayout(false);
            this.pnlFlow.ResumeLayout(false);
            this.cmsFlow.ResumeLayout(false);
            this.pnlProps.ResumeLayout(false);
            this.splitBottom.Panel1.ResumeLayout(false);
            this.splitBottom.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitBottom)).EndInit();
            this.splitBottom.ResumeLayout(false);
            this.pnlOutput.ResumeLayout(false);
            this.cmsLog.ResumeLayout(false);
            this.pnlVars.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsMain;
        private System.Windows.Forms.ToolStripButton btnNew;
        private System.Windows.Forms.ToolStripButton btnOpen;
        private System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripButton btnSaveAs;
        private System.Windows.Forms.ToolStripButton btnImport;
        private System.Windows.Forms.ToolStripButton btnExport;
        private System.Windows.Forms.ToolStripSeparator sepFile;
        private System.Windows.Forms.ToolStripButton btnUndo;
        private System.Windows.Forms.ToolStripButton btnRedo;
        private System.Windows.Forms.ToolStripSeparator sepEdit;
        private System.Windows.Forms.ToolStripButton btnRun;
        private System.Windows.Forms.ToolStripButton btnStop;
        private System.Windows.Forms.ToolStripLabel lblDelay;
        private System.Windows.Forms.ToolStripComboBox cmbDelay;
        private System.Windows.Forms.ToolStripSeparator sepRun;
        private System.Windows.Forms.ToolStripButton btnUp;
        private System.Windows.Forms.ToolStripButton btnDown;
        private System.Windows.Forms.ToolStripButton btnDuplicate;
        private System.Windows.Forms.ToolStripButton btnToggle;
        private System.Windows.Forms.ToolStripButton btnDelete;
        private System.Windows.Forms.ToolStripDropDownButton btnLanguage;
        private System.Windows.Forms.ToolStripMenuItem mnuLangEnglish;
        private System.Windows.Forms.ToolStripMenuItem mnuLangJapanese;
        private System.Windows.Forms.ToolStripButton btnHelp;
        private System.Windows.Forms.ToolStripButton btnLogout;
        private System.Windows.Forms.StatusStrip ssMain;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.SplitContainer splitTop;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.TreeView tvActions;
        private System.Windows.Forms.Label lblActionsTitle;
        private System.Windows.Forms.SplitContainer splitCenter;
        private System.Windows.Forms.Panel pnlFlow;
        private System.Windows.Forms.TreeView tvFlow;
        private System.Windows.Forms.Label lblFlowTitle;
        private System.Windows.Forms.Panel pnlProps;
        private System.Windows.Forms.PropertyGrid pgProps;
        private System.Windows.Forms.Label lblPropsHint;
        private System.Windows.Forms.Label lblPropsTitle;
        private System.Windows.Forms.SplitContainer splitBottom;
        private System.Windows.Forms.Panel pnlOutput;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Label lblOutputTitle;
        private System.Windows.Forms.Panel pnlVars;
        private System.Windows.Forms.ListView lvVars;
        private System.Windows.Forms.ColumnHeader colVarName;
        private System.Windows.Forms.ColumnHeader colVarValue;
        private System.Windows.Forms.ColumnHeader colVarType;
        private System.Windows.Forms.Label lblVarsTitle;
        private System.Windows.Forms.ContextMenuStrip cmsFlow;
        private System.Windows.Forms.ToolStripMenuItem mnuAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuAddSetVariableStep;
        private System.Windows.Forms.ToolStripSeparator sepAdd1;
        private System.Windows.Forms.ToolStripMenuItem mnuAddIfStep;
        private System.Windows.Forms.ToolStripSeparator sepAdd2;
        private System.Windows.Forms.ToolStripMenuItem mnuAddForStep;
        private System.Windows.Forms.ToolStripMenuItem mnuAddWhileStep;
        private System.Windows.Forms.ToolStripMenuItem mnuAddBreakStep;
        private System.Windows.Forms.ToolStripMenuItem mnuAddContinueStep;
        private System.Windows.Forms.ToolStripSeparator sepAdd3;
        private System.Windows.Forms.ToolStripMenuItem mnuAddLogStep;
        private System.Windows.Forms.ToolStripMenuItem mnuAddMessageStep;
        private System.Windows.Forms.ToolStripSeparator sepAdd4;
        private System.Windows.Forms.ToolStripMenuItem mnuAddWaitStep;
        private System.Windows.Forms.ToolStripSeparator sepFlow1;
        private System.Windows.Forms.ToolStripMenuItem mnuMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuMoveDown;
        private System.Windows.Forms.ToolStripMenuItem mnuDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuToggle;
        private System.Windows.Forms.ToolStripMenuItem mnuDelete;
        private System.Windows.Forms.ContextMenuStrip cmsLog;
        private System.Windows.Forms.ToolStripMenuItem mnuClearLog;
        private System.Windows.Forms.ToolStripMenuItem mnuCopyLog;
        private System.Windows.Forms.Timer tmrRun;
    }
}
