using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimAutomate.Engine;
using SimAutomate.Localization;
using SimAutomate.Model;

namespace SimAutomate
{
    /// <summary>
    /// Flow designer: toolbox on the left, the sequence as a tree in the middle,
    /// properties of the selected step on the right, output and variables at the bottom.
    /// The layout lives in MainForm.Designer.cs (open it with the Windows Forms designer).
    /// Texts are translated at runtime from Localization\Strings*.resx by <see cref="ApplyLanguage"/>:
    /// a control or menu item named X uses the keys UI_X (text) and UI_X_Tip (tooltip).
    /// </summary>
    public partial class MainForm : Form
    {
        // ------------------------------------------------------------------ catalog

        /// <summary>All actions. The toolbox node and the "Add" menu item of each are named after the type.</summary>
        private static readonly Type[] Catalog =
        {
            typeof(SetVariableStep), typeof(IfStep), typeof(ForStep), typeof(WhileStep), typeof(BreakStep),
            typeof(ContinueStep), typeof(LogStep), typeof(MessageStep), typeof(WaitStep),
        };

        /// <summary>Finds an action type by its class name; null if the name is not in the catalog.</summary>
        private static Type ActionType(string name) { return Catalog.FirstOrDefault(t => t.Name == name); }

        /// <summary>Creates a new step of the given type with its default settings.</summary>
        private static Step CreateStep(Type type) { return (Step)Activator.CreateInstance(type); }

        /// <summary>Text colour of a step in the flow tree, by kind of action; grey when disabled.</summary>
        private static Color ColorFor(Step step)
        {
            if (!step.Enabled) return Color.Gray;
            if (step is SetVariableStep) return Color.FromArgb(0, 90, 180);
            if (step is IfStep) return Color.FromArgb(150, 60, 160);
            if (step is LoopStep || step is BreakStep || step is ContinueStep) return Color.FromArgb(0, 128, 70);
            return Color.FromArgb(40, 40, 40);
        }

        // ------------------------------------------------------------------ helper types

        private sealed class NodeTag
        {
            public Step Step;              // null for Then/Else branch nodes and placeholders
            public List<Step> Owner;       // list containing Step
            public List<Step> Container;   // list new steps go into when this node is the target (loops, branches, placeholders)
        }

        private sealed class DragPayload
        {
            public Type NewType;
            public Step Moving;
        }

        private sealed class DropTarget
        {
            public List<Step> List; public int Index; public TreeNode Node; public string Where;
        }

        private sealed class LogEntry
        {
            public string Text; public Color Color;
        }

        // ------------------------------------------------------------------ state

        private FlowDocument _doc;
        private string _filePath;
        private string _savedXml, _currentXml;
        private readonly Stack<string> _undo = new Stack<string>();
        private readonly Stack<string> _redo = new Stack<string>();
        private readonly Dictionary<Step, TreeNode> _nodeOf = new Dictionary<Step, TreeNode>();
        private readonly HashSet<object> _collapsed = new HashSet<object>();
        private bool _rebuilding;

        private bool _running;
        private CancellationTokenSource _cts;
        private RunContext _ctx;
        private TreeNode _runNode, _dropNode;
        private readonly ConcurrentQueue<LogEntry> _logQueue = new ConcurrentQueue<LogEntry>();
        private int _logLines;

        private readonly string _userId;
        private readonly UserLibrary _library;

        /// <summary>
        /// Builds the form for the logged-in user and loads the flow that user had open last,
        /// or the sample flow the first time (skipped in the Visual Studio designer).
        /// </summary>
        public MainForm(string userId)
        {
            _userId = userId;
            InitializeComponent();
            if (IsInDesigner) return;

            pgProps.PropertySort = PropertySort.Categorized;
            cmbDelay.SelectedIndex = 0;
            tvActions.ExpandAll();
            tvActions.SelectedNode = tvActions.Nodes[0].Nodes[0];

            _library = UserLibrary.ForUser(userId);
            LoadStartupDocument();
            ApplyLanguage();
        }

        private bool IsInDesigner { get { return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode; } }

        // ================================================================== language

        /// <summary>Switches to the language stored in the clicked menu item's Tag and remembers the choice.</summary>
        private void mnuLanguage_Click(object sender, EventArgs e)
        {
            var code = (string)((ToolStripItem)sender).Tag;
            if (code == L.Code) return;
            L.SetLanguage(code);
            Properties.Settings.Default.Language = code;
            Properties.Settings.Default.Save();
            ApplyLanguage();
            SetStatus(L.T("Status_LanguageChanged"));
        }

        /// <summary>Puts every text on the form into the current language.</summary>
        private void ApplyLanguage()
        {
            SuspendLayout();
            ApplyFonts();
            TranslateItems(tsMain.Items);
            TranslateItems(cmsFlow.Items);
            TranslateItems(cmsLog.Items);
            TranslateControls(this);

            lblUser.Text = L.F("Status_User", _userId.Replace("&", "&&")); // a single & would be shown as an underline
            colVarName.Text = L.T("UI_colVarName");
            colVarValue.Text = L.T("UI_colVarValue");
            colVarType.Text = L.T("UI_colVarType");

            foreach (TreeNode cat in tvActions.Nodes)
            {
                cat.Text = L.T("UI_" + cat.Name);
                foreach (TreeNode n in cat.Nodes)
                {
                    n.Text = L.T("Step_" + n.Name);
                    n.ToolTipText = L.T("Action_" + n.Name) + "\n" + L.T("UI_DragHint");
                }
            }

            int delay = cmbDelay.SelectedIndex;
            cmbDelay.Items.Clear();
            for (int i = 0; i < 5; i++) cmbDelay.Items.Add(L.T("Delay_" + i));
            cmbDelay.SelectedIndex = Math.Max(0, delay);

            mnuLangEnglish.Checked = L.Code == "en";
            mnuLangJapanese.Checked = L.Code == "ja";

            if (!_running) SetStatus(L.T("Status_Ready"));
            ResumeLayout();

            var path = tvFlow.SelectedNode == null ? null : PathOf(tvFlow.SelectedNode);
            RebuildTree(null, path);
            pgProps.SelectedObject = null; // forces the grid to re-read the translated names
            OnSelectionChanged();
            UpdateTitle();
        }

