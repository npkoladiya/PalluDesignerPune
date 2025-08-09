using Be.Windows.Forms;
using CH341A_Programmer;
using Microsoft.Data.SqlClient;
//using Microsoft.Identity.Client;
//using Syncfusion.SfDataGrid.XForms;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Data;
//using System.Drawing;
//using System.IO; // Add this at the top if not present
//using System.Linq;
//using System.Runtime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization; // Add this at the top if not present
using System.Windows.Forms;
using Xamarin.Forms.PlatformConfiguration;

//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Xml.Linq;
//using static LinqToDB.Common.Configuration;
//using static OpenTK.Graphics.OpenGL.GL;
using Button = System.Windows.Forms.Button;

namespace GithubDEvelopedCode
{

    public partial class Form6 : Form
    {
        private TreeView treeView;
        private Button btnMoveUp;
        private Button btnMoveDown;
        private TextBox txtRepeat;
        private Panel designLinesPanel;
        private Dictionary<TreeNode, OuterBlockData> outerBlockData = new Dictionary<TreeNode, OuterBlockData>(); // Unique data for outer blocks
        private Dictionary<TreeNode, InnerBlockData> innerBlockData = new Dictionary<TreeNode, InnerBlockData>(); // Unique data for inner blocks
        private Dictionary<TreeNode, List<DesignLine>> designLineData = new Dictionary<TreeNode, List<DesignLine>>(); // Unique design lines for each third-level node
        private RootDesignData RootDesignData = new RootDesignData();
        private List<Panel> thirdLevelPanels = new List<Panel>(); // To manage dynamic design line panels
        public const int LINE_PANEL_HEIGHT = 25;
        public const int LINE_PANEL_WIDTH = 220;
        public const int LINE_TEXTBOX_HEIGHT = 25;
        public const int LINE_WIDTH = 1;
        public const int LINE_SPACE = 1;
        public const int LINE_PER_PICK = 1;
        public const int Y_POSITION = 2;

        private TreeNode copiedOuterBlock = null;
        private Dictionary<TreeNode, OuterBlockData> copiedOuterBlockData = null;
        private Dictionary<TreeNode, InnerBlockData> copiedInnerBlockData = null;
        private Dictionary<TreeNode, List<DesignLine>> copiedDesignLineData = null;

        private TreeNode copiedInnerBlock = null;
        private Dictionary<TreeNode, InnerBlockData> copiedSingleInnerBlockData = null;
        private Dictionary<TreeNode, List<DesignLine>> copiedSingleDesignLineData = null;

        private Dictionary<TreeNode, DesignInfo> designInfoData = new Dictionary<TreeNode, DesignInfo>();

        private ContextMenuStrip treeContextMenu;
        private ToolStripMenuItem copyMenuItem;
        private ToolStripMenuItem pasteMenuItem;
        private ToolStripMenuItem renameMenuItem;
        private ToolStripMenuItem copyInnerMenuItem;
        private ToolStripMenuItem pasteInnerMenuItem;
        private ToolStripMenuItem moveHereMenuItem;
        private List<TreeNode> multiSelectedNodes = new List<TreeNode>();

        private const string DbFilePath = @"C:\Users\Lenovo\Downloads\DBPathPalluDesigner\MyDesignDB7.mdf";
        private const string DbFolderPath = @"C:\Users\Lenovo\Downloads\DBPathPalluDesigner";
        private const string ConnectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + DbFilePath + @";Integrated Security=True;";

        private TreeNode copiedPartyNode = null;
        private List<TreeNode> copiedDesignNodes = null;
        private List<string> copiedDesignJsons = null;

        private TreeNode copiedDesignNode = null;
        private string copiedDesignJson = null;
        private string copiedDesignSourceParty = null;

        private UsbManager _UsbManager = null;


        private string _FileName = "";

        private frmFind _formFind = null;
        private FindOptions _findOptions = new FindOptions();

        private frmGoTo _formGoto = null;

        public const int INNER_BLOCK_START_RPT_COUNT = 1;
        public const int INNER_BLOCK_START_LINE_COUNT = 2;
        public const int INNER_BLOCK_END_LINE_COUNT = 3;
        public const int INNER_BLOCK_END_RPT_COUNT = 4;
        public const int OUTER_BLOCK_START_RPT_COUNT = 5;
        public const int OUTER_BLOCK_START_LINE_COUNT = 6;
        public const int OUTER_BLOCK_END_LINE_COUNT = 7;
        public const int OUTER_BLOCK_END_RPT_COUNT = 8;
        public const int BLOCK_CODE_BIT_4 = 15;
        public const int STOP_BIT_1 = 128; // 8th bit
        public const int LAMP_BIT_1 = 64;  // 7th bit
        public const int BOX_BIT_2 = 48;  // 6-5 th bit

        int ADDRESS_TYPE = 5; // 1 for 128 bytes, 2 for 256 bytes


        public Form6()
        {
            InitializeComponent();
            InitializeTreeContextMenu();
            treeView.AllowDrop = true;
            treeView.ItemDrag += TreeView_ItemDrag;
            treeView.DragEnter += TreeView_DragEnter;
            treeView.DragDrop += TreeView_DragDrop;
            treeView.DrawMode = TreeViewDrawMode.OwnerDrawText;
            treeView.DrawNode += TreeView_DrawNode;
            // InitializeDefaultTreeStructure();

            // Enable mouse wheel zoom

            panelDesignPreview.Focus();
            panelDesignPreview.MouseEnter += (s, e) => panelDesignPreview.Focus();

            btnBx1PK.BackColor = Color.FromArgb(RootDesignData.Petti1ColorID);
            btnBx2PK.BackColor = Color.FromArgb(RootDesignData.Petti2ColorID);
            btnBx3PK.BackColor = Color.FromArgb(RootDesignData.Petti3ColorID);
            btnBx4PK.BackColor = Color.FromArgb(RootDesignData.Petti4ColorID);

            toolTip1.SetToolTip(txtSearch, "Enter Party Name or Design Number if you know then press Find Button");
            toolTip1.SetToolTip(btnAddPartyNode, "Add New Party Name");
            //toolTip1.SetToolTip(btnMoveDown, "Move the selected block down");
            //toolTip1.SetToolTip(txtRepeat, "Enter the repeat count for the block");
            InitializePartyWiseContextMenu();

            ReloadPartyWiseDesigns();

            PartyWiseDesigns.NodeMouseDoubleClick += PartyWiseDesigns_NodeMouseDoubleClick;
            treeViewDesigns.NodeMouseDoubleClick += treeViewDesigns_NodeMouseDoubleClick;
        }

        private void treeViewDesigns_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            // Reuse the UndoHex logic for the selected node
            treeViewDesigns.SelectedNode = e.Node;
            UndoHex_Click(sender, EventArgs.Empty);
            Party_Name.Text = "";
            DesignNumner.Text = "";
        }

