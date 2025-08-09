using Microsoft.Identity.Client;
using System.Windows.Forms;

namespace GithubDEvelopedCode
{
    partial class Form6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        public const int BTNX = 64;
        public const int BTNY = 25;

        //64, 25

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            treeView = new TreeView();
            designLinesPanel = new Panel();
            hbx_Edit = new Be.Windows.Forms.HexBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblRepeat = new Label();
            txtRepeat = new TextBox();
            btnAddBlock = new Button();
            btnDeleteBlock = new Button();
            btnExpandAll = new Button();
            label1 = new Label();
            radioPetti2 = new RadioButton();
            radioPetti4 = new RadioButton();
            txtPetti1Sum = new TextBox();
            txtPetti2Sum = new TextBox();
            txtPetti3Sum = new TextBox();
            txtPetti4Sum = new TextBox();
            DesignErrorBox = new RichTextBox();
            debug1 = new TextBox();
            wrtDgn = new Button();
            rdDgn = new Button();
            label9 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            StpDlyTxt = new Label();
            stopdelay = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ppi = new TextBox();
            saariLength = new TextBox();
            desigTotalPick = new TextBox();
            Party_Name = new TextBox();
            PartyName = new Label();
            btnBx4PK = new Button();
            btnBx3PK = new Button();
            btnBx2PK = new Button();
            btnBx1PK = new Button();
            label2 = new Label();
            label3 = new Label();
            StopBox = new RichTextBox();
            label4 = new Label();
            JumpBox = new RichTextBox();
            panelDesignPreview = new Panel();
            DesignPreview = new PictureBox();
            label5 = new Label();
            DesignNumner = new TextBox();
            PartyWiseDesigns = new TreeView();
            toolTip1 = new ToolTip(components);
            btnAddPartyNode = new Button();
            toolStrip1 = new ToolStrip();
            Save = new ToolStripButton();
            toolStripButton3 = new ToolStripButton();
            SaveHex = new ToolStripButton();
            btnDeleteDesign = new Button();
            btnDeleteParty = new Button();
            btnAddDesign = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            textBox3 = new TextBox();
            checkBox1 = new CheckBox();
            MakeHex = new Button();
            UndoHex = new Button();
            button2 = new Button();
            progressBar = new ProgressBar();
            Donglests = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lbl_Operations = new Label();
            panel3 = new Panel();
            button3 = new Button();
            textBox2 = new TextBox();
            moveup = new Button();
            movedown = new Button();
            treeViewDesigns = new TreeView();
            lbl_BitStatus = new Label();
            lbl_FileSize = new Label();
            lbl_Status = new Label();
            fillhexbnt = new Button();
            hexexport = new Button();
            panelDesignPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DesignPreview).BeginInit();
            toolStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // treeView
            // 
            treeView.BorderStyle = BorderStyle.FixedSingle;
            treeView.Location = new Point(3, 91);
            treeView.Name = "treeView";
            treeView.Size = new Size(142, 841);
            treeView.TabIndex = 1;
            treeView.AfterSelect += TreeView_AfterSelect;
            treeView.KeyDown += TreeView_KeyDown;
            // 
            // designLinesPanel
            // 
            designLinesPanel.AutoScroll = true;
            designLinesPanel.BorderStyle = BorderStyle.FixedSingle;
            designLinesPanel.Location = new Point(151, 91);
            designLinesPanel.Name = "designLinesPanel";
            designLinesPanel.Size = new Size(341, 841);
            designLinesPanel.TabIndex = 0;
            // 
            // hbx_Edit
            // 
            hbx_Edit.BorderStyle = BorderStyle.None;
            hbx_Edit.ColumnInfoVisible = true;
            hbx_Edit.Font = new Font("Segoe UI", 9F);
            hbx_Edit.LineInfoVisible = true;
            hbx_Edit.Location = new Point(37, 178);
            hbx_Edit.Name = "hbx_Edit";
            hbx_Edit.ShadowSelectionColor = Color.FromArgb(100, 60, 188, 255);
            hbx_Edit.Size = new Size(476, 652);
            hbx_Edit.StringViewVisible = true;
            hbx_Edit.TabIndex = 4;
            hbx_Edit.UseFixedBytesPerLine = true;
            hbx_Edit.Visible = false;
            hbx_Edit.VScrollBarVisible = true;
            hbx_Edit.CurrentLineChanged += hbx_Edit_CurrentLineChanged;
            hbx_Edit.Copied += hbx_Edit_Copied;
            hbx_Edit.CopiedHex += hbx_Edit_CopiedHex;
            hbx_Edit.DragDrop += hbx_Edit_DragDrop;
            hbx_Edit.DragEnter += hbx_Edit_DragEnter;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveCaption;
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSearch.Location = new Point(0, 73);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 29);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Find";
            btnSearch.TextAlign = ContentAlignment.TopCenter;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += BtnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(74, 76);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(130, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblRepeat
            // 
            lblRepeat.BackColor = SystemColors.ControlDark;
            lblRepeat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRepeat.Location = new Point(151, 54);
            lblRepeat.Name = "lblRepeat";
            lblRepeat.Size = new Size(59, 23);
            lblRepeat.TabIndex = 2;
            lblRepeat.Text = "Repeat";
            lblRepeat.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtRepeat
            // 
            txtRepeat.Location = new Point(208, 54);
            txtRepeat.Name = "txtRepeat";
            txtRepeat.Size = new Size(74, 23);
            txtRepeat.TabIndex = 3;
            txtRepeat.TextAlign = HorizontalAlignment.Center;
            txtRepeat.KeyDown += TxtRepeat_Leave;
            // 
            // btnAddBlock
            // 
            btnAddBlock.Location = new Point(3, 23);
            btnAddBlock.Name = "btnAddBlock";
            btnAddBlock.Size = new Size(75, 23);
            btnAddBlock.TabIndex = 6;
            btnAddBlock.Text = "Add Block";
            btnAddBlock.Click += BtnAddBlock_Click;
            // 
            // btnDeleteBlock
            // 
            btnDeleteBlock.Location = new Point(3, 47);
            btnDeleteBlock.Name = "btnDeleteBlock";
            btnDeleteBlock.Size = new Size(75, 23);
            btnDeleteBlock.TabIndex = 7;
            btnDeleteBlock.Text = "Del Block";
            btnDeleteBlock.Click += BtnDeleteBlock_Click;
            // 
            // btnExpandAll
            // 
            btnExpandAll.Location = new Point(78, 24);
            btnExpandAll.Name = "btnExpandAll";
            btnExpandAll.Size = new Size(67, 23);
            btnExpandAll.TabIndex = 8;
            btnExpandAll.Text = "Expand";
            btnExpandAll.Click += btnExpandAll_Click;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ControlDark;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(293, 28);
            label1.Name = "label1";
            label1.Size = new Size(199, 25);
            label1.TabIndex = 11;
            label1.Text = "Petty Type";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // radioPetti2
            // 
            radioPetti2.Checked = true;
            radioPetti2.Location = new Point(293, 56);
            radioPetti2.Name = "radioPetti2";
            radioPetti2.Size = new Size(61, 19);
            radioPetti2.TabIndex = 12;
            radioPetti2.TabStop = true;
            radioPetti2.Text = "2 Petty";
            radioPetti2.UseVisualStyleBackColor = true;
            radioPetti2.CheckedChanged += radioPetti_CheckedChanged;
            // 
            // radioPetti4
            // 
            radioPetti4.Location = new Point(356, 57);
            radioPetti4.Name = "radioPetti4";
            radioPetti4.Size = new Size(64, 19);
            radioPetti4.TabIndex = 13;
            radioPetti4.TabStop = true;
            radioPetti4.Text = "4 Petty";
            radioPetti4.UseVisualStyleBackColor = true;
            radioPetti4.CheckedChanged += radioPetti_CheckedChanged;
            // 
            // txtPetti1Sum
            // 
            txtPetti1Sum.Location = new Point(540, 1);
            txtPetti1Sum.Name = "txtPetti1Sum";
            txtPetti1Sum.ReadOnly = true;
            txtPetti1Sum.Size = new Size(58, 23);
            txtPetti1Sum.TabIndex = 14;
            txtPetti1Sum.TextAlign = HorizontalAlignment.Center;
            // 
            // txtPetti2Sum
            // 
            txtPetti2Sum.Location = new Point(540, 23);
            txtPetti2Sum.Name = "txtPetti2Sum";
            txtPetti2Sum.ReadOnly = true;
            txtPetti2Sum.Size = new Size(58, 23);
            txtPetti2Sum.TabIndex = 15;
            txtPetti2Sum.TextAlign = HorizontalAlignment.Center;
            // 
            // txtPetti3Sum
            // 
            txtPetti3Sum.Location = new Point(647, 0);
            txtPetti3Sum.Name = "txtPetti3Sum";
            txtPetti3Sum.ReadOnly = true;
            txtPetti3Sum.Size = new Size(55, 23);
            txtPetti3Sum.TabIndex = 16;
            txtPetti3Sum.TextAlign = HorizontalAlignment.Center;
            // 
            // txtPetti4Sum
            // 
            txtPetti4Sum.Location = new Point(647, 24);
            txtPetti4Sum.Name = "txtPetti4Sum";
            txtPetti4Sum.ReadOnly = true;
            txtPetti4Sum.Size = new Size(55, 23);
            txtPetti4Sum.TabIndex = 17;
            txtPetti4Sum.TextAlign = HorizontalAlignment.Center;
            // 
            // DesignErrorBox
            // 
            DesignErrorBox.BorderStyle = BorderStyle.FixedSingle;
            DesignErrorBox.Location = new Point(835, 397);
            DesignErrorBox.Name = "DesignErrorBox";
            DesignErrorBox.Size = new Size(189, 161);
            DesignErrorBox.TabIndex = 24;
            DesignErrorBox.Text = "";
            // 
            // debug1
            // 
            debug1.Location = new Point(702, 1);
            debug1.Name = "debug1";
            debug1.Size = new Size(100, 23);
            debug1.TabIndex = 26;
            // 
            // wrtDgn
            // 
            wrtDgn.Location = new Point(25, 91);
            wrtDgn.Name = "wrtDgn";
            wrtDgn.Size = new Size(44, 23);
            wrtDgn.TabIndex = 1;
            wrtDgn.Text = "Write Design";
            wrtDgn.UseVisualStyleBackColor = true;
            wrtDgn.Click += wrtDgn_Click;
            // 
            // rdDgn
            // 
            rdDgn.Location = new Point(25, 69);
            rdDgn.Name = "rdDgn";
            rdDgn.Size = new Size(44, 23);
            rdDgn.TabIndex = 0;
            rdDgn.Text = "Read Design";
            rdDgn.UseVisualStyleBackColor = true;
            rdDgn.Click += rdDgn_Click;
            // 
            // label9
            // 
            label9.BackColor = SystemColors.ControlDark;
            label9.Location = new Point(122, 69);
            label9.Name = "label9";
            label9.Size = new Size(75, 20);
            label9.TabIndex = 108;
            label9.Text = "Dgn ID";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(122, 92);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(75, 23);
            textBox1.TabIndex = 109;
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(72, 89);
            button1.Name = "button1";
            button1.Size = new Size(44, 23);
            button1.TabIndex = 0;
            button1.Text = "Del";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnDeleteDesignNode_Click;
            // 
            // StpDlyTxt
            // 
            StpDlyTxt.BackColor = SystemColors.ControlDark;
            StpDlyTxt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            StpDlyTxt.Location = new Point(708, 53);
            StpDlyTxt.Name = "StpDlyTxt";
            StpDlyTxt.Size = new Size(67, 23);
            StpDlyTxt.TabIndex = 13;
            StpDlyTxt.Text = "STP DLY ?";
            StpDlyTxt.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // stopdelay
            // 
            stopdelay.Location = new Point(778, 53);
            stopdelay.Name = "stopdelay";
            stopdelay.Size = new Size(58, 23);
            stopdelay.TabIndex = 12;
            stopdelay.Text = "2";
            stopdelay.TextAlign = HorizontalAlignment.Center;
            stopdelay.TextChanged += stopdelay_TextChanged;
            // 
            // label6
            // 
            label6.BackColor = SystemColors.ControlDark;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(708, 2);
            label6.Name = "label6";
            label6.Size = new Size(67, 22);
            label6.TabIndex = 7;
            label6.Text = "Tot PK";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.BackColor = SystemColors.ControlDark;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(708, 28);
            label7.Name = "label7";
            label7.Size = new Size(67, 22);
            label7.TabIndex = 8;
            label7.Text = "Length";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.BackColor = SystemColors.ControlDark;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.Location = new Point(499, 49);
            label8.Name = "label8";
            label8.Size = new Size(46, 20);
            label8.TabIndex = 9;
            label8.Text = "PPI";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ppi
            // 
            ppi.Location = new Point(540, 48);
            ppi.Name = "ppi";
            ppi.Size = new Size(46, 23);
            ppi.TabIndex = 5;
            ppi.Text = "80";
            ppi.TextAlign = HorizontalAlignment.Center;
            ppi.KeyDown += ppi_TextChanged;
            // 
            // saariLength
            // 
            saariLength.Location = new Point(778, 28);
            saariLength.Name = "saariLength";
            saariLength.ReadOnly = true;
            saariLength.Size = new Size(58, 23);
            saariLength.TabIndex = 4;
            saariLength.Text = "0";
            saariLength.TextAlign = HorizontalAlignment.Center;
            // 
            // desigTotalPick
            // 
            desigTotalPick.Location = new Point(778, 1);
            desigTotalPick.Name = "desigTotalPick";
            desigTotalPick.ReadOnly = true;
            desigTotalPick.Size = new Size(58, 23);
            desigTotalPick.TabIndex = 23;
            desigTotalPick.TextAlign = HorizontalAlignment.Center;
            // 
            // Party_Name
            // 
            Party_Name.Location = new Point(78, 0);
            Party_Name.Name = "Party_Name";
            Party_Name.ReadOnly = true;
            Party_Name.Size = new Size(191, 23);
            Party_Name.TabIndex = 28;
            // 
            // PartyName
            // 
            PartyName.BackColor = SystemColors.ControlDark;
            PartyName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            PartyName.Location = new Point(3, 0);
            PartyName.Name = "PartyName";
            PartyName.Size = new Size(79, 24);
            PartyName.TabIndex = 29;
            PartyName.Text = "Party Name";
            PartyName.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnBx4PK
            // 
            btnBx4PK.Location = new Point(604, 22);
            btnBx4PK.Name = "btnBx4PK";
            btnBx4PK.Size = new Size(46, 23);
            btnBx4PK.TabIndex = 33;
            btnBx4PK.Text = "Bx4PK";
            btnBx4PK.UseVisualStyleBackColor = true;
            btnBx4PK.Click += btnBx1PK_Click;
            // 
            // btnBx3PK
            // 
            btnBx3PK.Location = new Point(604, 0);
            btnBx3PK.Name = "btnBx3PK";
            btnBx3PK.Size = new Size(46, 23);
            btnBx3PK.TabIndex = 32;
            btnBx3PK.Text = "Bx3PK";
            btnBx3PK.UseVisualStyleBackColor = true;
            btnBx3PK.Click += btnBx1PK_Click;
            // 
            // btnBx2PK
            // 
            btnBx2PK.Location = new Point(498, 22);
            btnBx2PK.Name = "btnBx2PK";
            btnBx2PK.Size = new Size(47, 23);
            btnBx2PK.TabIndex = 31;
            btnBx2PK.Text = "Bx2PK";
            btnBx2PK.UseVisualStyleBackColor = true;
            btnBx2PK.Click += btnBx1PK_Click;
            // 
            // btnBx1PK
            // 
            btnBx1PK.Location = new Point(498, 1);
            btnBx1PK.Name = "btnBx1PK";
            btnBx1PK.Size = new Size(47, 23);
            btnBx1PK.TabIndex = 30;
            btnBx1PK.Text = "Bx1PK";
            btnBx1PK.UseVisualStyleBackColor = true;
            btnBx1PK.Click += btnBx1PK_Click;
            // 
            // label2
            // 
            label2.BackColor = SystemColors.ControlDark;
            label2.Font = new Font("Nirmala UI", 12F, FontStyle.Bold);
            label2.Location = new Point(835, 374);
            label2.Name = "label2";
            label2.Size = new Size(189, 27);
            label2.TabIndex = 34;
            label2.Text = "Wrong Petty Number";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.BackColor = SystemColors.ControlDark;
            label3.Font = new Font("Nirmala UI", 12F, FontStyle.Bold);
            label3.Location = new Point(835, 561);
            label3.Name = "label3";
            label3.Size = new Size(189, 29);
            label3.TabIndex = 36;
            label3.Text = "Stop Window";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // StopBox
            // 
            StopBox.BorderStyle = BorderStyle.FixedSingle;
            StopBox.Location = new Point(835, 584);
            StopBox.Name = "StopBox";
            StopBox.Size = new Size(189, 161);
            StopBox.TabIndex = 35;
            StopBox.Text = "";
            // 
            // label4
            // 
            label4.BackColor = SystemColors.ControlDark;
            label4.Font = new Font("Nirmala UI", 12F, FontStyle.Bold);
            label4.Location = new Point(835, 748);
            label4.Name = "label4";
            label4.Size = new Size(189, 29);
            label4.TabIndex = 38;
            label4.Text = "Jump Window";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // JumpBox
            // 
            JumpBox.BorderStyle = BorderStyle.FixedSingle;
            JumpBox.Location = new Point(835, 771);
            JumpBox.Name = "JumpBox";
            JumpBox.Size = new Size(189, 161);
            JumpBox.TabIndex = 37;
            JumpBox.Text = "";
            // 
            // panelDesignPreview
            // 
            panelDesignPreview.AutoScroll = true;
            panelDesignPreview.BorderStyle = BorderStyle.FixedSingle;
            panelDesignPreview.Controls.Add(DesignPreview);
            panelDesignPreview.Location = new Point(498, 91);
            panelDesignPreview.Name = "panelDesignPreview";
            panelDesignPreview.Size = new Size(331, 841);
            panelDesignPreview.TabIndex = 100;
            // 
            // DesignPreview
            // 
            DesignPreview.Location = new Point(1, 0);
            DesignPreview.Name = "DesignPreview";
            DesignPreview.Size = new Size(100, 50);
            DesignPreview.SizeMode = PictureBoxSizeMode.AutoSize;
            DesignPreview.TabIndex = 0;
            DesignPreview.TabStop = false;
            DesignPreview.MouseMove += DesignPreview_MouseMove;
            // 
            // label5
            // 
            label5.BackColor = SystemColors.ControlDark;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(293, 2);
            label5.Name = "label5";
            label5.Size = new Size(79, 24);
            label5.TabIndex = 103;
            label5.Text = "Design ID";
            label5.TextAlign = ContentAlignment.TopCenter;
            // 
            // DesignNumner
            // 
            DesignNumner.Location = new Point(374, 2);
            DesignNumner.Name = "DesignNumner";
            DesignNumner.ReadOnly = true;
            DesignNumner.Size = new Size(120, 23);
            DesignNumner.TabIndex = 102;
            // 
            // PartyWiseDesigns
            // 
            PartyWiseDesigns.Location = new Point(0, 102);
            PartyWiseDesigns.Name = "PartyWiseDesigns";
            PartyWiseDesigns.Size = new Size(204, 884);
            PartyWiseDesigns.TabIndex = 104;
            PartyWiseDesigns.KeyDown += TreeView_KeyDown;
            // 
            // btnAddPartyNode
            // 
            btnAddPartyNode.Location = new Point(0, 51);
            btnAddPartyNode.Name = "btnAddPartyNode";
            btnAddPartyNode.Size = new Size(75, 25);
            btnAddPartyNode.TabIndex = 0;
            btnAddPartyNode.Text = "Add Prty";
            btnAddPartyNode.Click += BtnAddPartyNode_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStrip1.Items.AddRange(new ToolStripItem[] { Save, toolStripButton3, SaveHex });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1904, 48);
            toolStrip1.TabIndex = 105;
            toolStrip1.Text = "toolStrip1";
            // 
            // Save
            // 
            Save.AutoSize = false;
            Save.BackColor = SystemColors.ButtonHighlight;
            Save.BackgroundImage = (Image)resources.GetObject("Save.BackgroundImage");
            Save.BackgroundImageLayout = ImageLayout.Stretch;
            Save.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Save.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Save.Image = (Image)resources.GetObject("Save.Image");
            Save.ImageAlign = ContentAlignment.TopCenter;
            Save.ImageTransparentColor = Color.Magenta;
            Save.Margin = new Padding(0);
            Save.Name = "Save";
            Save.Size = new Size(45, 48);
            Save.Text = "Save";
            Save.Click += Save_Click;
            // 
            // toolStripButton3
            // 
            toolStripButton3.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(23, 45);
            toolStripButton3.Text = "toolStripButton3";
            // 
            // SaveHex
            // 
            SaveHex.DisplayStyle = ToolStripItemDisplayStyle.Image;
            SaveHex.Image = (Image)resources.GetObject("SaveHex.Image");
            SaveHex.ImageTransparentColor = Color.Magenta;
            SaveHex.Name = "SaveHex";
            SaveHex.Size = new Size(23, 45);
            SaveHex.Text = "SaveHex";
            SaveHex.Click += saveToolStripMenuItem_Click;
            // 
            // btnDeleteDesign
            // 
            btnDeleteDesign.Location = new Point(141, 51);
            btnDeleteDesign.Name = "btnDeleteDesign";
            btnDeleteDesign.Size = new Size(60, 25);
            btnDeleteDesign.TabIndex = 106;
            btnDeleteDesign.Text = "Del Dgn";
            btnDeleteDesign.Click += BtnDeleteDesign_Click;
            // 
            // btnDeleteParty
            // 
            btnDeleteParty.Location = new Point(74, 51);
            btnDeleteParty.Name = "btnDeleteParty";
            btnDeleteParty.Size = new Size(70, 25);
            btnDeleteParty.TabIndex = 107;
            btnDeleteParty.Text = "Del Prty";
            btnDeleteParty.Click += BtnDeleteParty_Click;
            // 
            // btnAddDesign
            // 
            btnAddDesign.Location = new Point(78, 45);
            btnAddDesign.Name = "btnAddDesign";
            btnAddDesign.Size = new Size(67, 24);
            btnAddDesign.TabIndex = 6;
            btnAddDesign.Text = "+ Design";
            btnAddDesign.Click += BtnAddDesign_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(treeView);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(designLinesPanel);
            panel1.Controls.Add(DesignErrorBox);
            panel1.Controls.Add(panelDesignPreview);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(StopBox);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(JumpBox);
            panel1.Location = new Point(207, 51);
            panel1.Name = "panel1";
            panel1.Size = new Size(1031, 937);
            panel1.TabIndex = 108;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(checkBox1);
            panel2.Controls.Add(PartyName);
            panel2.Controls.Add(radioPetti4);
            panel2.Controls.Add(btnBx4PK);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnBx3PK);
            panel2.Controls.Add(radioPetti2);
            panel2.Controls.Add(desigTotalPick);
            panel2.Controls.Add(txtPetti1Sum);
            panel2.Controls.Add(Party_Name);
            panel2.Controls.Add(lblRepeat);
            panel2.Controls.Add(btnAddDesign);
            panel2.Controls.Add(saariLength);
            panel2.Controls.Add(txtPetti2Sum);
            panel2.Controls.Add(txtRepeat);
            panel2.Controls.Add(txtPetti4Sum);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(StpDlyTxt);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(ppi);
            panel2.Controls.Add(DesignNumner);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(txtPetti3Sum);
            panel2.Controls.Add(btnAddBlock);
            panel2.Controls.Add(stopdelay);
            panel2.Controls.Add(btnDeleteBlock);
            panel2.Controls.Add(btnBx1PK);
            panel2.Controls.Add(btnExpandAll);
            panel2.Controls.Add(btnBx2PK);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1021, 82);
            panel2.TabIndex = 109;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(890, 27);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 116;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(443, 56);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(45, 19);
            checkBox1.TabIndex = 115;
            checkBox1.Text = "Cut";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // MakeHex
            // 
            MakeHex.Location = new Point(1262, 222);
            MakeHex.Name = "MakeHex";
            MakeHex.Size = new Size(48, 32);
            MakeHex.TabIndex = 114;
            MakeHex.Text = ">";
            MakeHex.UseVisualStyleBackColor = true;
            MakeHex.Click += MakeHex_Click;
            // 
            // UndoHex
            // 
            UndoHex.Location = new Point(1262, 260);
            UndoHex.Name = "UndoHex";
            UndoHex.Size = new Size(48, 32);
            UndoHex.TabIndex = 113;
            UndoHex.Text = "<";
            UndoHex.UseVisualStyleBackColor = true;
            UndoHex.Click += UndoHex_Click;
            // 
            // button2
            // 
            button2.Location = new Point(1262, 934);
            button2.Name = "button2";
            button2.Size = new Size(73, 32);
            button2.TabIndex = 112;
            button2.Text = "Hex View";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(57, 44);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(140, 23);
            progressBar.TabIndex = 1;
            // 
            // Donglests
            // 
            Donglests.BackColor = Color.Red;
            Donglests.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Donglests.Location = new Point(25, 44);
            Donglests.Name = "Donglests";
            Donglests.Size = new Size(34, 23);
            Donglests.TabIndex = 110;
            Donglests.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lbl_Operations
            // 
            lbl_Operations.Location = new Point(25, 20);
            lbl_Operations.Name = "lbl_Operations";
            lbl_Operations.Size = new Size(172, 25);
            lbl_Operations.TabIndex = 111;
            lbl_Operations.Text = "Progress Status";
            // 
            // panel3
            // 
            panel3.Controls.Add(button3);
            panel3.Controls.Add(textBox2);
            panel3.Controls.Add(moveup);
            panel3.Controls.Add(movedown);
            panel3.Controls.Add(treeViewDesigns);
            panel3.Controls.Add(lbl_BitStatus);
            panel3.Controls.Add(lbl_Operations);
            panel3.Controls.Add(lbl_FileSize);
            panel3.Controls.Add(lbl_Status);
            panel3.Controls.Add(wrtDgn);
            panel3.Controls.Add(progressBar);
            panel3.Controls.Add(rdDgn);
            panel3.Controls.Add(hbx_Edit);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(textBox1);
            panel3.Controls.Add(Donglests);
            panel3.Controls.Add(button1);
            panel3.Location = new Point(1316, 51);
            panel3.Name = "panel3";
            panel3.Size = new Size(513, 849);
            panel3.TabIndex = 113;
            // 
            // button3
            // 
            button3.Location = new Point(243, 110);
            button3.Name = "button3";
            button3.Size = new Size(99, 28);
            button3.TabIndex = 119;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(29, 135);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 118;
            // 
            // moveup
            // 
            moveup.Location = new Point(3, 255);
            moveup.Name = "moveup";
            moveup.Size = new Size(25, 28);
            moveup.TabIndex = 117;
            moveup.Text = "^";
            moveup.TextAlign = ContentAlignment.TopCenter;
            moveup.UseVisualStyleBackColor = true;
            moveup.Click += btnMoveUp_Click;
            // 
            // movedown
            // 
            movedown.Location = new Point(3, 289);
            movedown.Name = "movedown";
            movedown.Size = new Size(25, 28);
            movedown.TabIndex = 114;
            movedown.Text = "v";
            movedown.UseVisualStyleBackColor = true;
            movedown.Click += btnMoveDown_Click;
            // 
            // treeViewDesigns
            // 
            treeViewDesigns.Location = new Point(34, 164);
            treeViewDesigns.Name = "treeViewDesigns";
            treeViewDesigns.Size = new Size(215, 512);
            treeViewDesigns.TabIndex = 116;
            // 
            // lbl_BitStatus
            // 
            lbl_BitStatus.AutoSize = true;
            lbl_BitStatus.Location = new Point(203, 59);
            lbl_BitStatus.Name = "lbl_BitStatus";
            lbl_BitStatus.Size = new Size(71, 15);
            lbl_BitStatus.TabIndex = 115;
            lbl_BitStatus.Text = "lbl_BitStatus";
            lbl_BitStatus.Visible = false;
            // 
            // lbl_FileSize
            // 
            lbl_FileSize.AutoSize = true;
            lbl_FileSize.Location = new Point(203, 42);
            lbl_FileSize.Name = "lbl_FileSize";
            lbl_FileSize.Size = new Size(63, 15);
            lbl_FileSize.TabIndex = 114;
            lbl_FileSize.Text = "lbl_FileSize";
            lbl_FileSize.Visible = false;
            // 
            // lbl_Status
            // 
            lbl_Status.AutoSize = true;
            lbl_Status.Location = new Point(203, 27);
            lbl_Status.Name = "lbl_Status";
            lbl_Status.Size = new Size(57, 15);
            lbl_Status.TabIndex = 1;
            lbl_Status.Text = "lbl_Status";
            lbl_Status.Visible = false;
            // 
            // fillhexbnt
            // 
            fillhexbnt.Location = new Point(1244, 67);
            fillhexbnt.Name = "fillhexbnt";
            fillhexbnt.Size = new Size(75, 23);
            fillhexbnt.TabIndex = 115;
            fillhexbnt.Text = "button3";
            fillhexbnt.UseVisualStyleBackColor = true;
            fillhexbnt.Click += fillhexbnt_Click;
            // 
            // hexexport
            // 
            hexexport.Location = new Point(1238, 120);
            hexexport.Name = "hexexport";
            hexexport.Size = new Size(75, 23);
            hexexport.TabIndex = 1;
            hexexport.Text = "button3";
            hexexport.UseVisualStyleBackColor = true;
            hexexport.Click += hexExportBtn_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(hexexport);
            Controls.Add(fillhexbnt);
            Controls.Add(panel3);
            Controls.Add(UndoHex);
            Controls.Add(MakeHex);
            Controls.Add(btnAddPartyNode);
            Controls.Add(toolStrip1);
            Controls.Add(btnDeleteDesign);
            Controls.Add(btnSearch);
            Controls.Add(button2);
            Controls.Add(PartyWiseDesigns);
            Controls.Add(txtSearch);
            Controls.Add(debug1);
            Controls.Add(btnDeleteParty);
            Controls.Add(panel1);
            Name = "Form6";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Form6";
            Load += Form6_Load;
            panelDesignPreview.ResumeLayout(false);
            panelDesignPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DesignPreview).EndInit();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRepeat;
        private Button btnAddBlock;
        private Button btnDeleteBlock;
        private Button btnExpandAll;
        private Label label1;
        private RadioButton radioPetti2;
        private RadioButton radioPetti4;

        private TextBox txtPetti1Sum;
        private TextBox txtPetti2Sum;
        private TextBox txtPetti3Sum;
        private TextBox txtPetti4Sum;
        private RichTextBox DesignErrorBox;
        private TextBox debug1;
        private Button wrtDgn;
        private Button rdDgn;
        private Panel panel7;
        private Label StpDlyTxt;
        private TextBox stopdelay;
        private Label label7;
        private Label label8;
        private TextBox ppi;
        private TextBox saariLength;
        private TextBox Party_Name;
        private Label PartyName;
        private Button btnBx4PK;
        private Button btnBx3PK;
        private Button btnBx2PK;
        private Button btnBx1PK;
        private Label label2;
        private Label label3;
        private RichTextBox StopBox;
        private Label label4;
        private RichTextBox JumpBox;
        private Panel panelDesignPreview;
        private PictureBox DesignPreview;
        private Button button1;
        private Label label6;
        private TextBox desigTotalPick;
        private ToolTip pickToolTip = new ToolTip();
        private Label label5;
        private TextBox DesignNumner;
        private TreeView PartyWiseDesigns;
        private ContextMenuStrip partyWiseContextMenu;
        private ToolStripMenuItem renamePartyWiseMenuItem;

        // Add these fields to your Form6 class
        private TextBox txtSearch;
        private Button btnSearch;
        private ToolTip toolTip1;

        private Button btnAddPartyNode;
        private ToolStrip toolStrip1;
        private ToolStripButton Save;
        private ToolStripButton toolStripButton3;

        private Button btnDeleteDesign;
        private Button btnDeleteParty;
        private Button btnAddDesign;
        private Label label9;
        private TextBox textBox1;
        private Panel panel1;
        private Panel panel2;
        private Label Donglests;
        private System.Windows.Forms.Timer timer1;
        private ProgressBar progressBar;
        private Label lbl_Operations;
        private Button button2;
        
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private Panel panel3;
        private Label lbl_FileSize;
        private Label lbl_Status;
        private Label lbl_BitStatus;
        private Be.Windows.Forms.HexBox hbx_Edit;
        private Button UndoHex;
        private Button MakeHex;
        private CheckBox checkBox1;
        private TreeView treeViewDesigns;
        private Button moveup;
        private Button movedown;
        private Button fillhexbnt;
        private Button hexexport;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button3;
        private ToolStripButton SaveHex;
        //private System.Windows.Forms.Timer timer1;
    }
}