        // ------------------------------------------------------------------ fonts

        private const string LatinUiFont = "Segoe UI";

        /// <summary>
        /// Segoe UI has no Japanese glyphs, so Windows would substitute a larger-looking font for them.
        /// In Japanese the UI font (as set in the designer) is swapped for Yu Gothic UI / Meiryo UI.
        /// </summary>
        private void ApplyFonts()
        {
            string family = UiFontFamily();
            SwapFonts(this, family);
            foreach (var strip in new ToolStrip[] { tsMain, ssMain, cmsFlow, cmsLog }) strip.Font = SwapFont(strip.Font, family);
            foreach (TreeNode cat in tvActions.Nodes)
                foreach (TreeNode n in cat.Nodes) n.NodeFont = SwapFont(n.NodeFont, family);
        }

        /// <summary>UI font family for the current language.</summary>
        internal static string UiFontFamily() { return L.Code == "ja" ? JapaneseUiFont() : LatinUiFont; }

        /// <summary>First installed Japanese UI font, or Segoe UI if there is none.</summary>
        private static string JapaneseUiFont()
        {
            var installed = new HashSet<string>(FontFamily.Families.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
            foreach (var name in new[] { "Yu Gothic UI", "Meiryo UI", "MS UI Gothic" })
                if (installed.Contains(name)) return name;
            return LatinUiFont;
        }

        /// <summary>Applies the UI font family to a control and all its children.</summary>
        internal static void SwapFonts(Control parent, string family)
        {
            parent.Font = SwapFont(parent.Font, family);
            foreach (Control c in parent.Controls) SwapFonts(c, family);
        }

        /// <summary>Same size and style in the other UI font family; other fonts (e.g. Consolas in the log) are kept.</summary>
        private static Font SwapFont(Font font, string family)
        {
            if (font == null || font.Name == family) return font;
            bool uiFont = font.Name == LatinUiFont || font.Name == "Yu Gothic UI" || font.Name == "Meiryo UI" || font.Name == "MS UI Gothic";
            return uiFont ? new Font(family, font.SizeInPoints, font.Style) : font;
        }

        /// <summary>Translates the text and tooltips of toolbar / menu items, including submenus.</summary>
        private static void TranslateItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                if (string.IsNullOrEmpty(item.Name)) continue;
                if (item.Name.StartsWith("mnuAdd") && ActionType(item.Name.Substring(6)) != null)
                    item.Text = L.T("Step_" + item.Name.Substring(6));
                else
                {
                    string text = L.Find("UI_" + item.Name);
                    if (text != null) item.Text = text;
                }
                string tip = L.Find("UI_" + item.Name + "_Tip");
                if (tip != null) item.ToolTipText = tip;
                var dd = item as ToolStripDropDownItem;
                if (dd != null) TranslateItems(dd.DropDownItems);
            }
        }