        private void MakeHex_Click(object sender, EventArgs e)
        {
            //below code convert single design into sinngle tree node and 
            // also copies design data into DesignInfo structure created for node
            // Existing logic (add node to treeViewDesigns, etc.)


            string designName = DesignNumner.Text.Trim();

            if (!string.IsNullOrEmpty(designName))
            {
                if (designName.Length > 15)
                    designName = designName.Substring(0, 15);

                int newIndex = treeViewDesigns.Nodes.Count;

                var info = new DesignInfo
                {
                    DesignID = (byte)newIndex, //1
                    DesignName = designName,   //15
                    StartAddress = 0,           //2  //updated 
                    NoOfBytes_totDesign = 0,    ///2
                    MaxSaari = (byte)RootDesignData.Repeat,
                    PPI = (byte)RootDesignData.PPI,
                    StopDelay = (byte)RootDesignData.StopDelay,
                    MaxPetty = (byte)RootDesignData.MaxPetti,
                    CutEnable = (byte)RootDesignData.CutEnable,
                    CutPik = (ushort)RootDesignData.CutPick,
                    SarriDesignPik = (ushort)RootDesignData.TotalPick,
                    SarriDesignLines = 0, // Will be calculated later
                    CutDesignLines = 0, // Will be calculated later
                    sarriDgnAddress = 0, // Will be set later
                    cutDgnAddress = 0, // Will be set later
                    //DesignBytes
                };



                // --- Begin new logic for byte array generation ---
                List<byte> designArray = new List<byte>();
                int maxBytesDesign = 0;
                int maxBytesCut = 0;

                // Helper to get high/low byte
                static byte High8(int val) => (byte)((val >> 8) & 0xFF);
                static byte Low8(int val) => (byte)(val & 0xFF);

                // Helper to encode a design row
                byte EncodeDesignRow(DesignLine line)
                {
                    int value = 0;
                    // 8th bit: stop (red)
                    if (line.RoundShapeColor == Color.Red) value |= 128;
                    // 7th bit: lamp (green)
                    if (line.LampShapeColor == Color.LimeGreen) value |= 64;
                    // 6th/5th: Petti-1
                    int petti = line.Petti;
                    value |= ((petti - 1) & 0x3) << 4;
                    // 4th-1st: 0000 (reserved)
                    return (byte)value;
                }

                // Helper to process OB/IB nodes
                void ProcessObNodes(TreeNode designNode, ref int maxBytes)
                {
                    foreach (TreeNode obNode in designNode.Nodes)
                    {
                        if (!outerBlockData.TryGetValue(obNode, out var obData)) continue;

                        // OUTER_BLOCK_START_RPT_COUNT
                        designArray.Add((byte)OUTER_BLOCK_START_RPT_COUNT);
                        designArray.Add(High8(obData.Repeat));
                        designArray.Add(Low8(obData.Repeat));

                        // Calculate total design rows and IB count
                        int ibCount = obNode.Nodes.Count;
                        int totalRows = 0;
                        foreach (TreeNode ibNode in obNode.Nodes)
                        {
                            if (designLineData.TryGetValue(ibNode, out var lines))
                                totalRows += lines.Count;
                        }
                        int totalRowsPlus4IB = totalRows + 4 * ibCount;

                        // OUTER_BLOCK_START_LINE_COUNT
                        designArray.Add((byte)OUTER_BLOCK_START_LINE_COUNT);
                        designArray.Add(High8(totalRowsPlus4IB));
                        designArray.Add(Low8(totalRowsPlus4IB));

                        // For each IB
                        foreach (TreeNode ibNode in obNode.Nodes)
                        {
                            if (!innerBlockData.TryGetValue(ibNode, out var ibData)) continue;
                            if (!designLineData.TryGetValue(ibNode, out var lines)) continue;

                            // INNER_BLOCK_START_RPT_COUNT
                            designArray.Add((byte)INNER_BLOCK_START_RPT_COUNT);
                            designArray.Add(High8(ibData.Repeat));
                            designArray.Add(Low8(ibData.Repeat));

                            // INNER_BLOCK_START_LINE_COUNT
                            designArray.Add((byte)INNER_BLOCK_START_LINE_COUNT);
                            designArray.Add(High8(lines.Count));
                            designArray.Add(Low8(lines.Count));

                            // Design rows
                            foreach (var line in lines)
                            {
                                designArray.Add(EncodeDesignRow(line));
                                int picksByte = line.Picks;
                               // if (byte.TryParse(line.Picks, out byte picksByte))
                                {
                                    designArray.Add(High8(picksByte));
                                    designArray.Add(Low8(picksByte));
                                }
                            }

                            // INNER_BLOCK_END_LINE_COUNT
                            designArray.Add((byte)INNER_BLOCK_END_LINE_COUNT);
                            designArray.Add(High8(lines.Count));
                            designArray.Add(Low8(lines.Count));

                            // INNER_BLOCK_END_RPT_COUNT
                            designArray.Add((byte)INNER_BLOCK_END_RPT_COUNT);
                            designArray.Add(High8(ibData.Repeat));
                            designArray.Add(Low8(ibData.Repeat));
                        }

                        // OUTER_BLOCK_END_LINE_COUNT
                        designArray.Add((byte)OUTER_BLOCK_END_LINE_COUNT);
                        designArray.Add(High8(totalRowsPlus4IB));
                        designArray.Add(Low8(totalRowsPlus4IB));

                        // OUTER_BLOCK_END_RPT_COUNT
                        designArray.Add((byte)OUTER_BLOCK_END_RPT_COUNT);
                        designArray.Add(High8(obData.Repeat));
                        designArray.Add(Low8(obData.Repeat));
                    }
                    maxBytes = designArray.Count;
                }

                // Main design node
                if (treeView.Nodes.Count > 0)
                {
                    ProcessObNodes(treeView.Nodes[0], ref maxBytesDesign);
                    info.SarriDesignLines = (ushort)(maxBytesDesign / 3); // Each design row is 3 bytes
                }

                // Cut node (if present)
                if (treeView.Nodes.Count > 1 && checkBox1.Checked == true)
                {
                    ProcessObNodes(treeView.Nodes[1], ref maxBytesCut);
                    info.CutDesignLines = (ushort)((maxBytesCut - maxBytesDesign) / 3); // Each cut row is 3 bytes
                }


                // Assign to DesignDetail
                info.DesignBytes = designArray.ToList();


                // Assign NoOfBytes to DesignInfo
                info.NoOfBytes_totDesign = (ushort)(maxBytesDesign + (maxBytesCut - maxBytesDesign) + 32); // 38 bytes , other than design bbytes

                // Assign StartAddress
                if (treeViewDesigns.Nodes.Count == 0)
                {
                    info.StartAddress = 256;
                }
                else
                {
                    // Get previous node's info
                    var prevNode = treeViewDesigns.Nodes[treeViewDesigns.Nodes.Count - 1];
                    if (designInfoData.TryGetValue(prevNode, out var prevInfo))
                    {
                        info.StartAddress = (ushort)(prevInfo.StartAddress + prevInfo.NoOfBytes_totDesign);
                        info.StartAddress = (ushort)((info.StartAddress / 128 + 1) * 128); // Align to 128 bytes boundary
                    }
                    else
                    {
                        info.StartAddress = 256;
                    }
                }

                info.sarriDgnAddress = (ushort)(info.StartAddress + 32); // Start address for sarri design
                info.cutDgnAddress = (ushort)(info.sarriDgnAddress + info.SarriDesignLines * 3); // Start address for cut design
                // Store the DesignInfo for this node


                // Add to treeViewDesigns
                TreeNode parent = new TreeNode(designName);
                designInfoData[parent] = info;
                treeViewDesigns.Nodes.Add(parent);
            }
            else
            {
                MessageBox.Show("No Design in Design Box", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            WriteDesignInfoToHexBox();

        }

        private void FillHexBufferWith1To16()
        {
            int size = 65536; // or any buffer size you need
            byte[] buffer = new byte[size];
            for (int i = 0; i < size; i++)
            {
                buffer[i] = (byte)((i % 16) + 1); // 1 to 16 in each row
            }

            // Set the buffer to the HexBox
            hbx_Edit.ByteProvider = new Be.Windows.Forms.DynamicByteProvider(buffer);

            // Optionally update file size status or other UI
            UpdateFileSizeStatus();
        }



        private void btnMoveUp_Click(object sender, EventArgs e)
        {
            TreeNode selectedNode = treeViewDesigns.SelectedNode;
            if (selectedNode == null) return;

            TreeNodeCollection nodes = selectedNode.Parent == null ? treeViewDesigns.Nodes : selectedNode.Parent.Nodes;
            int index = selectedNode.Index;

            if (index > 0)
            {
                nodes.RemoveAt(index);
                nodes.Insert(index - 1, selectedNode);
                treeViewDesigns.SelectedNode = selectedNode;
                selectedNode.EnsureVisible();
                UpdateDesignIDs();
            }
        }

        private void btnMoveDown_Click(object sender, EventArgs e)
        {
            TreeNode selectedNode = treeViewDesigns.SelectedNode;
            if (selectedNode == null) return;

            TreeNodeCollection nodes = selectedNode.Parent == null ? treeViewDesigns.Nodes : selectedNode.Parent.Nodes;
            int index = selectedNode.Index;

            if (index < nodes.Count - 1)
            {
                nodes.RemoveAt(index);
                nodes.Insert(index + 1, selectedNode);
                treeViewDesigns.SelectedNode = selectedNode;
                selectedNode.EnsureVisible();
                UpdateDesignIDs();
            }
        }

        private void UpdateDesignIDs()
        {
            for (byte i = 0; i < treeViewDesigns.Nodes.Count; i++)
            {
                TreeNode node = treeViewDesigns.Nodes[i];
                if (designInfoData.TryGetValue(node, out var info))
                {
                    info.DesignID = i;
                    // Optionally update the child node text if you want to reflect the new ID in the UI
                    foreach (TreeNode child in node.Nodes)
                    {
                        if (child.Text.StartsWith("DesignID:"))
                        {
                            child.Text = $"DesignID: {i}";
                            break;
                        }
                    }
                }
            }
        }

        private void btnDeleteDesignNode_Click(object sender, EventArgs e)
        {
            if (treeViewDesigns.SelectedNode != null)
            {
                treeViewDesigns.Nodes.Remove(treeViewDesigns.SelectedNode);
            }
            else
            {
                MessageBox.Show("Please select a node to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }






        private void InitializePartyWiseContextMenu()
        {
            partyWiseContextMenu = new ContextMenuStrip();
            renamePartyWiseMenuItem = new ToolStripMenuItem("Rename", null, RenamePartyWiseNode_Click);
            partyWiseContextMenu.Items.Add(renamePartyWiseMenuItem);

            PartyWiseDesigns.MouseUp += PartyWiseDesigns_MouseUp;
        }

        private void PartyWiseDesigns_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                TreeNode node = PartyWiseDesigns.GetNodeAt(e.X, e.Y);
                if (node != null)
                {
                    PartyWiseDesigns.SelectedNode = node;
                    // Enable rename for both party and design nodes
                    renamePartyWiseMenuItem.Enabled = true;
                    partyWiseContextMenu.Show(PartyWiseDesigns, e.Location);
                }
            }
        }

        private void RenamePartyWiseNode_Click(object sender, EventArgs e)
        {
            TreeNode node = PartyWiseDesigns.SelectedNode;
            if (node == null) return;

            bool isPartyNode = node.Parent == null;
            string oldName = node.Text;
            string prompt = isPartyNode ? "Enter new party name:" : "Enter new design name:";
            string input = Microsoft.VisualBasic.Interaction.InputBox(prompt, "Rename", oldName);

            if (string.IsNullOrWhiteSpace(input) || input.Trim() == oldName)
                return;

            string newName = input.Trim();

            // Duplicate check
            if (isPartyNode)
            {
                if (PartyWiseDesigns.Nodes.Cast<TreeNode>().Any(n => n != node && n.Text.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("A party with this name already exists.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Update in DB
                try
                {
                    using (var connection = new SqlConnection(ConnectionString))
                    {
                        connection.Open();
                        // Update party name in Parties table
                        string updateParty = "UPDATE Parties SET PartyName = @NewName WHERE PartyName = @OldName";
                        using (var cmd = new SqlCommand(updateParty, connection))
                        {
                            cmd.Parameters.AddWithValue("@NewName", newName);
                            cmd.Parameters.AddWithValue("@OldName", oldName);
                            cmd.ExecuteNonQuery();
                        }
                        // Update all designs under this party
                        string updateDesigns = "UPDATE Designs SET PartyName = @NewName WHERE PartyName = @OldName";
                        using (var cmd = new SqlCommand(updateDesigns, connection))
                        {
                            cmd.Parameters.AddWithValue("@NewName", newName);
                            cmd.Parameters.AddWithValue("@OldName", oldName);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else // Design node
            {
                TreeNode partyNode = node.Parent;
                if (partyNode.Nodes.Cast<TreeNode>().Any(n => n != node && n.Text.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("A design with this name already exists under this party.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Update in DB
                try
                {
                    using (var connection = new SqlConnection(ConnectionString))
                    {
                        connection.Open();
                        string updateDesign = "UPDATE Designs SET DesignNumber = @NewName WHERE DesignNumber = @OldName AND PartyName = @PartyName";
                        using (var cmd = new SqlCommand(updateDesign, connection))
                        {
                            cmd.Parameters.AddWithValue("@NewName", newName);
                            cmd.Parameters.AddWithValue("@OldName", oldName);
                            cmd.Parameters.AddWithValue("@PartyName", partyNode.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Update in tree and refresh
            node.Text = newName;
            ReloadPartyWiseDesigns();
        }

        public void timer1_Tick(object sender, EventArgs e)
        {
            // textBox1.Text = "Timer1 called";
            if (!UsbManager.IsRunning)
            {

                int connectedProgrammer = UsbManager.GetConnectedProgrammer();

                if (connectedProgrammer == 1)
                {
                    // textBox2.Text = "CH341A Connected";
                    // programmerToolStripMenuItem.Visible = false;
                    Donglests.BackColor = Color.LightGreen;
                }
                else
                {
                    //lbl_ConnectionStatus.Text = "No Programmer Connected";
                    //programmerToolStripMenuItem.Visible = false;
                    Donglests.BackColor = Color.Red;
                }
            }
        }

        private void InitialSetup()
        {


            hbx_Edit.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, SystemFonts.MessageBoxFont.Size + float.Parse("2.0"), SystemFonts.MessageBoxFont.Style);

            ManageAbility();

            _UsbManager = new UsbManager();

            timer1.Enabled = true;
        }



        private void ManageAbility(bool readFromChip = false)
        {
            if (hbx_Edit.ByteProvider == null)
            {
                //saveToolStripMenuItem.Enabled = btn_Save.Enabled = false;

                //findToolStripMenuItem.Enabled = false;
                //findNextToolStripMenuItem.Enabled = false;
                //goToToolStripMenuItem.Enabled = false;

                //selectAllToolStripMenuItem.Enabled = false;
            }
            else
            {
                //saveToolStripMenuItem.Enabled = btn_Save.Enabled = (hbx_Edit.ByteProvider.HasChanges() || readFromChip);

                //findToolStripMenuItem.Enabled = true;
                //findNextToolStripMenuItem.Enabled = true;
                //goToToolStripMenuItem.Enabled = true;

                //selectAllToolStripMenuItem.Enabled = true;
            }

            ManageAbilityForCopyAndPaste();
        }

        private void ManageAbilityForCopyAndPaste()
        {
            //copyHexToolStripMenuItem.Enabled = copyToolStripMenuItem.Enabled = hbx_Edit.CanCopy();

            //cutToolStripMenuItem.Enabled = hbx_Edit.CanCut();
            //pasteToolStripMenuItem.Enabled = hbx_Edit.CanPaste();
            //pasteHexToolStripMenuItem.Enabled = hbx_Edit.CanPasteHex();
        }

        public void OpenFile()
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                OpenFile(openFileDialog.FileName);
            }
        }


        private void OpenFile(string fileName)
        {
            if (!File.Exists(fileName))
            {
                Program.ShowMessage("The file you have selected does not exist.");
                return;
            }

            if (CloseFile() == DialogResult.Cancel)
                return;

            try
            {
                DynamicFileByteProvider dynamicFileByteProvider;
                try
                {
                    // try to open in write mode
                    dynamicFileByteProvider = new DynamicFileByteProvider(fileName);
                    dynamicFileByteProvider.Changed += new EventHandler(byteProvider_Changed);
                    dynamicFileByteProvider.LengthChanged += new EventHandler(byteProvider_LengthChanged);
                }
                catch (IOException) // write mode failed
                {
                    try
                    {
                        // try to open in read-only mode
                        dynamicFileByteProvider = new DynamicFileByteProvider(fileName, true);
                        if (Program.ShowQuestion("The file is locked by another process. Do you want to continue and open it in read-only mode?") == DialogResult.No)
                        {
                            dynamicFileByteProvider.Dispose();
                            return;
                        }
                    }
                    catch (IOException) // read-only also failed
                    {
                        // file cannot be opened
                        Program.ShowError("File is locked by another process and cannot be opened!");
                        return;
                    }
                }

                hbx_Edit.ByteProvider = dynamicFileByteProvider;
                _FileName = fileName;

                UpdateFileSizeStatus();
            }
            catch (Exception ex1)
            {
                Program.ShowError(ex1);
                return;
            }
            finally
            {

                ManageAbility();
            }
        }

    
        private void SaveFile()
        {
            if (hbx_Edit.ByteProvider == null)
            {
                MessageBox.Show("No data to save.", "Save Hex", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Intel HEX Files (*.hex)|*.hex|All Files (*.*)|*.*";
                saveFileDialog.Title = "Save as Intel HEX";
                saveFileDialog.FileName = "export.hex";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        long length = hbx_Edit.ByteProvider.Length;
                        byte[] buffer = new byte[length];
                        for (long i = 0; i < length; i++)
                            buffer[i] = hbx_Edit.ByteProvider.ReadByte(i);

                        using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.ASCII))
                        {
                            int bytesPerLine = 16;
                            int address = 0;
                            while (address < buffer.Length)
                            {
                                int count = Math.Min(bytesPerLine, buffer.Length - address);
                                byte checksum = 0;

                                // Start code
                                writer.Write(":");

                                // Byte count
                                writer.Write(count.ToString("X2"));
                                checksum += (byte)count;

                                // Address (high byte, low byte)
                                writer.Write(((address >> 8) & 0xFF).ToString("X2"));
                                checksum += (byte)((address >> 8) & 0xFF);
                                writer.Write((address & 0xFF).ToString("X2"));
                                checksum += (byte)(address & 0xFF);

                                // Record type (00 = data)
                                writer.Write("00");
                                checksum += 0x00;

                                // Data bytes
                                for (int i = 0; i < count; i++)
                                {
                                    byte b = buffer[address + i];
                                    writer.Write(b.ToString("X2"));
                                    checksum += b;
                                }

                                // Two's complement of checksum
                                checksum = (byte)(~checksum + 1);
                                writer.WriteLine(checksum.ToString("X2"));

                                address += count;
                            }

                            // End-of-file record
                            writer.WriteLine(":00000001FF");
                        }
                        MessageBox.Show("Hex file saved successfully.", "Save Hex", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to save hex file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void CleanUp()
        {
            if (hbx_Edit.ByteProvider != null)
            {
                IDisposable byteProvider = hbx_Edit.ByteProvider as IDisposable;
                if (byteProvider != null)
                    byteProvider.Dispose();
                hbx_Edit.ByteProvider = null;
            }
            _FileName = null;
        }

        private DialogResult CloseFile()
        {
            if (hbx_Edit.ByteProvider == null)
                return DialogResult.OK;

            try

            {
                if (hbx_Edit.ByteProvider != null && hbx_Edit.ByteProvider.HasChanges())
                {
                    DialogResult res = MessageBox.Show("The file has been changed. Do you want to save changes?",
                        Program.SoftwareName,
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Warning);

                    if (res == DialogResult.Yes)
                    {
                        SaveFile();
                        CleanUp();
                    }
                    else if (res == DialogResult.No)
                    {
                        CleanUp();
                    }
                    else if (res == DialogResult.Cancel)
                    {
                        return res;
                    }

                    return res;
                }
                else
                {
                    CleanUp();
                    return DialogResult.OK;
                }
            }
            finally
            {
                ManageAbility();
            }
        }

        private void UpdateFileSizeStatus()
        {
            if (hbx_Edit.ByteProvider == null)
                lbl_FileSize.Text = string.Empty;
            else
                lbl_FileSize.Text = Tools.GetDisplayBytes(this.hbx_Edit.ByteProvider.Length);
        }

        private void Find()
        {
            ShowFind();
        }

        private frmFind ShowFind()
        {
            if (_formFind == null || _formFind.IsDisposed)
            {
                _formFind = new frmFind(ref hbx_Edit);
                _formFind.SetFindOptions(_findOptions);
                _formFind.Show(this);
            }
            else
            {
                _formFind.Focus();
            }
            return _formFind;
        }

        private void GoTo()
        {
            if (_formGoto == null || _formGoto.IsDisposed)
            {
                _formGoto = new frmGoTo(ref hbx_Edit);
                _formGoto.SetMaxByteIndex(hbx_Edit.ByteProvider.Length);
                _formGoto.SetDefaultValue(hbx_Edit.SelectionStart);
                _formGoto.Show(this);
            }

        }

        private void FillBuffer()
        {
            frmFill fill = new frmFill(ref hbx_Edit);
            fill.Show();
        }



        private void About()
        {
            frmAbout about = new frmAbout();
            about.Show();
        }



        private void byteProvider_Changed(object sender, EventArgs e)
        {
            ManageAbility();
        }

        private void byteProvider_LengthChanged(object sender, EventArgs e)
        {
            UpdateFileSizeStatus();
        }

        private void btn_Open_Click(object sender, EventArgs e)
        {
            OpenFile();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFile();
        }

        private void hbx_Edit_DragDrop(object sender, DragEventArgs e)
        {
            object oFileNames = e.Data.GetData(DataFormats.FileDrop);
            string[] fileNames = (string[])oFileNames;
            if (fileNames.Length == 1)
            {
                OpenFile(fileNames[0]);
            }
        }

        private void hbx_Edit_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
        }

        private void hbx_Edit_Copied(object sender, EventArgs e)
        {
            ManageAbilityForCopyAndPaste();
        }

        private void hbx_Edit_CopiedHex(object sender, EventArgs e)
        {
            ManageAbilityForCopyAndPaste();
        }

        private void hbx_Edit_CurrentLineChanged(object sender, EventArgs e)
        {
            lbl_Status.Text = string.Format("Ln {0}    Col {1}",
                hbx_Edit.CurrentLine, hbx_Edit.CurrentPositionInLine);

            string bitPresentation = string.Empty;

            byte? currentByte = hbx_Edit.ByteProvider != null && hbx_Edit.ByteProvider.Length > hbx_Edit.SelectionStart
                ? hbx_Edit.ByteProvider.ReadByte(hbx_Edit.SelectionStart)
                : (byte?)null;

            BitInfo bitInfo = currentByte != null ? new BitInfo((byte)currentByte, hbx_Edit.SelectionStart) : null;

            if (bitInfo != null)
            {
                byte currentByteNotNull = (byte)currentByte;
                bitPresentation = string.Format("Bits of Byte {0}: {1}"
                    , hbx_Edit.SelectionStart
                    , bitInfo.ToString()
                    );
            }

            lbl_BitStatus.Text = bitPresentation;
        }

        private void btn_FontSizePlus_Click(object sender, EventArgs e)
        {
            hbx_Edit.Font = new Font(hbx_Edit.Font.FontFamily, hbx_Edit.Font.Size + float.Parse("1.0"), hbx_Edit.Font.Style);
        }

        private void btn_FontSizeMinus_Click(object sender, EventArgs e)
        {
            hbx_Edit.Font = new Font(hbx_Edit.Font.FontFamily, hbx_Edit.Font.Size - float.Parse("1.0"), hbx_Edit.Font.Style);
        }

        
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseFile() == DialogResult.Cancel)
                e.Cancel = true;
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hbx_Edit.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hbx_Edit.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hbx_Edit.Paste();
        }

        private void copyHexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hbx_Edit.CopyHex();
        }

        private void pasteHexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hbx_Edit.PasteHex();
        }

        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowFind();
        }

        private void findNextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowFind().FindNext();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hbx_Edit.SelectAll();
        }

        private void goToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GoTo();
        }
        private void btn_Fill_Click(object sender, EventArgs e)
        {
            FillBuffer();
        }


        public void rdDgn_Click(object sender, EventArgs e)
        {
            if (CheckProgrammerIsConnected() > 0)
            {
                ReadChip();

            }
        }



        private void ReadChip()
        {
            //read the chip and show hext format data into listbox
            // take first design and covnert into designddata annd show in left side design panel



            UsbManager.Start = DateTime.Now;

            ReadI2CChip();

            ReadDesignInfoFromHexBox();
        }

        private void ReadDesignInfoFromHexBox()
        {
            if (hbx_Edit.ByteProvider == null)
                return;

            // 1. Read the buffer from HexBox
            long bufferLength = hbx_Edit.ByteProvider.Length;
            byte[] buffer = new byte[bufferLength];
            for (long i = 0; i < bufferLength; i++)
                buffer[i] = hbx_Edit.ByteProvider.ReadByte(i);

            // 2. Clear current design info
            treeViewDesigns.Nodes.Clear();
            designInfoData.Clear();

            // 3. Read index table (first 256 bytes, 5 bytes per node)
            int bytesPerNode = 8;
            int maxNodes = 256 / bytesPerNode;
            for (int i = 0; i < maxNodes; i++)
            {
                int offset = i * bytesPerNode;
                if (offset + 4 >= buffer.Length)
                    break;

                byte designID = buffer[offset + 0];
                ushort sarriDesignPik = (ushort)((buffer[offset + 1] << 8) | buffer[offset + 2]);
                ushort startAddress = (ushort)((buffer[offset + 3] << 8) | buffer[offset + 4]);

                // If the entry is empty (0xFF), stop reading
                if (designID == 0xFF && sarriDesignPik == 0xFFFF && startAddress == 0xFFFF)
                    break;

                // 4. Read design info header at startAddress
                int pos = startAddress;
                if (pos + 18 + 15 > buffer.Length)
                    break;

                var info = new DesignInfo();
                info.DesignID = buffer[pos++];
                info.MaxSaari = buffer[pos++];
                info.StopDelay = buffer[pos++];
                info.CutEnable = buffer[pos++];
                info.SarriDesignPik = (ushort)((buffer[pos++] << 8) | buffer[pos++]);
                info.CutPik = (ushort)((buffer[pos++] << 8) | buffer[pos++]);
                info.SarriDesignLines = (ushort)((buffer[pos++] << 8) | buffer[pos++]);
                info.CutDesignLines = (ushort)((buffer[pos++] << 8) | buffer[pos++]);
                info.sarriDgnAddress = (ushort)((buffer[pos++] << 8) | buffer[pos++]);
                // Only read cutDgnAddress if CutEnable == 1
                if (info.CutEnable == 1)
                {
                    info.cutDgnAddress = (ushort)((buffer[pos++] << 8) | buffer[pos++]);
                }
                info.MaxPetty = buffer[pos++];
                info.PPI = buffer[pos++];

                // Read design name (15 bytes, ASCII, trim at first null)
                byte[] nameBytes = new byte[15];
                for (int j = 0; j < 15; j++)
                    nameBytes[j] = buffer[pos++];
                string designName = Encoding.ASCII.GetString(nameBytes).TrimEnd('\0');
                info.DesignName = designName;

                // 5. Read DesignBytes
                info.NoOfBytes_totDesign = 0; // You may want to recalculate this if needed
                int sizeOfSariDesignBytes = (info.SarriDesignLines + info.CutDesignLines) * 3;
                info.DesignBytes = new List<byte>();
                int designBytesPos = info.sarriDgnAddress;
                for (int j = 0; j < sizeOfSariDesignBytes && (designBytesPos + j) < buffer.Length; j++)
                {
                    info.DesignBytes.Add(buffer[designBytesPos + j]);
                }

                // 6. Add to treeViewDesigns and designInfoData
                TreeNode node = new TreeNode(designName);
                designInfoData[node] = info;
                treeViewDesigns.Nodes.Add(node);
            }
        }


        private void ReadI2CChip()
        {

            try
            {
                //ComboboxItem cbi = (ComboboxItem)cbx_ChipSize.SelectedItem;
                ///this is for 24LC512 chip
                int size = 65536;
                int addressType = 5;
                int pageSize = 128;

                byte[] result = UsbManager.ReadI2CChip(size, addressType, pageSize, this.progressBar, this.lbl_Operations);

                // ExportBytesToTextFile(result);

                MemoryStream ms = new MemoryStream(result);

                DynamicFileByteProvider dynamicFileByteProvider;

                dynamicFileByteProvider = new DynamicFileByteProvider(ms);
                dynamicFileByteProvider.Changed += new EventHandler(byteProvider_Changed);
                dynamicFileByteProvider.LengthChanged += new EventHandler(byteProvider_LengthChanged);

                hbx_Edit.ByteProvider = dynamicFileByteProvider;

                UpdateFileSizeStatus();

                _FileName = "";

                MessageBox.Show("Dongle Reading Done", Program.SoftwareName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Program.ShowError(ex);
                return;
            }
            finally
            {

                // ManageAbility(true);
            }
        }

        private void ExportBytesToTextFile(byte[] result)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "Export Bytes to Text File";
                saveFileDialog.FileName = "chip_dump.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                        {
                            for (int i = 0; i < result.Length; i++)
                            {
                                if (i % 16 == 0 && i != 0)
                                    writer.WriteLine();

                                if (i % 16 != 0)
                                    writer.Write(" ");

                                writer.Write(result[i].ToString("X2"));
                            }
                        }
                        MessageBox.Show("Export successful.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private int CheckProgrammerIsConnected()
        {
            if (UsbManager.ConnectedProgrammer < 0)
                MessageBox.Show("Dongle Not Connected", Program.SoftwareName, MessageBoxButtons.OK, MessageBoxIcon.Error);

            return UsbManager.ConnectedProgrammer;
        }

        private void wrtDgn_Click(object sender, EventArgs e)
        {


            if (CheckProgrammerIsConnected() > 0)
                WriteChip(false);
        }


        private void WriteDesignInfoToHexBox()
        {
            int nodeCount = treeViewDesigns.Nodes.Count;
            int bytesPerNode = 8;

            // 1. Calculate the required buffer size
            int maxEndAddress = 0;
            for (int i = 0; i < nodeCount; i++)
            {
                TreeNode node = treeViewDesigns.Nodes[i];
                if (designInfoData.TryGetValue(node, out var info))
                {
                    // Calculate the last byte written for this node
                    int endOfHeader = info.StartAddress + 18 + 15; // 18 header bytes + 15 name bytes
                    int endOfDesign = info.sarriDgnAddress + (info.SarriDesignLines + info.CutDesignLines) * 3;
                    int endOfCut = info.cutDgnAddress + (info.CutDesignLines) * 3;
                    int nodeEnd = Math.Max(Math.Max(endOfHeader, endOfDesign), endOfCut);
                    if (nodeEnd > maxEndAddress)
                        maxEndAddress = nodeEnd;
                }
            }
            // Add space for the index table (first 256 bytes, or nodeCount * bytesPerNode, whichever is larger)
            int indexTableSize = Math.Max(256, nodeCount * bytesPerNode);
            int bufferSize = Math.Max(maxEndAddress, indexTableSize);

            // Add a little extra for safety
            //bufferSize += 32;

            // 2. Allocate buffer and fill with 0xFF
            byte[] buffer = new byte[bufferSize];
            for (int i = 0; i < buffer.Length; i++)
                buffer[i] = 0xFF;


            // 3. Write DesignInfo table
            for (int i = 0; i < nodeCount; i++)
            {
                TreeNode node = treeViewDesigns.Nodes[i];
                if (!designInfoData.TryGetValue(node, out var info)) continue;
                int offset = i * bytesPerNode;

                // Index table buffer create //5byte
                buffer[offset + 0] = info.DesignID;
                buffer[offset + 1] = (byte)((info.SarriDesignPik >> 8) & 0xFF);
                buffer[offset + 2] = (byte)(info.SarriDesignPik & 0xFF);
                buffer[offset + 3] = (byte)((info.StartAddress >> 8) & 0xFF);
                buffer[offset + 4] = (byte)(info.StartAddress & 0xFF);
                buffer[offset + 5] = (byte)(0xFF);
                buffer[offset + 6] = (byte)(0xFF);
                buffer[offset + 7] = (byte)(0xFF);

                int pos = info.StartAddress;
                string name = info.DesignName ?? string.Empty;
                byte[] nameBytes = Encoding.ASCII.GetBytes(name.PadRight(15, '\0').Substring(0, 15));
                // Write header fields
                // if (pos + 18 + 15 > buffer.Length) continue; // Prevent out-of-bounds
                buffer[pos++] = info.DesignID;
                buffer[pos++] = info.MaxSaari;
                buffer[pos++] = info.StopDelay;
                buffer[pos++] = info.CutEnable;
                buffer[pos++] = (byte)((info.SarriDesignPik >> 8) & 0xFF);
                buffer[pos++] = (byte)(info.SarriDesignPik & 0xFF);
                buffer[pos++] = (byte)((info.CutPik >> 8) & 0xFF);
                buffer[pos++] = (byte)(info.CutPik & 0xFF);
                buffer[pos++] = (byte)((info.SarriDesignLines >> 8) & 0xFF);
                buffer[pos++] = (byte)(info.SarriDesignLines & 0xFF);
                buffer[pos++] = (byte)((info.CutDesignLines >> 8) & 0xFF);
                buffer[pos++] = (byte)(info.CutDesignLines & 0xFF);
                buffer[pos++] = (byte)((info.sarriDgnAddress >> 8) & 0xFF);
                buffer[pos++] = (byte)(info.sarriDgnAddress & 0xFF);
                //if (info.CutEnable == 1)
                {
                    buffer[pos++] = (byte)((info.cutDgnAddress >> 8) & 0xFF);
                    buffer[pos++] = (byte)(info.cutDgnAddress & 0xFF);
                }
                buffer[pos++] = info.MaxPetty;
                buffer[pos++] = info.PPI;

                // Write design name bytes
                for (int j = 0; j < 15; j++)
                {
                    if (pos < buffer.Length)
                        buffer[pos++] = nameBytes[j];
                }

                // Write DesignBytes
                pos = info.sarriDgnAddress;
                int sizeOfSariDesignBytes = (info.SarriDesignLines + info.CutDesignLines) * 3;
                if (info.DesignBytes != null)
                {
                    for (int j = 0; j < sizeOfSariDesignBytes; j++)
                    {
                        if (pos < buffer.Length)
                            buffer[pos++] = info.DesignBytes[j];
                    }
                }
            }

            // 4. Write buffer to HexBox
            hbx_Edit.ByteProvider = new Be.Windows.Forms.DynamicByteProvider(buffer);
        }

        private void WriteChip(bool auto)
        {
            //add code 
            // call function to convert designline to hex bytes and show preview on right sid listbox
            //ConvertDesignLineToHexBytes();
            //ShowPreviewOnRightSide();

            if (!auto)
            {
                //if ((ConfirmAction("Are you sure to program the chip?") == DialogResult.No))
                //{
                //    return;
                //}
                //else
                {
                    UsbManager.Start = DateTime.Now;
                    WriteI2CChip(auto);
                }

            }


        }


        private void WriteI2CChip(bool auto)
        {
            try
            {
                int size = 65536;
                int addressType = 5;
                int pageSize = 128;

                Stream stream;
                if (hbx_Edit.ByteProvider is DynamicFileByteProvider fileProvider)
                {
                    fileProvider.ApplyChanges();
                    stream = fileProvider.GetStream();
                }
                else if (hbx_Edit.ByteProvider is DynamicByteProvider memProvider)
                {
                    // Get the bytes and wrap in a MemoryStream
                    byte[] bytes = memProvider.Bytes.ToArray();
                    stream = new MemoryStream(bytes);
                }
                else
                {
                    MessageBox.Show("Unsupported byte provider type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MemoryStream ms = new MemoryStream();
                stream.CopyTo(ms);

                if (stream.Length > size)
                {
                    MessageBox.Show("The data you are trying to program is bigger than the chip size.", Program.SoftwareName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (stream.Length < size) // fill buffer with 0xFF
                {
                    //DialogResult dr = MessageBox.Show("The data you are trying to program is smaller than the chip size. The rest of the chip will be filled with FF. Are you sure to continue?", Program.SoftwareName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    //if (dr != DialogResult.Yes)
                    //    return;

                    //size = (int)stream.Length / 128;
                    //size = (int)((size + 1) * 128);
                    //textBox2.Text = size.ToString();


                    ms.Position = ms.Length;

                    byte[] remaining = new byte[size - ms.Length];
                    for (int i = 0; i < remaining.Length; i++)
                        remaining[i] = 0xFF;

                    ms.Write(remaining, 0, remaining.Length);

                    // Update HexBox with the new padded buffer
                    ms.Position = 0;
                    byte[] fullBuffer = ms.ToArray();
                    hbx_Edit.ByteProvider = new Be.Windows.Forms.DynamicByteProvider(fullBuffer);
                }

                UsbManager.WriteI2CChip(ms, size, addressType, pageSize, this.progressBar, this.lbl_Operations);
                //ExportWriteI2CDataToTextFile(ms);
                ms.Close();
                ms.Dispose();

                UpdateFileSizeStatus();



                _FileName = "";
            }
            catch (Exception ex)
            {
                Program.ShowError(ex);
                return;
            }
            finally
            {
                ManageAbility(true);
            }
        }

        private void ExportWriteI2CDataToTextFile(Stream dataStream)
        {
            // Ensure the stream is at the beginning
            dataStream.Position = 0;
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "Export WriteI2C Data to Text File";
                saveFileDialog.FileName = "write_chip_dump.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                        {
                            int bytesRead;
                            int byteIndex = 0;
                            byte[] buffer = new byte[4096];
                            while ((bytesRead = dataStream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                for (int i = 0; i < bytesRead; i++)
                                {
                                    if (byteIndex % 16 == 0 && byteIndex != 0)
                                        writer.WriteLine();
                                    else if (byteIndex % 16 != 0)
                                        writer.Write(" ");

                                    writer.Write(buffer[i].ToString("X2"));
                                    byteIndex++;
                                }
                            }
                        }
                        MessageBox.Show("Export successful.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void EraseChip(bool auto)
        {
            if (!auto)
            {
                if ((ConfirmAction("Are you sure to program the chip?") == DialogResult.No))
                {
                    return;
                }
                else
                {
                    EraseI2CChip(auto);
                }
            }
        }

        private DialogResult ConfirmAction(string message)
        {
            DialogResult result = MessageBox.Show(message, Program.SoftwareName, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            return result;
        }
        private void EraseI2CChip(bool auto)
        {

            try
            {
                int size = 65536;
                int addressType = 5;
                int pageSize = 128;

                byte[] emptyStream = new byte[size];
                UsbManager.memset(emptyStream, 0xFF, size);
                MemoryStream ms = new MemoryStream(emptyStream);

                if (!auto)
                {
                    DynamicFileByteProvider dynamicFileByteProvider;

                    dynamicFileByteProvider = new DynamicFileByteProvider(ms);
                    dynamicFileByteProvider.Changed += new EventHandler(byteProvider_Changed);
                    dynamicFileByteProvider.LengthChanged += new EventHandler(byteProvider_LengthChanged);

                    hbx_Edit.ByteProvider = dynamicFileByteProvider;
                }

                UsbManager.WriteI2CChip(ms, size, addressType, pageSize, this.progressBar, this.lbl_Operations);

                UpdateFileSizeStatus();

                _FileName = "";

                if (!auto)
                    MessageBox.Show("Dongle Errased", Program.SoftwareName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Program.ShowError(ex);
                return;
            }
            finally
            {

                ManageAbility(true);
            }
        }

        private void VerifyChip()
        {
            UsbManager.Start = DateTime.Now;
            VerifyI2CChip();
        }

        private void VerifyI2CChip()
        {

            try
            {
                int size = 65536;
                int addressType = 5;
                int pageSize = 128;

                byte[] result = UsbManager.ReadI2CChip(size, addressType, pageSize, this.progressBar, this.lbl_Operations);

                DynamicFileByteProvider provider = (DynamicFileByteProvider)hbx_Edit.ByteProvider;
                provider.ApplyChanges();
                Stream stream = provider.GetStream();

                stream.Position = 0;

                byte[] fromEditor = Tools.ReadToEnd(stream);

                bool foundDifference = false;
                for (long i = 0; i < result.Length; ++i)
                {
                    if (result[i] != fromEditor[i])
                    {
                        foundDifference = true;
                        break;
                    }
                }

                if (foundDifference)
                    MessageBox.Show("The chip was not matching the current document." + " Time elapsed: " + UsbManager.GetElapsedTime(UsbManager.Start, DateTime.Now), Program.SoftwareName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                else
                    MessageBox.Show("The chip has been verified successfully. All content are the same." + " Time elapsed: " + UsbManager.GetElapsedTime(UsbManager.Start, DateTime.Now), Program.SoftwareName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Program.ShowError(ex);
                return;
            }
            finally
            {

                ManageAbility(true);
            }
        }



        // Overload to allow appending and labeling
        private void ShowStopPicksForDesignNode(TreeNode designNode, bool append = false)
        {
            if (designNode == null || designNode.Level != 0)
                return;

            if (!append)
                StopBox.Clear();

            int pickCounter = 1;
            foreach (TreeNode outerBlock in designNode.Nodes)
            {
                if (!outerBlockData.TryGetValue(outerBlock, out var obData))
                    continue;

                for (int obRepeat = 0; obRepeat < obData.Repeat; obRepeat++)
                {
                    foreach (TreeNode innerBlock in outerBlock.Nodes)
                    {
                        if (!innerBlockData.TryGetValue(innerBlock, out var ibData))
                            continue;

                        for (int ibRepeat = 0; ibRepeat < ibData.Repeat; ibRepeat++)
                        {
                            if (!designLineData.TryGetValue(innerBlock, out var lines))
                                continue;

                            foreach (var line in lines)
                            {
                                //if (!int.TryParse(line.Picks, out int picks))
                                int picks = line.Picks;
                                
                                    pickCounter += picks; // skip invalid, but keep counter in sync
                                    //continue;
                                

                                int rowStartPick = pickCounter;
                                int rowEndPick = pickCounter + picks - 1;

                                if (line.RoundShapeColor == Color.Red)
                                {
                                    // Label with root node name for clarity
                                    StopBox.AppendText($"{designNode.Text}: {rowEndPick}\r\n");
                                }

                                pickCounter += picks;
                            }
                        }
                    }
                }
            }
        }

        private void CheckForJumps()
        {
            JumpBox.Clear();

            // Helper to get Petti value from a DesignLine (returns -1 if invalid)
            int GetPetti(DesignLine line)
            {
               
               //return int.TryParse(line.Petti, out int p) ? p : -1;
                return (line.Petti >= 1 && line.Petti <= 4) ? line.Petti : -1;

            }

            foreach (TreeNode rootNode in treeView.Nodes) // Iterate all root nodes, including "Cut Section"
            {
                var obNodes = rootNode.Nodes.Cast<TreeNode>().ToList();
                for (int obIdx = 0; obIdx < obNodes.Count; obIdx++)
                {
                    var obNode = obNodes[obIdx];
                    var ibNodes = obNode.Nodes.Cast<TreeNode>().ToList();

                    // 1. Check jumps within each IB node
                    for (int ibIdx = 0; ibIdx < ibNodes.Count; ibIdx++)
                    {
                        var ibNode = ibNodes[ibIdx];
                        if (!designLineData.TryGetValue(ibNode, out var lines) || lines.Count == 0)
                            continue;

                        // a. Step-to-step in IB
                        for (int i = 1; i < lines.Count; i++)
                        {
                            int prevPetti = GetPetti(lines[i - 1]);
                            int currPetti = GetPetti(lines[i]);
                            if (prevPetti > 0 && currPetti > 0 && Math.Abs(currPetti - prevPetti) > 1)
                            {
                                JumpBox.AppendText($"{rootNode.Text}->{obNode.Text}->{ibNode.Text}->step{i + 1}\r\n");
                            }
                        }

                        // b. If IB repeat > 1, check first and last row
                        if (innerBlockData.TryGetValue(ibNode, out var ibData) && ibData.Repeat > 1 && lines.Count > 1)
                        {
                            int firstPetti = GetPetti(lines[0]);
                            int lastPetti = GetPetti(lines[^1]);
                            if (firstPetti > 0 && lastPetti > 0 && Math.Abs(firstPetti - lastPetti) > 1)
                            {
                                JumpBox.AppendText($"{rootNode.Text}->{obNode.Text}->{ibNode.Text}->repeatJump\r\n");
                            }
                        }
                    }

                    // 2. If more than one IB, check last row of previous IB and first row of next IB
                    for (int ibIdx = 1; ibIdx < ibNodes.Count; ibIdx++)
                    {
                        var prevIB = ibNodes[ibIdx - 1];
                        var currIB = ibNodes[ibIdx];
                        if (designLineData.TryGetValue(prevIB, out var prevLines) && prevLines.Count > 0 &&
                            designLineData.TryGetValue(currIB, out var currLines) && currLines.Count > 0)
                        {
                            int prevPetti = GetPetti(prevLines[^1]);
                            int currPetti = GetPetti(currLines[0]);
                            if (prevPetti > 0 && currPetti > 0 && Math.Abs(currPetti - prevPetti) > 1)
                            {
                                JumpBox.AppendText($"{rootNode.Text}->{obNode.Text}->{prevIB.Text}/{currIB.Text}->IBJump\r\n");
                            }
                        }
                    }

                    // 3. If OB repeat > 1, check first row of first IB and last row of last IB
                    if (outerBlockData.TryGetValue(obNode, out var obData) && obData.Repeat > 1 && ibNodes.Count > 0)
                    {
                        var firstIB = ibNodes[0];
                        var lastIB = ibNodes[^1];
                        if (designLineData.TryGetValue(firstIB, out var firstLines) && firstLines.Count > 0 &&
                            designLineData.TryGetValue(lastIB, out var lastLines) && lastLines.Count > 0)
                        {
                            int firstPetti = GetPetti(firstLines[0]);
                            int lastPetti = GetPetti(lastLines[^1]);
                            if (firstPetti > 0 && lastPetti > 0 && Math.Abs(firstPetti - lastPetti) > 1)
                            {
                                JumpBox.AppendText($"{rootNode.Text}->{obNode.Text}->OBRepeatJump\r\n");
                            }
                        }
                    }
                }

                // 4. If more than one OB, check last row of last IB of previous OB and first row of first IB of next OB
                for (int obIdx = 1; obIdx < obNodes.Count; obIdx++)
                {
                    var prevOB = obNodes[obIdx - 1];
                    var currOB = obNodes[obIdx];
                    var prevIBs = prevOB.Nodes.Cast<TreeNode>().ToList();
                    var currIBs = currOB.Nodes.Cast<TreeNode>().ToList();
                    if (prevIBs.Count > 0 && currIBs.Count > 0)
                    {
                        var prevLastIB = prevIBs[^1];
                        var currFirstIB = currIBs[0];
                        if (designLineData.TryGetValue(prevLastIB, out var prevLines) && prevLines.Count > 0 &&
                            designLineData.TryGetValue(currFirstIB, out var currLines) && currLines.Count > 0)
                        {
                            int prevPetti = GetPetti(prevLines[^1]);
                            int currPetti = GetPetti(currLines[0]);
                            if (prevPetti > 0 && currPetti > 0 && Math.Abs(prevPetti - currPetti) > 1)
                            {
                                JumpBox.AppendText($"{rootNode.Text}->{prevOB.Text}/{currOB.Text}->OBJump\r\n");
                            }
                        }
                    }
                }
            }
        }

        private void BtnDeleteDesign_Click(object sender, EventArgs e)
        {
            // Ensure a design node is selected
            if (PartyWiseDesigns.SelectedNode == null || PartyWiseDesigns.SelectedNode.Parent == null)
            {
                MessageBox.Show("Please select a design to delete.", "Delete Design", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string partyName = PartyWiseDesigns.SelectedNode.Parent.Text;
            string designNumber = PartyWiseDesigns.SelectedNode.Text;

            var result = MessageBox.Show(
                $"Are you sure you want to delete design '{designNumber}' under party '{partyName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SqlConnection(ConnectionString))
                    {
                        connection.Open();
                        string deleteQuery = "DELETE FROM Designs WHERE PartyName = @PartyName AND DesignNumber = @DesignNumber";
                        using (var command = new SqlCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@PartyName", partyName);
                            command.Parameters.AddWithValue("@DesignNumber", designNumber);
                            command.ExecuteNonQuery();
                        }
                    }
                    ReloadPartyWiseDesigns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDeleteParty_Click(object sender, EventArgs e)
        {
            // Ensure a party node is selected (parent node)
            if (PartyWiseDesigns.SelectedNode == null || PartyWiseDesigns.SelectedNode.Parent != null)
            {
                MessageBox.Show("Please select a party to delete.", "Delete Party", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TreeNode nodeToDelete = PartyWiseDesigns.SelectedNode;
            int nodeIndex = nodeToDelete.Index;
            string partyName = nodeToDelete.Text;

            // Determine the next node to select after deletion
            string nextPartyToSelect = null;
            if (PartyWiseDesigns.Nodes.Count > 1)
            {
                // Try next node
                if (nodeIndex < PartyWiseDesigns.Nodes.Count - 1)
                    nextPartyToSelect = PartyWiseDesigns.Nodes[nodeIndex + 1].Text;
                // Or previous node
                else if (nodeIndex > 0)
                    nextPartyToSelect = PartyWiseDesigns.Nodes[nodeIndex - 1].Text;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete party '{partyName}' and all its designs?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SqlConnection(ConnectionString))
                    {
                        connection.Open();

                        // Delete all designs for this party
                        string deleteDesignsQuery = "DELETE FROM Designs WHERE PartyName = @PartyName";
                        using (var command = new SqlCommand(deleteDesignsQuery, connection))
                        {
                            command.Parameters.AddWithValue("@PartyName", partyName);
                            command.ExecuteNonQuery();
                        }

                        // Delete the party itself from Parties table
                        string deletePartyQuery = "DELETE FROM Parties WHERE PartyName = @PartyName";
                        using (var command = new SqlCommand(deletePartyQuery, connection))
                        {
                            command.Parameters.AddWithValue("@PartyName", partyName);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Reload the tree
                    ReloadPartyWiseDesigns();

                    // Select the next or previous node by name
                    if (!string.IsNullOrEmpty(nextPartyToSelect))
                    {
                        foreach (TreeNode node in PartyWiseDesigns.Nodes)
                        {
                            if (string.Equals(node.Text, nextPartyToSelect, StringComparison.OrdinalIgnoreCase))
                            {
                                PartyWiseDesigns.SelectedNode = node;
                                PartyWiseDesigns.Focus();
                                return;
                            }
                        }
                    }

                    // If no next/previous node, select the first node if available
                    if (PartyWiseDesigns.Nodes.Count > 0)
                    {
                        PartyWiseDesigns.SelectedNode = PartyWiseDesigns.Nodes[0];
                        PartyWiseDesigns.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }




        private void PartyWiseDesigns_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Parent == null) return;

            string partyName = e.Node.Parent.Text;
            string designNumber = e.Node.Text;

            // Set UI fields
            DesignNumner.Text = designNumber;
            Party_Name.Text = partyName;

            // Fetch design data from DB
            string designJson = null;
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT DesignData FROM Designs WHERE PartyName = @PartyName AND DesignNumber = @DesignNumber";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PartyName", partyName);
                    command.Parameters.AddWithValue("@DesignNumber", designNumber);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            designJson = reader["DesignData"] as string;
                    }
                }
            }

            if (string.IsNullOrEmpty(designJson))
            {
                MessageBox.Show("No design data found for this entry.");
                return;
            }

            // Deserialize
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var loaded = JsonSerializer.Deserialize<DesignSaveObject>(designJson, options);
            if (loaded == null)
            {
                MessageBox.Show("Failed to load design data.");
                return;
            }

                // After deserializing loaded.DesignLines
                foreach (var lines in loaded.DesignLines ?? Enumerable.Empty<List<DesignLine>>())
                {
                    foreach (var line in lines)
                    {
                        // Normalize stop color
                        if (line.RoundShapeColorArgb == Color.Red.ToArgb())
                            line.RoundShapeColor = Color.Red;
                        else if (line.RoundShapeColorArgb == Color.White.ToArgb())
                            line.RoundShapeColor = Color.White;
                        // Add more colors if needed

                        // Normalize lamp color
                        if (line.LampShapeColorArgb == Color.LimeGreen.ToArgb())
                            line.LampShapeColor = Color.LimeGreen;
                        else if (line.LampShapeColorArgb == Color.White.ToArgb())
                            line.LampShapeColor = Color.White;
                        // Add more colors if needed
                    }
            }

            // Restore RootDesignData and UI
            RootDesignData = loaded.Root ?? new RootDesignData();
            ppi.Text = RootDesignData.PPI.ToString();
            txtRepeat.Text = RootDesignData.Repeat.ToString();
            stopdelay.Text = RootDesignData.StopDelay.ToString();
            radioPetti2.Checked = (RootDesignData.MaxPetti == 2);
            radioPetti4.Checked = (RootDesignData.MaxPetti == 4);

            // This will check the box, but will NOT trigger the event handler!
            checkBox1.Checked = (RootDesignData.CutEnable == 1);

            // Clear current data
            treeView.Nodes.Clear();
            outerBlockData.Clear();
            innerBlockData.Clear();
            designLineData.Clear();

            // Rebuild tree from lists
            TreeNode designNode = new TreeNode("Design");
            treeView.Nodes.Add(designNode);

            int obCount = loaded.OuterBlocks?.Count ?? 0;
            int ibCount = loaded.InnerBlocks?.Count ?? 0;
            int dlCount = loaded.DesignLines?.Count ?? 0;

            int cutSectionOBs = (RootDesignData.CutEnable == 1) ? 1 : 0;
            int mainDesignOBs = obCount - cutSectionOBs;

            int ibIndex = 0, dlIndex = 0;

            // Main Design OB/IB
            for (int i = 0; i < mainDesignOBs; i++)
            {
                var obData = loaded.OuterBlocks[i];
                TreeNode obNode = new TreeNode($"OB{i + 1}");
                designNode.Nodes.Add(obNode);
                outerBlockData[obNode] = obData;

                int ibsPerOb = ibCount / obCount;
                for (int j = 0; j < ibsPerOb; j++, ibIndex++)
                {
                    var ibData = loaded.InnerBlocks[ibIndex];
                    TreeNode ibNode = new TreeNode($"IB{j + 1}");
                    obNode.Nodes.Add(ibNode);
                    innerBlockData[ibNode] = ibData;

                    if (dlIndex < dlCount)
                        designLineData[ibNode] = loaded.DesignLines[dlIndex++];
                }
            }

            // Cut Section OB/IB
            if (RootDesignData.CutEnable == 1 && cutSectionOBs == 1)
            {
                TreeNode cutNode = new TreeNode("Cut Section");
                treeView.Nodes.Add(cutNode);

                int cutObIndex = obCount - 1;
                var cutObData = loaded.OuterBlocks[cutObIndex];
                TreeNode cutObNode = new TreeNode("OB1");
                cutNode.Nodes.Add(cutObNode);
                outerBlockData[cutObNode] = cutObData;

                int ibsPerOb = ibCount / obCount;
                for (int j = 0; j < ibsPerOb; j++, ibIndex++)
                {
                    var ibData = loaded.InnerBlocks[ibIndex];
                    TreeNode ibNode = new TreeNode($"IB{j + 1}");
                    cutObNode.Nodes.Add(ibNode);
                    innerBlockData[ibNode] = ibData;

                    if (dlIndex < dlCount)
                        designLineData[ibNode] = loaded.DesignLines[dlIndex++];
                }
            }

            designNode.Expand();
            treeView.SelectedNode = designNode;
            treeView.Focus();
        }

        // Helper class for deserialization
        private class DesignSaveObject
        {
            public RootDesignData Root { get; set; }
            public List<OuterBlockData> OuterBlocks { get; set; }
            public List<InnerBlockData> InnerBlocks { get; set; }
            public List<List<DesignLine>> DesignLines { get; set; }
        }



        private void BtnAddPartyNode_Click(object sender, EventArgs e)
        {
            while (true)
            {
                string nodeName = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter new party node name:", "Add Party Node", "New Party");

                if (string.IsNullOrWhiteSpace(nodeName))
                    return;

                string partyName = nodeName.Trim();

                // Check if party already exists in Parties table
                bool exists = false;
                try
                {
                    EnsureDatabaseExists();
                    using (var connection = new SqlConnection(ConnectionString))
                    {
                        connection.Open();
                        string checkQuery = "SELECT COUNT(*) FROM Parties WHERE PartyName = @PartyName";
                        using (var command = new SqlCommand(checkQuery, connection))
                        {
                            command.Parameters.AddWithValue("@PartyName", partyName);
                            exists = (int)command.ExecuteScalar() > 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (exists)
                {
                    MessageBox.Show("Party name already exists. Please enter a different name.", "Duplicate Party", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    continue;
                }

                // Insert new party into Parties table
                try
                {
                    using (var connection = new SqlConnection(ConnectionString))
                    {
                        connection.Open();
                        string insertQuery = "INSERT INTO Parties (PartyName) VALUES (@PartyName)";
                        using (var command = new SqlCommand(insertQuery, connection))
                        {
                            command.Parameters.AddWithValue("@PartyName", partyName);
                            command.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ReloadPartyWiseDesigns();

                // Optionally, select the new node
                foreach (TreeNode node in PartyWiseDesigns.Nodes)
                {
                    if (string.Equals(node.Text, partyName, StringComparison.OrdinalIgnoreCase))
                    {
                        PartyWiseDesigns.SelectedNode = node;
                        PartyWiseDesigns.Focus();
                        break;
                    }
                }
                break;
            }
        }

        private void BtnAddDesign_Click(object sender, EventArgs e)
        {
            // Clear the tree and all related data
            InitializeDefaultTreeStructure();
        }

        private void ReloadPartyWiseDesigns()
        {
            // Save expanded state and selected node path
            var expandedPaths = GetExpandedNodePaths(PartyWiseDesigns);
            string? selectedPath = PartyWiseDesigns.SelectedNode?.FullPath;

            PartyWiseDesigns.Nodes.Clear();

            try
            {
                EnsureDatabaseExists();

                // Load parties and designs from database
                List<string> partyList = new List<string>();
                Dictionary<string, List<string>> designDict = new Dictionary<string, List<string>>();

                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    // Get all parties
                    string partyQuery = "SELECT PartyName FROM Parties";
                    using (var partyCmd = new SqlCommand(partyQuery, connection))
                    using (var reader = partyCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string partyName = reader["PartyName"].ToString();
                            if (!string.IsNullOrWhiteSpace(partyName))
                                partyList.Add(partyName);
                        }
                    }

                    // Get all designs
                    string designQuery = "SELECT PartyName, DesignNumber FROM Designs";
                    using (var designCmd = new SqlCommand(designQuery, connection))
                    using (var reader = designCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string partyName = reader["PartyName"].ToString();
                            string designNumber = reader["DesignNumber"].ToString();
                            if (!string.IsNullOrWhiteSpace(partyName) && !string.IsNullOrWhiteSpace(designNumber))
                            {
                                if (!designDict.ContainsKey(partyName))
                                    designDict[partyName] = new List<string>();
                                designDict[partyName].Add(designNumber);
                            }
                        }
                    }
                }

                // Build tree
                foreach (var partyName in partyList)
                {
                    var partyNode = new TreeNode(partyName);
                    if (designDict.TryGetValue(partyName, out var designs))
                    {
                        foreach (var designNumber in designs)
                        {
                            if (!string.IsNullOrWhiteSpace(designNumber))
                                partyNode.Nodes.Add(new TreeNode(designNumber));
                        }
                    }
                    PartyWiseDesigns.Nodes.Add(partyNode);
                }

                // Restore expanded state
                RestoreExpandedNodePaths(PartyWiseDesigns, expandedPaths);

                // Restore selected node if possible
                if (!string.IsNullOrEmpty(selectedPath))
                {
                    var node = FindNodeByFullPath(PartyWiseDesigns.Nodes, selectedPath);
                    if (node != null)
                    {
                        PartyWiseDesigns.SelectedNode = node;
                        PartyWiseDesigns.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading designs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper to find a node by its FullPath
        private TreeNode FindNodeByFullPath(TreeNodeCollection nodes, string fullPath)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.FullPath == fullPath)
                    return node;
                var found = FindNodeByFullPath(node.Nodes, fullPath);
                if (found != null)
                    return found;
            }
            return null;
        }

        // Helper to get expanded node paths
        private List<string> GetExpandedNodePaths(TreeView tree)
        {
            var expanded = new List<string>();
            foreach (TreeNode node in tree.Nodes)
                GetExpandedNodePathsRecursive(node, expanded);
            return expanded;
        }

        private void GetExpandedNodePathsRecursive(TreeNode node, List<string> expanded)
        {
            if (node.IsExpanded)
                expanded.Add(node.FullPath);
            foreach (TreeNode child in node.Nodes)
                GetExpandedNodePathsRecursive(child, expanded);
        }

        // Helper to expand nodes by path
        private void RestoreExpandedNodePaths(TreeView tree, List<string> expandedPaths)
        {
            foreach (TreeNode node in tree.Nodes)
                RestoreExpandedNodePathsRecursive(node, expandedPaths);
        }

        private void RestoreExpandedNodePathsRecursive(TreeNode node, List<string> expandedPaths)
        {
            if (expandedPaths.Contains(node.FullPath))
                node.Expand();
            foreach (TreeNode child in node.Nodes)
                RestoreExpandedNodePathsRecursive(child, expandedPaths);
        }
        // Call this before any DB operation
        private void EnsureDatabaseExists()
        {
            // Create folder if it doesn't exist
            if (!Directory.Exists(DbFolderPath))
                Directory.CreateDirectory(DbFolderPath);

            // If the database file does not exist, create it
            if (!File.Exists(DbFilePath))
            {
                // Create the database
                string createDbConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;";
                string dbName = Path.GetFileNameWithoutExtension(DbFilePath);

                // The CREATE DATABASE statement with file path
                string createDbSql = $@"
                CREATE DATABASE [{dbName}]
                ON (NAME = N'{dbName}', FILENAME = '{DbFilePath}')
            ";

                using (var connection = new SqlConnection(createDbConnectionString))
                using (var command = new SqlCommand(createDbSql, connection))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                // Now create the required tables
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string createPartiesTableSql = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Parties' AND xtype='U')
                        CREATE TABLE Parties (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            PartyName NVARCHAR(100) NOT NULL UNIQUE
                        )";
                    using (var command = new SqlCommand(createPartiesTableSql, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string createDesignsTableSql = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Designs' AND xtype='U')
                        CREATE TABLE Designs (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            DesignNumber NVARCHAR(100) NOT NULL,
                            PartyName NVARCHAR(100) NOT NULL,
                            DesignData NVARCHAR(MAX) NULL
                        )";
                    using (var command = new SqlCommand(createDesignsTableSql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }



        // Helper to add design as sub-node under party name
        private void AddDesignNodeToPartyTree(string partyName, string designNumber)
        {
            // Find or create party node
            TreeNode partyNode = null;
            foreach (TreeNode node in PartyWiseDesigns.Nodes)
            {
                if (string.Equals(node.Text, partyName, StringComparison.OrdinalIgnoreCase))
                {
                    partyNode = node;
                    break;
                }
            }
            if (partyNode == null)
            {
                partyNode = new TreeNode(partyName);
                PartyWiseDesigns.Nodes.Add(partyNode);
            }

            // Add design as sub-node if not already present
            foreach (TreeNode child in partyNode.Nodes)
            {
                if (string.Equals(child.Text, designNumber, StringComparison.OrdinalIgnoreCase))
                    return; // Already exists
            }
            partyNode.Nodes.Add(new TreeNode(designNumber));
            partyNode.Expand();
        }


        private void ShowAllDesignLinesForOuterBlock(TreeNode outerBlock)
        {
            designLinesPanel.Controls.Clear();
            thirdLevelPanels.Clear();

            int y = 0;
            int rowHeight = LINE_PANEL_HEIGHT + 2;
            int bracketWidth = 40;
            int repeatBoxHeight = 20;
            int repeatBoxWidth = 40;

            // Header
            Panel headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(300, 20),
                BackColor = Color.LightGray
            };
            headerPanel.Controls.Add(new Label { Text = "Stop", TextAlign = ContentAlignment.MiddleCenter, Location = new Point(5, Y_POSITION), Size = new Size(35, 20) });
            headerPanel.Controls.Add(new Label { Text = "Lamp", TextAlign = ContentAlignment.MiddleCenter, Location = new Point(40, Y_POSITION), Size = new Size(40, 20) });
            headerPanel.Controls.Add(new Label { Text = "Pik", TextAlign = ContentAlignment.MiddleCenter, Location = new Point(80, Y_POSITION), Size = new Size(40, 20) });
            headerPanel.Controls.Add(new Label { Text = "Bx", TextAlign = ContentAlignment.MiddleCenter, Location = new Point(135, Y_POSITION), Size = new Size(20, 20) });
            designLinesPanel.Controls.Add(headerPanel);
            y += headerPanel.Height + 5;

            var innerBlockRowRanges = new List<(int startY, int endY, int repeat, int rowCount, TreeNode innerBlock)>();

            int outerRowCount = 0;
            if (!outerBlockData.TryGetValue(outerBlock, out var obData))
                return;

            foreach (TreeNode innerBlock in outerBlock.Nodes)
            {
                int innerStartY = y;
                int innerRowCount = 0;

                if (!innerBlockData.TryGetValue(innerBlock, out var ibData) && innerBlock.Nodes.Count > 0)
                    continue;

                if (!designLineData.TryGetValue(innerBlock, out var lines) && innerBlock.Nodes.Count > 0)
                    continue;

                foreach (var line in lines)
                {
                    AddDesignLinePanel(0, y, line, innerBlock, true);
                    y += rowHeight;
                    innerRowCount++;
                    outerRowCount++;
                }

                if (innerRowCount > 0)
                    innerBlockRowRanges.Add((innerStartY, y - 2, ibData.Repeat, innerRowCount, innerBlock));
            }

            // Draw inner block brackets
            foreach (var (startY, endY, repeat, rowCount, innerBlock) in innerBlockRowRanges)
            {
                Panel bracketPanel = new Panel
                {
                    Location = new Point(LINE_PANEL_WIDTH, startY),
                    Size = new Size(bracketWidth, rowCount * rowHeight),
                    BackColor = Color.Transparent
                };

                int bracketPanelHeight = bracketPanel.Height;
                int repeatBoxY = bracketPanelHeight / 2 - repeatBoxHeight / 2;

                Label lblRepeat = new Label
                {
                    Text = innerBlock.Text,
                    AutoSize = false,
                    Width = repeatBoxWidth,
                    Height = 16,
                    Location = new Point(0, repeatBoxY - 18),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                bracketPanel.Controls.Add(lblRepeat);

                TextBox txtRepeat = new TextBox
                {
                    Text = repeat.ToString(),
                    TextAlign = HorizontalAlignment.Center,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(0, repeatBoxY),
                    Size = new Size(repeatBoxWidth, repeatBoxHeight),
                    Font = this.Font,
                    ReadOnly = true,
                    TabStop = false,
                };
                bracketPanel.Controls.Add(txtRepeat);

                bracketPanel.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    int h = bracketPanel.Height;
                    int w = bracketPanel.Width;
                    int boxCenterX = w - 2;
                    int boxTop = repeatBoxY;
                    int boxBottom = repeatBoxY + repeatBoxHeight;
                    g.DrawLine(Pens.Black, boxCenterX, 0, boxCenterX, boxTop);
                    g.DrawLine(Pens.Black, boxCenterX, boxBottom, boxCenterX, h - 1);
                    g.DrawLine(Pens.Black, boxCenterX, 0, 6, 0);
                    g.DrawLine(Pens.Black, boxCenterX, h - 1, 6, h - 1);
                };
                designLinesPanel.Controls.Add(bracketPanel);
                bracketPanel.BringToFront();
            }

            // Hide the "Add Row" button if present
            Button btnAddRow = this.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Add Row");
            if (btnAddRow != null)
            {
                btnAddRow.Visible = false;
            }


            CheckForJumps();

        }


        private void ShowAllDesignLinesForDesignNode()
        {
            designLinesPanel.Controls.Clear();
            thirdLevelPanels.Clear();

            int y = 0; // Start position for first row (after header)
            int rowHeight = LINE_PANEL_HEIGHT + 2;
            int bracketWidth = 40; // Width for bracket area
            int repeatBoxHeight = 20;
            int repeatBoxWidth = 40;

            // --- Add header line (same as ShowDesignLines) ---
            Panel headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(300, 20),
                BackColor = Color.Gray,

            };

            Label lblStop = new Label
            {
                Text = "Stop",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(5, Y_POSITION),
                Size = new Size(35, 20)
            };
            headerPanel.Controls.Add(lblStop);

            Label lblLamp = new Label
            {
                Text = "Lamp",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(40, Y_POSITION),
                Size = new Size(40, 20)
            };
            headerPanel.Controls.Add(lblLamp);

            Label lblPik = new Label
            {
                Text = "Pik",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(80, Y_POSITION),
                Size = new Size(40, 20)
            };
            headerPanel.Controls.Add(lblPik);

            Label lblBx = new Label
            {
                Text = "Bx",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(135, Y_POSITION),
                Size = new Size(20, 20)
            };
            headerPanel.Controls.Add(lblBx);

            txtRepeat.Text = RootDesignData.Repeat.ToString();

            designLinesPanel.Controls.Add(headerPanel);
            y += headerPanel.Height + 5; // Add some space after header

            // To keep track of where to draw brackets and their associated nodes/data
            var innerBlockRowRanges = new List<(int startY, int endY, int repeat, int rowCount, TreeNode innerBlock)>();
            var outerBlockRowRanges = new List<(int startY, int endY, int repeat, int rowCount, TreeNode outerBlock)>();

            foreach (TreeNode outerBlock in treeView.Nodes[0].Nodes)
            {
                int outerStartY = y;
                int outerRowCount = 0;

                if (!outerBlockData.TryGetValue(outerBlock, out var obData))
                    continue;

                foreach (TreeNode innerBlock in outerBlock.Nodes)
                {
                    int innerStartY = y;
                    int innerRowCount = 0;

                    if (!innerBlockData.TryGetValue(innerBlock, out var ibData))
                        continue;

                    TreeNode designLinesNode = innerBlock;
                    if (!designLineData.TryGetValue(designLinesNode, out var lines))
                        continue;

                    foreach (var line in lines)
                    {
                        AddDesignLinePanel(0, y, line, designLinesNode, true); // true = read-only
                        y += rowHeight;
                        innerRowCount++;
                        outerRowCount++;
                    }

                    if (innerRowCount > 0)
                        innerBlockRowRanges.Add((innerStartY, y - 2, ibData.Repeat, innerRowCount, innerBlock));
                }

                if (outerRowCount > 0)
                    outerBlockRowRanges.Add((outerStartY, y - 2, obData.Repeat, outerRowCount, outerBlock));
            }

            // Draw inner block brackets (right side, closer to row)
            foreach (var (startY, endY, repeat, rowCount, innerBlock) in innerBlockRowRanges)
            {
                Panel bracketPanel = new Panel
                {
                    Location = new Point(LINE_PANEL_WIDTH, startY),
                    Size = new Size(bracketWidth, rowCount * rowHeight),
                    BackColor = Color.Transparent
                };

                int bracketPanelHeight = bracketPanel.Height;
                int repeatBoxY = bracketPanelHeight / 2 - repeatBoxHeight / 2;


                // Add label above repeat textbox
                Label lblRepeat = new Label
                {
                    Text = innerBlock.Text, // or outerBlock.Text for outer block
                    AutoSize = false,
                    Width = repeatBoxWidth, // match the width of the repeat TextBox
                    Height = 16,            // or any suitable height
                    Location = new Point(0, repeatBoxY - 18),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                bracketPanel.Controls.Add(lblRepeat);



                // Read-only TextBox for repeat number
                TextBox txtRepeat = new TextBox
                {
                    Text = repeat.ToString(),
                    TextAlign = HorizontalAlignment.Center,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(0, repeatBoxY),
                    Size = new Size(repeatBoxWidth, repeatBoxHeight),
                    Font = this.Font,
                    ReadOnly = true,
                    TabStop = false,

                };
                bracketPanel.Controls.Add(txtRepeat);

                bracketPanel.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    int h = bracketPanel.Height;
                    int w = bracketPanel.Width;

                    // Center X of the repeat box
                    int boxCenterX = w - 2;
                    int boxTop = repeatBoxY;
                    int boxBottom = repeatBoxY + repeatBoxHeight;

                    // Draw vertical bracket line above the box (centered)
                    g.DrawLine(Pens.Black, boxCenterX, 0, boxCenterX, boxTop);

                    // Draw vertical bracket line below the box (centered)
                    g.DrawLine(Pens.Black, boxCenterX, boxBottom, boxCenterX, h - 1);

                    // Draw top horizontal
                    g.DrawLine(Pens.Black, boxCenterX, 0, 6, 0);

                    // Draw bottom horizontal
                    g.DrawLine(Pens.Black, boxCenterX, h - 1, 6, h - 1);
                };
                designLinesPanel.Controls.Add(bracketPanel);
                bracketPanel.BringToFront();
            }

            // Draw outer block brackets (right side, further right, with space)
            foreach (var (startY, endY, repeat, rowCount, outerBlock) in outerBlockRowRanges)
            {
                Panel bracketPanel = new Panel
                {
                    Location = new Point(LINE_PANEL_WIDTH + bracketWidth + 20, startY),
                    Size = new Size(bracketWidth, rowCount * rowHeight),
                    BackColor = Color.Transparent
                };

                int bracketPanelHeight = bracketPanel.Height;
                int repeatBoxY = bracketPanelHeight / 2 - repeatBoxHeight / 2;

                Label lblBlockName = new Label
                {
                    Text = outerBlock.Text, // or outerBlock.Text for outer block
                    AutoSize = false,
                    Width = repeatBoxWidth, // match the width of the repeat TextBox
                    Height = 16,            // or any suitable height
                    Location = new Point(0, repeatBoxY - 18),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                bracketPanel.Controls.Add(lblBlockName);

                // Read-only TextBox for repeat number
                TextBox txtRepeat = new TextBox
                {
                    Text = repeat.ToString(),
                    TextAlign = HorizontalAlignment.Center,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(0, repeatBoxY),
                    Size = new Size(repeatBoxWidth, repeatBoxHeight),
                    Font = this.Font,
                    ForeColor = Color.Blue,
                    ReadOnly = true,
                    TabStop = false
                };
                bracketPanel.Controls.Add(txtRepeat);

                bracketPanel.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    int h = bracketPanel.Height;
                    int w = bracketPanel.Width;

                    int boxCenterX = w - 2;
                    int boxTop = repeatBoxY;
                    int boxBottom = repeatBoxY + repeatBoxHeight;

                    // Draw vertical bracket line above the box (centered)
                    g.DrawLine(Pens.Blue, boxCenterX, 0, boxCenterX, boxTop);

                    // Draw vertical bracket line below the box (centered)
                    g.DrawLine(Pens.Blue, boxCenterX, boxBottom, boxCenterX, h - 1);

                    // Draw top horizontal
                    g.DrawLine(Pens.Blue, boxCenterX, 0, 6, 0);

                    // Draw bottom horizontal
                    g.DrawLine(Pens.Blue, boxCenterX, h - 1, 6, h - 1);
                };
                designLinesPanel.Controls.Add(bracketPanel);
                bracketPanel.BringToFront();
            }

            // Hide the "Add Row" button if present
            Button btnAddRow = this.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Add Row");
            if (btnAddRow != null)
            {
                btnAddRow.Visible = false;
            }



            CheckForJumps();
        }

        private void DrawColorLines(TreeNode node)
        {
            if (node == null)
                return;

            // Prepare color mapping for Petti numbers
            Dictionary<int, Color> pettiColorMap = new()
            {
                { 1, Color.FromArgb(RootDesignData.Petti1ColorID) },
                { 2, Color.FromArgb(RootDesignData.Petti2ColorID) },
                { 3, Color.FromArgb(RootDesignData.Petti3ColorID) },
                { 4, Color.FromArgb(RootDesignData.Petti4ColorID) }
            };

            int previewWidth = panelDesignPreview.Width;
            int y = 0;
            int totalLines = 0;

            // Helper to count total lines to determine image height
            void CountLines(List<DesignLine> lines, int repeat)
            {
                for (int r = 0; r < repeat; r++)
                {
                    foreach (var line in lines)
                    {
                        //if (int.TryParse(line.Picks, out int picks))
                            int picks = line.Picks;
                            totalLines += picks;
                    }
                }
            }



            // Helper to draw lines
            void DrawDesignLines(Graphics g, List<DesignLine> lines, int repeat)
            {
                for (int r = 0; r < repeat; r++)
                {
                    foreach (var line in lines)
                    {
                        if (line.Picks <= 0 || line.Petti <= 0)
                            continue;
                        int picks = line.Picks;
                        int petti = line.Petti;

                        Color mainColor = pettiColorMap.TryGetValue(petti, out var c) ? c : Color.Black;
                        bool isLampGreen = line.LampShapeColor == Color.LimeGreen;
                        bool isStopRed = line.RoundShapeColor == Color.Red;

                        int xStart = 0;
                        int xEnd = previewWidth;

                        // Calculate segment boundaries
                        int totalWidth = previewWidth;
                        int left20 = (int)Math.Round(totalWidth * 0.2);
                        int right20 = (int)Math.Round(totalWidth * 0.2);
                        int middleStart = left20;
                        int middleEnd = totalWidth - right20;

                        for (int i = 0; i < picks;)
                        {
                            // Draw left 20% (green if lamp is green, else petti color)
                            if (left20 > 0)
                            {
                                using (Pen pen = new Pen(isLampGreen ? Color.LimeGreen : mainColor, LINE_WIDTH))
                                {
                                    g.DrawLine(pen, xStart, y, xStart + left20, y);
                                }
                            }

                            // Draw middle 60% (petti color)
                            if (middleEnd > middleStart)
                            {
                                using (Pen pen = new Pen(mainColor, LINE_WIDTH))
                                {
                                    g.DrawLine(pen, middleStart, y, middleEnd, y);
                                }
                            }

                            // Draw right 20% (black if stop is red, else petti color)
                            if (right20 > 0)
                            {
                                using (Pen pen = new Pen(isStopRed ? Color.Black : mainColor, LINE_WIDTH))
                                {
                                    g.DrawLine(pen, middleEnd, y, xEnd, y);
                                }
                            }

                            y += LINE_SPACE;
                            i += LINE_PER_PICK; // THIS DRAWS ONE LINE PER ONE PICK
                        }
                    }
                }
            }

            // Calculate total lines for the selected node
            if (node.Level == 2) // Inner Block
            {
                if (innerBlockData.TryGetValue(node, out var ibData))
                {
                    TreeNode designLinesNode = node;
                    if (designLineData.TryGetValue(designLinesNode, out var lines))
                        CountLines(lines, ibData.Repeat);


                }
            }
            else if (node.Level == 1) // Outer Block
            {
                if (outerBlockData.TryGetValue(node, out var obData))
                {
                    for (int obRepeat = 0; obRepeat < obData.Repeat; obRepeat++)
                    {
                        foreach (TreeNode innerBlock in node.Nodes)
                        {
                            if (innerBlockData.TryGetValue(innerBlock, out var ibData) && node.Nodes.Count > 0)
                            {
                                TreeNode designLinesNode = innerBlock;
                                if (designLineData.TryGetValue(designLinesNode, out var lines))
                                    CountLines(lines, ibData.Repeat);
                            }
                        }
                    }
                }
            }
            else if (node.Level == 0) // Design node
            {
                foreach (TreeNode outerBlock in node.Nodes)
                {
                    if (outerBlockData.TryGetValue(outerBlock, out var obData))
                    {
                        for (int obRepeat = 0; obRepeat < obData.Repeat; obRepeat++)
                        {
                            foreach (TreeNode innerBlock in outerBlock.Nodes)
                            {
                                if (innerBlockData.TryGetValue(innerBlock, out var ibData) && node.Nodes.Count > 0)
                                {
                                    TreeNode designLinesNode = innerBlock;
                                    if (designLineData.TryGetValue(designLinesNode, out var lines))
                                        CountLines(lines, ibData.Repeat);
                                }
                            }
                        }
                    }
                }
            }

            if (totalLines == 0)
                totalLines = 1; // Avoid zero height



            // Create the bitmap with the required height
            Bitmap bmp = new Bitmap(previewWidth, totalLines);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                y = 0; // Reset y for drawing

                if (node.Level == 2) //innner block 
                {
                    if (innerBlockData.TryGetValue(node, out var ibData))
                    {
                        TreeNode designLinesNode = node;
                        if (designLineData.TryGetValue(designLinesNode, out var lines))
                            DrawDesignLines(g, lines, ibData.Repeat);
                    }
                }
                else if (node.Level == 1)
                {
                    if (outerBlockData.TryGetValue(node, out var obData))
                    {
                        for (int obRepeat = 0; obRepeat < obData.Repeat; obRepeat++)
                        {
                            foreach (TreeNode innerBlock in node.Nodes)
                            {
                                if (innerBlockData.TryGetValue(innerBlock, out var ibData) && node.Nodes.Count > 0)
                                {
                                    TreeNode designLinesNode = innerBlock;
                                    if (designLineData.TryGetValue(designLinesNode, out var lines))
                                        DrawDesignLines(g, lines, ibData.Repeat);
                                }
                            }
                        }
                    }
                }
                else if (node.Level == 0)
                {
                    foreach (TreeNode outerBlock in node.Nodes)
                    {
                        if (outerBlockData.TryGetValue(outerBlock, out var obData))
                        {
                            for (int obRepeat = 0; obRepeat < obData.Repeat; obRepeat++)
                            {
                                foreach (TreeNode innerBlock in outerBlock.Nodes)
                                {
                                    if (innerBlockData.TryGetValue(innerBlock, out var ibData) && node.Nodes.Count > 0)
                                    {
                                        TreeNode designLinesNode = innerBlock;
                                        if (designLineData.TryGetValue(designLinesNode, out var lines))
                                            DrawDesignLines(g, lines, ibData.Repeat);
                                    }
                                }
                            }
                        }
                    }
                }
            }





            // Set up PictureBox for scrolling
            panelDesignPreview.Controls.Clear();
            DesignPreview.Image = bmp;
            DesignPreview.SizeMode = PictureBoxSizeMode.AutoSize;
            DesignPreview.Size = bmp.Size;
            panelDesignPreview.Controls.Add(DesignPreview);
            CheckForJumps();
        }


        private void InitializeDefaultTreeStructure()
        {
            // Clear any existing nodes and data
            treeView.Nodes.Clear();
            outerBlockData.Clear();
            innerBlockData.Clear();
            designLineData.Clear();

            // Create the top-level "Design" node
            TreeNode designNode = new TreeNode("Design");
            treeView.Nodes.Add(designNode);

            // Create Outer Block
            TreeNode outerBlock = new TreeNode("OB1");
            designNode.Nodes.Add(outerBlock);
            outerBlockData[outerBlock] = new OuterBlockData();

            // Create Inner Block
            TreeNode innerBlock = new TreeNode("IB1");
            outerBlock.Nodes.Add(innerBlock);
            innerBlockData[innerBlock] = new InnerBlockData();

            // Create Design Lines node
            //TreeNode designLinesNode = new TreeNode("Design Lines");
            //innerBlock.Nodes.Add(designLinesNode);
            designLineData[innerBlock] = new List<DesignLine>
            {
                new DesignLine
                {
                    Picks = 2,
                    Petti = 1,
                    RoundShapeColor = Color.White,
                    LampShapeColor = Color.White
                }
            };

            ppi.Text = RootDesignData.PPI.ToString();
            txtRepeat.Text = RootDesignData.Repeat.ToString();
            stopdelay.Text = RootDesignData.StopDelay.ToString();

            if (RootDesignData.MaxPetti == 2)
                radioPetti2.Checked = true;
            else
                radioPetti4.Checked = true;

            checkBox1.Checked = false;

            Party_Name.Text = "";
            DesignNumner.Text = "";

            // Optionally expand the "Design" node by default
            designNode.Expand();
        }

        private void InitializeTreeContextMenu()
        {
            treeContextMenu = new ContextMenuStrip();
            copyMenuItem = new ToolStripMenuItem("Copy Outer Block", null, CopyOuterBlock_Click);
            pasteMenuItem = new ToolStripMenuItem("Paste Outer Block", null, PasteOuterBlock_Click);
            copyInnerMenuItem = new ToolStripMenuItem("Copy Inner Block", null, CopyInnerBlock_Click);
            pasteInnerMenuItem = new ToolStripMenuItem("Paste Inner Block", null, PasteInnerBlock_Click);
            renameMenuItem = new ToolStripMenuItem("Rename", null, RenameBlock_Click);
            moveHereMenuItem = new ToolStripMenuItem("Move Here", null, MoveHereMenuItem_Click);

            treeContextMenu.Items.AddRange(new ToolStripItem[] {
                copyMenuItem, pasteMenuItem,
                copyInnerMenuItem, pasteInnerMenuItem,
                renameMenuItem, moveHereMenuItem
            });
            treeView.ContextMenuStrip = treeContextMenu;
            treeView.MouseUp += TreeView_MouseUp;
        }

        private void TreeView_MouseUp(object sender, MouseEventArgs e)
        {

            if (sender == treeView)
            {
                if (e.Button == MouseButtons.Left)
                {
                    TreeNode node = treeView.GetNodeAt(e.X, e.Y);
                    if (node != null)
                    {
                        if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
                        {
                            // Toggle selection
                            if (multiSelectedNodes.Contains(node))
                                multiSelectedNodes.Remove(node);
                            else
                                multiSelectedNodes.Add(node);
                        }
                        else if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift && multiSelectedNodes.Count > 0)
                        {
                            // Range select (same level only)
                            var last = multiSelectedNodes.Last();
                            if (last.Parent == node.Parent)
                            {
                                var siblings = node.Parent == null ? treeView.Nodes[0].Nodes.Cast<TreeNode>().ToList() : node.Parent.Nodes.Cast<TreeNode>().ToList();
                                int idx1 = siblings.IndexOf(last);
                                int idx2 = siblings.IndexOf(node);
                                int start = Math.Min(idx1, idx2);
                                int end = Math.Max(idx1, idx2);
                                multiSelectedNodes.Clear();
                                for (int i = start; i <= end; i++)
                                    multiSelectedNodes.Add(siblings[i]);
                            }
                        }
                        else
                        {
                            multiSelectedNodes.Clear();
                            multiSelectedNodes.Add(node);
                        }
                        treeView.SelectedNode = node;
                        treeView.Invalidate();
                    }
                }
                else if (e.Button == MouseButtons.Right)
                {
                    TreeNode node = treeView.GetNodeAt(e.X, e.Y);
                    if (node != null)
                    {
                        if (!multiSelectedNodes.Contains(node))
                        {
                            multiSelectedNodes.Clear();
                            multiSelectedNodes.Add(node);
                        }
                        treeView.SelectedNode = node;
                        copyMenuItem.Enabled = node.Level == 1; // Outer Block
                        pasteMenuItem.Enabled = copiedOuterBlock != null && node.Level == 1;
                        copyInnerMenuItem.Enabled = node.Level == 2; // Inner Block
                        pasteInnerMenuItem.Enabled = copiedInnerBlock != null && node.Level == 1;
                        renameMenuItem.Enabled = node.Level == 0 || node.Level == 1 || node.Level == 2;
                        // Enable "Move Here" only if more than one node is selected and all are same level as node
                        moveHereMenuItem.Enabled = multiSelectedNodes.Count > 1 &&
                                                   multiSelectedNodes.All(n => n.Level == node.Level) &&
                                                   (node.Level == 0 || (node.Level == 1 && multiSelectedNodes.All(n => n.Parent == node.Parent)));
                        treeContextMenu.Show(treeView, e.Location);
                    }
                }
            }
            else
            {


            }

        }



        private void TreeView_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (multiSelectedNodes.Contains(e.Node))
            {
                e.Graphics.FillRectangle(Brushes.LightBlue, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, treeView.Font, e.Bounds, Color.Black, TextFormatFlags.GlyphOverhangPadding);
            }
            else
            {
                e.DrawDefault = true;
            }

        }

        private void BtnAddBlock_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode != null)
            {
                TreeNode selectedNode = treeView.SelectedNode;


                if (selectedNode.Level == 1) // Outer Block
                {
                    // Add a new outer block after the selected block
                    TreeNode newOuterBlock = new TreeNode($"OB{treeView.Nodes[0].Nodes.Count + 1}");
                    TreeNode newInnerBlock = new TreeNode("IB1");
                    //TreeNode newDesignLine = new TreeNode("Design Lines");

                    // newInnerBlock.Nodes.Add(newDesignLine); // Add design line to inner block
                    newOuterBlock.Nodes.Add(newInnerBlock); // Add inner block to outer block

                    int index = treeView.Nodes[0].Nodes.IndexOf(selectedNode);
                    treeView.Nodes[0].Nodes.Insert(index + 1, newOuterBlock);

                    // Initialize data for the new outer block
                    outerBlockData[newOuterBlock] = new OuterBlockData();

                    // Initialize data for the new inner block
                    innerBlockData[newInnerBlock] = new InnerBlockData();

                    // Add default design line row for the new design line node
                    designLineData[newInnerBlock] = new List<DesignLine>
                    {
                        new DesignLine
                        {
                            Picks = 2,
                            Petti = 1,
                            RoundShapeColor = Color.White,
                            LampShapeColor = Color.White
                        }
                    };
                }
                else if (selectedNode.Level == 2) // Inner Block
                {
                    // Add a new inner block after the selected block
                    TreeNode newInnerBlock = new TreeNode($"IB{selectedNode.Parent.Nodes.Count + 1}");
                    // TreeNode newDesignLine = new TreeNode("Design Lines");

                    //  newInnerBlock.Nodes.Add(newDesignLine); // Add design line to inner block

                    int index = selectedNode.Parent.Nodes.IndexOf(selectedNode);
                    selectedNode.Parent.Nodes.Insert(index + 1, newInnerBlock);

                    // Initialize data for the new inner block
                    innerBlockData[newInnerBlock] = new InnerBlockData();

                    // Add default design line row for the new design line node
                    designLineData[newInnerBlock] = new List<DesignLine>
                    {
                        new DesignLine
                        {
                            Picks = 2,
                            Petti = 1,
                            RoundShapeColor = Color.White,
                            LampShapeColor = Color.White
                        }
                    };
                }
            }
            else
            {
                MessageBox.Show("Please select a block to add after.");
            }

        }

        private void BtnDeleteBlock_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode != null)
            {
                TreeNode selectedNode = treeView.SelectedNode;
                if (selectedNode.Level == 0) // Outer Block
                {
                    // Check if there is only one outer block remaining
                    if (treeView.Nodes.Count == 1)
                    {
                        MessageBox.Show("The last outer block cannot be deleted.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Prevent deletion
                    }

                    // Delete the selected outer block
                    treeView.Nodes[0].Nodes.Remove(selectedNode);
                }
                else if (selectedNode.Level == 1) // Outer Block
                {
                    // Check if there is only one outer block remaining
                    if (treeView.Nodes[0].Nodes.Count == 1)
                    {
                        MessageBox.Show("The last outer block cannot be deleted.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Prevent deletion
                    }

                    // Delete the selected outer block
                    treeView.Nodes[0].Nodes.Remove(selectedNode);
                }
                else if (selectedNode.Level == 2) // Inner Block
                {
                    // Check if there is only one inner block under the parent outer block
                    if (selectedNode.Parent.Nodes.Count == 1)
                    {
                        MessageBox.Show("The last inner block under this outer block cannot be deleted.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Prevent deletion
                    }

                    // Delete the selected inner block
                    selectedNode.Parent.Nodes.Remove(selectedNode);
                }
            }
            else
            {
                MessageBox.Show("Please select a block to delete.");
            }

        }

        private void PasteInnerBlockSmart()
        {
            if (copiedInnerBlock == null)
                return;

            TreeNode target = treeView.SelectedNode;
            if (target == null)
                return;

            TreeNode pasteParent = null;
            int insertIndex = -1;

            if (target.Level == 1) // Outer block selected
            {
                pasteParent = target;
                insertIndex = pasteParent.Nodes.Count; // Insert at end (after all inner blocks)
            }
            else if (target.Level == 2 && target.Parent != null && target.Parent.Level == 1)
            {
                pasteParent = target.Parent;
                insertIndex = pasteParent.Nodes.IndexOf(target) + 1; // Insert after selected inner block
            }
            else
            {
                // Not a valid paste target
                return;
            }

            // Find next available inner block number for this outer block
            int maxInnerNum = 0;
            foreach (TreeNode node in pasteParent.Nodes)
            {
                if (node.Text.StartsWith("IB"))
                {
                    if (int.TryParse(node.Text.Replace("IB", ""), out int num))
                        maxInnerNum = Math.Max(maxInnerNum, num);
                }
            }
            int newInnerNum = maxInnerNum + 1;

            // Clone the copied node and its data
            TreeNode newInner = CloneTreeNode(copiedInnerBlock);

            // Rename inner block
            newInner.Text = $"IB{newInnerNum}";

            // Insert at calculated position
            pasteParent.Nodes.Insert(insertIndex, newInner);

            // Copy data dictionaries
            if (copiedSingleInnerBlockData != null && copiedSingleInnerBlockData.TryGetValue(copiedInnerBlock, out var ibData))
                innerBlockData[newInner] = ibData.Clone();
            //innerBlockData[newInner] = new InnerBlockData { Repeat = ibData.Repeat, TotalPick = ibData.TotalPick };

            // Copy design lines
            if (copiedSingleDesignLineData != null && copiedSingleDesignLineData.TryGetValue(copiedInnerBlock, out var lines))
            {
                designLineData[newInner] = lines.Select(l => new DesignLine
                {
                    Picks = l.Picks,
                    Petti = l.Petti,
                    RoundShapeColor = l.RoundShapeColor,
                    LampShapeColor = l.LampShapeColor
                }).ToList();
            }

            treeView.SelectedNode = newInner;
        }



        private void TreeView_ItemDrag(object sender, ItemDragEventArgs e)
        {
            // Start dragging the selected node
            DoDragDrop(e.Item, DragDropEffects.Move);

        }

        private void TreeView_DragEnter(object sender, DragEventArgs e)
        {
            // Allow moving nodes
            if (e.Data.GetDataPresent(typeof(TreeNode)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }

        }

        private void TreeView_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(TreeNode)))
                return;

            TreeNode draggedNode = (TreeNode)e.Data.GetData(typeof(TreeNode));
            Point targetPoint = treeView.PointToClient(new Point(e.X, e.Y));
            TreeNode targetNode = treeView.GetNodeAt(targetPoint);

            // If dropping below all nodes, GetNodeAt returns null. Find the parent and treat as "insert at end".
            bool insertAtEnd = false;
            if (targetNode == null)
            {
                // Outer block drag
                if (draggedNode.Level == 0)
                {
                    targetNode = treeView.Nodes[0].Nodes.Count > 0 ? treeView.Nodes[0].Nodes[treeView.Nodes[0].Nodes.Count - 1] : null;
                    insertAtEnd = true;
                }
                // Inner block drag
                else if (draggedNode.Level == 1 && draggedNode.Parent != null)
                {
                    targetNode = draggedNode.Parent.Nodes.Count > 0 ? draggedNode.Parent.Nodes[draggedNode.Parent.Nodes.Count - 1] : null;
                    insertAtEnd = true;
                }
            }

            if (draggedNode == null || (targetNode == null && !insertAtEnd))
                return;

            // OUTER BLOCK REORDERING
            if (draggedNode.Level == 1 && (targetNode == null || targetNode.Level == 1) && draggedNode != targetNode)
            {
                int oldIndex = treeView.Nodes[0].Nodes.IndexOf(draggedNode);
                int targetIndex = insertAtEnd
                    ? treeView.Nodes[0].Nodes.Count - 1
                    : treeView.Nodes[0].Nodes.IndexOf(targetNode);

                if (oldIndex == -1 || targetIndex == -1) return;

                treeView.Nodes[0].Nodes.RemoveAt(oldIndex);
                // If dropping at end, insert after last node
                if (insertAtEnd)
                    treeView.Nodes[0].Nodes.Add(draggedNode);
                else
                {
                    if (oldIndex < targetIndex) targetIndex--;
                    treeView.Nodes[0].Nodes.Insert(targetIndex, draggedNode);
                }

                // No auto-renaming of outer block names
            }
            // INNER BLOCK REORDERING OR MOVING
            else if (draggedNode.Level == 2)
            {
                TreeNode oldParent = draggedNode.Parent;

                // 1. Move inner block to another outer block
                if (targetNode.Level == 1 && oldParent != targetNode)
                {
                    oldParent.Nodes.Remove(draggedNode);
                    targetNode.Nodes.Add(draggedNode);

                    // Move data in innerBlockData
                    if (innerBlockData.TryGetValue(draggedNode, out var ibData))
                    {
                        innerBlockData.Remove(draggedNode);
                        innerBlockData[draggedNode] = ibData;
                    }
                    // Move designLineData
                    if (draggedNode.Nodes.Count > 0)
                    {
                        var designNode = draggedNode;
                        if (designLineData.TryGetValue(designNode, out var lines))
                        {
                            designLineData.Remove(designNode);
                            designLineData[designNode] = lines;
                        }
                    }

                    // No auto-renaming of inner block names
                }
                // 2. Reorder inner block within the same parent
                else if ((targetNode.Level == 2 && oldParent == targetNode.Parent && draggedNode != targetNode) || insertAtEnd)
                {
                    TreeNode parentNode = oldParent;
                    int oldIndex = parentNode.Nodes.IndexOf(draggedNode);
                    int targetIndex = insertAtEnd
                        ? parentNode.Nodes.Count - 1
                        : parentNode.Nodes.IndexOf(targetNode);

                    if (oldIndex == -1 || targetIndex == -1) return;

                    parentNode.Nodes.RemoveAt(oldIndex);
                    if (insertAtEnd)
                        parentNode.Nodes.Add(draggedNode);
                    else
                    {
                        if (oldIndex < targetIndex) targetIndex--;
                        parentNode.Nodes.Insert(targetIndex, draggedNode);
                    }

                    // No auto-renaming of inner block names
                }
            }

            treeView.SelectedNode = draggedNode; // Reselect the dragged node

        }
        private void DesignLevelConfigPara_Write()
        {



        }

        private void TreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            int value = 1;
            ClearThirdLevelContent();
            if (e.Node.Level == 0) // design node
            {
                //txtRepeat.Hide();
                //BlockPick.Hide();
                ShowAllDesignLinesForDesignNode();
                // ShowStopPicksForDesignNode(e.Node);
                ShowAllStopPicks();
                sumOuterBlokcs(e.Node);

            }
            else if (e.Node.Level == 1) // Outer Block
            {
                ShowOuterBlockControls(e.Node);
                var data = outerBlockData[treeView.SelectedNode];
                value = data.Repeat;
                ShowAllDesignLinesForOuterBlock(e.Node); // Show summary for this outer block
            }
            else if (e.Node.Level == 2) // Inner Block
            {
                ShowInnerBlockControls(e.Node);
                var data = innerBlockData[treeView.SelectedNode];
                value = data.Repeat;
                ShowDesignLines(e.Node);
            }
            SelectedNodePicsUpdate(value);

        }

        private void ShowOuterBlockControls(TreeNode node)
        {
            if (!outerBlockData.ContainsKey(node))
            {
                outerBlockData[node] = new OuterBlockData();
            }

            var data = outerBlockData[node];

            txtRepeat.Show();
            //BlockPick.Show();
            // Set the values in the text boxes
            txtRepeat.Text = data.Repeat.ToString();
            //BlockPick.Text = data.TotalPick.ToString();
            txtPetti1Sum.Text = data.TotalPick1.ToString();
            txtPetti2Sum.Text = data.TotalPick2.ToString();
            txtPetti3Sum.Text = data.TotalPick3.ToString();
            txtPetti4Sum.Text = data.TotalPick4.ToString();


        }

        private void ShowAllStopPicks()
        {
            StopBox.Clear();
            foreach (TreeNode rootNode in treeView.Nodes)
            {
                ShowStopPicksForDesignNode(rootNode, append: true);
            }
        }
        private void ShowInnerBlockControls(TreeNode node)
        {

            if (!innerBlockData.ContainsKey(node))
            {
                innerBlockData[node] = new InnerBlockData();
            }

            var data = innerBlockData[node];
            txtRepeat.Show();
            // BlockPick.Show();
            // Set the values in the text boxes
            txtRepeat.Text = data.Repeat.ToString();
            // BlockPick.Text = data.TotalPick.ToString();
            txtPetti1Sum.Text = data.TotalPick1.ToString();
            txtPetti2Sum.Text = data.TotalPick2.ToString();
            txtPetti3Sum.Text = data.TotalPick3.ToString();
            txtPetti4Sum.Text = data.TotalPick4.ToString();
        }

        private void ShowDesignLines(TreeNode node)
        {
            if (!innerBlockData.ContainsKey(node))
            {
                innerBlockData[node] = new InnerBlockData();
            }

            //txtRepeat.Hide();
            //BlockPick.Hide();

            // Set the values in the text boxes
            // txtRepeat.Text = data.Repeat.ToString();
            // BlockTotPk.Text = data.TotalPick.ToString();


            if (!designLineData.ContainsKey(node))
            {
                designLineData[node] = new List<DesignLine>();
            }

            designLinesPanel.Controls.Clear();
            thirdLevelPanels.Clear();

            // --- Add header line ---
            Panel headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(300, 20),
                BackColor = Color.LightGray
            };

            // Stop (round shape)
            Label lblStop = new Label
            {
                Text = "Stop",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(5, Y_POSITION),
                Size = new Size(35, 20)
            };
            headerPanel.Controls.Add(lblStop);

            // Lamp (lamp shape)
            Label lblLamp = new Label
            {
                Text = "Lamp",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(40, Y_POSITION),
                Size = new Size(40, 20)
            };
            headerPanel.Controls.Add(lblLamp);

            // Pik (Picks box)
            Label lblPik = new Label
            {
                Text = "Pik",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(80, Y_POSITION),
                Size = new Size(40, 20)
            };
            headerPanel.Controls.Add(lblPik);

            // Bx (Petti box)
            Label lblBx = new Label
            {
                Text = "Bx",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(135, Y_POSITION),
                Size = new Size(20, 20)
            };
            headerPanel.Controls.Add(lblBx);

            designLinesPanel.Controls.Add(headerPanel);
            // --- End header line ---

            var lines = designLineData[node];
            int y = headerPanel.Height + 5; // Consistent with summary methods
            foreach (var line in lines)
            {
                AddDesignLinePanel(0, y, line, node);
                y += LINE_PANEL_HEIGHT + 2; // Reduced space between rows (panel height 40 + 2px gap)
            }

            // Ensure the "Add Row" button is visible
            Button btnAddRow = this.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Add Row");
            if (btnAddRow != null)
            {
                btnAddRow.Visible = true;
            }

            // Update Petti and Pick sums for the parent inner block
            if (node.Parent != null)
                updateInnerBlockPik(treeView.SelectedNode);


            CheckForJumps();


        }

        private void AddDesignLinePanel(int x, int y, DesignLine line, TreeNode node, bool readOnly = false)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(LINE_PANEL_WIDTH, LINE_PANEL_HEIGHT),
                BackColor = Color.Gold,
                AutoSize = false,
            };

            // Add line number label
            Label lblLineNumber = new Label
            {
                Text = (designLineData[node].IndexOf(line) + 1).ToString(),
                Location = new Point(0, Y_POSITION),
                Size = new Size(20, LINE_TEXTBOX_HEIGHT)
            };
            panel.Controls.Add(lblLineNumber);

            // Add round shape (stop color)
            PictureBox roundShape = new PictureBox
            {
                Location = new Point(lblLineNumber.Location.X + lblLineNumber.Size.Width, Y_POSITION),
                Size = new Size(LINE_TEXTBOX_HEIGHT, LINE_TEXTBOX_HEIGHT),
                Image = DrawRoundShape(line.RoundShapeColor),
                BackColor = Color.Transparent,
                Enabled = !readOnly
            };
            if (!readOnly)
            {
                roundShape.Click += (s, e) =>
                {
                    line.RoundShapeColor = (line.RoundShapeColor == Color.White) ? Color.Red : Color.White;
                    roundShape.Image = DrawRoundShape(line.RoundShapeColor);
                };
            }
            panel.Controls.Add(roundShape);

            // Add lamp shape (lamp color)
            PictureBox lampShape = new PictureBox
            {
                Location = new Point(roundShape.Location.X + roundShape.Size.Width, Y_POSITION),
                Size = new Size(LINE_TEXTBOX_HEIGHT, LINE_TEXTBOX_HEIGHT),
                Image = DrawLampShape(line.LampShapeColor),
                BackColor = Color.Transparent,
                Enabled = !readOnly
            };
            if (!readOnly)
            {
                lampShape.Click += (s, e) =>
                {
                    line.LampShapeColor = (line.LampShapeColor == Color.White) ? Color.LimeGreen : Color.White;
                    lampShape.Image = DrawLampShape(line.LampShapeColor);
                };
            }
            panel.Controls.Add(lampShape);

            // Add Picks textbox
            TextBox txtPicks = new TextBox
            {
                Location = new Point(lampShape.Location.X + lampShape.Size.Width, Y_POSITION),
                Size = new Size(60, LINE_TEXTBOX_HEIGHT),
                Text = line.Picks.ToString(),
                TextAlign = HorizontalAlignment.Center,
                ReadOnly = readOnly,
                TabStop = !readOnly
            };
            if (!readOnly)
            {
                txtPicks.Leave += (s, e) =>
                {
                    if (int.TryParse(txtPicks.Text, out int value) && value >= 2 && value <= 65000 && value % 2 == 0)
                    {
                        line.Picks = value;
                    }
                    else
                    {
                        MessageBox.Show("Picks must be an even number between 2 and 65000.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPicks.Text = string.Empty;
                    }
                    var (v1, v2, v3, v4) = updateInnerBlockPik(treeView.SelectedNode);
                };
                txtPicks.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        if (int.TryParse(txtPicks.Text, out int value) && value >= 2 && value <= 65000 && value % 2 == 0)
                        {
                            line.Picks = value;
                            DrawColorLines(treeView.SelectedNode);
                        }
                        else
                        {
                            MessageBox.Show("Picks must be an even number between 2 and 65000.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtPicks.Text = string.Empty;
                        }
                        var (v1, v2, v3, v4) = updateInnerBlockPik(treeView.SelectedNode);
                    }
                };
            }
            panel.Controls.Add(txtPicks);

            // Add Petti textbox
            TextBox txtPetti = new TextBox
            {
                Location = new Point(txtPicks.Location.X + txtPicks.Size.Width, Y_POSITION),
                Size = new Size(LINE_TEXTBOX_HEIGHT, LINE_TEXTBOX_HEIGHT),
                Text = line.Petti.ToString(),
                TextAlign = HorizontalAlignment.Center,
                ReadOnly = readOnly,
                TabStop = !readOnly
            };
            if (!readOnly)
            {
                txtPetti.Leave += (s, e) =>
                {
                    int maxPetti = radioPetti2.Checked ? 2 : 4;
                    if (int.TryParse(txtPetti.Text, out int value) && value >= 1 && value <= maxPetti)
                    {
                        line.Petti = value;
                    }
                    else
                    {
                        MessageBox.Show($"Petti must be a number between 1 and {maxPetti}.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPetti.Text = string.Empty;
                    }
                    var (v1, v2, v3, v4) = updateInnerBlockPik(treeView.SelectedNode);
                };
                txtPetti.PreviewKeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Tab)
                        e.IsInputKey = true;
                    var (v1, v2, v3, v4) = updateInnerBlockPik(treeView.SelectedNode);
                };
                txtPetti.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                    {
                        bool validPicks = int.TryParse(txtPicks.Text, out int picksVal) && picksVal >= 2 && picksVal <= 65000 && picksVal % 2 == 0;
                        int maxPetti = radioPetti2.Checked ? 2 : 4;
                        bool validPetti = int.TryParse(txtPetti.Text, out int pettiVal) && pettiVal >= 1 && pettiVal <= maxPetti;

                        if (!validPetti)
                        {
                            MessageBox.Show($"Petti must be a number between 1 and {maxPetti}.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtPetti.Focus();
                            e.SuppressKeyPress = true;
                            return;
                        }

                        // Always update the line with the latest textbox values
                        line.Picks = picksVal;
                        line.Petti = pettiVal;

                        int currentIndex = designLineData[node].IndexOf(line);
                        if (currentIndex == designLineData[node].Count - 1)
                        {
                            var newLine = new DesignLine
                            {
                                Picks = line.Picks,
                                Petti = line.Petti,
                                RoundShapeColor = line.RoundShapeColor,
                                LampShapeColor = line.LampShapeColor
                            };
                            designLineData[node].Add(newLine);

                            ShowDesignLines(node);

                            var newPanel = designLinesPanel.Controls[designLinesPanel.Controls.Count - 1] as Panel;
                            if (newPanel != null)
                            {
                                var newPicks = newPanel.Controls.OfType<TextBox>().FirstOrDefault(tb => tb.Location.X == txtPicks.Location.X);
                                if (newPicks != null)
                                    newPicks.Focus();
                            }
                        }
                        e.SuppressKeyPress = true;

                        var (v1, v2, v3, v4) = updateInnerBlockPik(treeView.SelectedNode);
                    }
                };
            }
            panel.Controls.Add(txtPetti);

            // Add/Delete Row buttons only if not read-only
            if (!readOnly)
            {
                // Add Delete Row button
                Button btnDeleteRow = new Button
                {
                    Text = "X",
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Location = new Point(txtPetti.Location.X + txtPetti.Size.Width + 10, Y_POSITION),
                    Size = new Size(LINE_TEXTBOX_HEIGHT, LINE_TEXTBOX_HEIGHT),
                    AutoSize = false,
                };
                btnDeleteRow.Click += (s, e) =>
                {
                    if (designLineData[node].Count > 1)
                    {
                        designLineData[node].Remove(line);
                        ShowDesignLines(node);
                    }
                    else
                    {
                        MessageBox.Show("Last row cannot be deleted.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };
                panel.Controls.Add(btnDeleteRow);

                // Add Add Row button (just after Delete)
                Button btnAddRowInline = new Button
                {
                    Text = "+",
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Location = new Point(btnDeleteRow.Location.X + btnDeleteRow.Size.Width + 5, Y_POSITION),
                    Size = new Size(LINE_TEXTBOX_HEIGHT, LINE_TEXTBOX_HEIGHT),
                    AutoSize = false,
                };
                btnAddRowInline.Click += (s, e) =>
                {
                    int currentIndex = designLineData[node].IndexOf(line);

                    if (int.TryParse(txtPicks.Text, out int picksValue))
                    {
                        line.Picks = picksValue;
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid number for Picks.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    if (int.TryParse(txtPetti.Text, out int pettiValue))
                    {
                        line.Petti = pettiValue;
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid number for Petti.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    var newLine = new DesignLine
                    {
                        Picks = line.Picks,
                        Petti = line.Petti,
                        RoundShapeColor = line.RoundShapeColor,
                        LampShapeColor = line.LampShapeColor
                    };

                    designLineData[node].Insert(currentIndex + 1, newLine);

                    ShowDesignLines(node);

                    var newPanel = designLinesPanel.Controls.OfType<Panel>().ElementAtOrDefault(currentIndex + 2);
                    if (newPanel != null)
                    {
                        var newPicks = newPanel.Controls.OfType<TextBox>().FirstOrDefault();
                        if (newPicks != null)
                            newPicks.Focus();
                    }
                };
                panel.Controls.Add(btnAddRowInline);
            }

            designLinesPanel.Controls.Add(panel);
            thirdLevelPanels.Add(panel);
            DrawColorLines(treeView.SelectedNode);
        }

        private void ClearThirdLevelContent()
        {
            designLinesPanel.Controls.Clear();
            thirdLevelPanels.Clear();

        }

        // Example: draw a round shape (circle)
        private Bitmap DrawRoundShape(Color fillColor)
        {
            Bitmap bmp = new Bitmap(LINE_TEXTBOX_HEIGHT, LINE_TEXTBOX_HEIGHT);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.FillEllipse(new SolidBrush(fillColor), 0, Y_POSITION, LINE_TEXTBOX_HEIGHT - 10, LINE_TEXTBOX_HEIGHT - 10);
                g.DrawEllipse(Pens.Black, 0, Y_POSITION, LINE_TEXTBOX_HEIGHT - 10, LINE_TEXTBOX_HEIGHT - 10);
            }

            return bmp;
        }

        // Example: draw a lamp shape (bulb-like)
        private Bitmap DrawLampShape(Color fillColor)
        {
            Bitmap bmp = new Bitmap(LINE_TEXTBOX_HEIGHT, LINE_TEXTBOX_HEIGHT);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.FillEllipse(new SolidBrush(fillColor), 0, Y_POSITION, LINE_TEXTBOX_HEIGHT - 10, LINE_TEXTBOX_HEIGHT - 10); // Lamp bulb
                g.DrawEllipse(Pens.Black, 0, Y_POSITION, LINE_TEXTBOX_HEIGHT - 10, LINE_TEXTBOX_HEIGHT - 10); // Lamp outline
            }
            return bmp;
        }

        private void TxtRepeat_Leave(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (treeView.SelectedNode != null && treeView.SelectedNode.Level == 0) // Design node
                {
                    if (int.TryParse(txtRepeat.Text, out int value))
                    {
                        if (value >= 0 && value <= 99)
                            RootDesignData.Repeat = value;
                        else
                        {
                            MessageBox.Show("Sarri Repeat between 0 to 99", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtRepeat.Text = "1";
                        }

                    }
                    else
                    {
                        MessageBox.Show("Sarri Repeat between 0 to 99", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtRepeat.Text = "1";
                    }

                }
                else if (int.TryParse(txtRepeat.Text, out int value)) // Validate numeric input
                {
                    if (value >= 1 && value <= 65000) // Check range
                    {
                        if (treeView.SelectedNode != null)
                        {
                            SelectedNodePicsUpdate(value);
                        }
                        else
                            MessageBox.Show("treeView.SelectedNode != null", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Please enter a value between 1 and 65000.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtRepeat.Text = "1"; // Reset to default value
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric value.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRepeat.Text = "1"; // Reset to default value
                }
            }
        }

        void SelectedNodePicsUpdate(int value)
        {
            if (treeView.SelectedNode.Level == 0) // design block
            {
                var (var1, var2, var3, var4) = sumOuterBlokcs(treeView.SelectedNode);
                // Test.Text = "design node clicked";
                DrawColorLines(treeView.SelectedNode);
            }
            else if (treeView.SelectedNode.Level == 1) // Outer Block
            {
                var data = outerBlockData[treeView.SelectedNode];
                data.Repeat = value; // Update Repeat variable              
                var (var1, var2, var3, var4) = sumInnerBlokcs(treeView.SelectedNode);
                // Test.Text = "outer node clicked";
                DrawColorLines(treeView.SelectedNode);
            }
            else if (treeView.SelectedNode.Level == 2) // Inner Block
            {
                var data = innerBlockData[treeView.SelectedNode];
                data.Repeat = value; // Update Repeat variable
                var (var1, var2, var3, var4) = updateInnerBlockPik(treeView.SelectedNode);
                //Test.Text = "inner node clicked";
                DrawColorLines(treeView.SelectedNode);
            }

        }

        private void CopyPartyNode()
        {
            if (PartyWiseDesigns.SelectedNode == null || PartyWiseDesigns.SelectedNode.Parent != null)
                return; // Only copy party nodes (root level)

            copiedPartyNode = (TreeNode)PartyWiseDesigns.SelectedNode.Clone();
            copiedDesignNodes = new List<TreeNode>();
            copiedDesignJsons = new List<string>();

            // Deep copy design data for each design under the party
            foreach (TreeNode designNode in PartyWiseDesigns.SelectedNode.Nodes)
            {
                copiedDesignNodes.Add((TreeNode)designNode.Clone());

                // Fetch design JSON from DB
                string partyName = PartyWiseDesigns.SelectedNode.Text;
                string designNumber = designNode.Text;
                string designJson = null;
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT DesignData FROM Designs WHERE PartyName = @PartyName AND DesignNumber = @DesignNumber";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PartyName", partyName);
                        command.Parameters.AddWithValue("@DesignNumber", designNumber);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                                designJson = reader["DesignData"] as string;
                        }
                    }
                }
                copiedDesignJsons.Add(designJson);
            }
        }

        private void PastePartyNode()
        {
            if (copiedPartyNode == null || copiedDesignNodes == null || copiedDesignJsons == null)
                return;

            // Generate a new unique party name
            string baseName = copiedPartyNode.Text + "_Copy";
            string newPartyName = baseName;
            int suffix = 1;
            while (PartyWiseDesigns.Nodes.Cast<TreeNode>().Any(n => n.Text.Equals(newPartyName, StringComparison.OrdinalIgnoreCase)))
            {
                newPartyName = baseName + suffix;
                suffix++;
            }

            // Insert new party node
            TreeNode newPartyNode = new TreeNode(newPartyName);
            PartyWiseDesigns.Nodes.Add(newPartyNode);

            // Insert all designs under the new party node and into the database
            for (int i = 0; i < copiedDesignNodes.Count; i++)
            {
                TreeNode designNode = copiedDesignNodes[i];
                string oldDesignNumber = designNode.Text;
                string newDesignNumber = oldDesignNumber; // Optionally, you can add a suffix to design numbers as well

                // Ensure unique design number under the new party
                int designSuffix = 1;
                while (newPartyNode.Nodes.Cast<TreeNode>().Any(n => n.Text.Equals(newDesignNumber, StringComparison.OrdinalIgnoreCase)))
                {
                    newDesignNumber = oldDesignNumber + "_" + designSuffix;
                    designSuffix++;
                }

                TreeNode newDesignNode = new TreeNode(newDesignNumber);
                newPartyNode.Nodes.Add(newDesignNode);

                // Insert into database
                string designJson = copiedDesignJsons[i];
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    // Insert new party if not exists
                    string insertParty = "IF NOT EXISTS (SELECT 1 FROM Parties WHERE PartyName = @PartyName) INSERT INTO Parties (PartyName) VALUES (@PartyName)";
                    using (var cmd = new SqlCommand(insertParty, connection))
                    {
                        cmd.Parameters.AddWithValue("@PartyName", newPartyName);
                        cmd.ExecuteNonQuery();
                    }
                    // Insert design
                    string insertDesign = "INSERT INTO Designs (DesignNumber, PartyName, DesignData) VALUES (@DesignNumber, @PartyName, @DesignData)";
                    using (var cmd = new SqlCommand(insertDesign, connection))
                    {
                        cmd.Parameters.AddWithValue("@DesignNumber", newDesignNumber);
                        cmd.Parameters.AddWithValue("@PartyName", newPartyName);
                        cmd.Parameters.AddWithValue("@DesignData", designJson ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            // Optionally, expand and select the new party node
            newPartyNode.Expand();
            PartyWiseDesigns.SelectedNode = newPartyNode;
            PartyWiseDesigns.Focus();

            // Reload tree to reflect DB changes
            ReloadPartyWiseDesigns();
        }

        private void TreeView_KeyDown(object sender, KeyEventArgs e)
        {
            // Handle key events for the main design treeView

            // PartyWiseDesigns tree
            if (sender == PartyWiseDesigns)
            {
                // Ensure the control has focus
                if (!PartyWiseDesigns.Focused)
                    PartyWiseDesigns.Focus();

                if (e.KeyCode == Keys.Delete && PartyWiseDesigns.SelectedNode != null)
                {
                    if (PartyWiseDesigns.SelectedNode.Parent == null)
                        BtnDeleteParty_Click(sender, e);
                    else
                        BtnDeleteDesign_Click(sender, e);
                    e.Handled = true;
                }
                // Design Node Copy
                if (e.Control && e.KeyCode == Keys.C && PartyWiseDesigns.SelectedNode?.Parent != null)
                {
                    //MessageBox.Show("Copy design nnode");
                    CopyDesignNode();
                    e.Handled = true;
                }
                // Design Node Paste
                else if (e.Control && e.KeyCode == Keys.V && copiedDesignNode != null &&
                            (PartyWiseDesigns.SelectedNode?.Parent == null || PartyWiseDesigns.SelectedNode?.Parent != null))
                {
                    PasteDesignNode();
                    e.Handled = true;
                }
                // Party Node Copy
                else if (e.Control && e.KeyCode == Keys.C && PartyWiseDesigns.SelectedNode?.Parent == null)
                {
                    //MessageBox.Show("Copy party node");
                    CopyPartyNode();
                    e.Handled = true;
                }
                // Party Node Paste
                else if (e.Control && e.KeyCode == Keys.V && copiedPartyNode != null && PartyWiseDesigns.SelectedNode?.Parent == null)
                {
                    PastePartyNode();
                    e.Handled = true;
                }

            }
            else if (sender == treeView)
            {
                if (e.KeyCode == Keys.Delete)
                {
                    BtnDeleteBlock_Click(sender, e);
                    e.Handled = true;
                }
                else if (e.Control && e.KeyCode == Keys.C && treeView.SelectedNode?.Level == 2)
                {
                    CopyInnerBlock_Click(sender, e);
                    e.Handled = true;
                }
                else if (e.Control && e.KeyCode == Keys.V && copiedInnerBlock != null)
                {
                    PasteInnerBlockSmart();
                    e.Handled = true;
                }
                else if (e.Control && e.KeyCode == Keys.C && treeView.SelectedNode?.Level == 1)
                {
                    CopyOuterBlock_Click(sender, e);
                    e.Handled = true;
                }
                else if (e.Control && e.KeyCode == Keys.V && treeView.SelectedNode?.Level == 1 && copiedOuterBlock != null)
                {
                    PasteOuterBlock_Click(sender, e);
                    e.Handled = true;
                }
            }
        }

        private void CopyDesignNode()
        {
            if (PartyWiseDesigns.SelectedNode == null || PartyWiseDesigns.SelectedNode.Parent == null)
                return; // Only copy design nodes

            copiedDesignNode = (TreeNode)PartyWiseDesigns.SelectedNode.Clone();
            copiedDesignSourceParty = PartyWiseDesigns.SelectedNode.Parent.Text;
            copiedDesignJson = null;

            // Fetch design JSON from DB
            string partyName = copiedDesignSourceParty;
            string designNumber = PartyWiseDesigns.SelectedNode.Text;
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT DesignData FROM Designs WHERE PartyName = @PartyName AND DesignNumber = @DesignNumber";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PartyName", partyName);
                    command.Parameters.AddWithValue("@DesignNumber", designNumber);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            copiedDesignJson = reader["DesignData"] as string;
                    }
                }
            }
        }



        private void PasteDesignNode()
        {
            if (copiedDesignNode == null || copiedDesignJson == null)
                return;

            // Determine the target party node and insert index
            TreeNode targetNode = PartyWiseDesigns.SelectedNode;
            if (targetNode == null)
                return;

            TreeNode partyNode;
            int insertIndex;

            if (targetNode.Parent == null)
            {
                // Party node selected: paste as last child
                partyNode = targetNode;
                insertIndex = partyNode.Nodes.Count;
            }
            else
            {
                // Design node selected: paste after this design node
                partyNode = targetNode.Parent;
                insertIndex = partyNode.Nodes.IndexOf(targetNode) + 1;
            }

            // Generate a unique design number under the target party
            string baseDesignNumber = copiedDesignNode.Text;
            string newDesignNumber = baseDesignNumber;
            int suffix = 1;
            while (partyNode.Nodes.Cast<TreeNode>().Any(n => n.Text.Equals(newDesignNumber, StringComparison.OrdinalIgnoreCase)))
            {
                newDesignNumber = baseDesignNumber + "_Copy" + (suffix > 1 ? suffix.ToString() : "");
                suffix++;
            }

            // Insert into database
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string insertDesign = "INSERT INTO Designs (DesignNumber, PartyName, DesignData) VALUES (@DesignNumber, @PartyName, @DesignData)";
                    using (var cmd = new SqlCommand(insertDesign, connection))
                    {
                        cmd.Parameters.AddWithValue("@DesignNumber", newDesignNumber);
                        cmd.Parameters.AddWithValue("@PartyName", partyNode.Text);
                        cmd.Parameters.AddWithValue("@DesignData", copiedDesignJson ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Reload tree to reflect DB changes
            ReloadPartyWiseDesigns();

            // Expand and select the new design node
            foreach (TreeNode pNode in PartyWiseDesigns.Nodes)
            {
                if (pNode.Text.Equals(partyNode.Text, StringComparison.OrdinalIgnoreCase))
                {
                    pNode.Expand();
                    // Find the new node and move it to the correct position if needed
                    TreeNode newNode = null;
                    foreach (TreeNode dNode in pNode.Nodes)
                    {
                        if (dNode.Text.Equals(newDesignNumber, StringComparison.OrdinalIgnoreCase))
                        {
                            newNode = dNode;
                            break;
                        }
                    }
                    if (newNode != null)
                    {
                        // Move to correct position if not already there
                        int currentIndex = pNode.Nodes.IndexOf(newNode);
                        if (currentIndex != insertIndex && insertIndex < pNode.Nodes.Count)
                        {
                            pNode.Nodes.RemoveAt(currentIndex);
                            pNode.Nodes.Insert(insertIndex, newNode);
                        }
                        PartyWiseDesigns.SelectedNode = newNode;
                        PartyWiseDesigns.Focus();
                    }
                    return;
                }
            }
        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void UpdateLeftTreeRootName() // pending 
        {
            if (PartyWiseDesigns.Nodes.Count > 0)
                PartyWiseDesigns.Nodes[0].Text = RootDesignData.partyName.ToString();
        }
        // Search logic
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
                return;

            TreeNode found = FindNodeByText(treeView.Nodes, searchText);
            if (found != null)
            {
                treeView.SelectedNode = found;
                treeView.Focus();
            }
            else
            {
                MessageBox.Show("Node not found.");
            }
        }

        // Recursive search helper
        private TreeNode FindNodeByText(TreeNodeCollection nodes, string text)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Text.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                    return node;
                TreeNode found = FindNodeByText(node.Nodes, text);
                if (found != null)
                    return found;
            }
            return null;
        }

        private void btnExpandAll_Click(object sender, EventArgs e)
        {
            if (btnExpandAll.Text == "Expand All")
            {
                treeView.ExpandAll(); // Expand all nodes
                btnExpandAll.Text = "Collapse All"; // Change button text
            }
            else
            {
                treeView.CollapseAll(); // Collapse all nodes
                btnExpandAll.Text = "Expand All"; // Change button text
            }

        }




        //beloe function to sum all outer blocks when design node slected
        private (int petti1, int petti2, int petti3, int petti4) sumOuterBlokcs(TreeNode DesignNode)
        {
            int totalPetti1 = 0, totalPetti2 = 0, totalPetti3 = 0, totalPetti4 = 0, totalPetti = 0;

            if (DesignNode == null || DesignNode.Level != 0)
            {
                //Test.Text = "NOT THE NODE 2 HENCE RETURNED";
                return (0, 0, 0, 0);
            }

            foreach (TreeNode OuterNode in DesignNode.Nodes)
            {
                // Each inner block should have only one "Design Lines" node as its child
                if (OuterNode.Nodes.Count > 0)
                {
                    totalPetti1 += outerBlockData[OuterNode].TotalPick1 * outerBlockData[OuterNode].Repeat;
                    totalPetti2 += outerBlockData[OuterNode].TotalPick2 * outerBlockData[OuterNode].Repeat;
                    totalPetti3 += outerBlockData[OuterNode].TotalPick3 * outerBlockData[OuterNode].Repeat;
                    totalPetti4 += outerBlockData[OuterNode].TotalPick4 * outerBlockData[OuterNode].Repeat;
                    totalPetti += outerBlockData[OuterNode].TotalPick * outerBlockData[OuterNode].Repeat;

                    //Test.Text = totalPetti1.ToString() + " " + totalPetti2.ToString() + " " + totalPetti3.ToString() + " " + totalPetti4.ToString() + " " + outerBlockData[OuterNode].Repeat.ToString();

                }
            }

            if (DesignNode.Index == 0)
            {
                RootDesignData.TotalPick1 = totalPetti1;
                RootDesignData.TotalPick2 = totalPetti2;
                RootDesignData.TotalPick3 = totalPetti3;
                RootDesignData.TotalPick4 = totalPetti4;
                RootDesignData.TotalPick = totalPetti;
            }
            else
            {
                RootDesignData.CutPick = totalPetti;
            }

            // Example: display in textboxes or labels
            txtPetti1Sum.Text = totalPetti1.ToString();
            txtPetti2Sum.Text = totalPetti2.ToString();
            txtPetti3Sum.Text = totalPetti3.ToString();
            txtPetti4Sum.Text = totalPetti4.ToString();
            desigTotalPick.Text = (totalPetti).ToString();
            saariLength.Text = SariLengthCalc(totalPetti).ToString();
            //saariLength.Text = ( RootDesignData.PPI).ToString();

            // Test.Text = totalPetti1.ToString() + " " + totalPetti2.ToString() + " " + totalPetti3.ToString() + " " + totalPetti4.ToString();

            DrawColorLines(treeView.SelectedNode);

            return (totalPetti1, totalPetti2, totalPetti3, totalPetti4);

        }

        private float SariLengthCalc(float TotPik)
        {
            float SarriLnth;
            SarriLnth = ((float)(TotPik) / (float)(RootDesignData.PPI)) * 0.0254f;
            return SarriLnth;
        }

        // below function to sum all internal block piks of selected outer block
        private (int petti1, int petti2, int petti3, int petti4) sumInnerBlokcs(TreeNode IBNode)
        {
            int totalPetti1 = 0, totalPetti2 = 0, totalPetti3 = 0, totalPetti4 = 0, totalPetti = 0;

            if (IBNode == null || IBNode.Level != 1)
            {
                // Test.Text = "NOT THE NODE 2 HENCE RETURNED";
                return (0, 0, 0, 0);
            }

            foreach (TreeNode innerBlock in IBNode.Nodes)
            {
                totalPetti1 += innerBlockData[innerBlock].TotalPick1 * innerBlockData[innerBlock].Repeat;
                totalPetti2 += innerBlockData[innerBlock].TotalPick2 * innerBlockData[innerBlock].Repeat;
                totalPetti3 += innerBlockData[innerBlock].TotalPick3 * innerBlockData[innerBlock].Repeat;
                totalPetti4 += innerBlockData[innerBlock].TotalPick4 * innerBlockData[innerBlock].Repeat;
                totalPetti += innerBlockData[innerBlock].TotalPick * innerBlockData[innerBlock].Repeat;
            }

            outerBlockData[IBNode].TotalPick1 = totalPetti1;
            outerBlockData[IBNode].TotalPick2 = totalPetti2;
            outerBlockData[IBNode].TotalPick3 = totalPetti3;
            outerBlockData[IBNode].TotalPick4 = totalPetti4;
            outerBlockData[IBNode].TotalPick = totalPetti1 + totalPetti2 + totalPetti3 + totalPetti4;

            // Example: display in textboxes or labels
            txtPetti1Sum.Text = totalPetti1.ToString();
            txtPetti2Sum.Text = totalPetti2.ToString();
            txtPetti3Sum.Text = totalPetti3.ToString();
            txtPetti4Sum.Text = totalPetti4.ToString();
            desigTotalPick.Text = (totalPetti).ToString();
            saariLength.Text = SariLengthCalc(totalPetti).ToString();

            //

            DrawColorLines(treeView.SelectedNode);

            return (totalPetti1, totalPetti2, totalPetti3, totalPetti4);
        }

        private (int petti1, int petti2, int petti3, int petti4) updateInnerBlockPik(TreeNode designLinesNode)
        {
            if (designLinesNode == null || designLinesNode.Level != 2)
            {
                //Test.Text = "NOT THE NODE 2 HENCE RETURNED";
                return (0, 0, 0, 0);
            }

            int totalPetti1 = 0, totalPetti2 = 0, totalPetti3 = 0, totalPetti4 = 0;

            if (designLineData.TryGetValue(designLinesNode, out var lines))
            {
                foreach (var line in lines)
                {
                    int picks = line.Picks;
                    int petti = line.Petti;
                    if (picks > 0 && petti > 0)
                    {
                        switch (petti)
                        {
                            case 1: totalPetti1 += picks; break;
                            case 2: totalPetti2 += picks; break;
                            case 3: totalPetti3 += picks; break;
                            case 4: totalPetti4 += picks; break;
                        }
                    }
                }
            }

            innerBlockData[designLinesNode].TotalPick1 = totalPetti1;
            innerBlockData[designLinesNode].TotalPick2 = totalPetti2;
            innerBlockData[designLinesNode].TotalPick3 = totalPetti3;
            innerBlockData[designLinesNode].TotalPick4 = totalPetti4;
            innerBlockData[designLinesNode].TotalPick = totalPetti1 + totalPetti2 + totalPetti3 + totalPetti4;

            // Example: display in textboxes or labels
            txtPetti1Sum.Text = totalPetti1.ToString();
            txtPetti2Sum.Text = totalPetti2.ToString();
            txtPetti3Sum.Text = totalPetti3.ToString();
            txtPetti4Sum.Text = totalPetti4.ToString();
            desigTotalPick.Text = (innerBlockData[designLinesNode].TotalPick).ToString();
            saariLength.Text = SariLengthCalc(innerBlockData[designLinesNode].TotalPick).ToString();
            //Test.Text = totalPetti1.ToString() + " " + totalPetti2.ToString() + " " + totalPetti3.ToString() + " " + totalPetti4.ToString();

            DrawColorLines(treeView.SelectedNode);

            return (totalPetti1, totalPetti2, totalPetti3, totalPetti4);
        }

        private void DesignPreview_MouseMove(object sender, MouseEventArgs e)
        {
            // Calculate pick number from Y coordinate
            int pickNumber = e.Y + 1; // 1-based, since Y=0 is first pick line

            // Clamp to image height
            if (DesignPreview.Image != null && pickNumber > DesignPreview.Image.Height)
                pickNumber = DesignPreview.Image.Height;

            // Show tooltip near mouse
            pickToolTip.Show($"Pick: {pickNumber}", DesignPreview, e.Location.X + 15, e.Location.Y + 10, 1000);
        }

        private void radioPetti_CheckedChanged(object sender, EventArgs e)
        {
            int maxPetti = radioPetti2.Checked ? 2 : 4;
            DesignErrorBox.Clear();

            foreach (TreeNode rootNode in treeView.Nodes) // <-- Iterate all root nodes
            {
                foreach (TreeNode outerBlock in rootNode.Nodes)
                {
                    foreach (TreeNode innerBlock in outerBlock.Nodes)
                    {
                        if (designLineData.ContainsKey(innerBlock))
                        {
                            var lines = designLineData[innerBlock];
                            for (int i = 0; i < lines.Count; i++)
                            {
                                var line = lines[i];
                                if (line.Petti < 1 || line.Petti > maxPetti)
                                {
                                    // Label with root node for clarity
                                    string msg = $"{rootNode.Text} -> {outerBlock.Text} -> {innerBlock.Text} -> {i + 1}";
                                    DesignErrorBox.AppendText(msg + Environment.NewLine);
                                }
                            }
                        }
                    }
                }
            }

            RootDesignData.MaxPetti = radioPetti2.Checked ? 2 : 4;

            // MessageBox.Show(RootDesignData.MaxPetti.ToString());
        }

        private void CopyOuterBlock_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode != null && treeView.SelectedNode.Level == 1)
            {
                copiedOuterBlock = CloneTreeNode(treeView.SelectedNode);
                // Deep copy data
                copiedOuterBlockData = new Dictionary<TreeNode, OuterBlockData>();
                copiedInnerBlockData = new Dictionary<TreeNode, InnerBlockData>();
                copiedDesignLineData = new Dictionary<TreeNode, List<DesignLine>>();

                // Copy outer block data
                if (outerBlockData.TryGetValue(treeView.SelectedNode, out var obData))
                    copiedOuterBlockData[copiedOuterBlock] = obData.Clone();
                //[copiedOuterBlock] = new OuterBlockData { Repeat = obData.Repeat, TotalPick = obData.TotalPick };

                // Copy inner blocks and design lines
                for (int i = 0; i < treeView.SelectedNode.Nodes.Count; i++)
                {
                    var origInner = treeView.SelectedNode.Nodes[i];
                    var copyInner = copiedOuterBlock.Nodes[i];

                    if (innerBlockData.TryGetValue(origInner, out var ibData))
                        copiedInnerBlockData[copyInner] = ibData.Clone();

                    // Always copy design lines if present
                    if (designLineData.TryGetValue(origInner, out var lines))
                        copiedDesignLineData[copyInner] = lines.Select(l => new DesignLine
                        {
                            Picks = l.Picks,
                            Petti = l.Petti,
                            RoundShapeColor = l.RoundShapeColor,
                            LampShapeColor = l.LampShapeColor
                        }).ToList();
                }


                // Clear inner block copy buffer
                copiedInnerBlock = null;
                copiedSingleInnerBlockData = null;
                copiedSingleDesignLineData = null;

                //UpdateDesignTotPickForAllOuterBlocks();
            }
        }

        private void PasteOuterBlock_Click(object sender, EventArgs e)
        {
            if (copiedOuterBlock == null) return;
            TreeNode target = treeView.SelectedNode;
            if (target == null) return;

            // Find next available outer block number
            int maxOuterNum = 0;
            foreach (TreeNode node in treeView.Nodes[0].Nodes)
            {
                if (node.Text.StartsWith("OB"))
                {
                    if (int.TryParse(node.Text.Replace("OB", ""), out int num))
                        maxOuterNum = Math.Max(maxOuterNum, num);
                }
            }
            int newOuterNum = maxOuterNum + 1;

            // Clone the copied node and its data
            TreeNode newOuter = CloneTreeNode(copiedOuterBlock);

            // Rename outer block
            newOuter.Text = $"OB{newOuterNum}";

            // Rename inner blocks sequentially
            for (int i = 0; i < newOuter.Nodes.Count; i++)
            {
                newOuter.Nodes[i].Text = $"IB{i + 1}";
            }

            // Insert node
            int insertIndex = (target.Level == 0) ? treeView.Nodes[0].Nodes.IndexOf(target) + 1 : treeView.Nodes[0].Nodes.Count;
            treeView.Nodes[0].Nodes.Insert(insertIndex, newOuter);

            // Copy data dictionaries
            if (copiedOuterBlockData.TryGetValue(copiedOuterBlock, out var obData))
                outerBlockData[newOuter] = obData.Clone();
            //outerBlockData[newOuter] = new OuterBlockData { Repeat = obData.Repeat, TotalPick = obData.TotalPick };

            for (int i = 0; i < copiedOuterBlock.Nodes.Count; i++)
            {
                var origInner = copiedOuterBlock.Nodes[i];
                var newInner = newOuter.Nodes[i];

                if (copiedInnerBlockData.TryGetValue(origInner, out var ibData))
                    innerBlockData[newInner] = ibData.Clone();

                // Always paste design lines if present
                if (copiedDesignLineData.TryGetValue(origInner, out var lines))
                    designLineData[newInner] = lines.Select(l => new DesignLine
                    {
                        Picks = l.Picks,
                        Petti = l.Petti,
                        RoundShapeColor = l.RoundShapeColor,
                        LampShapeColor = l.LampShapeColor
                    }).ToList();
            }
            treeView.SelectedNode = newOuter;

        }

        private void CopyInnerBlock_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode != null && treeView.SelectedNode.Level == 2)
            {
                copiedInnerBlock = CloneTreeNode(treeView.SelectedNode);
                copiedSingleInnerBlockData = new Dictionary<TreeNode, InnerBlockData>();
                copiedSingleDesignLineData = new Dictionary<TreeNode, List<DesignLine>>();

                // Copy inner block data
                if (innerBlockData.TryGetValue(treeView.SelectedNode, out var ibData))
                    copiedSingleInnerBlockData[copiedInnerBlock] = ibData.Clone();
                //copiedSingleInnerBlockData[copiedInnerBlock] = new InnerBlockData { Repeat = ibData.Repeat, TotalPick = ibData.TotalPick };

                // Copy design lines
                // Copy design lines (always, since designLineData is keyed by the inner block itself)
                if (designLineData.TryGetValue(treeView.SelectedNode, out var lines))
                {
                    copiedSingleDesignLineData[copiedInnerBlock] = lines.Select(l => new DesignLine
                    {
                        Picks = l.Picks,
                        Petti = l.Petti,
                        RoundShapeColor = l.RoundShapeColor,
                        LampShapeColor = l.LampShapeColor
                    }).ToList();
                }

                // Clear outer block copy buffer
                copiedOuterBlock = null;
                copiedOuterBlockData = null;
                copiedInnerBlockData = null;
                copiedDesignLineData = null;
            }
        }

        private void PasteInnerBlock_Click(object sender, EventArgs e)
        {
            if (copiedInnerBlock == null) return;
            TreeNode target = treeView.SelectedNode;
            if (target == null || target.Level != 1) return; // Only allow paste into outer block

            // Find next available inner block number for this outer block
            int maxInnerNum = 0;
            foreach (TreeNode node in target.Nodes)
            {
                if (node.Text.StartsWith("Inner Block"))
                {
                    if (int.TryParse(node.Text.Replace("Inner Block", ""), out int num))
                        maxInnerNum = Math.Max(maxInnerNum, num);
                }
            }
            int newInnerNum = maxInnerNum + 1;

            // Clone the copied node and its data
            TreeNode newInner = CloneTreeNode(copiedInnerBlock);

            // Rename inner block
            newInner.Text = $"IB{newInnerNum}";

            // Insert at end
            target.Nodes.Add(newInner);

            // Copy data dictionaries
            if (copiedSingleInnerBlockData.TryGetValue(copiedInnerBlock, out var ibData))
                innerBlockData[newInner] = ibData.Clone(); innerBlockData[newInner] = ibData.Clone();
            //innerBlockData[newInner] = new InnerBlockData { Repeat = ibData.Repeat, TotalPick = ibData.TotalPick };

            if (copiedSingleDesignLineData != null && copiedSingleDesignLineData.TryGetValue(copiedInnerBlock, out var lines))
            {
                designLineData[newInner] = lines.Select(l => new DesignLine
                {
                    Picks = l.Picks,
                    Petti = l.Petti,
                    RoundShapeColor = l.RoundShapeColor,
                    LampShapeColor = l.LampShapeColor
                }).ToList();
            }
            treeView.SelectedNode = newInner;

        }

        private void RenameBlock_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null) return;
            TreeNode node = treeView.SelectedNode;
            string oldName = node.Text;
            string prompt = node.Level == 0 ? "Enter new name for Design Block:"
                         : node.Level == 1 ? "Enter new name for Outer Block:"
                         : "Enter new name for Inner Block:";

            string input = Microsoft.VisualBasic.Interaction.InputBox(prompt, "Rename Block", oldName);

            if (!string.IsNullOrWhiteSpace(input))
            {
                // Optional: check for duplicate names among siblings
                if (node.Parent != null && node.Parent.Nodes.Cast<TreeNode>().Any(n => n != node && n.Text == input.Trim()))
                {
                    MessageBox.Show("A block with this name already exists at this level.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                node.Text = input.Trim();
            }
        }

        private TreeNode CloneTreeNode(TreeNode node)
        {
            TreeNode newNode = new TreeNode(node.Text);
            foreach (TreeNode child in node.Nodes)
                newNode.Nodes.Add(CloneTreeNode(child));

            return newNode;
        }

        private void MoveSelectedNodes(TreeNode targetNode)
        {
            if (multiSelectedNodes.Count == 0 || targetNode == null)
                return;

            // Only allow moving nodes of the same level at once
            int level = multiSelectedNodes[0].Level;
            if (multiSelectedNodes.Any(n => n.Level != level))
                return;

            if (level == 0)
            {
                // Outer blocks
                foreach (var node in multiSelectedNodes.OrderByDescending(n => treeView.Nodes[0].Nodes.IndexOf(n)))
                    treeView.Nodes[0].Nodes.Remove(node);

                int insertIndex = treeView.Nodes[0].Nodes.IndexOf(targetNode);
                foreach (var node in multiSelectedNodes)
                    treeView.Nodes[0].Nodes.Insert(insertIndex++, node);
            }
            else if (level == 1)
            {
                // Inner blocks, must have same parent as target
                var parent = targetNode.Parent;
                if (multiSelectedNodes.Any(n => n.Parent != parent))
                    return;

                foreach (var node in multiSelectedNodes.OrderByDescending(n => parent.Nodes.IndexOf(n)))
                    parent.Nodes.Remove(node);

                int insertIndex = parent.Nodes.IndexOf(targetNode);
                foreach (var node in multiSelectedNodes)
                    parent.Nodes.Insert(insertIndex++, node);
            }
            treeView.SelectedNode = multiSelectedNodes.Last();
            treeView.Invalidate();

        }

        private void MoveHereMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode != null)
            {
                MoveSelectedNodes(treeView.SelectedNode);
            }

        }

        private void DesignRPT_TextChanged(object sender, EventArgs e)
        {
            DesignLevelConfigPara_Write();
        }

        private void ppi_TextChanged(object sender, KeyEventArgs e)
        {


            int totpikbox = 0, value = 0;

            if (e.KeyCode == Keys.Enter)
            {
                if (int.TryParse(ppi.Text, out value))
                {
                    if (value >= 40 && value <= 200)
                    {
                        RootDesignData.PPI = value;

                        if (int.TryParse(desigTotalPick.Text, out value))
                        {
                            saariLength.Text = SariLengthCalc(value).ToString();
                        }




                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid number.");
                        RootDesignData.PPI = 60;
                        ppi.Text = RootDesignData.PPI.ToString();
                        if (int.TryParse(desigTotalPick.Text, out value))
                        {
                            saariLength.Text = SariLengthCalc(value).ToString();
                        }
                    }
                }

            }
        }

        private void stopdelay_TextChanged(object sender, EventArgs e)
        {
            DesignLevelConfigPara_Write();
        }

        //color change of box 
        private void btnBx1PK_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                using (ColorDialog colorDialog = new ColorDialog())
                {
                    colorDialog.Color = btn.BackColor;
                    if (colorDialog.ShowDialog() == DialogResult.OK)
                    {
                        btn.BackColor = colorDialog.Color;

                        // Assign color code to the correct PettiXColorID property
                        if (btn == btnBx1PK)
                            RootDesignData.Petti1ColorID = colorDialog.Color.ToArgb();
                        else if (btn == btnBx2PK)
                            RootDesignData.Petti2ColorID = colorDialog.Color.ToArgb();
                        else if (btn == btnBx3PK)
                            RootDesignData.Petti3ColorID = colorDialog.Color.ToArgb();
                        else if (btn == btnBx4PK)
                            RootDesignData.Petti4ColorID = colorDialog.Color.ToArgb();
                    }


                    //debug1.Text  = rootDesignData.Petti1ColorID.ToString();
                    //debug2.Text = rootDesignData.Petti2ColorID.ToString();
                    //debug3.Text = rootDesignData.Petti3ColorID.ToString();
                    //debug4.Text = rootDesignData.Petti4ColorID.ToString();

                }
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void Save_Click(object sender, EventArgs e)
        {
            string designNumber = DesignNumner.Text.Trim();
            string selectedParty = Party_Name.Text.Trim();

            // If either is missing, prompt for both using PartyWiseDesignForm
            if (string.IsNullOrWhiteSpace(designNumber) || string.IsNullOrWhiteSpace(selectedParty))
            {
                // 1. Get all party names from the Parties table
                List<string> partyNames = new List<string>();
                try
                {
                    EnsureDatabaseExists();
                    using (var connection = new SqlConnection(ConnectionString))
                    {
                        connection.Open();
                        string query = "SELECT PartyName FROM Parties";
                        using (var command = new SqlCommand(query, connection))
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                partyNames.Add(reader["PartyName"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading party names: " + ex.Message);
                    return;
                }

                using (var dlg = new PartySelectForm(partyNames, DesignNumner.Text))
                {
                    dlg.StartPosition = FormStartPosition.CenterParent;
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        selectedParty = dlg.SelectedParty;
                        designNumber = dlg.DesignName;
                        Party_Name.Text = selectedParty;
                        DesignNumner.Text = designNumber;
                    }
                    else
                    {
                        return; // Cancelled
                    }
                }
            }

            // Gather all outer/inner blocks and design lines, including Cut Section if present
            var allOuterBlocks = new List<OuterBlockData>();
            var allInnerBlocks = new List<InnerBlockData>();
            var allDesignLines = new List<List<DesignLine>>();

            foreach (TreeNode root in treeView.Nodes)
            {
                foreach (TreeNode ob in root.Nodes)
                {
                    if (outerBlockData.TryGetValue(ob, out var obData))
                        allOuterBlocks.Add(obData);

                    foreach (TreeNode ib in ob.Nodes)
                    {
                        if (innerBlockData.TryGetValue(ib, out var ibData))
                            allInnerBlocks.Add(ibData);

                        if (designLineData.TryGetValue(ib, out var lines))
                            allDesignLines.Add(lines);
                    }
                }
            }


            // Serialize all design data
            var designSaveObject = new
            {
                Root = RootDesignData,
                OuterBlocks = allOuterBlocks,
                InnerBlocks = allInnerBlocks,
                DesignLines = allDesignLines
            };
            string designJson = JsonSerializer.Serialize(designSaveObject);

            // Save design to database (update if exists, insert if not)
            try
            {
                EnsureDatabaseExists();
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Designs WHERE DesignNumber = @DesignNumber AND PartyName = @PartyName";
                    using (var checkCmd = new SqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@DesignNumber", designNumber);
                        checkCmd.Parameters.AddWithValue("@PartyName", selectedParty);
                        int count = (int)checkCmd.ExecuteScalar();

                        string query;
                        if (count > 0)
                        {
                            // Update existing design
                            query = "UPDATE Designs SET DesignData = @DesignData WHERE DesignNumber = @DesignNumber AND PartyName = @PartyName";
                        }
                        else
                        {
                            // Insert new design
                            query = "INSERT INTO Designs (DesignNumber, PartyName, DesignData) VALUES (@DesignNumber, @PartyName, @DesignData)";
                        }

                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@DesignNumber", designNumber);
                            command.Parameters.AddWithValue("@PartyName", selectedParty);
                            command.Parameters.AddWithValue("@DesignData", designJson);
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ReloadPartyWiseDesigns();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                // Add "Cut Section" root node if not present
                bool cutExists = treeView.Nodes.Cast<TreeNode>().Any(n => n.Text == "Cut Section");
                if (!cutExists)
                {
                    TreeNode cutNode = new TreeNode("Cut Section");
                    // Add default outer and inner block
                    TreeNode cutOuter = new TreeNode("OB1");
                    TreeNode cutInner = new TreeNode("IB1");
                    cutOuter.Nodes.Add(cutInner);
                    cutNode.Nodes.Add(cutOuter);

                    // Initialize data dictionaries
                    outerBlockData[cutOuter] = new OuterBlockData();
                    innerBlockData[cutInner] = new InnerBlockData();
                    designLineData[cutInner] = new List<DesignLine>
                    {
                        new DesignLine
                        {
                            Picks = 2,
                            Petti = 1,
                            RoundShapeColor = Color.White,
                            LampShapeColor = Color.White
                        }
                    };

                    treeView.Nodes.Add(cutNode);
                }
                RootDesignData.CutEnable = 1;
            }
            else
            {
                // Remove "Cut Section" root node if present
                TreeNode cutNode = treeView.Nodes.Cast<TreeNode>().FirstOrDefault(n => n.Text == "Cut Section");
                if (cutNode != null)
                {
                    // Remove associated data
                    foreach (TreeNode ob in cutNode.Nodes)
                    {
                        outerBlockData.Remove(ob);
                        foreach (TreeNode ib in ob.Nodes)
                        {
                            innerBlockData.Remove(ib);
                            designLineData.Remove(ib);
                        }
                    }
                    treeView.Nodes.Remove(cutNode);
                }
                RootDesignData.CutEnable = 0;
            }
        }





        private void button2_Click(object sender, EventArgs e)
        {
            // In button2_Click or similar event
            hbx_Edit.Visible = true;
            hbx_Edit.Location = new Point(0, 0);
            hbx_Edit.Size = new Size(1000, 700);
            var newForm = new Form();
            newForm.Controls.Add(hbx_Edit); // This removes hbx_Edit from the main form!
            newForm.ShowDialog();
        }


        private void fillhexbnt_Click(object sender, EventArgs e)
        {
            int size = 65536;
            int internalcounter = 0;
            byte[] buffer = new byte[size];
            for (int i = 0; i < size; i++)
            {
                buffer[i] = (byte)(internalcounter);
                internalcounter++;
                if (internalcounter > 255)
                    internalcounter = 0;
            }

            // Set the buffer to the HexBox
            hbx_Edit.ByteProvider = new Be.Windows.Forms.DynamicByteProvider(buffer);

            // Optionally update file size status or other UI
            UpdateFileSizeStatus();
        }



        private void hexExportBtn_Click(object sender, EventArgs e)
        {
            if (hbx_Edit.ByteProvider == null)
            {
                MessageBox.Show("No data to export.", "Export Hex", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Intel HEX Files (*.hex)|*.hex|All Files (*.*)|*.*";
                saveFileDialog.Title = "Export Intel HEX Buffer";
                saveFileDialog.FileName = "export.hex";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        long length = hbx_Edit.ByteProvider.Length;
                        byte[] buffer = new byte[length];
                        for (long i = 0; i < length; i++)
                            buffer[i] = hbx_Edit.ByteProvider.ReadByte(i);

                        using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.ASCII))
                        {
                            int bytesPerLine = 16;
                            int address = 0;
                            while (address < buffer.Length)
                            {
                                int count = Math.Min(bytesPerLine, buffer.Length - address);
                                byte checksum = 0;

                                // Start code
                                writer.Write(":");

                                // Byte count
                                writer.Write(count.ToString("X2"));
                                checksum += (byte)count;

                                // Address (high byte, low byte)
                                writer.Write(((address >> 8) & 0xFF).ToString("X2"));
                                checksum += (byte)((address >> 8) & 0xFF);
                                writer.Write((address & 0xFF).ToString("X2"));
                                checksum += (byte)(address & 0xFF);

                                // Record type (00 = data)
                                writer.Write("00");
                                checksum += 0x00;

                                // Data bytes
                                for (int i = 0; i < count; i++)
                                {
                                    byte b = buffer[address + i];
                                    writer.Write(b.ToString("X2"));
                                    checksum += b;
                                }

                                // Two's complement of checksum
                                checksum = (byte)(~checksum + 1);
                                writer.WriteLine(checksum.ToString("X2"));

                                address += count;
                            }

                            // End-of-file record
                            writer.WriteLine(":00000001FF");
                        }
                        MessageBox.Show("Export successful (Intel HEX format).", "Export Hex", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void UndoHex_Click(object sender, EventArgs e)
        {
            if (treeViewDesigns.SelectedNode == null)
            {
                MessageBox.Show("Please select a design node to undo hex.", "Undo Hex", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TreeNode selectedNode = treeViewDesigns.SelectedNode;

            if (!designInfoData.TryGetValue(selectedNode, out var info) || info.DesignBytes == null)
            {
                MessageBox.Show("No design data found for the selected node.", "Undo Hex", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            treeView.Nodes.Clear();
            outerBlockData.Clear();
            innerBlockData.Clear();
            designLineData.Clear();

            TreeNode rootNode = new TreeNode(info.DesignName ?? $"Design_{info.DesignID}");
            treeView.Nodes.Add(rootNode);

            var bytes = info.DesignBytes;
            int pos = 0;
            int totalBytes = bytes.Count;

            ushort ReadU16()
            {
                if (pos + 1 >= totalBytes) return 0;
                ushort val = (ushort)((bytes[pos] << 8) | bytes[pos + 1]);
                pos += 2;
                return val;
            }

            int ReadBlockCount()
            {
                if (pos + 1 >= totalBytes) return 0;
                int val = (bytes[pos] << 8) | bytes[pos + 1];
                pos += 2;
                return val;
            }

            // Decode blocks and lines
            while (pos < totalBytes)
            {
                if (pos + 3 > totalBytes || bytes[pos] != OUTER_BLOCK_START_RPT_COUNT)
                    break;
                pos++;
                int obRepeat = ReadBlockCount();

                if (pos + 3 > totalBytes || bytes[pos] != OUTER_BLOCK_START_LINE_COUNT)
                    break;
                pos++;
                int obLineCount = ReadBlockCount();

                TreeNode obNode = new TreeNode($"OB{rootNode.Nodes.Count + 1}");
                rootNode.Nodes.Add(obNode);
                var obData = new OuterBlockData { Repeat = obRepeat };
                outerBlockData[obNode] = obData;

                while (pos < totalBytes && bytes[pos] == INNER_BLOCK_START_RPT_COUNT)
                {
                    pos++;
                    int ibRepeat = ReadBlockCount();

                    if (pos + 3 > totalBytes || bytes[pos] != INNER_BLOCK_START_LINE_COUNT)
                        break;
                    pos++;
                    int ibLineCount = ReadBlockCount();

                    TreeNode ibNode = new TreeNode($"IB{obNode.Nodes.Count + 1}");
                    obNode.Nodes.Add(ibNode);
                    var ibData = new InnerBlockData { Repeat = ibRepeat };
                    innerBlockData[ibNode] = ibData;

                    var lines = new List<DesignLine>();
                    for (int l = 0; l < ibLineCount && pos + 3 <= totalBytes; l++)
                    {
                        byte flags = bytes[pos++];
                        byte picksHi = bytes[pos++];
                        byte picksLo = bytes[pos++];
                        int picks = (picksHi << 8) | picksLo;

                        Color roundShapeColor = (flags & STOP_BIT_1) != 0 ? Color.Red : Color.White;
                        Color lampShapeColor = (flags & LAMP_BIT_1) != 0 ? Color.LimeGreen : Color.White;
                        int petti = ((flags & BOX_BIT_2) >> 4) + 1;

                        lines.Add(new DesignLine
                        {
                            Picks = picks,
                            Petti = petti,
                            RoundShapeColor = roundShapeColor,
                            LampShapeColor = lampShapeColor
                        });
                    }
                    designLineData[ibNode] = lines;

                    // --- Calculate IB totals immediately after filling lines ---
                    updateInnerBlockPik(ibNode);

                    if (pos + 3 > totalBytes || bytes[pos] != INNER_BLOCK_END_LINE_COUNT)
                        break;
                    pos += 3;

                    if (pos + 3 > totalBytes || bytes[pos] != INNER_BLOCK_END_RPT_COUNT)
                        break;
                    pos += 3;
                }

                // --- Calculate OB totals after all IBs are processed ---
                sumInnerBlokcs(obNode);

                if (pos + 3 > totalBytes || bytes[pos] != OUTER_BLOCK_END_LINE_COUNT)
                    break;
                pos += 3;

                if (pos + 3 > totalBytes || bytes[pos] != OUTER_BLOCK_END_RPT_COUNT)
                    break;
                pos += 3;
            }

            // --- Calculate root totals after all OBs are processed ---
            sumOuterBlokcs(rootNode);

            rootNode.Expand();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FillHexBufferWith1To16();
        }
    }



    // Class to store design line data
    public class DesignLine
    {
        //public int Picks { get; set; } = 2;   // Default: 2
        //public int Petti { get; set; } = 1;   // Default: 1
        //public Color RoundShapeColor { get; set; } = Color.White;
        //public Color LampShapeColor { get; set; } = Color.White;
        //public int TotalPick1 { get; set; } = 0;
        //public int TotalPick2 { get; set; } = 0;
        //public int TotalPick3 { get; set; } = 0;
        //public int TotalPick4 { get; set; } = 0;
        //public int TotalPick { get; set; } = 0; // Default value

        //public int Repeat = 1; // Default value

        //public class DesignLine
        //{
            public int Picks { get; set; } = 2;
            public int Petti { get; set; } = 1;

            [JsonIgnore]
            public Color RoundShapeColor { get; set; } = Color.White;

            [JsonPropertyName("RoundShapeColor")]
            public int RoundShapeColorArgb
            {
                get => RoundShapeColor.ToArgb();
                set => RoundShapeColor = Color.FromArgb(value);
            }

            [JsonIgnore]
            public Color LampShapeColor { get; set; } = Color.White;

            [JsonPropertyName("LampShapeColor")]
            public int LampShapeColorArgb
            {
                get => LampShapeColor.ToArgb();
                set => LampShapeColor = Color.FromArgb(value);
            }

            public int TotalPick1 { get; set; } = 0;
            public int TotalPick2 { get; set; } = 0;
            public int TotalPick3 { get; set; } = 0;
            public int TotalPick4 { get; set; } = 0;
            public int TotalPick { get; set; } = 0;
            public int Repeat = 1;
        //}
    }

    // Class to store outer block data
    public class OuterBlockData
    {
        public int Repeat { get; set; } = 1; // Default value

        [JsonIgnore]
        public Label LabelRepeat { get; } = new Label { Text = "Repeat:", Location = new Point(280, 70) };

        public int TotalPick1 { get; set; } = 0;
        public int TotalPick2 { get; set; } = 0;
        public int TotalPick3 { get; set; } = 0;
        public int TotalPick4 { get; set; } = 0;
        public int TotalPick { get; set; } = 0; // Default value

        public OuterBlockData Clone()
        {
            return new OuterBlockData
            {
                Repeat = this.Repeat,
                TotalPick1 = this.TotalPick1,
                TotalPick2 = this.TotalPick2,
                TotalPick3 = this.TotalPick3,
                TotalPick4 = this.TotalPick4,
                TotalPick = this.TotalPick
                // LabelRepeat is UI, not data, so not cloned
            };
        }
    }

    // Class to store inner block data
    public class InnerBlockData
    {
        public int Repeat { get; set; } = 1; // Default value
        public int TotalPick1 { get; set; } = 0; // Default value
        public int TotalPick2 { get; set; } = 0; // Default value
        public int TotalPick3 { get; set; } = 0; // Default value
        public int TotalPick4 { get; set; } = 0; // Default value
        public int TotalPick { get; set; } = 0; // Default value


        public InnerBlockData Clone()
        {
            return new InnerBlockData
            {
                Repeat = this.Repeat,
                TotalPick1 = this.TotalPick1,
                TotalPick2 = this.TotalPick2,
                TotalPick3 = this.TotalPick3,
                TotalPick4 = this.TotalPick4,
                TotalPick = this.TotalPick
            };
        }
    }
 

    public class RootDesignData
    {
        public int DesignID { get; set; }
        public string DesignName { get; set; } = string.Empty;
        public int TotalPick { get; set; } = 0;
        public int Repeat { get; set; } = 99;

        public int partyName { get; set; }

        public int TotalPick1 { get; set; } = 0;
        public int TotalPick2 { get; set; } = 0;
        public int TotalPick3 { get; set; } = 0;
        public int TotalPick4 { get; set; } = 0;
        
        
        public int CutEnable { get; set; } = 0;
        public int CutPick { get; set; } = 0;
        public int StopDelay { get; set; } = 2;
        public int MaxPetti { get; set; } = 2;
        public int PPI { get; set; } = 60;
        public int Length { get; set; }
        public int Petti1ColorID { get; set; } = Color.LightSeaGreen.ToArgb();   // Default: Black
        public int Petti2ColorID { get; set; } = Color.Yellow.ToArgb();     // Default: Red
        public int Petti3ColorID { get; set; } = Color.LightBlue.ToArgb();   // Default: Green
        public int Petti4ColorID { get; set; } = Color.LightGreen.ToArgb();
        public int HexBytes { get; set; } = 0;
    }

    public class DesignInfo
    {
        public byte DesignID { get; set; } = 0; // 0 to 50
        private string _designName = string.Empty;
        public string DesignName
        {
            get => _designName;
            set => _designName = value?.Length > 15 ? value.Substring(0, 15) : value ?? string.Empty;
        }
        public ushort StartAddress { get; set; }
        public ushort NoOfBytes_totDesign { get; set; }

        public byte MaxSaari { get; set; }
        public ushort SarriDesignPik { get; set; }
        public ushort CutPik { get; set; }
        public byte PPI { get; set; }
        public byte StopDelay { get; set; }
        public byte MaxPetty { get; set; }
        public byte CutEnable { get; set; }
        public ushort SarriDesignLines { get; set; }
        public ushort CutDesignLines { get; set; }
        public ushort sarriDgnAddress { get; set; } // Maximum bytes for the design
        public ushort cutDgnAddress { get; set; } // Maximum bytes for the cut section
        public List<byte> DesignBytes { get; set; } = new List<byte>();

    }


}