        /// <summary>Translates every label below the given control.</summary>
        private static void TranslateControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label)
                {
                    string text = L.Find("UI_" + c.Name);
                    if (text != null) c.Text = text;
                }
                TranslateControls(c);
            }
        }

        // ================================================================== toolbar & menu handlers

        /// <summary>Toolbar "New": starts an empty flow.</summary>
        private void btnNew_Click(object sender, EventArgs e) { NewDocument(); }
        /// <summary>Toolbar "Open": loads a flow from a file.</summary>
        private void btnOpen_Click(object sender, EventArgs e) { OpenDocument(); }
        /// <summary>Toolbar "Save": saves to the current file.</summary>
        private void btnSave_Click(object sender, EventArgs e) { SaveDocument(false); }
        /// <summary>Toolbar "Save as": always asks for a file name.</summary>
        private void btnSaveAs_Click(object sender, EventArgs e) { SaveDocument(true); }
        /// <summary>Toolbar "Import": copies a shared flow file into the user's flows and opens it.</summary>
        private void btnImport_Click(object sender, EventArgs e) { ImportDocument(); }
        /// <summary>Toolbar "Export": writes a copy of the flow to a file to give to others.</summary>
        private void btnExport_Click(object sender, EventArgs e) { ExportDocument(); }
        /// <summary>Toolbar "Undo": reverts the last edit.</summary>
        private void btnUndo_Click(object sender, EventArgs e) { Undo(); }
        /// <summary>Toolbar "Redo": reapplies the last undone edit.</summary>
        private void btnRedo_Click(object sender, EventArgs e) { Redo(); }
        /// <summary>Toolbar "Run": starts the flow.</summary>
        private void btnRun_Click(object sender, EventArgs e) { RunFlow(); }
        /// <summary>Toolbar "Stop": cancels the running flow.</summary>
        private void btnStop_Click(object sender, EventArgs e) { StopFlow(); }
        /// <summary>Toolbar / context menu "Move up": moves the selected step up within its list.</summary>
        private void btnUp_Click(object sender, EventArgs e) { MoveSelected(-1); }
        /// <summary>Toolbar / context menu "Move down": moves the selected step down within its list.</summary>
        private void btnDown_Click(object sender, EventArgs e) { MoveSelected(1); }
        /// <summary>Toolbar / context menu "Duplicate": copies the selected step.</summary>
        private void btnDuplicate_Click(object sender, EventArgs e) { DuplicateSelected(); }
        /// <summary>Toolbar / context menu "Enable/disable": toggles the selected step.</summary>
        private void btnToggle_Click(object sender, EventArgs e) { ToggleSelected(); }
        /// <summary>Toolbar / context menu "Delete": removes the selected step.</summary>
        private void btnDelete_Click(object sender, EventArgs e) { DeleteSelected(); }
        /// <summary>Toolbar "Log out": closes the window and goes back to the login.</summary>
        private void btnLogout_Click(object sender, EventArgs e) { LogOut(); }
        /// <summary>Toolbar "Help": shows the expression help.</summary>
        private void btnHelp_Click(object sender, EventArgs e) { ShowHelp(); }

        /// <summary>Applies the new step delay at once, even while a flow is running.</summary>
        private void cmbDelay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ctx != null) _ctx.StepDelayMs = SelectedDelay();
        }

        /// <summary>Context menu "Add": the item name is "mnuAdd" plus the step type to add.</summary>
        private void mnuAddAction_Click(object sender, EventArgs e)
        {
            var type = ActionType(((ToolStripItem)sender).Name.Substring("mnuAdd".Length));
            if (type != null) AddAtSelection(type);
        }

        /// <summary>Enables only the context menu items that make sense for the current selection.</summary>
        private void cmsFlow_Opening(object sender, CancelEventArgs e)
        {
            bool hasStep = SelectedStep != null && !_running;
            mnuAdd.Enabled = !_running;
            mnuMoveUp.Enabled = mnuMoveDown.Enabled = mnuDuplicate.Enabled = mnuToggle.Enabled = mnuDelete.Enabled = hasStep;
        }

        /// <summary>Clears the output panel.</summary>
        private void mnuClearLog_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();
            _logLines = 0;
        }

        /// <summary>Copies the whole output to the clipboard.</summary>
        private void mnuCopyLog_Click(object sender, EventArgs e)
        {
            if (rtbLog.TextLength > 0) Clipboard.SetText(rtbLog.Text);
        }

        /// <summary>Writes the welcome text once the form is visible.</summary>
        private void MainForm_Shown(object sender, EventArgs e)
        {
            Log(L.T("Welcome"), Color.Gray);
        }

        // ================================================================== toolbox handlers

        /// <summary>Keeps the toolbox categories always expanded.</summary>
        private void tvActions_BeforeCollapse(object sender, TreeViewCancelEventArgs e) { e.Cancel = true; }

        /// <summary>Adds the double-clicked action to the flow.</summary>
        private void tvActions_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var type = ActionType(e.Node.Name);
            if (type != null) AddAtSelection(type);
        }

        /// <summary>Adds the selected action to the flow when Enter is pressed.</summary>
        private void tvActions_KeyDown(object sender, KeyEventArgs e)
        {
            var type = tvActions.SelectedNode == null ? null : ActionType(tvActions.SelectedNode.Name);
            if (e.KeyCode == Keys.Enter && type != null) { AddAtSelection(type); e.Handled = true; }
        }

        /// <summary>Starts dragging a new action from the toolbox.</summary>
        private void tvActions_ItemDrag(object sender, ItemDragEventArgs e)
        {
            var type = ActionType(((TreeNode)e.Item).Name);
            if (type != null && !_running) tvActions.DoDragDrop(new DragPayload { NewType = type }, DragDropEffects.Copy);
        }

        // ================================================================== flow tree handlers

        /// <summary>Shows the newly selected step in the Properties panel.</summary>
        private void tvFlow_AfterSelect(object sender, TreeViewEventArgs e) { OnSelectionChanged(); }

        /// <summary>Remembers a node the user collapsed, so a tree rebuild keeps it collapsed.</summary>
        private void tvFlow_AfterCollapse(object sender, TreeViewEventArgs e) { if (!_rebuilding) _collapsed.Add(KeyOf(e.Node)); }

        /// <summary>Forgets the collapsed state of a node the user expanded.</summary>
        private void tvFlow_AfterExpand(object sender, TreeViewEventArgs e) { if (!_rebuilding) _collapsed.Remove(KeyOf(e.Node)); }

        /// <summary>Clears the selection on an empty area; a right-click also selects the node under the mouse.</summary>
        private void tvFlow_MouseDown(object sender, MouseEventArgs e)
        {
            var node = NodeAtY(e.Y);
            if (node == null) tvFlow.SelectedNode = null; // click on empty area = "append to end"
            else if (e.Button == MouseButtons.Right) tvFlow.SelectedNode = node;
            OnSelectionChanged();
        }

        /// <summary>Starts dragging an existing step to another place.</summary>
        private void tvFlow_ItemDrag(object sender, ItemDragEventArgs e)
        {
            var tag = TagOf((TreeNode)e.Item);
            if (tag != null && tag.Step != null && !_running) tvFlow.DoDragDrop(new DragPayload { Moving = tag.Step }, DragDropEffects.Move);
        }

        /// <summary>Moves the focus to the Properties panel to edit the double-clicked step.</summary>
        private void tvFlow_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var t = TagOf(e.Node);
            if (t != null && t.Step != null) pgProps.Focus();
        }

        /// <summary>Removes the drop highlight when the drag leaves the tree.</summary>
        private void tvFlow_DragLeave(object sender, EventArgs e) { SetDropHighlight(null); }

        /// <summary>Records an undo point and refreshes the tree after a property was edited.</summary>
        private void pgProps_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            CommitChange(false);
            RefreshNodes();
        }

        /// <summary>Updates the UI periodically while a flow is running.</summary>
        private void tmrRun_Tick(object sender, EventArgs e) { PumpRunState(); }

        // ================================================================== tree

        /// <summary>The flow data attached to a tree node; null if there is none.</summary>
        private static NodeTag TagOf(TreeNode node) { return node == null ? null : node.Tag as NodeTag; }

        private Step SelectedStep { get { var t = TagOf(tvFlow.SelectedNode); return t == null ? null : t.Step; } }

        /// <summary>Object identifying a node across rebuilds: its step, or the step list of a branch.</summary>
        private static object KeyOf(TreeNode node)
        {
            var t = TagOf(node);
            if (t == null) return node;
            return (object)t.Step ?? t.Container;
        }

        /// <summary>Recreates the whole flow tree, then selects the given step or, if none is given, the node at the given path.</summary>
        private void RebuildTree(Step select = null, int[] selectPath = null)
        {
            _rebuilding = true;
            tvFlow.BeginUpdate();
            try
            {
                _runNode = null; _dropNode = null;
                _nodeOf.Clear();
                tvFlow.Nodes.Clear();
                AddStepNodes(tvFlow.Nodes, _doc.Steps, 0);
                if (_doc.Steps.Count == 0)
                    tvFlow.Nodes.Add(new TreeNode(L.T("Tree_EmptyFlow")) { ForeColor = Color.Gray, Tag = new NodeTag { Container = _doc.Steps } });
                ApplyExpansion(tvFlow.Nodes);

                TreeNode target = null;
                if (select != null) _nodeOf.TryGetValue(select, out target);
                else if (selectPath != null) target = NodeFromPath(selectPath);
                tvFlow.SelectedNode = target;
                if (target != null) target.EnsureVisible();
            }
            finally
            {
                tvFlow.EndUpdate();
                _rebuilding = false;
            }
            OnSelectionChanged();
        }

        /// <summary>Adds a node for each step in the list, including nested steps. loopDepth is the number of enclosing loops.</summary>
        private void AddStepNodes(TreeNodeCollection nodes, List<Step> list, int loopDepth)
        {
            foreach (var step in list)
            {
                var node = new TreeNode { Tag = new NodeTag { Step = step, Owner = list, Container = step is LoopStep ? ((LoopStep)step).Body : null } };
                StyleNode(node, step, loopDepth);
                _nodeOf[step] = node;
                nodes.Add(node);

                var ifs = step as IfStep;
                if (ifs != null)
                {
                    node.Nodes.Add(BranchNode(L.T("Tree_Then"), ifs.Then, loopDepth));
                    node.Nodes.Add(BranchNode(L.T("Tree_Else"), ifs.Else, loopDepth));
                }
                var loop = step as LoopStep;
                if (loop != null)
                {
                    AddStepNodes(node.Nodes, loop.Body, loopDepth + 1);
                    if (loop.Body.Count == 0) node.Nodes.Add(Placeholder(loop.Body));
                }
            }
        }

        /// <summary>Creates the Then or Else node of an If step, with its steps.</summary>
        private TreeNode BranchNode(string text, List<Step> list, int loopDepth)
        {
            var node = new TreeNode(text) { ForeColor = Color.FromArgb(150, 60, 160), Tag = new NodeTag { Container = list } };
            AddStepNodes(node.Nodes, list, loopDepth);
            if (list.Count == 0) node.Nodes.Add(Placeholder(list));
            return node;
        }

        /// <summary>Creates the grey hint node shown inside an empty block.</summary>
        private static TreeNode Placeholder(List<Step> list)
        {
            return new TreeNode(L.T("Tree_Placeholder")) { ForeColor = Color.Silver, Tag = new NodeTag { Container = list } };
        }

        /// <summary>Expands all nodes except those the user collapsed.</summary>
        private void ApplyExpansion(TreeNodeCollection nodes)
        {
            foreach (TreeNode n in nodes)
            {
                if (n.Nodes.Count == 0) continue;
                if (_collapsed.Contains(KeyOf(n))) n.Collapse(); else n.Expand();
                ApplyExpansion(n.Nodes);
            }
        }

        /// <summary>Validation errors of one step, including Break / Continue used outside a loop.</summary>
        private static List<string> ErrorsOf(Step step, int loopDepth)
        {
            var errors = new List<string>();
            step.Validate(errors);
            if ((step is BreakStep || step is ContinueStep) && loopDepth == 0)
                errors.Add(L.F("Err_OutsideLoop", step.Title));
            return errors;
        }

        /// <summary>Sets the text, colour and error tooltip of a step's node.</summary>
        private static void StyleNode(TreeNode node, Step step, int loopDepth)
        {
            var text = new StringBuilder(step.Title);
            if (!string.IsNullOrEmpty(step.Summary)) text.Append("   ").Append(step.Summary.Replace("\r", " ").Replace("\n", " "));
            if (!string.IsNullOrWhiteSpace(step.Comment)) text.Append("      // ").Append(step.Comment);
            if (!step.Enabled) text.Append("   ").Append(L.T("Tree_Disabled"));
            node.Text = text.ToString();

            var errors = ErrorsOf(step, loopDepth);
            node.ForeColor = errors.Count > 0 ? Color.Red : ColorFor(step);
            node.ToolTipText = errors.Count > 0 ? string.Join("\n", errors) : "";
        }

        /// <summary>Refreshes text/colour of all nodes without rebuilding (keeps scroll position).</summary>
        private void RefreshNodes()
        {
            RefreshNodes(tvFlow.Nodes, 0);
            OnSelectionChanged();
        }

        /// <summary>Restyles the given nodes and their children, keeping track of the loop depth.</summary>
        private void RefreshNodes(TreeNodeCollection nodes, int loopDepth)
        {
            foreach (TreeNode n in nodes)
            {
                var t = TagOf(n);
                if (t != null && t.Step != null) StyleNode(n, t.Step, loopDepth);
                RefreshNodes(n.Nodes, loopDepth + (t != null && t.Step is LoopStep ? 1 : 0));
            }
        }

        /// <summary>Position of a node as child indexes from the root. Still usable after the tree is rebuilt.</summary>
        private static int[] PathOf(TreeNode node)
        {
            var path = new List<int>();
            for (var n = node; n != null; n = n.Parent) path.Insert(0, n.Index);
            return path.ToArray();
        }

        /// <summary>Finds the node at a path from PathOf; if it no longer exists, the deepest ancestor that does.</summary>
        private TreeNode NodeFromPath(int[] path)
        {
            TreeNodeCollection nodes = tvFlow.Nodes;
            TreeNode node = null;
            foreach (int i in path)
            {
                if (i >= nodes.Count) break;
                node = nodes[i];
                nodes = node.Nodes;
            }
            return node;
        }

        /// <summary>Visible node at a vertical position, at any horizontal position; null below the last node.</summary>
        private TreeNode NodeAtY(int y)
        {
            for (var n = tvFlow.TopNode; n != null; n = n.NextVisibleNode)
            {
                if (y >= n.Bounds.Top && y < n.Bounds.Bottom) return n;
                if (n.Bounds.Top > y) break;
            }
            return null;
        }

        /// <summary>Updates the Properties panel, hint text and buttons for the selected node.</summary>
        private void OnSelectionChanged()
        {
            var step = SelectedStep;
            if (pgProps.SelectedObject != step) pgProps.SelectedObject = step;
            var t = TagOf(tvFlow.SelectedNode);
            bool hasError = step != null && !string.IsNullOrEmpty(tvFlow.SelectedNode.ToolTipText);

            if (step != null)
            {
                lblPropsHint.Text = step.Title + ": " + L.T("Action_" + step.GetType().Name);
                if (hasError) lblPropsHint.Text += "\n⚠ " + tvFlow.SelectedNode.ToolTipText;
            }
            else if (t != null && t.Container != null)
                lblPropsHint.Text = L.T("Hint_InsideBlock");
            else
                lblPropsHint.Text = L.T("Hint_NoSelection");
            lblPropsHint.ForeColor = hasError ? Color.Firebrick : Color.DimGray;

            UpdateCommands();
        }

        /// <summary>Enables or disables buttons and panels for the current selection and run state.</summary>
        private void UpdateCommands()
        {
            bool edit = !_running, hasStep = SelectedStep != null;
            btnNew.Enabled = btnOpen.Enabled = btnImport.Enabled = btnExport.Enabled = btnLanguage.Enabled = edit;
            btnUndo.Enabled = edit && _undo.Count > 0;
            btnRedo.Enabled = edit && _redo.Count > 0;
            btnRun.Enabled = edit;
            btnStop.Enabled = _running;
            btnUp.Enabled = btnDown.Enabled = btnDuplicate.Enabled = btnToggle.Enabled = btnDelete.Enabled = edit && hasStep;
            tvActions.Enabled = edit;
            pgProps.Enabled = edit;
        }

        // ================================================================== editing

        /// <summary>Where a new step goes for the current selection: inside blocks, otherwise after the selected step.</summary>
        private void InsertionPoint(out List<Step> list, out int index)
        {
            var t = TagOf(tvFlow.SelectedNode);
            if (t == null) { list = _doc.Steps; index = list.Count; return; }
            if (t.Container != null) { list = t.Container; index = list.Count; return; }
            list = t.Owner; index = list.IndexOf(t.Step) + 1;
        }

        /// <summary>Adds a new step of the given type at the insertion point of the current selection.</summary>
        private void AddAtSelection(Type type)
        {
            if (_running) return;
            List<Step> list; int index;
            InsertionPoint(out list, out index);
            Insert(CreateStep(type), list, index);
        }

        /// <summary>Inserts a step into a list (index is clamped to the valid range), records the change and selects the step.</summary>
        private void Insert(Step step, List<Step> list, int index)
        {
            list.Insert(Math.Max(0, Math.Min(index, list.Count)), step);
            CommitChange(true, step);
            SetStatus(L.F("Status_Added", step.Title));
        }

        /// <summary>Moves the selected step within its list: -1 = up, 1 = down.</summary>
        private void MoveSelected(int delta)
        {
            var step = SelectedStep;
            if (step == null || _running) return;
            var list = _doc.FindOwner(step);
            int i = list.IndexOf(step), j = i + delta;
            if (j < 0 || j >= list.Count) { SetStatus(L.T("Status_CantMove")); return; }
            list.RemoveAt(i);
            list.Insert(j, step);
            CommitChange(true, step);
        }

        /// <summary>Moves a step to a position in any list, refusing to move a block into itself.</summary>
        private void MoveStep(Step step, List<Step> target, int index)
        {
            if (FlowDocument.ContainsList(step, target)) { SetStatus(L.T("Status_CantMoveIntoSelf")); return; }
            var owner = _doc.FindOwner(step);
            int old = owner.IndexOf(step);
            if (owner == target && (index == old || index == old + 1)) return;
            owner.RemoveAt(old);
            if (owner == target && old < index) index--;
            target.Insert(index, step);
            CommitChange(true, step);
        }

        /// <summary>Inserts a copy of the selected step right after it.</summary>
        private void DuplicateSelected()
        {
            var step = SelectedStep;
            if (step == null || _running) return;
            var list = _doc.FindOwner(step);
            Insert(FlowDocument.Clone(step), list, list.IndexOf(step) + 1);
        }

        /// <summary>Enables or disables the selected step.</summary>
        private void ToggleSelected()
        {
            var step = SelectedStep;
            if (step == null || _running) return;
            step.Enabled = !step.Enabled;
            CommitChange(false);
            RefreshNodes();
            pgProps.Refresh();
        }

        /// <summary>Deletes the selected step and selects a neighbour, or the parent block if the list is now empty.</summary>
        private void DeleteSelected()
        {
            var step = SelectedStep;
            if (step == null || _running) return;
            var list = _doc.FindOwner(step);
            int i = list.IndexOf(step);
            list.RemoveAt(i);
            Step next = list.Count == 0 ? null : list[Math.Min(i, list.Count - 1)];
            var path = PathOf(tvFlow.SelectedNode);
            CommitChange(true, next, next == null ? path.Take(path.Length - 1).ToArray() : null);
            SetStatus(L.F("Status_Deleted", step.Title));
        }

        /// <summary>Records an undo point if the document changed, then refreshes the view.</summary>
        private void CommitChange(bool rebuild, Step select = null, int[] selectPath = null)
        {
            string xml = _doc.ToXml();
            if (xml != _currentXml)
            {
                _undo.Push(_currentXml);
                _redo.Clear();
                _currentXml = xml;
            }
            if (rebuild) RebuildTree(select, selectPath);
            UpdateTitle();
            UpdateCommands();
        }

        /// <summary>Goes back to the state before the last edit.</summary>
        private void Undo() { Restore(_undo, _redo, "Status_UndoDone"); }
        /// <summary>Reapplies the last undone edit.</summary>
        private void Redo() { Restore(_redo, _undo, "Status_RedoDone"); }

        /// <summary>Loads the latest snapshot of one history stack and saves the current state on the other.</summary>
        private void Restore(Stack<string> from, Stack<string> to, string statusKey)
        {
            if (_running || from.Count == 0) return;
            var path = tvFlow.SelectedNode == null ? null : PathOf(tvFlow.SelectedNode);
            to.Push(_currentXml);
            _currentXml = from.Pop();
            _doc = FlowDocument.FromXml(_currentXml);
            _collapsed.Clear();
            RebuildTree(null, path);
            UpdateTitle();
            SetStatus(L.T(statusKey));
        }

        // ================================================================== drag & drop

        /// <summary>The dragged action or step; null if something else is being dragged.</summary>
        private static DragPayload PayloadOf(DragEventArgs e)
        {
            return e.Data.GetDataPresent(typeof(DragPayload)) ? (DragPayload)e.Data.GetData(typeof(DragPayload)) : null;
        }

        /// <summary>Works out where a drop at the given point goes: before, after or inside the node under it.</summary>
        private DropTarget GetDropTarget(Point pt)
        {
            var node = NodeAtY(pt.Y);
            if (node == null) return new DropTarget { List = _doc.Steps, Index = _doc.Steps.Count, Where = L.T("Drop_End") };
            var t = TagOf(node);
            if (t == null) return null;
            if (t.Step == null)
                return new DropTarget { List = t.Container, Index = t.Container.Count, Node = node, Where = L.T(node.Parent == null ? "Drop_IntoFlow" : "Drop_IntoBlock") };

            double rel = (pt.Y - node.Bounds.Top) / (double)node.Bounds.Height;
            int idx = t.Owner.IndexOf(t.Step);
            if (t.Container != null && rel >= 0.35)
                return new DropTarget { List = t.Container, Index = 0, Node = node, Where = L.F("Drop_StartOf", t.Step.Title) };
            if (rel < 0.5 || t.Container != null)
                return new DropTarget { List = t.Owner, Index = idx, Node = node, Where = L.F("Drop_Before", t.Step.Title) };
            return new DropTarget { List = t.Owner, Index = idx + 1, Node = node, Where = L.F("Drop_After", t.Step.Title) };
        }

        /// <summary>Scrolls near the edges, highlights the drop target and rejects invalid targets.</summary>
        private void tvFlow_DragOver(object sender, DragEventArgs e)
        {
            var p = PayloadOf(e);
            var pt = tvFlow.PointToClient(new Point(e.X, e.Y));

            // auto-scroll near the edges
            var hover = NodeAtY(pt.Y);
            if (pt.Y < 20 && tvFlow.TopNode != null && tvFlow.TopNode.PrevVisibleNode != null) tvFlow.TopNode.PrevVisibleNode.EnsureVisible();
            else if (pt.Y > tvFlow.ClientSize.Height - 20 && hover != null && hover.NextVisibleNode != null) hover.NextVisibleNode.EnsureVisible();

            var target = p == null || _running ? null : GetDropTarget(pt);
            if (target == null || (p.Moving != null && (FlowDocument.ContainsList(p.Moving, target.List) || (target.Node != null && TagOf(target.Node).Step == p.Moving))))
            {
                e.Effect = DragDropEffects.None;
                SetDropHighlight(null);
                return;
            }
            e.Effect = p.Moving != null ? DragDropEffects.Move : DragDropEffects.Copy;
            SetDropHighlight(target.Node);
            SetStatus(L.F(p.Moving != null ? "Drag_Move" : "Drag_Insert", target.Where));
        }

        /// <summary>Inserts the new action or moves the dragged step to the drop target.</summary>
        private void tvFlow_DragDrop(object sender, DragEventArgs e)
        {
            SetDropHighlight(null);
            var p = PayloadOf(e);
            if (p == null || _running) return;
            var target = GetDropTarget(tvFlow.PointToClient(new Point(e.X, e.Y)));
            if (target == null) return;
            if (p.NewType != null) Insert(CreateStep(p.NewType), target.List, target.Index);
            else if (p.Moving != null) MoveStep(p.Moving, target.List, target.Index);
            tvFlow.Focus();
        }

        /// <summary>Moves the blue drop highlight to the given node; null removes it.</summary>
        private void SetDropHighlight(TreeNode node)
        {
            if (_dropNode == node) return;
            if (_dropNode != null && _dropNode.TreeView != null) _dropNode.BackColor = Color.Empty;
            _dropNode = node;
            if (node != null) node.BackColor = Color.FromArgb(200, 225, 255);
        }

        // ================================================================== files

        /// <summary>Makes a document the current one and resets the undo history. path is null for an unsaved flow.</summary>
        private void LoadDocument(FlowDocument doc, string path)
        {
            _doc = doc;
            _filePath = path;
            _currentXml = _savedXml = doc.ToXml();
            _undo.Clear();
            _redo.Clear();
            _collapsed.Clear();
            RebuildTree();
            UpdateTitle();
            if (path != null) RememberLastFlow(path);
        }

        /// <summary>Opens the user's last flow; falls back to the sample flow if there is none or it cannot be read.</summary>
        private void LoadStartupDocument()
        {
            try
            {
                _library.EnsureCreated();
                string last = _library.LastFlow;
                if (last != null)
                {
                    LoadDocument(FlowDocument.Load(last), last);
                    return;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException)
            {
                // Unreadable folder or damaged file: start with the sample instead of failing to start.
            }
            LoadDocument(FlowDocument.CreateSample(), null);
        }

        /// <summary>Records the flow to reopen at the user's next login. Failing to record it is not worth an error.</summary>
        private void RememberLastFlow(string path)
        {
            try { _library.LastFlow = path; }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
        }

        private bool IsDirty { get { return _currentXml != _savedXml; } }

        /// <summary>Shows the file name, unsaved mark (*) and running state in the title bar.</summary>
        private void UpdateTitle()
        {
            string name = _filePath == null ? L.T("Title_Untitled") : Path.GetFileName(_filePath);
            Text = name + (IsDirty ? " *" : "") + " - SimAutomate" + (_running ? " " + L.T("Title_Running") : "");
        }

        /// <summary>Offers to save unsaved changes. Returns false if the user cancels or the save does not succeed.</summary>
        private bool ConfirmDiscard()
        {
            if (!IsDirty) return true;
            var r = MessageBox.Show(this, L.T("Ask_SaveChanges"), "SimAutomate", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (r == DialogResult.Cancel) return false;
            return r == DialogResult.No || SaveDocument(false);
        }

        /// <summary>Starts an empty flow after checking for unsaved changes.</summary>
        private void NewDocument()
        {
            if (_running || !ConfirmDiscard()) return;
            LoadDocument(new FlowDocument(), null);
            SetStatus(L.T("Status_NewFlow"));
        }

        /// <summary>Asks for a file and loads it after checking for unsaved changes.</summary>
        private void OpenDocument()
        {
            if (_running || !ConfirmDiscard()) return;
            using (var dlg = new OpenFileDialog { Filter = L.T("File_FilterOpen"), InitialDirectory = LibraryDirectory() })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    LoadDocument(FlowDocument.Load(dlg.FileName), dlg.FileName);
                    SetStatus(L.F("Status_Opened", dlg.FileName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, L.F("Err_Open", (ex.InnerException ?? ex).Message), "SimAutomate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>The user's Flows folder, created if needed; null (the dialog's own default) if it cannot be created.</summary>
        private string LibraryDirectory()
        {
            try
            {
                _library.EnsureCreated();
                return _library.FlowsDirectory;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>Asks for a flow file from someone else, copies it into the user's flows and opens the copy.</summary>
        private void ImportDocument()
        {
            if (_running || !ConfirmDiscard()) return;
            using (var dlg = new OpenFileDialog { Filter = L.T("File_FilterOpen"), Title = L.T("File_ImportTitle") })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    string copy = _library.Import(dlg.FileName);
                    LoadDocument(FlowDocument.Load(copy), copy);
                    SetStatus(L.F("Status_Imported", Path.GetFileName(copy)));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, L.F("Err_Open", (ex.InnerException ?? ex).Message), "SimAutomate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Writes a copy of the current flow, including unsaved changes, to a file of the user's choice.
        /// The flow stays linked to its own file, so this does not count as saving it.
        /// </summary>
        private void ExportDocument()
        {
            if (_running) return;
            string name = _filePath == null ? L.T("File_DefaultName") : Path.GetFileName(_filePath);
            using (var dlg = new SaveFileDialog { Filter = L.T("File_FilterSave"), DefaultExt = "xml", FileName = name, Title = L.T("File_ExportTitle") })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    _doc.Save(dlg.FileName);
                    SetStatus(L.F("Status_Exported", dlg.FileName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, L.F("Err_Save", ex.Message), "SimAutomate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>Saves the flow, asking for a file name if needed or if saveAs is set. Returns true if it was saved.</summary>
        private bool SaveDocument(bool saveAs)
        {
            if (_running) return false;
            string path = _filePath;
            if (saveAs || path == null)
            {
                using (var dlg = new SaveFileDialog
                {
                    Filter = L.T("File_FilterSave"),
                    DefaultExt = "xml",
                    FileName = path == null ? L.T("File_DefaultName") : Path.GetFileName(path),
                    InitialDirectory = path == null ? LibraryDirectory() : Path.GetDirectoryName(path),
                })
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return false;
                    path = dlg.FileName;
                }
            }
            try
            {
                _doc.Save(path);
                _filePath = path;
                _savedXml = _currentXml;
                UpdateTitle();
                RememberLastFlow(path);
                SetStatus(L.F("Status_Saved", path));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, L.F("Err_Save", ex.Message), "SimAutomate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ================================================================== running

        /// <summary>Delay before each step in milliseconds, from the toolbar selection.</summary>
        private int SelectedDelay()
        {
            switch (cmbDelay.SelectedIndex)
            {
                case 1: return 100;
                case 2: return 250;
                case 3: return 500;
                case 4: return 1000;
                default: return 0;
            }
        }

        /// <summary>Static check of the whole flow before running. Returns the first invalid step.</summary>
        private static Step ValidateFlow(List<Step> list, int loopDepth, List<string> messages)
        {
            Step first = null;
            foreach (var step in list.Where(s => s.Enabled))
            {
                var errors = ErrorsOf(step, loopDepth);
                if (errors.Count > 0)
                {
                    first = first ?? step;
                    foreach (var err in errors) messages.Add(step.Title + " (" + step.Summary + "): " + err);
                }
                foreach (var child in step.ChildLists())
                {
                    var f = ValidateFlow(child, loopDepth + (step is LoopStep ? 1 : 0), messages);
                    first = first ?? f;
                }
            }
            return first;
        }

        /// <summary>Validates the flow, runs it on a worker thread and reports the result in the output.</summary>
        private async void RunFlow()
        {
            if (_running) return;
            tvFlow.Focus(); // commits any pending edit in the property grid

            var problems = new List<string>();
            var bad = ValidateFlow(_doc.Steps, 0, problems);
            if (bad != null)
            {
                Log(L.T("Run_CannotRun"), Color.Firebrick);
                foreach (var p in problems) Log("  • " + p, Color.Firebrick);
                SelectStep(bad);
                SetStatus(L.T("Status_HasErrors"));
                return;
            }
            if (_doc.Steps.Count == 0) { SetStatus(L.T("Status_Empty")); return; }

            _cts = new CancellationTokenSource();
            _ctx = new RunContext(_cts.Token)
            {
                StepDelayMs = SelectedDelay(),
                Log = text => _logQueue.Enqueue(new LogEntry { Text = text, Color = Color.Black }),
                ShowMessage = (text, caption) => Invoke((Action)(() => MessageBox.Show(this, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information)))
            };
            _running = true;
            UpdateCommands();
            UpdateTitle();
            lvVars.Items.Clear();
            Log(L.T("Run_Started"), Color.FromArgb(0, 128, 0));
            SetStatus(L.T("Status_Running"));
            tmrRun.Start();
            var sw = System.Diagnostics.Stopwatch.StartNew();

            var ctx = _ctx;
            var steps = _doc.Steps;
            try
            {
                await Task.Run(() => ctx.RunBlock(steps));
                PumpRunState();
                Log(L.F("Run_Finished", sw.Elapsed.TotalSeconds.ToString("0.00")), Color.FromArgb(0, 128, 0));
                SetStatus(L.T("Status_Finished"));
            }
            catch (OperationCanceledException)
            {
                PumpRunState();
                Log(L.T("Run_Stopped"), Color.DarkOrange);
                SetStatus(L.T("Status_Stopped"));
            }
            catch (FlowException ex)
            {
                PumpRunState();
                Log(L.F("Run_Error", ex.Step.Title + "  " + ex.Step.Summary, ex.Message), Color.Firebrick);
                SetStatus(L.F("Status_Error", ex.Message));
                SelectStep(ex.Step);
            }
            catch (LoopSignal)
            {
                PumpRunState();
                Log(L.T("Run_LoopSignal"), Color.Firebrick);
            }
            catch (Exception ex)
            {
                PumpRunState();
                Log(L.F("Run_Unexpected", ex.Message), Color.Firebrick);
            }
            finally
            {
                tmrRun.Stop();
                SetRunHighlight(null);
                _running = false;
                _cts.Dispose();
                _cts = null;
                _ctx = null;
                UpdateCommands();
                UpdateTitle();
                if (_closeWhenStopped) BeginInvoke((Action)Close);
            }
        }

        /// <summary>Requests cancellation of the running flow; does nothing if none is running.</summary>
        private void StopFlow()
        {
            if (_cts != null) _cts.Cancel();
        }

        /// <summary>Selects the step in the tree and scrolls to it.</summary>
        private void SelectStep(Step step)
        {
            TreeNode node;
            if (step != null && _nodeOf.TryGetValue(step, out node))
            {
                tvFlow.SelectedNode = node;
                node.EnsureVisible();
                OnSelectionChanged();
            }
        }

        /// <summary>Moves log lines, the current step highlight and variable values from the worker to the UI.</summary>
        private void PumpRunState()
        {
            FlushLog();
            var ctx = _ctx;
            if (ctx == null) return;

            TreeNode node = null;
            var cur = ctx.CurrentStep;
            if (cur != null) _nodeOf.TryGetValue(cur, out node);
            SetRunHighlight(node);

            UpdateVariables(ctx.SnapshotVariables());
        }

        /// <summary>Moves the yellow "running" highlight to the given node; null removes it.</summary>
        private void SetRunHighlight(TreeNode node)
        {
            if (_runNode == node) return;
            if (_runNode != null && _runNode.TreeView != null) _runNode.BackColor = Color.Empty;
            _runNode = node;
            if (node != null)
            {
                node.BackColor = Color.FromArgb(255, 236, 150);
                node.EnsureVisible();
            }
        }

        /// <summary>Shows the variables; if the names are unchanged, only changed cells are updated to avoid flicker.</summary>
        private void UpdateVariables(List<KeyValuePair<string, object>> vars)
        {
            bool sameKeys = lvVars.Items.Count == vars.Count;
            for (int i = 0; sameKeys && i < vars.Count; i++) sameKeys = lvVars.Items[i].Text == vars[i].Key;

            if (!sameKeys)
            {
                lvVars.BeginUpdate();
                lvVars.Items.Clear();
                foreach (var kv in vars)
                    lvVars.Items.Add(new ListViewItem(new[] { kv.Key, Values.ToText(kv.Value), Values.TypeName(kv.Value) }));
                lvVars.EndUpdate();
                return;
            }
            for (int i = 0; i < vars.Count; i++)
            {
                var item = lvVars.Items[i];
                string value = Values.ToText(vars[i].Value), type = Values.TypeName(vars[i].Value);
                if (item.SubItems[1].Text != value) item.SubItems[1].Text = value;
                if (item.SubItems[2].Text != type) item.SubItems[2].Text = type;
            }
        }

        // ================================================================== output

        /// <summary>Writes a line to the output. Call on the UI thread only.</summary>
        private void Log(string text, Color color)
        {
            _logQueue.Enqueue(new LogEntry { Text = text, Color = color });
            FlushLog();
        }

        /// <summary>Writes the queued lines to the output, limiting the lines per call and the total length to stay responsive.</summary>
        private void FlushLog()
        {
            if (_logQueue.IsEmpty) return;
            var batch = new List<LogEntry>();
            LogEntry entry;
            while (_logQueue.TryDequeue(out entry)) batch.Add(entry);

            const int maxPerFlush = 500;
            int skipped = Math.Max(0, batch.Count - maxPerFlush);
            if (skipped > 0)
            {
                batch = batch.Skip(skipped).ToList();
                batch.Insert(0, new LogEntry { Text = L.F("Log_Skipped", skipped), Color = Color.Gray });
            }

            if (_logLines > 5000)
            {
                rtbLog.Clear();
                _logLines = 0;
                AppendLine(L.T("Log_Cleared"), Color.Gray);
            }
            string time = DateTime.Now.ToString("HH:mm:ss");
            foreach (var e in batch) AppendLine("[" + time + "] " + e.Text, e.Color);
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.ScrollToCaret();
        }

        /// <summary>Appends one coloured line to the output box.</summary>
        private void AppendLine(string text, Color color)
        {
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(text + "\n");
            _logLines++;
        }

        /// <summary>Shows a text in the status bar.</summary>
        private void SetStatus(string text) { lblStatus.Text = text; }

        /// <summary>Shows the help text with the list of expression functions.</summary>
        private void ShowHelp()
        {
            MessageBox.Show(this, L.F("Help_Text", string.Join(", ", Expr.FunctionNames)), L.T("Help_Caption"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ================================================================== keyboard & closing

        /// <summary>Handles the keyboard shortcuts; the editing ones only work while the flow tree has the focus.</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F5: RunFlow(); return true;
                case Keys.Shift | Keys.F5: StopFlow(); return true;
                case Keys.Control | Keys.N: NewDocument(); return true;
                case Keys.Control | Keys.O: OpenDocument(); return true;
                case Keys.Control | Keys.S: SaveDocument(false); return true;
                case Keys.Control | Keys.Shift | Keys.S: SaveDocument(true); return true;
            }
            if (tvFlow.Focused)
            {
                switch (keyData)
                {
                    case Keys.Delete: DeleteSelected(); return true;
                    case Keys.Control | Keys.D: DuplicateSelected(); return true;
                    case Keys.Control | Keys.E: ToggleSelected(); return true;
                    case Keys.Control | Keys.Z: Undo(); return true;
                    case Keys.Control | Keys.Y: Redo(); return true;
                    case Keys.Alt | Keys.Up: MoveSelected(-1); return true;
                    case Keys.Alt | Keys.Down: MoveSelected(1); return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>True once the window was closed by "Log out" rather than to exit; Program then shows the login again.</summary>
        public bool LoggedOut { get; private set; }

        /// <summary>Set when closing was asked for during a run: the window closes as soon as the run has stopped.</summary>
        private bool _closeWhenStopped;

        /// <summary>Closes the window to go back to the login. Unsaved changes and a running flow are handled as when exiting.</summary>
        private void LogOut()
        {
            LoggedOut = true;
            Close();
        }

        /// <summary>Asks before closing (or logging out) while a flow is running or there are unsaved changes.</summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_running)
            {
                e.Cancel = true; // the window closes once the stopped run has finished (see RunFlow)
                if (_closeWhenStopped) return;
                string ask = LoggedOut ? "Ask_StopAndLogout" : "Ask_StopAndExit";
                if (MessageBox.Show(this, L.T(ask), "SimAutomate", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                {
                    LoggedOut = false;
                    return;
                }
                _closeWhenStopped = true;
                StopFlow();
                return;
            }
            _closeWhenStopped = false;
            if (!ConfirmDiscard())
            {
                LoggedOut = false;
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }
    }
}
