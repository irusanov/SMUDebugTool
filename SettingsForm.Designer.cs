using System.Drawing;
using System.Windows.Forms;

namespace ZenStatesDebugTool
{
    partial class SettingsForm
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
                cpu?.Dispose();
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.labelStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.textBoxResult = new System.Windows.Forms.RichTextBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tabControl1 = new ZenStatesDebugTool.HiddenHeaderTabControl();
            this.tabPageCPU = new System.Windows.Forms.TabPage();
            this.groupBoxCoreControl = new System.Windows.Forms.GroupBox();
            this.panelX3D = new System.Windows.Forms.Panel();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.radioButtonManualCoreControl = new System.Windows.Forms.RadioButton();
            this.panelManualCoreControl = new System.Windows.Forms.Panel();
            this.label67 = new System.Windows.Forms.Label();
            this.tableLayoutPanel15 = new System.Windows.Forms.TableLayoutPanel();
            this.labelCore15 = new System.Windows.Forms.Label();
            this.labelCore14 = new System.Windows.Forms.Label();
            this.labelCore13 = new System.Windows.Forms.Label();
            this.labelCore12 = new System.Windows.Forms.Label();
            this.labelCore11 = new System.Windows.Forms.Label();
            this.labelCore10 = new System.Windows.Forms.Label();
            this.labelCore9 = new System.Windows.Forms.Label();
            this.labelCore8 = new System.Windows.Forms.Label();
            this.checkBox15 = new System.Windows.Forms.CheckBox();
            this.checkBox14 = new System.Windows.Forms.CheckBox();
            this.checkBox13 = new System.Windows.Forms.CheckBox();
            this.checkBox12 = new System.Windows.Forms.CheckBox();
            this.checkBox11 = new System.Windows.Forms.CheckBox();
            this.checkBox10 = new System.Windows.Forms.CheckBox();
            this.checkBox9 = new System.Windows.Forms.CheckBox();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.labelCore7 = new System.Windows.Forms.Label();
            this.labelCore6 = new System.Windows.Forms.Label();
            this.labelCore5 = new System.Windows.Forms.Label();
            this.labelCore4 = new System.Windows.Forms.Label();
            this.labelCore3 = new System.Windows.Forms.Label();
            this.labelCore2 = new System.Windows.Forms.Label();
            this.labelCore1 = new System.Windows.Forms.Label();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox0 = new System.Windows.Forms.CheckBox();
            this.labelCore0 = new System.Windows.Forms.Label();
            this.buttonApplyCoreMap = new System.Windows.Forms.Button();
            this.checkBoxSMT = new System.Windows.Forms.CheckBox();
            this.radioButtonX3D = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.checkBoxOcMode = new System.Windows.Forms.CheckBox();
            this.buttonApplyOcMode = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.comboBoxACF = new System.Windows.Forms.ComboBox();
            this.buttonApplyAC = new System.Windows.Forms.Button();
            this.label16 = new System.Windows.Forms.Label();
            this.comboBoxSCF = new System.Windows.Forms.ComboBox();
            this.comboBoxCore = new System.Windows.Forms.ComboBox();
            this.buttonApplySC = new System.Windows.Forms.Button();
            this.labelVid = new System.Windows.Forms.Label();
            this.comboBoxVid = new System.Windows.Forms.ComboBox();
            this.labelVidLimit = new System.Windows.Forms.Label();
            this.buttonApplyVid = new System.Windows.Forms.Button();
            this.buttonRefreshCpu = new System.Windows.Forms.Button();
            this.labelDangerZone = new System.Windows.Forms.Label();
            this.tabPageSmu = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonSmuLog = new System.Windows.Forms.Button();
            this.buttonProbe = new System.Windows.Forms.Button();
            this.buttonPMTable = new System.Windows.Forms.Button();
            this.buttonDefaults = new System.Windows.Forms.Button();
            this.buttonApply = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelCMDAddress = new System.Windows.Forms.Label();
            this.labelRSP = new System.Windows.Forms.Label();
            this.textBoxCMDAddress = new System.Windows.Forms.TextBox();
            this.textBoxRSPAddress = new System.Windows.Forms.TextBox();
            this.labelARG0 = new System.Windows.Forms.Label();
            this.textBoxARG0 = new System.Windows.Forms.TextBox();
            this.labelCMD = new System.Windows.Forms.Label();
            this.labelARGAddress = new System.Windows.Forms.Label();
            this.textBoxARGAddress = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.comboBoxMailboxSelect = new System.Windows.Forms.ComboBox();
            this.textBoxCMD = new System.Windows.Forms.NumericUpDown();
            this.tabPagePci = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonPciWrite = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxPciAddress = new System.Windows.Forms.TextBox();
            this.buttonPciRead = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxPciValue = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.textBoxPciStartReg = new System.Windows.Forms.TextBox();
            this.textBoxPciEndReg = new System.Windows.Forms.TextBox();
            this.buttonPciScan = new System.Windows.Forms.Button();
            this.ButtonPCIRangeMonitor = new System.Windows.Forms.Button();
            this.label52 = new System.Windows.Forms.Label();
            this.label53 = new System.Windows.Forms.Label();
            this.label54 = new System.Windows.Forms.Label();
            this.textBoxDumpStartAddress = new System.Windows.Forms.TextBox();
            this.textBoxDumpEndAddress = new System.Windows.Forms.TextBox();
            this.textBoxDumpName = new System.Windows.Forms.TextBox();
            this.buttonDump = new System.Windows.Forms.Button();
            this.tabPageMsr = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonMsrWrite = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.textBoxMsrAddress = new System.Windows.Forms.TextBox();
            this.buttonMsrRead = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.textBoxMsrEdx = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.textBoxMsrStart = new System.Windows.Forms.TextBox();
            this.textBoxMsrEnd = new System.Windows.Forms.TextBox();
            this.buttonMsrScan = new System.Windows.Forms.Button();
            this.label20 = new System.Windows.Forms.Label();
            this.textBoxMsrEax = new System.Windows.Forms.TextBox();
            this.tabPageCPUID = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this.label50 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.textBoxCpuid = new System.Windows.Forms.TextBox();
            this.textBoxCPUIDAddress = new System.Windows.Forms.TextBox();
            this.buttonCpuidDecode = new System.Windows.Forms.Button();
            this.buttonCPUIDRead = new System.Windows.Forms.Button();
            this.label25 = new System.Windows.Forms.Label();
            this.textBoxCPUIDeax = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.textBoxCPUIDedx = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.textBoxCPUIDebx = new System.Windows.Forms.TextBox();
            this.textBoxCPUIDecx = new System.Windows.Forms.TextBox();
            this.buttonCPUIDScan = new System.Windows.Forms.Button();
            this.tabPagePbo = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanelCcdActions = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanelCOList = new System.Windows.Forms.FlowLayoutPanel();
            this.labelPpt = new System.Windows.Forms.Label();
            this.labelTdc = new System.Windows.Forms.Label();
            this.labelEdc = new System.Windows.Forms.Label();
            this.labelScalar = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.numericUpDownPpt = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownTdc = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownEdc = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownScalar = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownFmax = new System.Windows.Forms.NumericUpDown();
            this.checkBoxProfileLimits = new System.Windows.Forms.CheckBox();
            this.flowLayoutPanelPboActions = new System.Windows.Forms.TableLayoutPanel();
            this.buttonGetCO = new System.Windows.Forms.Button();
            this.btnResetCO = new System.Windows.Forms.Button();
            this.btnSaveCOProfile = new System.Windows.Forms.Button();
            this.btnLoadCOProfile = new System.Windows.Forms.Button();
            this.buttonApplyPbo = new System.Windows.Forms.Button();
            this.tabPageCS = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel16 = new System.Windows.Forms.TableLayoutPanel();
            this.cs_min_high = new System.Windows.Forms.NumericUpDown();
            this.cs_min_med = new System.Windows.Forms.NumericUpDown();
            this.label38 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.cs_min_low = new System.Windows.Forms.NumericUpDown();
            this.cs_low_low = new System.Windows.Forms.NumericUpDown();
            this.cs_low_med = new System.Windows.Forms.NumericUpDown();
            this.cs_low_high = new System.Windows.Forms.NumericUpDown();
            this.cs_med_low = new System.Windows.Forms.NumericUpDown();
            this.cs_med_med = new System.Windows.Forms.NumericUpDown();
            this.cs_med_high = new System.Windows.Forms.NumericUpDown();
            this.cs_high_low = new System.Windows.Forms.NumericUpDown();
            this.cs_high_med = new System.Windows.Forms.NumericUpDown();
            this.cs_high_high = new System.Windows.Forms.NumericUpDown();
            this.cs_max_low = new System.Windows.Forms.NumericUpDown();
            this.cs_max_med = new System.Windows.Forms.NumericUpDown();
            this.cs_max_high = new System.Windows.Forms.NumericUpDown();
            this.buttonZeroCS = new System.Windows.Forms.Button();
            this.labelCsInfo = new System.Windows.Forms.Label();
            this.tableLayoutPanelCsActions = new System.Windows.Forms.TableLayoutPanel();
            this.buttonRefreshCS = new System.Windows.Forms.Button();
            this.buttonResetCS = new System.Windows.Forms.Button();
            this.buttonSaveCSProfile = new System.Windows.Forms.Button();
            this.buttonLoadCSProfile = new System.Windows.Forms.Button();
            this.buttonApplyCS = new System.Windows.Forms.Button();
            this.tabPageWmi = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel13 = new System.Windows.Forms.TableLayoutPanel();
            this.label49 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.comboBoxAvailableCommands = new System.Windows.Forms.ComboBox();
            this.comboBoxAvailableValues = new System.Windows.Forms.ComboBox();
            this.label48 = new System.Windows.Forms.Label();
            this.textBoxWmiArgument = new System.Windows.Forms.TextBox();
            this.buttonWmiCmdSend = new System.Windows.Forms.Button();
            this.tabPagePstates = new System.Windows.Forms.TabPage();
            this.tableLayoutPanelBclkInfo = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanelBclkNotice = new System.Windows.Forms.TableLayoutPanel();
            this.iconBoxBclkNotice = new ZenStatesDebugTool.Theming.IconBox();
            this.labelBclkInfo = new System.Windows.Forms.Label();
            this.tableLayoutPanelBclkDetails = new System.Windows.Forms.TableLayoutPanel();
            this.labelBclkStrapCaption = new System.Windows.Forms.Label();
            this.labelBclkStrap = new System.Windows.Forms.Label();
            this.labelBclkEclkCaption = new System.Windows.Forms.Label();
            this.labelBclkEclk = new System.Windows.Forms.Label();
            this.labelBclkRefClkCaption = new System.Windows.Forms.Label();
            this.labelBclkRefClk = new System.Windows.Forms.Label();
            this.labelBclkCpuCaption = new System.Windows.Forms.Label();
            this.labelBclkCpu = new System.Windows.Forms.Label();
            this.labelBclkMemCaption = new System.Windows.Forms.Label();
            this.labelBclkMem = new System.Windows.Forms.Label();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.labelBCLK = new System.Windows.Forms.Label();
            this.numericUpDownBclk = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonBCLKApply = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.pstateDid = new System.Windows.Forms.NumericUpDown();
            this.pstateFid = new System.Windows.Forms.NumericUpDown();
            this.pstateIdBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.pstateFrequency = new System.Windows.Forms.TextBox();
            this.labelPstateVid = new System.Windows.Forms.Label();
            this.pstateVid = new System.Windows.Forms.NumericUpDown();
            this.btnPstateWrite = new System.Windows.Forms.Button();
            this.btnPstateRead = new System.Windows.Forms.Button();
            this.tabPageInfo = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonExport = new System.Windows.Forms.Button();
            this.checkBoxReportScan = new System.Windows.Forms.CheckBox();
            this.smuInfoLabel = new System.Windows.Forms.Label();
            this.biosInfoLabel = new System.Windows.Forms.Label();
            this.mbVendorInfoLabel = new System.Windows.Forms.Label();
            this.labelInfoCpu = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cpuInfoLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.mbModelInfoLabel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cpuIdLabel = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.firmwareInfoLabel = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.modelInfoLabel = new System.Windows.Forms.Label();
            this.packageTypeInfoLabel = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.configInfoLabel = new System.Windows.Forms.Label();
            this.labelAgesa = new System.Windows.Forms.Label();
            this.agesaInfoLabel = new System.Windows.Forms.Label();
            this.tabPageSettings = new System.Windows.Forms.TabPage();
            this.checkBoxShowFusedOffCores = new System.Windows.Forms.CheckBox();
            this.comboBoxDefaultTab = new System.Windows.Forms.ComboBox();
            this.labelDefaultTab = new System.Windows.Forms.Label();
            this.buttonDiscardSettings = new System.Windows.Forms.Button();
            this.buttonSaveSettings = new System.Windows.Forms.Button();
            this.numericUpDownMaxVoltage = new System.Windows.Forms.NumericUpDown();
            this.labelMaxVoltage = new System.Windows.Forms.Label();
            this.checkBoxStartupAllUsers = new System.Windows.Forms.CheckBox();
            this.checkBoxApplyCOStartup = new System.Windows.Forms.CheckBox();
            this.comboBoxDriverNotifications = new System.Windows.Forms.ComboBox();
            this.labelDriverNotifications = new System.Windows.Forms.Label();
            this.checkBoxAutoUninstallDriver = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel11 = new System.Windows.Forms.TableLayoutPanel();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPageCPU.SuspendLayout();
            this.groupBoxCoreControl.SuspendLayout();
            this.panelX3D.SuspendLayout();
            this.panelManualCoreControl.SuspendLayout();
            this.tableLayoutPanel15.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            this.tabPageSmu.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textBoxCMD)).BeginInit();
            this.tabPagePci.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tabPageMsr.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.tabPageCPUID.SuspendLayout();
            this.tableLayoutPanel10.SuspendLayout();
            this.tabPagePbo.SuspendLayout();
            this.tableLayoutPanel12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPpt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTdc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownEdc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownScalar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFmax)).BeginInit();
            this.flowLayoutPanelPboActions.SuspendLayout();
            this.tabPageCS.SuspendLayout();
            this.tableLayoutPanel16.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cs_min_high)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_min_med)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_min_low)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_low_low)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_low_med)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_low_high)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_med_low)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_med_med)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_med_high)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_high_low)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_high_med)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_high_high)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_max_low)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_max_med)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_max_high)).BeginInit();
            this.tableLayoutPanelCsActions.SuspendLayout();
            this.tabPageWmi.SuspendLayout();
            this.tableLayoutPanel13.SuspendLayout();
            this.tabPagePstates.SuspendLayout();
            this.tableLayoutPanelBclkInfo.SuspendLayout();
            this.tableLayoutPanelBclkNotice.SuspendLayout();
            this.tableLayoutPanelBclkDetails.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBclk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pstateDid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pstateFid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pstateVid)).BeginInit();
            this.tabPageInfo.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tabPageSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxVoltage)).BeginInit();
            this.tableLayoutPanel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 388);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(766, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // labelStatus
            // 
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelStatus.Size = new System.Drawing.Size(22, 17);
            this.labelStatus.Text = "-";
            // 
            // textBoxResult
            // 
            this.textBoxResult.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxResult.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxResult.DetectUrls = false;
            this.textBoxResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxResult.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxResult.Location = new System.Drawing.Point(3, 0);
            this.textBoxResult.Margin = new System.Windows.Forms.Padding(0);
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(289, 358);
            this.textBoxResult.TabIndex = 4;
            this.textBoxResult.Text = "";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tabControl1);
            this.splitContainer1.Panel1.Padding = new System.Windows.Forms.Padding(5, 5, 4, 5);
            this.splitContainer1.Panel1MinSize = 220;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel11);
            this.splitContainer1.Panel2.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.splitContainer1.Panel2MinSize = 0;
            this.splitContainer1.Size = new System.Drawing.Size(766, 388);
            this.splitContainer1.SplitterDistance = 468;
            this.splitContainer1.SplitterWidth = 1;
            this.splitContainer1.TabIndex = 5;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageCPU);
            this.tabControl1.Controls.Add(this.tabPageSmu);
            this.tabControl1.Controls.Add(this.tabPagePci);
            this.tabControl1.Controls.Add(this.tabPageMsr);
            this.tabControl1.Controls.Add(this.tabPageCPUID);
            this.tabControl1.Controls.Add(this.tabPagePbo);
            this.tabControl1.Controls.Add(this.tabPageCS);
            this.tabControl1.Controls.Add(this.tabPageWmi);
            this.tabControl1.Controls.Add(this.tabPagePstates);
            this.tabControl1.Controls.Add(this.tabPageInfo);
            this.tabControl1.Controls.Add(this.tabPageSettings);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(5, 5);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(459, 378);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
            this.tabControl1.TabIndex = 2;
            this.tabControl1.Selected += new System.Windows.Forms.TabControlEventHandler(this.TabControl1_Selected);
            // 
            // tabPageCPU
            // 
            this.tabPageCPU.Controls.Add(this.groupBoxCoreControl);
            this.tabPageCPU.Controls.Add(this.tableLayoutPanel8);
            this.tabPageCPU.Location = new System.Drawing.Point(4, 40);
            this.tabPageCPU.Name = "tabPageCPU";
            this.tabPageCPU.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCPU.Size = new System.Drawing.Size(451, 334);
            this.tabPageCPU.TabIndex = 4;
            this.tabPageCPU.Text = "CPU";
            this.tabPageCPU.UseVisualStyleBackColor = true;
            // 
            // groupBoxCoreControl
            // 
            this.groupBoxCoreControl.Controls.Add(this.panelX3D);
            this.groupBoxCoreControl.Controls.Add(this.radioButtonManualCoreControl);
            this.groupBoxCoreControl.Controls.Add(this.panelManualCoreControl);
            this.groupBoxCoreControl.Controls.Add(this.radioButtonX3D);
            this.groupBoxCoreControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBoxCoreControl.Location = new System.Drawing.Point(3, 140);
            this.groupBoxCoreControl.Name = "groupBoxCoreControl";
            this.groupBoxCoreControl.Size = new System.Drawing.Size(445, 191);
            this.groupBoxCoreControl.TabIndex = 2;
            this.groupBoxCoreControl.TabStop = false;
            this.groupBoxCoreControl.Text = "Core Control";
            // 
            // panelX3D
            // 
            this.panelX3D.Controls.Add(this.button5);
            this.panelX3D.Controls.Add(this.button6);
            this.panelX3D.Location = new System.Drawing.Point(239, 12);
            this.panelX3D.Name = "panelX3D";
            this.panelX3D.Size = new System.Drawing.Size(89, 32);
            this.panelX3D.TabIndex = 9;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(8, 5);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(34, 23);
            this.button5.TabIndex = 5;
            this.button5.Text = "ON";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.Button5_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(48, 5);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(35, 23);
            this.button6.TabIndex = 6;
            this.button6.Text = "OFF";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.Button6_Click);
            // 
            // radioButtonManualCoreControl
            // 
            this.radioButtonManualCoreControl.AutoSize = true;
            this.radioButtonManualCoreControl.Location = new System.Drawing.Point(12, 41);
            this.radioButtonManualCoreControl.Name = "radioButtonManualCoreControl";
            this.radioButtonManualCoreControl.Size = new System.Drawing.Size(60, 17);
            this.radioButtonManualCoreControl.TabIndex = 4;
            this.radioButtonManualCoreControl.Text = "Manual";
            this.radioButtonManualCoreControl.UseVisualStyleBackColor = true;
            this.radioButtonManualCoreControl.CheckedChanged += new System.EventHandler(this.RadioButtonManualCoreControl_CheckedChanged);
            // 
            // panelManualCoreControl
            // 
            this.panelManualCoreControl.Controls.Add(this.label67);
            this.panelManualCoreControl.Controls.Add(this.tableLayoutPanel15);
            this.panelManualCoreControl.Controls.Add(this.buttonApplyCoreMap);
            this.panelManualCoreControl.Controls.Add(this.checkBoxSMT);
            this.panelManualCoreControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelManualCoreControl.Enabled = false;
            this.panelManualCoreControl.Location = new System.Drawing.Point(3, 66);
            this.panelManualCoreControl.Name = "panelManualCoreControl";
            this.panelManualCoreControl.Size = new System.Drawing.Size(439, 122);
            this.panelManualCoreControl.TabIndex = 8;
            // 
            // label67
            // 
            this.label67.AutoSize = true;
            this.label67.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label67.Location = new System.Drawing.Point(0, 102);
            this.label67.Name = "label67";
            this.label67.Size = new System.Drawing.Size(265, 13);
            this.label67.TabIndex = 2;
            this.label67.Text = "Deselect the cores you want to disable and click Apply";
            // 
            // tableLayoutPanel15
            // 
            this.tableLayoutPanel15.AutoSize = true;
            this.tableLayoutPanel15.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel15.ColumnCount = 8;
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel15.Controls.Add(this.labelCore15, 7, 4);
            this.tableLayoutPanel15.Controls.Add(this.labelCore14, 6, 4);
            this.tableLayoutPanel15.Controls.Add(this.labelCore13, 5, 4);
            this.tableLayoutPanel15.Controls.Add(this.labelCore12, 4, 4);
            this.tableLayoutPanel15.Controls.Add(this.labelCore11, 3, 4);
            this.tableLayoutPanel15.Controls.Add(this.labelCore10, 2, 4);
            this.tableLayoutPanel15.Controls.Add(this.labelCore9, 1, 4);
            this.tableLayoutPanel15.Controls.Add(this.labelCore8, 0, 4);
            this.tableLayoutPanel15.Controls.Add(this.checkBox15, 7, 3);
            this.tableLayoutPanel15.Controls.Add(this.checkBox14, 6, 3);
            this.tableLayoutPanel15.Controls.Add(this.checkBox13, 5, 3);
            this.tableLayoutPanel15.Controls.Add(this.checkBox12, 4, 3);
            this.tableLayoutPanel15.Controls.Add(this.checkBox11, 3, 3);
            this.tableLayoutPanel15.Controls.Add(this.checkBox10, 2, 3);
            this.tableLayoutPanel15.Controls.Add(this.checkBox9, 1, 3);
            this.tableLayoutPanel15.Controls.Add(this.checkBox8, 0, 3);
            this.tableLayoutPanel15.Controls.Add(this.labelCore7, 7, 1);
            this.tableLayoutPanel15.Controls.Add(this.labelCore6, 6, 1);
            this.tableLayoutPanel15.Controls.Add(this.labelCore5, 5, 1);
            this.tableLayoutPanel15.Controls.Add(this.labelCore4, 4, 1);
            this.tableLayoutPanel15.Controls.Add(this.labelCore3, 3, 1);
            this.tableLayoutPanel15.Controls.Add(this.labelCore2, 2, 1);
            this.tableLayoutPanel15.Controls.Add(this.labelCore1, 1, 1);
            this.tableLayoutPanel15.Controls.Add(this.checkBox7, 7, 0);
            this.tableLayoutPanel15.Controls.Add(this.checkBox6, 6, 0);
            this.tableLayoutPanel15.Controls.Add(this.checkBox5, 5, 0);
            this.tableLayoutPanel15.Controls.Add(this.checkBox4, 4, 0);
            this.tableLayoutPanel15.Controls.Add(this.checkBox3, 3, 0);
            this.tableLayoutPanel15.Controls.Add(this.checkBox2, 2, 0);
            this.tableLayoutPanel15.Controls.Add(this.checkBox1, 1, 0);
            this.tableLayoutPanel15.Controls.Add(this.checkBox0, 0, 0);
            this.tableLayoutPanel15.Controls.Add(this.labelCore0, 0, 1);
            this.tableLayoutPanel15.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel15.Name = "tableLayoutPanel15";
            this.tableLayoutPanel15.RowCount = 5;
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel15.Size = new System.Drawing.Size(224, 90);
            this.tableLayoutPanel15.TabIndex = 0;
            // 
            // labelCore15
            // 
            this.labelCore15.AutoSize = true;
            this.labelCore15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore15.Location = new System.Drawing.Point(199, 70);
            this.labelCore15.Name = "labelCore15";
            this.labelCore15.Size = new System.Drawing.Size(22, 20);
            this.labelCore15.TabIndex = 31;
            this.labelCore15.Text = "15";
            this.labelCore15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore14
            // 
            this.labelCore14.AutoSize = true;
            this.labelCore14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore14.Location = new System.Drawing.Point(171, 70);
            this.labelCore14.Name = "labelCore14";
            this.labelCore14.Size = new System.Drawing.Size(22, 20);
            this.labelCore14.TabIndex = 30;
            this.labelCore14.Text = "14";
            this.labelCore14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore13
            // 
            this.labelCore13.AutoSize = true;
            this.labelCore13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore13.Location = new System.Drawing.Point(143, 70);
            this.labelCore13.Name = "labelCore13";
            this.labelCore13.Size = new System.Drawing.Size(22, 20);
            this.labelCore13.TabIndex = 29;
            this.labelCore13.Text = "13";
            this.labelCore13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore12
            // 
            this.labelCore12.AutoSize = true;
            this.labelCore12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore12.Location = new System.Drawing.Point(115, 70);
            this.labelCore12.Name = "labelCore12";
            this.labelCore12.Size = new System.Drawing.Size(22, 20);
            this.labelCore12.TabIndex = 28;
            this.labelCore12.Text = "12";
            this.labelCore12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore11
            // 
            this.labelCore11.AutoSize = true;
            this.labelCore11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore11.Location = new System.Drawing.Point(87, 70);
            this.labelCore11.Name = "labelCore11";
            this.labelCore11.Size = new System.Drawing.Size(22, 20);
            this.labelCore11.TabIndex = 27;
            this.labelCore11.Text = "11";
            this.labelCore11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore10
            // 
            this.labelCore10.AutoSize = true;
            this.labelCore10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore10.Location = new System.Drawing.Point(59, 70);
            this.labelCore10.Name = "labelCore10";
            this.labelCore10.Size = new System.Drawing.Size(22, 20);
            this.labelCore10.TabIndex = 26;
            this.labelCore10.Text = "10";
            this.labelCore10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore9
            // 
            this.labelCore9.AutoSize = true;
            this.labelCore9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore9.Location = new System.Drawing.Point(31, 70);
            this.labelCore9.Name = "labelCore9";
            this.labelCore9.Size = new System.Drawing.Size(22, 20);
            this.labelCore9.TabIndex = 25;
            this.labelCore9.Text = "9";
            this.labelCore9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore8
            // 
            this.labelCore8.AutoSize = true;
            this.labelCore8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore8.Location = new System.Drawing.Point(3, 70);
            this.labelCore8.Name = "labelCore8";
            this.labelCore8.Size = new System.Drawing.Size(22, 20);
            this.labelCore8.TabIndex = 24;
            this.labelCore8.Text = "8";
            this.labelCore8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // checkBox15
            // 
            this.checkBox15.AutoSize = true;
            this.checkBox15.Enabled = false;
            this.checkBox15.Location = new System.Drawing.Point(203, 53);
            this.checkBox15.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox15.Name = "checkBox15";
            this.checkBox15.Size = new System.Drawing.Size(15, 14);
            this.checkBox15.TabIndex = 23;
            this.checkBox15.UseVisualStyleBackColor = true;
            // 
            // checkBox14
            // 
            this.checkBox14.AutoSize = true;
            this.checkBox14.Enabled = false;
            this.checkBox14.Location = new System.Drawing.Point(175, 53);
            this.checkBox14.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox14.Name = "checkBox14";
            this.checkBox14.Size = new System.Drawing.Size(15, 14);
            this.checkBox14.TabIndex = 22;
            this.checkBox14.UseVisualStyleBackColor = true;
            // 
            // checkBox13
            // 
            this.checkBox13.AutoSize = true;
            this.checkBox13.Enabled = false;
            this.checkBox13.Location = new System.Drawing.Point(147, 53);
            this.checkBox13.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox13.Name = "checkBox13";
            this.checkBox13.Size = new System.Drawing.Size(15, 14);
            this.checkBox13.TabIndex = 21;
            this.checkBox13.UseVisualStyleBackColor = true;
            // 
            // checkBox12
            // 
            this.checkBox12.AutoSize = true;
            this.checkBox12.Enabled = false;
            this.checkBox12.Location = new System.Drawing.Point(119, 53);
            this.checkBox12.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox12.Name = "checkBox12";
            this.checkBox12.Size = new System.Drawing.Size(15, 14);
            this.checkBox12.TabIndex = 20;
            this.checkBox12.UseVisualStyleBackColor = true;
            // 
            // checkBox11
            // 
            this.checkBox11.AutoSize = true;
            this.checkBox11.Enabled = false;
            this.checkBox11.Location = new System.Drawing.Point(91, 53);
            this.checkBox11.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox11.Name = "checkBox11";
            this.checkBox11.Size = new System.Drawing.Size(15, 14);
            this.checkBox11.TabIndex = 19;
            this.checkBox11.UseVisualStyleBackColor = true;
            // 
            // checkBox10
            // 
            this.checkBox10.AutoSize = true;
            this.checkBox10.Enabled = false;
            this.checkBox10.Location = new System.Drawing.Point(63, 53);
            this.checkBox10.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox10.Name = "checkBox10";
            this.checkBox10.Size = new System.Drawing.Size(15, 14);
            this.checkBox10.TabIndex = 18;
            this.checkBox10.UseVisualStyleBackColor = true;
            // 
            // checkBox9
            // 
            this.checkBox9.AutoSize = true;
            this.checkBox9.Enabled = false;
            this.checkBox9.Location = new System.Drawing.Point(35, 53);
            this.checkBox9.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox9.Name = "checkBox9";
            this.checkBox9.Size = new System.Drawing.Size(15, 14);
            this.checkBox9.TabIndex = 17;
            this.checkBox9.UseVisualStyleBackColor = true;
            // 
            // checkBox8
            // 
            this.checkBox8.AutoSize = true;
            this.checkBox8.Enabled = false;
            this.checkBox8.Location = new System.Drawing.Point(7, 53);
            this.checkBox8.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(15, 14);
            this.checkBox8.TabIndex = 16;
            this.checkBox8.UseVisualStyleBackColor = true;
            // 
            // labelCore7
            // 
            this.labelCore7.AutoSize = true;
            this.labelCore7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore7.Location = new System.Drawing.Point(199, 20);
            this.labelCore7.Name = "labelCore7";
            this.labelCore7.Size = new System.Drawing.Size(22, 20);
            this.labelCore7.TabIndex = 15;
            this.labelCore7.Text = "7";
            this.labelCore7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore6
            // 
            this.labelCore6.AutoSize = true;
            this.labelCore6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore6.Location = new System.Drawing.Point(171, 20);
            this.labelCore6.Name = "labelCore6";
            this.labelCore6.Size = new System.Drawing.Size(22, 20);
            this.labelCore6.TabIndex = 14;
            this.labelCore6.Text = "6";
            this.labelCore6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore5
            // 
            this.labelCore5.AutoSize = true;
            this.labelCore5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore5.Location = new System.Drawing.Point(143, 20);
            this.labelCore5.Name = "labelCore5";
            this.labelCore5.Size = new System.Drawing.Size(22, 20);
            this.labelCore5.TabIndex = 13;
            this.labelCore5.Text = "5";
            this.labelCore5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore4
            // 
            this.labelCore4.AutoSize = true;
            this.labelCore4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore4.Location = new System.Drawing.Point(115, 20);
            this.labelCore4.Name = "labelCore4";
            this.labelCore4.Size = new System.Drawing.Size(22, 20);
            this.labelCore4.TabIndex = 12;
            this.labelCore4.Text = "4";
            this.labelCore4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore3
            // 
            this.labelCore3.AutoSize = true;
            this.labelCore3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore3.Location = new System.Drawing.Point(87, 20);
            this.labelCore3.Name = "labelCore3";
            this.labelCore3.Size = new System.Drawing.Size(22, 20);
            this.labelCore3.TabIndex = 11;
            this.labelCore3.Text = "3";
            this.labelCore3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore2
            // 
            this.labelCore2.AutoSize = true;
            this.labelCore2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore2.Location = new System.Drawing.Point(59, 20);
            this.labelCore2.Name = "labelCore2";
            this.labelCore2.Size = new System.Drawing.Size(22, 20);
            this.labelCore2.TabIndex = 10;
            this.labelCore2.Text = "2";
            this.labelCore2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCore1
            // 
            this.labelCore1.AutoSize = true;
            this.labelCore1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore1.Location = new System.Drawing.Point(31, 20);
            this.labelCore1.Name = "labelCore1";
            this.labelCore1.Size = new System.Drawing.Size(22, 20);
            this.labelCore1.TabIndex = 9;
            this.labelCore1.Text = "1";
            this.labelCore1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Enabled = false;
            this.checkBox7.Location = new System.Drawing.Point(203, 3);
            this.checkBox7.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(15, 14);
            this.checkBox7.TabIndex = 7;
            this.checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Enabled = false;
            this.checkBox6.Location = new System.Drawing.Point(175, 3);
            this.checkBox6.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(15, 14);
            this.checkBox6.TabIndex = 6;
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Enabled = false;
            this.checkBox5.Location = new System.Drawing.Point(147, 3);
            this.checkBox5.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(15, 14);
            this.checkBox5.TabIndex = 5;
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Enabled = false;
            this.checkBox4.Location = new System.Drawing.Point(119, 3);
            this.checkBox4.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(15, 14);
            this.checkBox4.TabIndex = 4;
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Enabled = false;
            this.checkBox3.Location = new System.Drawing.Point(91, 3);
            this.checkBox3.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(15, 14);
            this.checkBox3.TabIndex = 3;
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Enabled = false;
            this.checkBox2.Location = new System.Drawing.Point(63, 3);
            this.checkBox2.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(15, 14);
            this.checkBox2.TabIndex = 2;
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Enabled = false;
            this.checkBox1.Location = new System.Drawing.Point(35, 3);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(15, 14);
            this.checkBox1.TabIndex = 1;
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox0
            // 
            this.checkBox0.AutoSize = true;
            this.checkBox0.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox0.Enabled = false;
            this.checkBox0.Location = new System.Drawing.Point(7, 3);
            this.checkBox0.Margin = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.checkBox0.Name = "checkBox0";
            this.checkBox0.Size = new System.Drawing.Size(15, 14);
            this.checkBox0.TabIndex = 0;
            this.checkBox0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox0.UseVisualStyleBackColor = true;
            // 
            // labelCore0
            // 
            this.labelCore0.AutoSize = true;
            this.labelCore0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCore0.Location = new System.Drawing.Point(3, 20);
            this.labelCore0.Name = "labelCore0";
            this.labelCore0.Size = new System.Drawing.Size(22, 20);
            this.labelCore0.TabIndex = 8;
            this.labelCore0.Text = "0";
            this.labelCore0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonApplyCoreMap
            // 
            this.buttonApplyCoreMap.Location = new System.Drawing.Point(241, 67);
            this.buttonApplyCoreMap.Name = "buttonApplyCoreMap";
            this.buttonApplyCoreMap.Size = new System.Drawing.Size(75, 23);
            this.buttonApplyCoreMap.TabIndex = 1;
            this.buttonApplyCoreMap.Text = "Apply";
            this.buttonApplyCoreMap.UseVisualStyleBackColor = true;
            this.buttonApplyCoreMap.Click += new System.EventHandler(this.ButtonApplyCoreMap_Click);
            // 
            // checkBoxSMT
            // 
            this.checkBoxSMT.AutoSize = true;
            this.checkBoxSMT.Location = new System.Drawing.Point(241, 2);
            this.checkBoxSMT.Name = "checkBoxSMT";
            this.checkBoxSMT.Size = new System.Drawing.Size(49, 17);
            this.checkBoxSMT.TabIndex = 3;
            this.checkBoxSMT.Text = "SMT";
            this.checkBoxSMT.UseVisualStyleBackColor = true;
            // 
            // radioButtonX3D
            // 
            this.radioButtonX3D.AutoSize = true;
            this.radioButtonX3D.Checked = true;
            this.radioButtonX3D.Location = new System.Drawing.Point(12, 18);
            this.radioButtonX3D.Name = "radioButtonX3D";
            this.radioButtonX3D.Size = new System.Drawing.Size(107, 17);
            this.radioButtonX3D.TabIndex = 7;
            this.radioButtonX3D.TabStop = true;
            this.radioButtonX3D.Text = "X3D Turbo Mode";
            this.radioButtonX3D.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.AutoSize = true;
            this.tableLayoutPanel8.ColumnCount = 4;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel8.Controls.Add(this.checkBoxOcMode, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this.buttonApplyOcMode, 3, 0);
            this.tableLayoutPanel8.Controls.Add(this.label14, 0, 1);
            this.tableLayoutPanel8.Controls.Add(this.comboBoxACF, 1, 1);
            this.tableLayoutPanel8.Controls.Add(this.buttonApplyAC, 3, 1);
            this.tableLayoutPanel8.Controls.Add(this.label16, 0, 2);
            this.tableLayoutPanel8.Controls.Add(this.comboBoxSCF, 1, 2);
            this.tableLayoutPanel8.Controls.Add(this.comboBoxCore, 2, 2);
            this.tableLayoutPanel8.Controls.Add(this.buttonApplySC, 3, 2);
            this.tableLayoutPanel8.Controls.Add(this.labelVid, 0, 3);
            this.tableLayoutPanel8.Controls.Add(this.comboBoxVid, 1, 3);
            this.tableLayoutPanel8.Controls.Add(this.labelVidLimit, 2, 3);
            this.tableLayoutPanel8.Controls.Add(this.buttonApplyVid, 3, 3);
            this.tableLayoutPanel8.Controls.Add(this.buttonRefreshCpu, 3, 4);
            this.tableLayoutPanel8.Controls.Add(this.labelDangerZone, 0, 4);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.Padding = new System.Windows.Forms.Padding(4, 3, 5, 3);
            this.tableLayoutPanel8.RowCount = 5;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel8.Size = new System.Drawing.Size(445, 150);
            this.tableLayoutPanel8.TabIndex = 1;
            // 
            // checkBoxOcMode
            // 
            this.checkBoxOcMode.AutoSize = true;
            this.tableLayoutPanel8.SetColumnSpan(this.checkBoxOcMode, 2);
            this.checkBoxOcMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxOcMode.Location = new System.Drawing.Point(7, 4);
            this.checkBoxOcMode.Margin = new System.Windows.Forms.Padding(3, 1, 3, 2);
            this.checkBoxOcMode.Name = "checkBoxOcMode";
            this.checkBoxOcMode.Size = new System.Drawing.Size(174, 23);
            this.checkBoxOcMode.TabIndex = 0;
            this.checkBoxOcMode.Text = "Manual OC mode";
            this.checkBoxOcMode.UseVisualStyleBackColor = true;
            // 
            // buttonApplyOcMode
            // 
            this.buttonApplyOcMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonApplyOcMode.Location = new System.Drawing.Point(361, 4);
            this.buttonApplyOcMode.Margin = new System.Windows.Forms.Padding(3, 1, 3, 2);
            this.buttonApplyOcMode.Name = "buttonApplyOcMode";
            this.buttonApplyOcMode.Size = new System.Drawing.Size(76, 23);
            this.buttonApplyOcMode.TabIndex = 1;
            this.buttonApplyOcMode.Text = "Apply";
            this.buttonApplyOcMode.UseVisualStyleBackColor = true;
            this.buttonApplyOcMode.Click += new System.EventHandler(this.ButtonApplyOcMode_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(7, 29);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(74, 28);
            this.label14.TabIndex = 2;
            this.label14.Text = "All cores";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxACF
            // 
            this.comboBoxACF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxACF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxACF.FormattingEnabled = true;
            this.comboBoxACF.Location = new System.Drawing.Point(87, 31);
            this.comboBoxACF.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxACF.Name = "comboBoxACF";
            this.comboBoxACF.Size = new System.Drawing.Size(94, 21);
            this.comboBoxACF.TabIndex = 3;
            // 
            // buttonApplyAC
            // 
            this.buttonApplyAC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonApplyAC.Location = new System.Drawing.Point(361, 30);
            this.buttonApplyAC.Margin = new System.Windows.Forms.Padding(3, 1, 3, 2);
            this.buttonApplyAC.Name = "buttonApplyAC";
            this.buttonApplyAC.Size = new System.Drawing.Size(76, 25);
            this.buttonApplyAC.TabIndex = 4;
            this.buttonApplyAC.Tag = "secondary";
            this.buttonApplyAC.Text = "Apply";
            this.buttonApplyAC.UseVisualStyleBackColor = true;
            this.buttonApplyAC.Click += new System.EventHandler(this.ButtonApplyAC_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Location = new System.Drawing.Point(7, 57);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(74, 32);
            this.label16.TabIndex = 5;
            this.label16.Text = "Single core";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxSCF
            // 
            this.comboBoxSCF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxSCF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSCF.FormattingEnabled = true;
            this.comboBoxSCF.Location = new System.Drawing.Point(87, 59);
            this.comboBoxSCF.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxSCF.Name = "comboBoxSCF";
            this.comboBoxSCF.Size = new System.Drawing.Size(94, 21);
            this.comboBoxSCF.TabIndex = 6;
            // 
            // comboBoxCore
            // 
            this.comboBoxCore.Dock = System.Windows.Forms.DockStyle.Left;
            this.comboBoxCore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCore.FormattingEnabled = true;
            this.comboBoxCore.Location = new System.Drawing.Point(187, 59);
            this.comboBoxCore.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxCore.Name = "comboBoxCore";
            this.comboBoxCore.Size = new System.Drawing.Size(94, 21);
            this.comboBoxCore.TabIndex = 7;
            // 
            // buttonApplySC
            // 
            this.buttonApplySC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonApplySC.Location = new System.Drawing.Point(361, 58);
            this.buttonApplySC.Margin = new System.Windows.Forms.Padding(3, 1, 3, 2);
            this.buttonApplySC.Name = "buttonApplySC";
            this.buttonApplySC.Size = new System.Drawing.Size(76, 29);
            this.buttonApplySC.TabIndex = 8;
            this.buttonApplySC.Tag = "secondary";
            this.buttonApplySC.Text = "Apply";
            this.buttonApplySC.UseVisualStyleBackColor = true;
            this.buttonApplySC.Click += new System.EventHandler(this.ButtonApplySC_Click);
            // 
            // labelVid
            // 
            this.labelVid.AutoSize = true;
            this.labelVid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelVid.Location = new System.Drawing.Point(7, 89);
            this.labelVid.Name = "labelVid";
            this.labelVid.Size = new System.Drawing.Size(74, 32);
            this.labelVid.TabIndex = 9;
            this.labelVid.Text = "Voltage (VID)";
            this.labelVid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxVid
            // 
            this.comboBoxVid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxVid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxVid.FormattingEnabled = true;
            this.comboBoxVid.Location = new System.Drawing.Point(87, 91);
            this.comboBoxVid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxVid.Name = "comboBoxVid";
            this.comboBoxVid.Size = new System.Drawing.Size(94, 21);
            this.comboBoxVid.TabIndex = 10;
            // 
            // labelVidLimit
            // 
            this.labelVidLimit.AutoSize = true;
            this.labelVidLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelVidLimit.Location = new System.Drawing.Point(187, 89);
            this.labelVidLimit.Name = "labelVidLimit";
            this.labelVidLimit.Size = new System.Drawing.Size(168, 32);
            this.labelVidLimit.TabIndex = 11;
            this.labelVidLimit.Text = "Max. 1.350 V";
            this.labelVidLimit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonApplyVid
            // 
            this.buttonApplyVid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonApplyVid.Location = new System.Drawing.Point(361, 90);
            this.buttonApplyVid.Margin = new System.Windows.Forms.Padding(3, 1, 3, 2);
            this.buttonApplyVid.Name = "buttonApplyVid";
            this.buttonApplyVid.Size = new System.Drawing.Size(76, 29);
            this.buttonApplyVid.TabIndex = 12;
            this.buttonApplyVid.Tag = "secondary";
            this.buttonApplyVid.Text = "Apply";
            this.buttonApplyVid.UseVisualStyleBackColor = true;
            this.buttonApplyVid.Click += new System.EventHandler(this.ButtonApplyVid_Click);
            // 
            // buttonRefreshCpu
            // 
            this.buttonRefreshCpu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonRefreshCpu.Location = new System.Drawing.Point(361, 122);
            this.buttonRefreshCpu.Margin = new System.Windows.Forms.Padding(3, 1, 3, 2);
            this.buttonRefreshCpu.Name = "buttonRefreshCpu";
            this.buttonRefreshCpu.Size = new System.Drawing.Size(76, 23);
            this.buttonRefreshCpu.TabIndex = 13;
            this.buttonRefreshCpu.Text = "Refresh";
            this.buttonRefreshCpu.UseVisualStyleBackColor = true;
            this.buttonRefreshCpu.Click += new System.EventHandler(this.ButtonRefreshCpu_Click);
            // 
            // labelDangerZone
            // 
            this.labelDangerZone.AutoSize = true;
            this.tableLayoutPanel8.SetColumnSpan(this.labelDangerZone, 2);
            this.labelDangerZone.Dock = System.Windows.Forms.DockStyle.Left;
            this.labelDangerZone.Location = new System.Drawing.Point(7, 121);
            this.labelDangerZone.Name = "labelDangerZone";
            this.labelDangerZone.Size = new System.Drawing.Size(68, 26);
            this.labelDangerZone.TabIndex = 14;
            this.labelDangerZone.Text = "Danger zone";
            this.labelDangerZone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabPageSmu
            // 
            this.tabPageSmu.Controls.Add(this.tableLayoutPanel7);
            this.tabPageSmu.Controls.Add(this.tableLayoutPanel6);
            this.tabPageSmu.Location = new System.Drawing.Point(4, 40);
            this.tabPageSmu.Margin = new System.Windows.Forms.Padding(0);
            this.tabPageSmu.Name = "tabPageSmu";
            this.tabPageSmu.Size = new System.Drawing.Size(451, 334);
            this.tabPageSmu.TabIndex = 0;
            this.tabPageSmu.Text = "SMU";
            this.tabPageSmu.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.AutoSize = true;
            this.tableLayoutPanel7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel7.ColumnCount = 1;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(0, 185);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel7.Size = new System.Drawing.Size(451, 0);
            this.tableLayoutPanel7.TabIndex = 4;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.AutoSize = true;
            this.tableLayoutPanel6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel6.ColumnCount = 2;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel2, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel6.Size = new System.Drawing.Size(451, 185);
            this.tableLayoutPanel6.TabIndex = 3;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoSize = true;
            this.tableLayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.buttonSmuLog, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.buttonProbe, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.buttonPMTable, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.buttonDefaults, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.buttonApply, 0, 3);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(358, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.Padding = new System.Windows.Forms.Padding(4, 5, 5, 5);
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(90, 155);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // buttonSmuLog
            // 
            this.buttonSmuLog.Location = new System.Drawing.Point(7, 37);
            this.buttonSmuLog.Name = "buttonSmuLog";
            this.buttonSmuLog.Size = new System.Drawing.Size(75, 23);
            this.buttonSmuLog.TabIndex = 5;
            this.buttonSmuLog.Text = "Monitor";
            this.buttonSmuLog.UseVisualStyleBackColor = true;
            this.buttonSmuLog.Click += new System.EventHandler(this.ButtonSMUMonitor_Click);
            // 
            // buttonProbe
            // 
            this.buttonProbe.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonProbe.Location = new System.Drawing.Point(7, 66);
            this.buttonProbe.Name = "buttonProbe";
            this.buttonProbe.Size = new System.Drawing.Size(75, 23);
            this.buttonProbe.TabIndex = 2;
            this.buttonProbe.Text = "Scan";
            this.buttonProbe.UseVisualStyleBackColor = true;
            this.buttonProbe.Click += new System.EventHandler(this.ButtonScan_Click);
            // 
            // buttonPMTable
            // 
            this.buttonPMTable.Location = new System.Drawing.Point(7, 8);
            this.buttonPMTable.Name = "buttonPMTable";
            this.buttonPMTable.Size = new System.Drawing.Size(75, 23);
            this.buttonPMTable.TabIndex = 3;
            this.buttonPMTable.Text = "PMTable";
            this.buttonPMTable.UseVisualStyleBackColor = true;
            this.buttonPMTable.Click += new System.EventHandler(this.ButtonPMTable_Click);
            // 
            // buttonDefaults
            // 
            this.buttonDefaults.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonDefaults.Location = new System.Drawing.Point(7, 124);
            this.buttonDefaults.Name = "buttonDefaults";
            this.buttonDefaults.Size = new System.Drawing.Size(75, 23);
            this.buttonDefaults.TabIndex = 1;
            this.buttonDefaults.Text = "Reset";
            this.buttonDefaults.UseVisualStyleBackColor = true;
            this.buttonDefaults.Click += new System.EventHandler(this.ButtonDefaults_Click);
            // 
            // buttonApply
            // 
            this.buttonApply.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonApply.Location = new System.Drawing.Point(7, 95);
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.Size = new System.Drawing.Size(75, 23);
            this.buttonApply.TabIndex = 0;
            this.buttonApply.Text = "Send";
            this.buttonApply.UseVisualStyleBackColor = true;
            this.buttonApply.Click += new System.EventHandler(this.ButtonApply_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.Controls.Add(this.labelCMDAddress, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelRSP, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.textBoxCMDAddress, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBoxRSPAddress, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelARG0, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.textBoxARG0, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.labelCMD, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.labelARGAddress, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.textBoxARGAddress, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label30, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxMailboxSelect, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.textBoxCMD, 1, 4);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(200, 179);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // labelCMDAddress
            // 
            this.labelCMDAddress.AutoSize = true;
            this.labelCMDAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCMDAddress.Location = new System.Drawing.Point(3, 34);
            this.labelCMDAddress.MinimumSize = new System.Drawing.Size(77, 27);
            this.labelCMDAddress.Name = "labelCMDAddress";
            this.labelCMDAddress.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.labelCMDAddress.Size = new System.Drawing.Size(94, 28);
            this.labelCMDAddress.TabIndex = 0;
            this.labelCMDAddress.Text = "CMD Address";
            this.labelCMDAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelRSP
            // 
            this.labelRSP.AutoSize = true;
            this.labelRSP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRSP.Location = new System.Drawing.Point(3, 62);
            this.labelRSP.MinimumSize = new System.Drawing.Size(77, 27);
            this.labelRSP.Name = "labelRSP";
            this.labelRSP.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.labelRSP.Size = new System.Drawing.Size(94, 28);
            this.labelRSP.TabIndex = 1;
            this.labelRSP.Text = "RSP Address";
            this.labelRSP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxCMDAddress
            // 
            this.textBoxCMDAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCMDAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCMDAddress.HideSelection = false;
            this.textBoxCMDAddress.Location = new System.Drawing.Point(104, 38);
            this.textBoxCMDAddress.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxCMDAddress.Name = "textBoxCMDAddress";
            this.textBoxCMDAddress.Size = new System.Drawing.Size(92, 20);
            this.textBoxCMDAddress.TabIndex = 2;
            // 
            // textBoxRSPAddress
            // 
            this.textBoxRSPAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxRSPAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxRSPAddress.HideSelection = false;
            this.textBoxRSPAddress.Location = new System.Drawing.Point(104, 66);
            this.textBoxRSPAddress.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxRSPAddress.Name = "textBoxRSPAddress";
            this.textBoxRSPAddress.Size = new System.Drawing.Size(92, 20);
            this.textBoxRSPAddress.TabIndex = 3;
            // 
            // labelARG0
            // 
            this.labelARG0.AutoSize = true;
            this.labelARG0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelARG0.Location = new System.Drawing.Point(3, 146);
            this.labelARG0.MinimumSize = new System.Drawing.Size(77, 27);
            this.labelARG0.Name = "labelARG0";
            this.labelARG0.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.labelARG0.Size = new System.Drawing.Size(94, 28);
            this.labelARG0.TabIndex = 4;
            this.labelARG0.Text = "Arguments";
            this.labelARG0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxARG0
            // 
            this.textBoxARG0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxARG0.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxARG0.HideSelection = false;
            this.textBoxARG0.Location = new System.Drawing.Point(104, 150);
            this.textBoxARG0.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxARG0.Name = "textBoxARG0";
            this.textBoxARG0.Size = new System.Drawing.Size(92, 20);
            this.textBoxARG0.TabIndex = 6;
            this.textBoxARG0.Text = "0";
            // 
            // labelCMD
            // 
            this.labelCMD.AutoSize = true;
            this.labelCMD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCMD.Location = new System.Drawing.Point(3, 118);
            this.labelCMD.MinimumSize = new System.Drawing.Size(77, 27);
            this.labelCMD.Name = "labelCMD";
            this.labelCMD.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.labelCMD.Size = new System.Drawing.Size(94, 28);
            this.labelCMD.TabIndex = 8;
            this.labelCMD.Text = "Command ID";
            this.labelCMD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelARGAddress
            // 
            this.labelARGAddress.AutoSize = true;
            this.labelARGAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelARGAddress.Location = new System.Drawing.Point(3, 90);
            this.labelARGAddress.MinimumSize = new System.Drawing.Size(77, 27);
            this.labelARGAddress.Name = "labelARGAddress";
            this.labelARGAddress.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.labelARGAddress.Size = new System.Drawing.Size(94, 28);
            this.labelARGAddress.TabIndex = 10;
            this.labelARGAddress.Text = "ARG Address";
            this.labelARGAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxARGAddress
            // 
            this.textBoxARGAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxARGAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxARGAddress.Location = new System.Drawing.Point(104, 94);
            this.textBoxARGAddress.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxARGAddress.Name = "textBoxARGAddress";
            this.textBoxARGAddress.Size = new System.Drawing.Size(92, 20);
            this.textBoxARGAddress.TabIndex = 11;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label30.Location = new System.Drawing.Point(3, 5);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(94, 29);
            this.label30.TabIndex = 12;
            this.label30.Text = "Mailbox";
            this.label30.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxMailboxSelect
            // 
            this.comboBoxMailboxSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMailboxSelect.FormattingEnabled = true;
            this.comboBoxMailboxSelect.Items.AddRange(new object[] {
            "RSMU",
            "MP1",
            "HSMP"});
            this.comboBoxMailboxSelect.Location = new System.Drawing.Point(104, 9);
            this.comboBoxMailboxSelect.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxMailboxSelect.Name = "comboBoxMailboxSelect";
            this.comboBoxMailboxSelect.Size = new System.Drawing.Size(92, 21);
            this.comboBoxMailboxSelect.TabIndex = 13;
            this.comboBoxMailboxSelect.SelectedIndexChanged += new System.EventHandler(this.ComboBoxMailboxSelect_SelectedIndexChanged);
            // 
            // textBoxCMD
            // 
            this.textBoxCMD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCMD.Hexadecimal = true;
            this.textBoxCMD.Location = new System.Drawing.Point(104, 122);
            this.textBoxCMD.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxCMD.Maximum = new decimal(new int[] {
            4095,
            0,
            0,
            0});
            this.textBoxCMD.Name = "textBoxCMD";
            this.textBoxCMD.Size = new System.Drawing.Size(92, 20);
            this.textBoxCMD.TabIndex = 14;
            this.textBoxCMD.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tabPagePci
            // 
            this.tabPagePci.Controls.Add(this.tableLayoutPanel4);
            this.tabPagePci.Location = new System.Drawing.Point(4, 40);
            this.tabPagePci.Name = "tabPagePci";
            this.tabPagePci.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePci.Size = new System.Drawing.Size(451, 334);
            this.tabPagePci.TabIndex = 1;
            this.tabPagePci.Text = "PCI";
            this.tabPagePci.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.AutoSize = true;
            this.tableLayoutPanel4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel4.ColumnCount = 4;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel4.Controls.Add(this.buttonPciWrite, 3, 1);
            this.tableLayoutPanel4.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.textBoxPciAddress, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.buttonPciRead, 3, 0);
            this.tableLayoutPanel4.Controls.Add(this.label7, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.textBoxPciValue, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.label12, 0, 3);
            this.tableLayoutPanel4.Controls.Add(this.label13, 0, 4);
            this.tableLayoutPanel4.Controls.Add(this.textBoxPciStartReg, 1, 3);
            this.tableLayoutPanel4.Controls.Add(this.textBoxPciEndReg, 1, 4);
            this.tableLayoutPanel4.Controls.Add(this.buttonPciScan, 3, 3);
            this.tableLayoutPanel4.Controls.Add(this.ButtonPCIRangeMonitor, 3, 4);
            this.tableLayoutPanel4.Controls.Add(this.label52, 0, 6);
            this.tableLayoutPanel4.Controls.Add(this.label53, 0, 7);
            this.tableLayoutPanel4.Controls.Add(this.label54, 0, 8);
            this.tableLayoutPanel4.Controls.Add(this.textBoxDumpStartAddress, 1, 6);
            this.tableLayoutPanel4.Controls.Add(this.textBoxDumpEndAddress, 1, 7);
            this.tableLayoutPanel4.Controls.Add(this.textBoxDumpName, 1, 8);
            this.tableLayoutPanel4.Controls.Add(this.buttonDump, 3, 6);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.tableLayoutPanel4.RowCount = 9;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel4.Size = new System.Drawing.Size(445, 253);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // buttonPciWrite
            // 
            this.buttonPciWrite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPciWrite.Location = new System.Drawing.Point(362, 39);
            this.buttonPciWrite.Name = "buttonPciWrite";
            this.buttonPciWrite.Size = new System.Drawing.Size(75, 25);
            this.buttonPciWrite.TabIndex = 5;
            this.buttonPciWrite.Text = "Write";
            this.buttonPciWrite.UseVisualStyleBackColor = true;
            this.buttonPciWrite.Click += new System.EventHandler(this.ButtonPciWrite_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 5);
            this.label5.MinimumSize = new System.Drawing.Size(77, 27);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label5.Size = new System.Drawing.Size(94, 31);
            this.label5.TabIndex = 0;
            this.label5.Text = "PCI Register";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxPciAddress
            // 
            this.textBoxPciAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxPciAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPciAddress.Location = new System.Drawing.Point(104, 9);
            this.textBoxPciAddress.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxPciAddress.Name = "textBoxPciAddress";
            this.textBoxPciAddress.Size = new System.Drawing.Size(92, 20);
            this.textBoxPciAddress.TabIndex = 1;
            this.textBoxPciAddress.Text = "0x0";
            this.textBoxPciAddress.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TextBoxPciAddress_KeyDown);
            // 
            // buttonPciRead
            // 
            this.buttonPciRead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPciRead.Location = new System.Drawing.Point(362, 8);
            this.buttonPciRead.Name = "buttonPciRead";
            this.buttonPciRead.Size = new System.Drawing.Size(75, 25);
            this.buttonPciRead.TabIndex = 2;
            this.buttonPciRead.Text = "Read";
            this.buttonPciRead.UseVisualStyleBackColor = true;
            this.buttonPciRead.Click += new System.EventHandler(this.ButtonPciRead_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(3, 36);
            this.label7.MinimumSize = new System.Drawing.Size(77, 27);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label7.Size = new System.Drawing.Size(94, 31);
            this.label7.TabIndex = 3;
            this.label7.Text = "Value";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxPciValue
            // 
            this.textBoxPciValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxPciValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPciValue.Location = new System.Drawing.Point(104, 40);
            this.textBoxPciValue.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxPciValue.Name = "textBoxPciValue";
            this.textBoxPciValue.Size = new System.Drawing.Size(92, 20);
            this.textBoxPciValue.TabIndex = 4;
            this.textBoxPciValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TextBoxPciValue_KeyDown);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(3, 87);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(94, 31);
            this.label12.TabIndex = 6;
            this.label12.Text = "Start Register";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(3, 118);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(94, 29);
            this.label13.TabIndex = 7;
            this.label13.Text = "End Register";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxPciStartReg
            // 
            this.textBoxPciStartReg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxPciStartReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPciStartReg.Location = new System.Drawing.Point(104, 91);
            this.textBoxPciStartReg.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxPciStartReg.Name = "textBoxPciStartReg";
            this.textBoxPciStartReg.Size = new System.Drawing.Size(92, 20);
            this.textBoxPciStartReg.TabIndex = 8;
            this.textBoxPciStartReg.Text = "0x50000";
            // 
            // textBoxPciEndReg
            // 
            this.textBoxPciEndReg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxPciEndReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPciEndReg.Location = new System.Drawing.Point(104, 122);
            this.textBoxPciEndReg.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxPciEndReg.Name = "textBoxPciEndReg";
            this.textBoxPciEndReg.Size = new System.Drawing.Size(92, 20);
            this.textBoxPciEndReg.TabIndex = 9;
            this.textBoxPciEndReg.Text = "0x50300";
            // 
            // buttonPciScan
            // 
            this.buttonPciScan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPciScan.Location = new System.Drawing.Point(362, 90);
            this.buttonPciScan.Name = "buttonPciScan";
            this.buttonPciScan.Size = new System.Drawing.Size(75, 25);
            this.buttonPciScan.TabIndex = 10;
            this.buttonPciScan.Text = "Scan";
            this.buttonPciScan.UseVisualStyleBackColor = true;
            this.buttonPciScan.Click += new System.EventHandler(this.ButtonPciScan_Click);
            // 
            // ButtonPCIRangeMonitor
            // 
            this.ButtonPCIRangeMonitor.Location = new System.Drawing.Point(362, 121);
            this.ButtonPCIRangeMonitor.Name = "ButtonPCIRangeMonitor";
            this.ButtonPCIRangeMonitor.Size = new System.Drawing.Size(75, 23);
            this.ButtonPCIRangeMonitor.TabIndex = 11;
            this.ButtonPCIRangeMonitor.Text = "Monitor";
            this.ButtonPCIRangeMonitor.UseVisualStyleBackColor = true;
            this.ButtonPCIRangeMonitor.Click += new System.EventHandler(this.ButtonPCIRangeMonitor_Click);
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label52.Location = new System.Drawing.Point(3, 167);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(94, 29);
            this.label52.TabIndex = 12;
            this.label52.Text = "Start Address";
            this.label52.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label53.Location = new System.Drawing.Point(3, 196);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(94, 26);
            this.label53.TabIndex = 13;
            this.label53.Text = "End Address";
            this.label53.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label54.Location = new System.Drawing.Point(3, 222);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(94, 26);
            this.label54.TabIndex = 14;
            this.label54.Text = "Dump Name";
            this.label54.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxDumpStartAddress
            // 
            this.textBoxDumpStartAddress.Location = new System.Drawing.Point(103, 170);
            this.textBoxDumpStartAddress.Name = "textBoxDumpStartAddress";
            this.textBoxDumpStartAddress.Size = new System.Drawing.Size(94, 20);
            this.textBoxDumpStartAddress.TabIndex = 15;
            this.textBoxDumpStartAddress.Text = "0xA200000";
            // 
            // textBoxDumpEndAddress
            // 
            this.textBoxDumpEndAddress.Location = new System.Drawing.Point(103, 199);
            this.textBoxDumpEndAddress.Name = "textBoxDumpEndAddress";
            this.textBoxDumpEndAddress.Size = new System.Drawing.Size(94, 20);
            this.textBoxDumpEndAddress.TabIndex = 16;
            this.textBoxDumpEndAddress.Text = "0xA2FFFFF";
            // 
            // textBoxDumpName
            // 
            this.textBoxDumpName.Location = new System.Drawing.Point(103, 225);
            this.textBoxDumpName.Name = "textBoxDumpName";
            this.textBoxDumpName.Size = new System.Drawing.Size(94, 20);
            this.textBoxDumpName.TabIndex = 17;
            this.textBoxDumpName.Text = "dump.bin";
            // 
            // buttonDump
            // 
            this.buttonDump.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonDump.Location = new System.Drawing.Point(362, 170);
            this.buttonDump.Name = "buttonDump";
            this.buttonDump.Size = new System.Drawing.Size(75, 23);
            this.buttonDump.TabIndex = 18;
            this.buttonDump.Text = "Dump";
            this.buttonDump.UseVisualStyleBackColor = true;
            this.buttonDump.Click += new System.EventHandler(this.ButtonDump_Click);
            // 
            // tabPageMsr
            // 
            this.tabPageMsr.Controls.Add(this.tableLayoutPanel9);
            this.tabPageMsr.Location = new System.Drawing.Point(4, 40);
            this.tabPageMsr.Name = "tabPageMsr";
            this.tabPageMsr.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMsr.Size = new System.Drawing.Size(451, 334);
            this.tabPageMsr.TabIndex = 5;
            this.tabPageMsr.Text = "MSR";
            this.tabPageMsr.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.AutoSize = true;
            this.tableLayoutPanel9.ColumnCount = 4;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel9.Controls.Add(this.buttonMsrWrite, 3, 2);
            this.tableLayoutPanel9.Controls.Add(this.label15, 0, 0);
            this.tableLayoutPanel9.Controls.Add(this.textBoxMsrAddress, 1, 0);
            this.tableLayoutPanel9.Controls.Add(this.buttonMsrRead, 3, 0);
            this.tableLayoutPanel9.Controls.Add(this.label17, 0, 1);
            this.tableLayoutPanel9.Controls.Add(this.textBoxMsrEdx, 0, 2);
            this.tableLayoutPanel9.Controls.Add(this.label18, 0, 4);
            this.tableLayoutPanel9.Controls.Add(this.label19, 0, 5);
            this.tableLayoutPanel9.Controls.Add(this.textBoxMsrStart, 1, 4);
            this.tableLayoutPanel9.Controls.Add(this.textBoxMsrEnd, 1, 5);
            this.tableLayoutPanel9.Controls.Add(this.buttonMsrScan, 3, 4);
            this.tableLayoutPanel9.Controls.Add(this.label20, 1, 1);
            this.tableLayoutPanel9.Controls.Add(this.textBoxMsrEax, 1, 2);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.tableLayoutPanel9.RowCount = 6;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel9.Size = new System.Drawing.Size(445, 178);
            this.tableLayoutPanel9.TabIndex = 1;
            // 
            // buttonMsrWrite
            // 
            this.buttonMsrWrite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonMsrWrite.Location = new System.Drawing.Point(361, 66);
            this.buttonMsrWrite.Name = "buttonMsrWrite";
            this.buttonMsrWrite.Size = new System.Drawing.Size(76, 25);
            this.buttonMsrWrite.TabIndex = 5;
            this.buttonMsrWrite.Text = "Write";
            this.buttonMsrWrite.UseVisualStyleBackColor = true;
            this.buttonMsrWrite.Click += new System.EventHandler(this.ButtonMsrWrite_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(3, 5);
            this.label15.MinimumSize = new System.Drawing.Size(77, 27);
            this.label15.Name = "label15";
            this.label15.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label15.Size = new System.Drawing.Size(94, 31);
            this.label15.TabIndex = 0;
            this.label15.Text = "MSR";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxMsrAddress
            // 
            this.textBoxMsrAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxMsrAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMsrAddress.Location = new System.Drawing.Point(104, 9);
            this.textBoxMsrAddress.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxMsrAddress.Name = "textBoxMsrAddress";
            this.textBoxMsrAddress.Size = new System.Drawing.Size(92, 20);
            this.textBoxMsrAddress.TabIndex = 1;
            this.textBoxMsrAddress.Text = "0xC0011000";
            // 
            // buttonMsrRead
            // 
            this.buttonMsrRead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonMsrRead.Location = new System.Drawing.Point(361, 8);
            this.buttonMsrRead.Name = "buttonMsrRead";
            this.buttonMsrRead.Size = new System.Drawing.Size(76, 25);
            this.buttonMsrRead.TabIndex = 2;
            this.buttonMsrRead.Text = "Read";
            this.buttonMsrRead.UseVisualStyleBackColor = true;
            this.buttonMsrRead.Click += new System.EventHandler(this.ButtonMsrRead_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Location = new System.Drawing.Point(3, 36);
            this.label17.MinimumSize = new System.Drawing.Size(77, 27);
            this.label17.Name = "label17";
            this.label17.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label17.Size = new System.Drawing.Size(94, 27);
            this.label17.TabIndex = 3;
            this.label17.Text = "EDX (63 - 32)";
            this.label17.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxMsrEdx
            // 
            this.textBoxMsrEdx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxMsrEdx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMsrEdx.Location = new System.Drawing.Point(4, 67);
            this.textBoxMsrEdx.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxMsrEdx.Name = "textBoxMsrEdx";
            this.textBoxMsrEdx.Size = new System.Drawing.Size(92, 20);
            this.textBoxMsrEdx.TabIndex = 4;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label18.Location = new System.Drawing.Point(3, 114);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(94, 31);
            this.label18.TabIndex = 6;
            this.label18.Text = "Start Address";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label19.Location = new System.Drawing.Point(3, 145);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(94, 28);
            this.label19.TabIndex = 7;
            this.label19.Text = "End Address";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxMsrStart
            // 
            this.textBoxMsrStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxMsrStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMsrStart.Location = new System.Drawing.Point(104, 118);
            this.textBoxMsrStart.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxMsrStart.Name = "textBoxMsrStart";
            this.textBoxMsrStart.Size = new System.Drawing.Size(92, 20);
            this.textBoxMsrStart.TabIndex = 8;
            this.textBoxMsrStart.Text = "0xC0011000";
            // 
            // textBoxMsrEnd
            // 
            this.textBoxMsrEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxMsrEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMsrEnd.Location = new System.Drawing.Point(104, 149);
            this.textBoxMsrEnd.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxMsrEnd.Name = "textBoxMsrEnd";
            this.textBoxMsrEnd.Size = new System.Drawing.Size(92, 20);
            this.textBoxMsrEnd.TabIndex = 9;
            this.textBoxMsrEnd.Text = "0xC0011FFF";
            // 
            // buttonMsrScan
            // 
            this.buttonMsrScan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonMsrScan.Location = new System.Drawing.Point(361, 117);
            this.buttonMsrScan.Name = "buttonMsrScan";
            this.buttonMsrScan.Size = new System.Drawing.Size(76, 25);
            this.buttonMsrScan.TabIndex = 10;
            this.buttonMsrScan.Text = "Scan";
            this.buttonMsrScan.UseVisualStyleBackColor = true;
            this.buttonMsrScan.Click += new System.EventHandler(this.ButtonMsrScan_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label20.Location = new System.Drawing.Point(103, 36);
            this.label20.MinimumSize = new System.Drawing.Size(77, 27);
            this.label20.Name = "label20";
            this.label20.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label20.Size = new System.Drawing.Size(94, 27);
            this.label20.TabIndex = 11;
            this.label20.Text = "EAX (31 - 0)";
            this.label20.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxMsrEax
            // 
            this.textBoxMsrEax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxMsrEax.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMsrEax.Location = new System.Drawing.Point(104, 67);
            this.textBoxMsrEax.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxMsrEax.Name = "textBoxMsrEax";
            this.textBoxMsrEax.Size = new System.Drawing.Size(92, 20);
            this.textBoxMsrEax.TabIndex = 12;
            // 
            // tabPageCPUID
            // 
            this.tabPageCPUID.Controls.Add(this.tableLayoutPanel10);
            this.tabPageCPUID.Location = new System.Drawing.Point(4, 40);
            this.tabPageCPUID.Name = "tabPageCPUID";
            this.tabPageCPUID.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCPUID.Size = new System.Drawing.Size(451, 334);
            this.tabPageCPUID.TabIndex = 6;
            this.tabPageCPUID.Text = "CPUID";
            this.tabPageCPUID.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.AutoSize = true;
            this.tableLayoutPanel10.ColumnCount = 4;
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel10.Controls.Add(this.label50, 0, 6);
            this.tableLayoutPanel10.Controls.Add(this.label21, 0, 0);
            this.tableLayoutPanel10.Controls.Add(this.textBoxCpuid, 1, 6);
            this.tableLayoutPanel10.Controls.Add(this.textBoxCPUIDAddress, 1, 0);
            this.tableLayoutPanel10.Controls.Add(this.buttonCpuidDecode, 3, 6);
            this.tableLayoutPanel10.Controls.Add(this.buttonCPUIDRead, 3, 0);
            this.tableLayoutPanel10.Controls.Add(this.label25, 0, 1);
            this.tableLayoutPanel10.Controls.Add(this.textBoxCPUIDeax, 1, 1);
            this.tableLayoutPanel10.Controls.Add(this.label22, 0, 4);
            this.tableLayoutPanel10.Controls.Add(this.label26, 0, 2);
            this.tableLayoutPanel10.Controls.Add(this.textBoxCPUIDedx, 1, 4);
            this.tableLayoutPanel10.Controls.Add(this.label27, 0, 3);
            this.tableLayoutPanel10.Controls.Add(this.textBoxCPUIDebx, 1, 2);
            this.tableLayoutPanel10.Controls.Add(this.textBoxCPUIDecx, 1, 3);
            this.tableLayoutPanel10.Controls.Add(this.buttonCPUIDScan, 3, 1);
            this.tableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel10.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.tableLayoutPanel10.RowCount = 7;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel10.Size = new System.Drawing.Size(445, 203);
            this.tableLayoutPanel10.TabIndex = 2;
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label50.Location = new System.Drawing.Point(2, 169);
            this.label50.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label50.MinimumSize = new System.Drawing.Size(58, 22);
            this.label50.Name = "label50";
            this.label50.Padding = new System.Windows.Forms.Padding(0, 4, 4, 4);
            this.label50.Size = new System.Drawing.Size(96, 29);
            this.label50.TabIndex = 4;
            this.label50.Text = "CPUID";
            this.label50.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(3, 5);
            this.label21.MinimumSize = new System.Drawing.Size(77, 27);
            this.label21.Name = "label21";
            this.label21.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label21.Size = new System.Drawing.Size(77, 27);
            this.label21.TabIndex = 0;
            this.label21.Text = "CPUID";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxCpuid
            // 
            this.textBoxCpuid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCpuid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCpuid.Location = new System.Drawing.Point(103, 172);
            this.textBoxCpuid.Name = "textBoxCpuid";
            this.textBoxCpuid.Size = new System.Drawing.Size(94, 20);
            this.textBoxCpuid.TabIndex = 2;
            // 
            // textBoxCPUIDAddress
            // 
            this.textBoxCPUIDAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCPUIDAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCPUIDAddress.Location = new System.Drawing.Point(104, 9);
            this.textBoxCPUIDAddress.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxCPUIDAddress.Name = "textBoxCPUIDAddress";
            this.textBoxCPUIDAddress.Size = new System.Drawing.Size(92, 20);
            this.textBoxCPUIDAddress.TabIndex = 1;
            this.textBoxCPUIDAddress.Text = "0x00000001";
            // 
            // buttonCpuidDecode
            // 
            this.buttonCpuidDecode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonCpuidDecode.Location = new System.Drawing.Point(360, 172);
            this.buttonCpuidDecode.Name = "buttonCpuidDecode";
            this.buttonCpuidDecode.Size = new System.Drawing.Size(77, 23);
            this.buttonCpuidDecode.TabIndex = 0;
            this.buttonCpuidDecode.Text = "Decode";
            this.buttonCpuidDecode.UseVisualStyleBackColor = true;
            this.buttonCpuidDecode.Click += new System.EventHandler(this.ButtonCpuidDecode_Click);
            // 
            // buttonCPUIDRead
            // 
            this.buttonCPUIDRead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonCPUIDRead.Location = new System.Drawing.Point(360, 8);
            this.buttonCPUIDRead.Name = "buttonCPUIDRead";
            this.buttonCPUIDRead.Size = new System.Drawing.Size(77, 25);
            this.buttonCPUIDRead.TabIndex = 2;
            this.buttonCPUIDRead.Text = "Read";
            this.buttonCPUIDRead.UseVisualStyleBackColor = true;
            this.buttonCPUIDRead.Click += new System.EventHandler(this.ButtonCPUIDRead_Click);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label25.Location = new System.Drawing.Point(3, 36);
            this.label25.MinimumSize = new System.Drawing.Size(77, 27);
            this.label25.Name = "label25";
            this.label25.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label25.Size = new System.Drawing.Size(94, 29);
            this.label25.TabIndex = 11;
            this.label25.Text = "EAX";
            this.label25.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxCPUIDeax
            // 
            this.textBoxCPUIDeax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCPUIDeax.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCPUIDeax.Location = new System.Drawing.Point(104, 40);
            this.textBoxCPUIDeax.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxCPUIDeax.Name = "textBoxCPUIDeax";
            this.textBoxCPUIDeax.ReadOnly = true;
            this.textBoxCPUIDeax.Size = new System.Drawing.Size(92, 20);
            this.textBoxCPUIDeax.TabIndex = 12;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label22.Location = new System.Drawing.Point(3, 121);
            this.label22.MinimumSize = new System.Drawing.Size(77, 27);
            this.label22.Name = "label22";
            this.label22.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label22.Size = new System.Drawing.Size(94, 28);
            this.label22.TabIndex = 3;
            this.label22.Text = "EDX";
            this.label22.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label26.Location = new System.Drawing.Point(3, 65);
            this.label26.MinimumSize = new System.Drawing.Size(77, 27);
            this.label26.Name = "label26";
            this.label26.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label26.Size = new System.Drawing.Size(94, 28);
            this.label26.TabIndex = 13;
            this.label26.Text = "EBX";
            this.label26.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxCPUIDedx
            // 
            this.textBoxCPUIDedx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCPUIDedx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCPUIDedx.Location = new System.Drawing.Point(104, 125);
            this.textBoxCPUIDedx.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxCPUIDedx.Name = "textBoxCPUIDedx";
            this.textBoxCPUIDedx.ReadOnly = true;
            this.textBoxCPUIDedx.Size = new System.Drawing.Size(92, 20);
            this.textBoxCPUIDedx.TabIndex = 4;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label27.Location = new System.Drawing.Point(3, 93);
            this.label27.MinimumSize = new System.Drawing.Size(77, 27);
            this.label27.Name = "label27";
            this.label27.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label27.Size = new System.Drawing.Size(94, 28);
            this.label27.TabIndex = 14;
            this.label27.Text = "ECX";
            this.label27.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxCPUIDebx
            // 
            this.textBoxCPUIDebx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCPUIDebx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCPUIDebx.Location = new System.Drawing.Point(104, 69);
            this.textBoxCPUIDebx.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxCPUIDebx.Name = "textBoxCPUIDebx";
            this.textBoxCPUIDebx.ReadOnly = true;
            this.textBoxCPUIDebx.Size = new System.Drawing.Size(92, 20);
            this.textBoxCPUIDebx.TabIndex = 15;
            // 
            // textBoxCPUIDecx
            // 
            this.textBoxCPUIDecx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCPUIDecx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCPUIDecx.Location = new System.Drawing.Point(104, 97);
            this.textBoxCPUIDecx.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxCPUIDecx.Name = "textBoxCPUIDecx";
            this.textBoxCPUIDecx.ReadOnly = true;
            this.textBoxCPUIDecx.Size = new System.Drawing.Size(92, 20);
            this.textBoxCPUIDecx.TabIndex = 16;
            // 
            // buttonCPUIDScan
            // 
            this.buttonCPUIDScan.Location = new System.Drawing.Point(360, 39);
            this.buttonCPUIDScan.Name = "buttonCPUIDScan";
            this.buttonCPUIDScan.Size = new System.Drawing.Size(77, 23);
            this.buttonCPUIDScan.TabIndex = 10;
            this.buttonCPUIDScan.Text = "Scan";
            this.buttonCPUIDScan.UseVisualStyleBackColor = true;
            this.buttonCPUIDScan.Click += new System.EventHandler(this.ButtonCPUIDScan_Click);
            // 
            // tabPagePbo
            // 
            this.tabPagePbo.Controls.Add(this.tableLayoutPanel12);
            this.tabPagePbo.Location = new System.Drawing.Point(4, 40);
            this.tabPagePbo.Name = "tabPagePbo";
            this.tabPagePbo.Size = new System.Drawing.Size(451, 334);
            this.tabPagePbo.TabIndex = 7;
            this.tabPagePbo.Text = "PBO";
            this.tabPagePbo.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel12
            // 
            this.tableLayoutPanel12.ColumnCount = 5;
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel12.Controls.Add(this.flowLayoutPanelCcdActions, 0, 0);
            this.tableLayoutPanel12.Controls.Add(this.flowLayoutPanelCOList, 0, 1);
            this.tableLayoutPanel12.Controls.Add(this.labelPpt, 0, 2);
            this.tableLayoutPanel12.Controls.Add(this.labelTdc, 1, 2);
            this.tableLayoutPanel12.Controls.Add(this.labelEdc, 2, 2);
            this.tableLayoutPanel12.Controls.Add(this.labelScalar, 3, 2);
            this.tableLayoutPanel12.Controls.Add(this.label51, 4, 2);
            this.tableLayoutPanel12.Controls.Add(this.numericUpDownPpt, 0, 3);
            this.tableLayoutPanel12.Controls.Add(this.numericUpDownTdc, 1, 3);
            this.tableLayoutPanel12.Controls.Add(this.numericUpDownEdc, 2, 3);
            this.tableLayoutPanel12.Controls.Add(this.numericUpDownScalar, 3, 3);
            this.tableLayoutPanel12.Controls.Add(this.numericUpDownFmax, 4, 3);
            this.tableLayoutPanel12.Controls.Add(this.checkBoxProfileLimits, 0, 4);
            this.tableLayoutPanel12.Controls.Add(this.flowLayoutPanelPboActions, 0, 6);
            this.tableLayoutPanel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel12.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel12.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel12.Name = "tableLayoutPanel12";
            this.tableLayoutPanel12.Padding = new System.Windows.Forms.Padding(3);
            this.tableLayoutPanel12.RowCount = 7;
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel12.Size = new System.Drawing.Size(451, 334);
            this.tableLayoutPanel12.TabIndex = 0;
            // 
            // flowLayoutPanelCcdActions
            // 
            this.flowLayoutPanelCcdActions.AutoSize = true;
            this.flowLayoutPanelCcdActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel12.SetColumnSpan(this.flowLayoutPanelCcdActions, 5);
            this.flowLayoutPanelCcdActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCcdActions.Location = new System.Drawing.Point(6, 6);
            this.flowLayoutPanelCcdActions.Margin = new System.Windows.Forms.Padding(3, 3, 3, 2);
            this.flowLayoutPanelCcdActions.Name = "flowLayoutPanelCcdActions";
            this.flowLayoutPanelCcdActions.Size = new System.Drawing.Size(439, 1);
            this.flowLayoutPanelCcdActions.TabIndex = 1;
            this.flowLayoutPanelCcdActions.WrapContents = false;
            // 
            // flowLayoutPanelCOList
            // 
            this.flowLayoutPanelCOList.AutoScroll = true;
            this.tableLayoutPanel12.SetColumnSpan(this.flowLayoutPanelCOList, 5);
            this.flowLayoutPanelCOList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCOList.Location = new System.Drawing.Point(6, 8);
            this.flowLayoutPanelCOList.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.flowLayoutPanelCOList.Name = "flowLayoutPanelCOList";
            this.flowLayoutPanelCOList.Size = new System.Drawing.Size(439, 228);
            this.flowLayoutPanelCOList.TabIndex = 2;
            // 
            // labelPpt
            // 
            this.labelPpt.AutoSize = true;
            this.labelPpt.Dock = System.Windows.Forms.DockStyle.Left;
            this.labelPpt.Location = new System.Drawing.Point(6, 242);
            this.labelPpt.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.labelPpt.Name = "labelPpt";
            this.labelPpt.Size = new System.Drawing.Size(48, 13);
            this.labelPpt.TabIndex = 60;
            this.labelPpt.Text = "PPT (W)";
            // 
            // labelTdc
            // 
            this.labelTdc.AutoSize = true;
            this.labelTdc.Dock = System.Windows.Forms.DockStyle.Left;
            this.labelTdc.Location = new System.Drawing.Point(95, 242);
            this.labelTdc.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.labelTdc.Name = "labelTdc";
            this.labelTdc.Size = new System.Drawing.Size(45, 13);
            this.labelTdc.TabIndex = 61;
            this.labelTdc.Text = "TDC (A)";
            // 
            // labelEdc
            // 
            this.labelEdc.AutoSize = true;
            this.labelEdc.Dock = System.Windows.Forms.DockStyle.Left;
            this.labelEdc.Location = new System.Drawing.Point(184, 242);
            this.labelEdc.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.labelEdc.Name = "labelEdc";
            this.labelEdc.Size = new System.Drawing.Size(45, 13);
            this.labelEdc.TabIndex = 62;
            this.labelEdc.Text = "EDC (A)";
            // 
            // labelScalar
            // 
            this.labelScalar.AutoSize = true;
            this.labelScalar.Dock = System.Windows.Forms.DockStyle.Left;
            this.labelScalar.Location = new System.Drawing.Point(273, 242);
            this.labelScalar.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.labelScalar.Name = "labelScalar";
            this.labelScalar.Size = new System.Drawing.Size(51, 13);
            this.labelScalar.TabIndex = 63;
            this.labelScalar.Text = "Scalar (x)";
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Dock = System.Windows.Forms.DockStyle.Left;
            this.label51.Location = new System.Drawing.Point(362, 242);
            this.label51.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(64, 13);
            this.label51.TabIndex = 56;
            this.label51.Text = "FMax (MHz)";
            // 
            // numericUpDownPpt
            // 
            this.numericUpDownPpt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.numericUpDownPpt.Location = new System.Drawing.Point(6, 255);
            this.numericUpDownPpt.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.numericUpDownPpt.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDownPpt.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownPpt.Name = "numericUpDownPpt";
            this.numericUpDownPpt.Size = new System.Drawing.Size(83, 20);
            this.numericUpDownPpt.TabIndex = 64;
            this.numericUpDownPpt.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownPpt.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // numericUpDownTdc
            // 
            this.numericUpDownTdc.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.numericUpDownTdc.Location = new System.Drawing.Point(95, 255);
            this.numericUpDownTdc.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.numericUpDownTdc.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDownTdc.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownTdc.Name = "numericUpDownTdc";
            this.numericUpDownTdc.Size = new System.Drawing.Size(83, 20);
            this.numericUpDownTdc.TabIndex = 65;
            this.numericUpDownTdc.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownTdc.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // numericUpDownEdc
            // 
            this.numericUpDownEdc.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.numericUpDownEdc.Location = new System.Drawing.Point(184, 255);
            this.numericUpDownEdc.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.numericUpDownEdc.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDownEdc.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownEdc.Name = "numericUpDownEdc";
            this.numericUpDownEdc.Size = new System.Drawing.Size(83, 20);
            this.numericUpDownEdc.TabIndex = 66;
            this.numericUpDownEdc.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownEdc.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // numericUpDownScalar
            // 
            this.numericUpDownScalar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.numericUpDownScalar.Location = new System.Drawing.Point(273, 255);
            this.numericUpDownScalar.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.numericUpDownScalar.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDownScalar.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownScalar.Name = "numericUpDownScalar";
            this.numericUpDownScalar.Size = new System.Drawing.Size(83, 20);
            this.numericUpDownScalar.TabIndex = 67;
            this.numericUpDownScalar.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownScalar.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // numericUpDownFmax
            // 
            this.numericUpDownFmax.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.numericUpDownFmax.Increment = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.numericUpDownFmax.Location = new System.Drawing.Point(362, 255);
            this.numericUpDownFmax.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.numericUpDownFmax.Maximum = new decimal(new int[] {
            9000,
            0,
            0,
            0});
            this.numericUpDownFmax.Name = "numericUpDownFmax";
            this.numericUpDownFmax.Size = new System.Drawing.Size(83, 20);
            this.numericUpDownFmax.TabIndex = 59;
            this.numericUpDownFmax.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // checkBoxProfileLimits
            // 
            this.checkBoxProfileLimits.AutoSize = true;
            this.tableLayoutPanel12.SetColumnSpan(this.checkBoxProfileLimits, 5);
            this.checkBoxProfileLimits.Dock = System.Windows.Forms.DockStyle.Left;
            this.checkBoxProfileLimits.Location = new System.Drawing.Point(6, 282);
            this.checkBoxProfileLimits.Margin = new System.Windows.Forms.Padding(3, 4, 3, 2);
            this.checkBoxProfileLimits.Name = "checkBoxProfileLimits";
            this.checkBoxProfileLimits.Size = new System.Drawing.Size(196, 17);
            this.checkBoxProfileLimits.TabIndex = 56;
            this.checkBoxProfileLimits.Text = "Include limits and FMax in the profile";
            this.checkBoxProfileLimits.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanelPboActions
            // 
            this.flowLayoutPanelPboActions.ColumnCount = 5;
            this.tableLayoutPanel12.SetColumnSpan(this.flowLayoutPanelPboActions, 5);
            this.flowLayoutPanelPboActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.flowLayoutPanelPboActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.flowLayoutPanelPboActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.flowLayoutPanelPboActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.flowLayoutPanelPboActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.flowLayoutPanelPboActions.Controls.Add(this.buttonGetCO, 0, 0);
            this.flowLayoutPanelPboActions.Controls.Add(this.btnResetCO, 1, 0);
            this.flowLayoutPanelPboActions.Controls.Add(this.btnSaveCOProfile, 2, 0);
            this.flowLayoutPanelPboActions.Controls.Add(this.btnLoadCOProfile, 3, 0);
            this.flowLayoutPanelPboActions.Controls.Add(this.buttonApplyPbo, 4, 0);
            this.flowLayoutPanelPboActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelPboActions.Location = new System.Drawing.Point(3, 306);
            this.flowLayoutPanelPboActions.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanelPboActions.Name = "flowLayoutPanelPboActions";
            this.flowLayoutPanelPboActions.RowCount = 1;
            this.flowLayoutPanelPboActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.flowLayoutPanelPboActions.Size = new System.Drawing.Size(445, 25);
            this.flowLayoutPanelPboActions.TabIndex = 0;
            // 
            // buttonGetCO
            // 
            this.buttonGetCO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonGetCO.Location = new System.Drawing.Point(0, 0);
            this.buttonGetCO.Margin = new System.Windows.Forms.Padding(0, 0, 1, 0);
            this.buttonGetCO.Name = "buttonGetCO";
            this.buttonGetCO.Size = new System.Drawing.Size(88, 25);
            this.buttonGetCO.TabIndex = 32;
            this.buttonGetCO.Text = "Refresh";
            this.buttonGetCO.UseVisualStyleBackColor = true;
            this.buttonGetCO.Click += new System.EventHandler(this.buttonGetCO_Click);
            // 
            // btnResetCO
            // 
            this.btnResetCO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResetCO.Location = new System.Drawing.Point(90, 0);
            this.btnResetCO.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnResetCO.Name = "btnResetCO";
            this.btnResetCO.Size = new System.Drawing.Size(87, 25);
            this.btnResetCO.TabIndex = 57;
            this.btnResetCO.Text = "Reset";
            this.btnResetCO.UseVisualStyleBackColor = true;
            this.btnResetCO.Click += new System.EventHandler(this.BtnResetCO_Click);
            // 
            // btnSaveCOProfile
            // 
            this.btnSaveCOProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveCOProfile.Location = new System.Drawing.Point(179, 0);
            this.btnSaveCOProfile.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnSaveCOProfile.Name = "btnSaveCOProfile";
            this.btnSaveCOProfile.Size = new System.Drawing.Size(87, 25);
            this.btnSaveCOProfile.TabIndex = 53;
            this.btnSaveCOProfile.Text = "Save";
            this.btnSaveCOProfile.UseVisualStyleBackColor = true;
            this.btnSaveCOProfile.Click += new System.EventHandler(this.BtnSaveCOProfile_Click);
            // 
            // btnLoadCOProfile
            // 
            this.btnLoadCOProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoadCOProfile.Location = new System.Drawing.Point(268, 0);
            this.btnLoadCOProfile.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnLoadCOProfile.Name = "btnLoadCOProfile";
            this.btnLoadCOProfile.Size = new System.Drawing.Size(87, 25);
            this.btnLoadCOProfile.TabIndex = 54;
            this.btnLoadCOProfile.Text = "Load";
            this.btnLoadCOProfile.UseVisualStyleBackColor = true;
            this.btnLoadCOProfile.Click += new System.EventHandler(this.BtnLoadCOProfile_Click);
            // 
            // buttonApplyPbo
            // 
            this.buttonApplyPbo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonApplyPbo.Enabled = false;
            this.buttonApplyPbo.Location = new System.Drawing.Point(357, 0);
            this.buttonApplyPbo.Margin = new System.Windows.Forms.Padding(1, 0, 0, 0);
            this.buttonApplyPbo.Name = "buttonApplyPbo";
            this.buttonApplyPbo.Size = new System.Drawing.Size(88, 25);
            this.buttonApplyPbo.TabIndex = 55;
            this.buttonApplyPbo.Text = "Apply";
            this.buttonApplyPbo.UseVisualStyleBackColor = true;
            this.buttonApplyPbo.Click += new System.EventHandler(this.ButtonApplyPbo_Click);
            // 
            // tabPageCS
            // 
            this.tabPageCS.Controls.Add(this.tableLayoutPanel16);
            this.tabPageCS.Location = new System.Drawing.Point(4, 40);
            this.tabPageCS.Name = "tabPageCS";
            this.tabPageCS.Size = new System.Drawing.Size(451, 334);
            this.tabPageCS.TabIndex = 9;
            this.tabPageCS.Text = "Curve Shaper";
            this.tabPageCS.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel16
            // 
            this.tableLayoutPanel16.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel16.ColumnCount = 5;
            this.tableLayoutPanel16.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel16.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tableLayoutPanel16.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tableLayoutPanel16.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tableLayoutPanel16.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel16.Controls.Add(this.cs_min_high, 3, 1);
            this.tableLayoutPanel16.Controls.Add(this.cs_min_med, 2, 1);
            this.tableLayoutPanel16.Controls.Add(this.label38, 0, 5);
            this.tableLayoutPanel16.Controls.Add(this.label37, 0, 4);
            this.tableLayoutPanel16.Controls.Add(this.label36, 0, 3);
            this.tableLayoutPanel16.Controls.Add(this.label35, 0, 2);
            this.tableLayoutPanel16.Controls.Add(this.label34, 0, 1);
            this.tableLayoutPanel16.Controls.Add(this.label33, 3, 0);
            this.tableLayoutPanel16.Controls.Add(this.label32, 2, 0);
            this.tableLayoutPanel16.Controls.Add(this.label31, 1, 0);
            this.tableLayoutPanel16.Controls.Add(this.cs_min_low, 1, 1);
            this.tableLayoutPanel16.Controls.Add(this.cs_low_low, 1, 2);
            this.tableLayoutPanel16.Controls.Add(this.cs_low_med, 2, 2);
            this.tableLayoutPanel16.Controls.Add(this.cs_low_high, 3, 2);
            this.tableLayoutPanel16.Controls.Add(this.cs_med_low, 1, 3);
            this.tableLayoutPanel16.Controls.Add(this.cs_med_med, 2, 3);
            this.tableLayoutPanel16.Controls.Add(this.cs_med_high, 3, 3);
            this.tableLayoutPanel16.Controls.Add(this.cs_high_low, 1, 4);
            this.tableLayoutPanel16.Controls.Add(this.cs_high_med, 2, 4);
            this.tableLayoutPanel16.Controls.Add(this.cs_high_high, 3, 4);
            this.tableLayoutPanel16.Controls.Add(this.cs_max_low, 1, 5);
            this.tableLayoutPanel16.Controls.Add(this.cs_max_med, 2, 5);
            this.tableLayoutPanel16.Controls.Add(this.cs_max_high, 3, 5);
            this.tableLayoutPanel16.Controls.Add(this.buttonZeroCS, 4, 1);
            this.tableLayoutPanel16.Controls.Add(this.labelCsInfo, 0, 6);
            this.tableLayoutPanel16.Controls.Add(this.tableLayoutPanelCsActions, 0, 7);
            this.tableLayoutPanel16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel16.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel16.Name = "tableLayoutPanel16";
            this.tableLayoutPanel16.Padding = new System.Windows.Forms.Padding(3);
            this.tableLayoutPanel16.RowCount = 8;
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel16.Size = new System.Drawing.Size(451, 334);
            this.tableLayoutPanel16.TabIndex = 0;
            // 
            // cs_min_high
            // 
            this.cs_min_high.Location = new System.Drawing.Point(186, 30);
            this.cs_min_high.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_min_high.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_min_high.Name = "cs_min_high";
            this.cs_min_high.Size = new System.Drawing.Size(54, 20);
            this.cs_min_high.TabIndex = 10;
            this.cs_min_high.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_min_high.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_min_med
            // 
            this.cs_min_med.Location = new System.Drawing.Point(120, 30);
            this.cs_min_med.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_min_med.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_min_med.Name = "cs_min_med";
            this.cs_min_med.Size = new System.Drawing.Size(54, 20);
            this.cs_min_med.TabIndex = 9;
            this.cs_min_med.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_min_med.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label38.Location = new System.Drawing.Point(6, 131);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(42, 26);
            this.label38.TabIndex = 7;
            this.label38.Text = "Max";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label37.Location = new System.Drawing.Point(6, 105);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(42, 26);
            this.label37.TabIndex = 6;
            this.label37.Text = "High";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label36.Location = new System.Drawing.Point(6, 79);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(42, 26);
            this.label36.TabIndex = 5;
            this.label36.Text = "Med";
            this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label35.Location = new System.Drawing.Point(6, 53);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(42, 26);
            this.label35.TabIndex = 4;
            this.label35.Text = "Low";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label34.Location = new System.Drawing.Point(6, 27);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(42, 26);
            this.label34.TabIndex = 3;
            this.label34.Text = "Min";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label33.Location = new System.Drawing.Point(186, 3);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(60, 24);
            this.label33.TabIndex = 2;
            this.label33.Text = "High T";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label32.Location = new System.Drawing.Point(120, 3);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(60, 24);
            this.label32.TabIndex = 1;
            this.label32.Text = "Med T";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label31.Location = new System.Drawing.Point(54, 3);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(60, 24);
            this.label31.TabIndex = 0;
            this.label31.Text = "Low T";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cs_min_low
            // 
            this.cs_min_low.Location = new System.Drawing.Point(54, 30);
            this.cs_min_low.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_min_low.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_min_low.Name = "cs_min_low";
            this.cs_min_low.Size = new System.Drawing.Size(54, 20);
            this.cs_min_low.TabIndex = 8;
            this.cs_min_low.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_min_low.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_low_low
            // 
            this.cs_low_low.Location = new System.Drawing.Point(54, 56);
            this.cs_low_low.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_low_low.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_low_low.Name = "cs_low_low";
            this.cs_low_low.Size = new System.Drawing.Size(54, 20);
            this.cs_low_low.TabIndex = 11;
            this.cs_low_low.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_low_low.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_low_med
            // 
            this.cs_low_med.Location = new System.Drawing.Point(120, 56);
            this.cs_low_med.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_low_med.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_low_med.Name = "cs_low_med";
            this.cs_low_med.Size = new System.Drawing.Size(54, 20);
            this.cs_low_med.TabIndex = 12;
            this.cs_low_med.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_low_med.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_low_high
            // 
            this.cs_low_high.Location = new System.Drawing.Point(186, 56);
            this.cs_low_high.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_low_high.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_low_high.Name = "cs_low_high";
            this.cs_low_high.Size = new System.Drawing.Size(54, 20);
            this.cs_low_high.TabIndex = 13;
            this.cs_low_high.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_low_high.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_med_low
            // 
            this.cs_med_low.Location = new System.Drawing.Point(54, 82);
            this.cs_med_low.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_med_low.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_med_low.Name = "cs_med_low";
            this.cs_med_low.Size = new System.Drawing.Size(54, 20);
            this.cs_med_low.TabIndex = 14;
            this.cs_med_low.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_med_low.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_med_med
            // 
            this.cs_med_med.Location = new System.Drawing.Point(120, 82);
            this.cs_med_med.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_med_med.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_med_med.Name = "cs_med_med";
            this.cs_med_med.Size = new System.Drawing.Size(54, 20);
            this.cs_med_med.TabIndex = 15;
            this.cs_med_med.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_med_med.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_med_high
            // 
            this.cs_med_high.Location = new System.Drawing.Point(186, 82);
            this.cs_med_high.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_med_high.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_med_high.Name = "cs_med_high";
            this.cs_med_high.Size = new System.Drawing.Size(54, 20);
            this.cs_med_high.TabIndex = 16;
            this.cs_med_high.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_med_high.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_high_low
            // 
            this.cs_high_low.Location = new System.Drawing.Point(54, 108);
            this.cs_high_low.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_high_low.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_high_low.Name = "cs_high_low";
            this.cs_high_low.Size = new System.Drawing.Size(54, 20);
            this.cs_high_low.TabIndex = 17;
            this.cs_high_low.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_high_low.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_high_med
            // 
            this.cs_high_med.Location = new System.Drawing.Point(120, 108);
            this.cs_high_med.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_high_med.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_high_med.Name = "cs_high_med";
            this.cs_high_med.Size = new System.Drawing.Size(54, 20);
            this.cs_high_med.TabIndex = 18;
            this.cs_high_med.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_high_med.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_high_high
            // 
            this.cs_high_high.Location = new System.Drawing.Point(186, 108);
            this.cs_high_high.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_high_high.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_high_high.Name = "cs_high_high";
            this.cs_high_high.Size = new System.Drawing.Size(54, 20);
            this.cs_high_high.TabIndex = 19;
            this.cs_high_high.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_high_high.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_max_low
            // 
            this.cs_max_low.Location = new System.Drawing.Point(54, 134);
            this.cs_max_low.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_max_low.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_max_low.Name = "cs_max_low";
            this.cs_max_low.Size = new System.Drawing.Size(54, 20);
            this.cs_max_low.TabIndex = 20;
            this.cs_max_low.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_max_low.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_max_med
            // 
            this.cs_max_med.Location = new System.Drawing.Point(120, 134);
            this.cs_max_med.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_max_med.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_max_med.Name = "cs_max_med";
            this.cs_max_med.Size = new System.Drawing.Size(54, 20);
            this.cs_max_med.TabIndex = 21;
            this.cs_max_med.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_max_med.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // cs_max_high
            // 
            this.cs_max_high.Location = new System.Drawing.Point(186, 134);
            this.cs_max_high.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.cs_max_high.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.cs_max_high.Name = "cs_max_high";
            this.cs_max_high.Size = new System.Drawing.Size(54, 20);
            this.cs_max_high.TabIndex = 22;
            this.cs_max_high.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.cs_max_high.ValueChanged += new System.EventHandler(this.MarginControl_ValueChanged);
            // 
            // buttonZeroCS
            // 
            this.buttonZeroCS.Location = new System.Drawing.Point(257, 29);
            this.buttonZeroCS.Margin = new System.Windows.Forms.Padding(8, 2, 0, 3);
            this.buttonZeroCS.Name = "buttonZeroCS";
            this.tableLayoutPanel16.SetRowSpan(this.buttonZeroCS, 2);
            this.buttonZeroCS.Size = new System.Drawing.Size(72, 22);
            this.buttonZeroCS.TabIndex = 22;
            this.buttonZeroCS.Text = "Zero all";
            this.buttonZeroCS.UseVisualStyleBackColor = true;
            this.buttonZeroCS.Click += new System.EventHandler(this.ButtonZeroCS_Click);
            // 
            // labelCsInfo
            // 
            this.tableLayoutPanel16.SetColumnSpan(this.labelCsInfo, 5);
            this.labelCsInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCsInfo.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelCsInfo.Location = new System.Drawing.Point(3, 165);
            this.labelCsInfo.Margin = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.labelCsInfo.Name = "labelCsInfo";
            this.labelCsInfo.Size = new System.Drawing.Size(445, 135);
            this.labelCsInfo.TabIndex = 28;
            this.labelCsInfo.Text = "Rows are frequency tiers, columns are temperature bands. Range -50 to +30.\r\n\r\nSav" +
    "e and Load use the same profile as the PBO tab.";
            this.labelCsInfo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // tableLayoutPanelCsActions
            // 
            this.tableLayoutPanelCsActions.ColumnCount = 5;
            this.tableLayoutPanel16.SetColumnSpan(this.tableLayoutPanelCsActions, 5);
            this.tableLayoutPanelCsActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelCsActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelCsActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelCsActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelCsActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelCsActions.Controls.Add(this.buttonRefreshCS, 0, 0);
            this.tableLayoutPanelCsActions.Controls.Add(this.buttonResetCS, 1, 0);
            this.tableLayoutPanelCsActions.Controls.Add(this.buttonSaveCSProfile, 2, 0);
            this.tableLayoutPanelCsActions.Controls.Add(this.buttonLoadCSProfile, 3, 0);
            this.tableLayoutPanelCsActions.Controls.Add(this.buttonApplyCS, 4, 0);
            this.tableLayoutPanelCsActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelCsActions.Location = new System.Drawing.Point(3, 306);
            this.tableLayoutPanelCsActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanelCsActions.Name = "tableLayoutPanelCsActions";
            this.tableLayoutPanelCsActions.RowCount = 1;
            this.tableLayoutPanelCsActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelCsActions.Size = new System.Drawing.Size(445, 25);
            this.tableLayoutPanelCsActions.TabIndex = 27;
            // 
            // buttonRefreshCS
            // 
            this.buttonRefreshCS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonRefreshCS.Location = new System.Drawing.Point(0, 0);
            this.buttonRefreshCS.Margin = new System.Windows.Forms.Padding(0, 0, 1, 0);
            this.buttonRefreshCS.Name = "buttonRefreshCS";
            this.buttonRefreshCS.Size = new System.Drawing.Size(88, 25);
            this.buttonRefreshCS.TabIndex = 23;
            this.buttonRefreshCS.Text = "Refresh";
            this.buttonRefreshCS.UseVisualStyleBackColor = true;
            this.buttonRefreshCS.Click += new System.EventHandler(this.ButtonRefreshCS_Click);
            // 
            // buttonResetCS
            // 
            this.buttonResetCS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonResetCS.Enabled = false;
            this.buttonResetCS.Location = new System.Drawing.Point(90, 0);
            this.buttonResetCS.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.buttonResetCS.Name = "buttonResetCS";
            this.buttonResetCS.Size = new System.Drawing.Size(87, 25);
            this.buttonResetCS.TabIndex = 24;
            this.buttonResetCS.Text = "Discard";
            this.buttonResetCS.UseVisualStyleBackColor = true;
            this.buttonResetCS.Click += new System.EventHandler(this.ButtonResetCS_Click);
            // 
            // buttonSaveCSProfile
            // 
            this.buttonSaveCSProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonSaveCSProfile.Location = new System.Drawing.Point(179, 0);
            this.buttonSaveCSProfile.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.buttonSaveCSProfile.Name = "buttonSaveCSProfile";
            this.buttonSaveCSProfile.Size = new System.Drawing.Size(87, 25);
            this.buttonSaveCSProfile.TabIndex = 25;
            this.buttonSaveCSProfile.Text = "Save";
            this.buttonSaveCSProfile.UseVisualStyleBackColor = true;
            this.buttonSaveCSProfile.Click += new System.EventHandler(this.BtnSaveCSProfile_Click);
            // 
            // buttonLoadCSProfile
            // 
            this.buttonLoadCSProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonLoadCSProfile.Location = new System.Drawing.Point(268, 0);
            this.buttonLoadCSProfile.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.buttonLoadCSProfile.Name = "buttonLoadCSProfile";
            this.buttonLoadCSProfile.Size = new System.Drawing.Size(87, 25);
            this.buttonLoadCSProfile.TabIndex = 26;
            this.buttonLoadCSProfile.Text = "Load";
            this.buttonLoadCSProfile.UseVisualStyleBackColor = true;
            this.buttonLoadCSProfile.Click += new System.EventHandler(this.BtnLoadCSProfile_Click);
            // 
            // buttonApplyCS
            // 
            this.buttonApplyCS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonApplyCS.Enabled = false;
            this.buttonApplyCS.Location = new System.Drawing.Point(357, 0);
            this.buttonApplyCS.Margin = new System.Windows.Forms.Padding(1, 0, 0, 0);
            this.buttonApplyCS.Name = "buttonApplyCS";
            this.buttonApplyCS.Size = new System.Drawing.Size(88, 25);
            this.buttonApplyCS.TabIndex = 27;
            this.buttonApplyCS.Text = "Apply";
            this.buttonApplyCS.UseVisualStyleBackColor = true;
            this.buttonApplyCS.Click += new System.EventHandler(this.ButtonApplyCS_Click);
            // 
            // tabPageWmi
            // 
            this.tabPageWmi.Controls.Add(this.tableLayoutPanel13);
            this.tabPageWmi.Location = new System.Drawing.Point(4, 40);
            this.tabPageWmi.Name = "tabPageWmi";
            this.tabPageWmi.Size = new System.Drawing.Size(451, 334);
            this.tabPageWmi.TabIndex = 8;
            this.tabPageWmi.Text = "AMD ACPI";
            this.tabPageWmi.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel13
            // 
            this.tableLayoutPanel13.ColumnCount = 2;
            this.tableLayoutPanel13.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableLayoutPanel13.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel13.Controls.Add(this.label49, 0, 2);
            this.tableLayoutPanel13.Controls.Add(this.label47, 0, 0);
            this.tableLayoutPanel13.Controls.Add(this.comboBoxAvailableCommands, 1, 0);
            this.tableLayoutPanel13.Controls.Add(this.comboBoxAvailableValues, 1, 1);
            this.tableLayoutPanel13.Controls.Add(this.label48, 0, 1);
            this.tableLayoutPanel13.Controls.Add(this.textBoxWmiArgument, 1, 2);
            this.tableLayoutPanel13.Controls.Add(this.buttonWmiCmdSend, 1, 3);
            this.tableLayoutPanel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel13.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel13.Name = "tableLayoutPanel13";
            this.tableLayoutPanel13.RowCount = 5;
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel13.Size = new System.Drawing.Size(451, 334);
            this.tableLayoutPanel13.TabIndex = 0;
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label49.Location = new System.Drawing.Point(3, 54);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(84, 26);
            this.label49.TabIndex = 4;
            this.label49.Text = "Argument";
            this.label49.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label47.Location = new System.Drawing.Point(3, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(84, 27);
            this.label47.TabIndex = 0;
            this.label47.Text = "Command";
            this.label47.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxAvailableCommands
            // 
            this.comboBoxAvailableCommands.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxAvailableCommands.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAvailableCommands.FormattingEnabled = true;
            this.comboBoxAvailableCommands.Location = new System.Drawing.Point(93, 3);
            this.comboBoxAvailableCommands.Name = "comboBoxAvailableCommands";
            this.comboBoxAvailableCommands.Size = new System.Drawing.Size(355, 21);
            this.comboBoxAvailableCommands.TabIndex = 1;
            this.comboBoxAvailableCommands.SelectedIndexChanged += new System.EventHandler(this.ComboBoxAvailableCommands_SelectedIndexChanged);
            // 
            // comboBoxAvailableValues
            // 
            this.comboBoxAvailableValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxAvailableValues.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAvailableValues.FormattingEnabled = true;
            this.comboBoxAvailableValues.Location = new System.Drawing.Point(93, 30);
            this.comboBoxAvailableValues.Name = "comboBoxAvailableValues";
            this.comboBoxAvailableValues.Size = new System.Drawing.Size(355, 21);
            this.comboBoxAvailableValues.TabIndex = 2;
            this.comboBoxAvailableValues.SelectedIndexChanged += new System.EventHandler(this.ComboBoxAvailableValues_SelectedIndexChanged);
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label48.Location = new System.Drawing.Point(3, 27);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(84, 27);
            this.label48.TabIndex = 3;
            this.label48.Text = "Values";
            this.label48.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxWmiArgument
            // 
            this.textBoxWmiArgument.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxWmiArgument.Location = new System.Drawing.Point(93, 57);
            this.textBoxWmiArgument.Name = "textBoxWmiArgument";
            this.textBoxWmiArgument.Size = new System.Drawing.Size(355, 20);
            this.textBoxWmiArgument.TabIndex = 5;
            // 
            // buttonWmiCmdSend
            // 
            this.buttonWmiCmdSend.Location = new System.Drawing.Point(93, 83);
            this.buttonWmiCmdSend.Name = "buttonWmiCmdSend";
            this.buttonWmiCmdSend.Size = new System.Drawing.Size(75, 23);
            this.buttonWmiCmdSend.TabIndex = 6;
            this.buttonWmiCmdSend.Text = "Send";
            this.buttonWmiCmdSend.UseVisualStyleBackColor = true;
            this.buttonWmiCmdSend.Click += new System.EventHandler(this.ButtonWmiCmdSend_Click);
            // 
            // tabPagePstates
            // 
            this.tabPagePstates.AutoScroll = true;
            this.tabPagePstates.Controls.Add(this.tableLayoutPanelBclkInfo);
            this.tabPagePstates.Controls.Add(this.tableLayoutPanel5);
            this.tabPagePstates.Location = new System.Drawing.Point(4, 40);
            this.tabPagePstates.Name = "tabPagePstates";
            this.tabPagePstates.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePstates.Size = new System.Drawing.Size(451, 334);
            this.tabPagePstates.TabIndex = 3;
            this.tabPagePstates.Text = "PStates";
            this.tabPagePstates.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanelBclkInfo
            // 
            this.tableLayoutPanelBclkInfo.AutoSize = true;
            this.tableLayoutPanelBclkInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanelBclkInfo.ColumnCount = 1;
            this.tableLayoutPanelBclkInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelBclkInfo.Controls.Add(this.tableLayoutPanelBclkNotice, 0, 0);
            this.tableLayoutPanelBclkInfo.Controls.Add(this.tableLayoutPanelBclkDetails, 0, 1);
            this.tableLayoutPanelBclkInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanelBclkInfo.Location = new System.Drawing.Point(3, 188);
            this.tableLayoutPanelBclkInfo.Name = "tableLayoutPanelBclkInfo";
            this.tableLayoutPanelBclkInfo.RowCount = 3;
            this.tableLayoutPanelBclkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelBclkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelBclkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelBclkInfo.Size = new System.Drawing.Size(445, 117);
            this.tableLayoutPanelBclkInfo.TabIndex = 6;
            this.tableLayoutPanelBclkInfo.Visible = false;
            // 
            // tableLayoutPanelBclkNotice
            // 
            this.tableLayoutPanelBclkNotice.AutoSize = true;
            this.tableLayoutPanelBclkNotice.ColumnCount = 2;
            this.tableLayoutPanelBclkNotice.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanelBclkNotice.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelBclkNotice.Controls.Add(this.iconBoxBclkNotice, 0, 1);
            this.tableLayoutPanelBclkNotice.Controls.Add(this.labelBclkInfo, 1, 1);
            this.tableLayoutPanelBclkNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelBclkNotice.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelBclkNotice.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.tableLayoutPanelBclkNotice.Name = "tableLayoutPanelBclkNotice";
            this.tableLayoutPanelBclkNotice.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tableLayoutPanelBclkNotice.RowCount = 2;
            this.tableLayoutPanelBclkNotice.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanelBclkNotice.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelBclkNotice.Size = new System.Drawing.Size(445, 31);
            this.tableLayoutPanelBclkNotice.TabIndex = 0;
            // 
            // iconBoxBclkNotice
            // 
            this.iconBoxBclkNotice.BackColor = System.Drawing.Color.Transparent;
            this.iconBoxBclkNotice.Location = new System.Drawing.Point(6, 10);
            this.iconBoxBclkNotice.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.iconBoxBclkNotice.Name = "iconBoxBclkNotice";
            this.iconBoxBclkNotice.Size = new System.Drawing.Size(16, 16);
            this.iconBoxBclkNotice.TabIndex = 0;
            this.iconBoxBclkNotice.TabStop = false;
            // 
            // labelBclkInfo
            // 
            this.labelBclkInfo.AutoSize = true;
            this.labelBclkInfo.BackColor = System.Drawing.Color.Transparent;
            this.labelBclkInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelBclkInfo.Location = new System.Drawing.Point(28, 11);
            this.labelBclkInfo.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.labelBclkInfo.Name = "labelBclkInfo";
            this.labelBclkInfo.Size = new System.Drawing.Size(411, 15);
            this.labelBclkInfo.TabIndex = 0;
            this.labelBclkInfo.Text = "BCLK can\'t be detected, so it can\'t be changed here.";
            // 
            // tableLayoutPanelBclkDetails
            // 
            this.tableLayoutPanelBclkDetails.AutoSize = true;
            this.tableLayoutPanelBclkDetails.ColumnCount = 2;
            this.tableLayoutPanelBclkDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanelBclkDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkStrapCaption, 0, 0);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkStrap, 1, 0);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkEclkCaption, 0, 1);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkEclk, 1, 1);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkRefClkCaption, 0, 2);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkRefClk, 1, 2);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkCpuCaption, 0, 3);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkCpu, 1, 3);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkMemCaption, 0, 4);
            this.tableLayoutPanelBclkDetails.Controls.Add(this.labelBclkMem, 1, 4);
            this.tableLayoutPanelBclkDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelBclkDetails.Location = new System.Drawing.Point(0, 34);
            this.tableLayoutPanelBclkDetails.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanelBclkDetails.Name = "tableLayoutPanelBclkDetails";
            this.tableLayoutPanelBclkDetails.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.tableLayoutPanelBclkDetails.RowCount = 5;
            this.tableLayoutPanelBclkDetails.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelBclkDetails.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelBclkDetails.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelBclkDetails.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelBclkDetails.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanelBclkDetails.Size = new System.Drawing.Size(445, 83);
            this.tableLayoutPanelBclkDetails.TabIndex = 1;
            // 
            // labelBclkStrapCaption
            // 
            this.labelBclkStrapCaption.AutoSize = true;
            this.labelBclkStrapCaption.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelBclkStrapCaption.Location = new System.Drawing.Point(9, 5);
            this.labelBclkStrapCaption.Margin = new System.Windows.Forms.Padding(3, 1, 12, 1);
            this.labelBclkStrapCaption.Name = "labelBclkStrapCaption";
            this.labelBclkStrapCaption.Size = new System.Drawing.Size(108, 13);
            this.labelBclkStrapCaption.TabIndex = 1;
            this.labelBclkStrapCaption.Text = "Clock generator strap";
            // 
            // labelBclkStrap
            // 
            this.labelBclkStrap.AutoSize = true;
            this.labelBclkStrap.Location = new System.Drawing.Point(153, 5);
            this.labelBclkStrap.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.labelBclkStrap.Name = "labelBclkStrap";
            this.labelBclkStrap.Size = new System.Drawing.Size(10, 13);
            this.labelBclkStrap.TabIndex = 2;
            this.labelBclkStrap.Text = "-";
            // 
            // labelBclkEclkCaption
            // 
            this.labelBclkEclkCaption.AutoSize = true;
            this.labelBclkEclkCaption.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelBclkEclkCaption.Location = new System.Drawing.Point(9, 20);
            this.labelBclkEclkCaption.Margin = new System.Windows.Forms.Padding(3, 1, 12, 1);
            this.labelBclkEclkCaption.Name = "labelBclkEclkCaption";
            this.labelBclkEclkCaption.Size = new System.Drawing.Size(62, 13);
            this.labelBclkEclkCaption.TabIndex = 3;
            this.labelBclkEclkCaption.Text = "eCLK mode";
            // 
            // labelBclkEclk
            // 
            this.labelBclkEclk.AutoSize = true;
            this.labelBclkEclk.Location = new System.Drawing.Point(153, 20);
            this.labelBclkEclk.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.labelBclkEclk.Name = "labelBclkEclk";
            this.labelBclkEclk.Size = new System.Drawing.Size(10, 13);
            this.labelBclkEclk.TabIndex = 4;
            this.labelBclkEclk.Text = "-";
            // 
            // labelBclkRefClkCaption
            // 
            this.labelBclkRefClkCaption.AutoSize = true;
            this.labelBclkRefClkCaption.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelBclkRefClkCaption.Location = new System.Drawing.Point(9, 35);
            this.labelBclkRefClkCaption.Margin = new System.Windows.Forms.Padding(3, 1, 12, 1);
            this.labelBclkRefClkCaption.Name = "labelBclkRefClkCaption";
            this.labelBclkRefClkCaption.Size = new System.Drawing.Size(106, 13);
            this.labelBclkRefClkCaption.TabIndex = 5;
            this.labelBclkRefClkCaption.Text = "CPU reference clock";
            // 
            // labelBclkRefClk
            // 
            this.labelBclkRefClk.AutoSize = true;
            this.labelBclkRefClk.Location = new System.Drawing.Point(153, 35);
            this.labelBclkRefClk.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.labelBclkRefClk.Name = "labelBclkRefClk";
            this.labelBclkRefClk.Size = new System.Drawing.Size(10, 13);
            this.labelBclkRefClk.TabIndex = 6;
            this.labelBclkRefClk.Text = "-";
            // 
            // labelBclkCpuCaption
            // 
            this.labelBclkCpuCaption.AutoSize = true;
            this.labelBclkCpuCaption.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelBclkCpuCaption.Location = new System.Drawing.Point(9, 50);
            this.labelBclkCpuCaption.Margin = new System.Windows.Forms.Padding(3, 1, 12, 1);
            this.labelBclkCpuCaption.Name = "labelBclkCpuCaption";
            this.labelBclkCpuCaption.Size = new System.Drawing.Size(114, 13);
            this.labelBclkCpuCaption.TabIndex = 7;
            this.labelBclkCpuCaption.Text = "CPU BCLK (measured)";
            // 
            // labelBclkCpu
            // 
            this.labelBclkCpu.AutoSize = true;
            this.labelBclkCpu.Location = new System.Drawing.Point(153, 50);
            this.labelBclkCpu.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.labelBclkCpu.Name = "labelBclkCpu";
            this.labelBclkCpu.Size = new System.Drawing.Size(10, 13);
            this.labelBclkCpu.TabIndex = 8;
            this.labelBclkCpu.Text = "-";
            // 
            // labelBclkMemCaption
            // 
            this.labelBclkMemCaption.AutoSize = true;
            this.labelBclkMemCaption.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelBclkMemCaption.Location = new System.Drawing.Point(9, 65);
            this.labelBclkMemCaption.Margin = new System.Windows.Forms.Padding(3, 1, 12, 1);
            this.labelBclkMemCaption.Name = "labelBclkMemCaption";
            this.labelBclkMemCaption.Size = new System.Drawing.Size(129, 13);
            this.labelBclkMemCaption.TabIndex = 9;
            this.labelBclkMemCaption.Text = "Memory BCLK (measured)";
            // 
            // labelBclkMem
            // 
            this.labelBclkMem.AutoSize = true;
            this.labelBclkMem.Location = new System.Drawing.Point(153, 65);
            this.labelBclkMem.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.labelBclkMem.Name = "labelBclkMem";
            this.labelBclkMem.Size = new System.Drawing.Size(10, 13);
            this.labelBclkMem.TabIndex = 10;
            this.labelBclkMem.Text = "-";
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.AutoSize = true;
            this.tableLayoutPanel5.ColumnCount = 4;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel5.Controls.Add(this.labelBCLK, 0, 6);
            this.tableLayoutPanel5.Controls.Add(this.numericUpDownBclk, 1, 6);
            this.tableLayoutPanel5.Controls.Add(this.label10, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.buttonBCLKApply, 3, 6);
            this.tableLayoutPanel5.Controls.Add(this.label9, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.pstateDid, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.pstateFid, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.pstateIdBox, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.label11, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.pstateFrequency, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.labelPstateVid, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.pstateVid, 1, 4);
            this.tableLayoutPanel5.Controls.Add(this.btnPstateWrite, 3, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnPstateRead, 3, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.tableLayoutPanel5.RowCount = 7;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel5.Size = new System.Drawing.Size(445, 185);
            this.tableLayoutPanel5.TabIndex = 1;
            // 
            // labelBCLK
            // 
            this.labelBCLK.AutoSize = true;
            this.labelBCLK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelBCLK.Location = new System.Drawing.Point(3, 151);
            this.labelBCLK.Name = "labelBCLK";
            this.labelBCLK.Size = new System.Drawing.Size(94, 29);
            this.labelBCLK.TabIndex = 4;
            this.labelBCLK.Text = "BCLK";
            this.labelBCLK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numericUpDownBclk
            // 
            this.numericUpDownBclk.DecimalPlaces = 4;
            this.numericUpDownBclk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numericUpDownBclk.Increment = new decimal(new int[] {
            625,
            0,
            0,
            262144});
            this.numericUpDownBclk.Location = new System.Drawing.Point(103, 154);
            this.numericUpDownBclk.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.numericUpDownBclk.Minimum = new decimal(new int[] {
            95,
            0,
            0,
            0});
            this.numericUpDownBclk.Name = "numericUpDownBclk";
            this.numericUpDownBclk.Size = new System.Drawing.Size(94, 20);
            this.numericUpDownBclk.TabIndex = 5;
            this.numericUpDownBclk.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Location = new System.Drawing.Point(2, 65);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label10.Size = new System.Drawing.Size(96, 26);
            this.label10.TabIndex = 6;
            this.label10.Text = "FID";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(2, 5);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label8.Size = new System.Drawing.Size(96, 31);
            this.label8.TabIndex = 0;
            this.label8.Text = "PState ID";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonBCLKApply
            // 
            this.buttonBCLKApply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonBCLKApply.Location = new System.Drawing.Point(360, 154);
            this.buttonBCLKApply.Name = "buttonBCLKApply";
            this.buttonBCLKApply.Size = new System.Drawing.Size(77, 23);
            this.buttonBCLKApply.TabIndex = 3;
            this.buttonBCLKApply.Text = "Apply";
            this.buttonBCLKApply.UseVisualStyleBackColor = true;
            this.buttonBCLKApply.Click += new System.EventHandler(this.ButtonBCLKApply_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Location = new System.Drawing.Point(2, 36);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label9.Size = new System.Drawing.Size(96, 29);
            this.label9.TabIndex = 3;
            this.label9.Text = "DID";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pstateDid
            // 
            this.pstateDid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pstateDid.Enabled = false;
            this.pstateDid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pstateDid.Location = new System.Drawing.Point(103, 39);
            this.pstateDid.Name = "pstateDid";
            this.pstateDid.Size = new System.Drawing.Size(94, 20);
            this.pstateDid.TabIndex = 4;
            // 
            // pstateFid
            // 
            this.pstateFid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pstateFid.Enabled = false;
            this.pstateFid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pstateFid.Location = new System.Drawing.Point(103, 68);
            this.pstateFid.Name = "pstateFid";
            this.pstateFid.Size = new System.Drawing.Size(94, 20);
            this.pstateFid.TabIndex = 7;
            // 
            // pstateIdBox
            // 
            this.pstateIdBox.DisplayMember = "0";
            this.pstateIdBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.pstateIdBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.pstateIdBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pstateIdBox.IntegralHeight = false;
            this.pstateIdBox.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7"});
            this.pstateIdBox.Location = new System.Drawing.Point(103, 8);
            this.pstateIdBox.Name = "pstateIdBox";
            this.pstateIdBox.Size = new System.Drawing.Size(94, 21);
            this.pstateIdBox.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(2, 91);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label11.Size = new System.Drawing.Size(96, 26);
            this.label11.TabIndex = 9;
            this.label11.Text = "Frequency";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pstateFrequency
            // 
            this.pstateFrequency.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pstateFrequency.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pstateFrequency.Location = new System.Drawing.Point(103, 94);
            this.pstateFrequency.Name = "pstateFrequency";
            this.pstateFrequency.ReadOnly = true;
            this.pstateFrequency.Size = new System.Drawing.Size(94, 20);
            this.pstateFrequency.TabIndex = 10;
            // 
            // labelPstateVid
            // 
            this.labelPstateVid.AutoSize = true;
            this.labelPstateVid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelPstateVid.Location = new System.Drawing.Point(2, 117);
            this.labelPstateVid.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPstateVid.Name = "labelPstateVid";
            this.labelPstateVid.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.labelPstateVid.Size = new System.Drawing.Size(96, 26);
            this.labelPstateVid.TabIndex = 13;
            this.labelPstateVid.Text = "VID";
            this.labelPstateVid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pstateVid
            // 
            this.pstateVid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pstateVid.Enabled = false;
            this.pstateVid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pstateVid.Location = new System.Drawing.Point(103, 120);
            this.pstateVid.Name = "pstateVid";
            this.pstateVid.Size = new System.Drawing.Size(94, 20);
            this.pstateVid.TabIndex = 14;
            // 
            // btnPstateWrite
            // 
            this.btnPstateWrite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPstateWrite.Enabled = false;
            this.btnPstateWrite.Location = new System.Drawing.Point(360, 39);
            this.btnPstateWrite.Name = "btnPstateWrite";
            this.btnPstateWrite.Size = new System.Drawing.Size(77, 23);
            this.btnPstateWrite.TabIndex = 11;
            this.btnPstateWrite.Text = "Write";
            this.btnPstateWrite.UseVisualStyleBackColor = true;
            this.btnPstateWrite.Click += new System.EventHandler(this.BtnPstateWrite_Click);
            // 
            // btnPstateRead
            // 
            this.btnPstateRead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPstateRead.Location = new System.Drawing.Point(360, 8);
            this.btnPstateRead.Name = "btnPstateRead";
            this.btnPstateRead.Size = new System.Drawing.Size(77, 25);
            this.btnPstateRead.TabIndex = 12;
            this.btnPstateRead.Text = "Read";
            this.btnPstateRead.UseVisualStyleBackColor = true;
            this.btnPstateRead.Click += new System.EventHandler(this.BtnPstateRead_Click);
            // 
            // tabPageInfo
            // 
            this.tabPageInfo.Controls.Add(this.tableLayoutPanel3);
            this.tabPageInfo.Location = new System.Drawing.Point(4, 40);
            this.tabPageInfo.Name = "tabPageInfo";
            this.tabPageInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageInfo.Size = new System.Drawing.Size(451, 334);
            this.tabPageInfo.TabIndex = 2;
            this.tabPageInfo.Text = "Info";
            this.tabPageInfo.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.AutoSize = true;
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.buttonExport, 0, 12);
            this.tableLayoutPanel3.Controls.Add(this.checkBoxReportScan, 0, 13);
            this.tableLayoutPanel3.Controls.Add(this.smuInfoLabel, 1, 10);
            this.tableLayoutPanel3.Controls.Add(this.biosInfoLabel, 1, 7);
            this.tableLayoutPanel3.Controls.Add(this.mbVendorInfoLabel, 1, 5);
            this.tableLayoutPanel3.Controls.Add(this.labelInfoCpu, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label1, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 10);
            this.tableLayoutPanel3.Controls.Add(this.label3, 0, 7);
            this.tableLayoutPanel3.Controls.Add(this.cpuInfoLabel, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label4, 0, 6);
            this.tableLayoutPanel3.Controls.Add(this.mbModelInfoLabel, 1, 6);
            this.tableLayoutPanel3.Controls.Add(this.label6, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.cpuIdLabel, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.label23, 0, 9);
            this.tableLayoutPanel3.Controls.Add(this.firmwareInfoLabel, 1, 9);
            this.tableLayoutPanel3.Controls.Add(this.label24, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.label28, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.modelInfoLabel, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.packageTypeInfoLabel, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.label29, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.configInfoLabel, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.labelAgesa, 0, 8);
            this.tableLayoutPanel3.Controls.Add(this.agesaInfoLabel, 1, 8);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.tableLayoutPanel3.RowCount = 14;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.Size = new System.Drawing.Size(445, 328);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // buttonExport
            // 
            this.buttonExport.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.buttonExport.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this.buttonExport, 2);
            this.buttonExport.Location = new System.Drawing.Point(3, 272);
            this.buttonExport.Name = "buttonExport";
            this.buttonExport.Size = new System.Drawing.Size(102, 26);
            this.buttonExport.TabIndex = 1;
            this.buttonExport.Text = "Debug Report";
            this.buttonExport.UseVisualStyleBackColor = true;
            this.buttonExport.Click += new System.EventHandler(this.ButtonExport_Click);
            // 
            // checkBoxReportScan
            // 
            this.checkBoxReportScan.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.checkBoxReportScan.AutoSize = true;
            this.checkBoxReportScan.Checked = true;
            this.checkBoxReportScan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tableLayoutPanel3.SetColumnSpan(this.checkBoxReportScan, 2);
            this.checkBoxReportScan.Location = new System.Drawing.Point(3, 303);
            this.checkBoxReportScan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 3);
            this.checkBoxReportScan.Name = "checkBoxReportScan";
            this.checkBoxReportScan.Size = new System.Drawing.Size(259, 17);
            this.checkBoxReportScan.TabIndex = 2;
            this.checkBoxReportScan.Text = "Include SMU mailbox scan (can hang the system)";
            this.checkBoxReportScan.UseVisualStyleBackColor = true;
            // 
            // smuInfoLabel
            // 
            this.smuInfoLabel.AutoEllipsis = true;
            this.smuInfoLabel.AutoSize = true;
            this.smuInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.smuInfoLabel.Location = new System.Drawing.Point(74, 235);
            this.smuInfoLabel.Name = "smuInfoLabel";
            this.smuInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.smuInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.smuInfoLabel.TabIndex = 7;
            this.smuInfoLabel.Text = "-";
            this.smuInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // biosInfoLabel
            // 
            this.biosInfoLabel.AutoEllipsis = true;
            this.biosInfoLabel.AutoSize = true;
            this.biosInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.biosInfoLabel.Location = new System.Drawing.Point(74, 166);
            this.biosInfoLabel.Name = "biosInfoLabel";
            this.biosInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.biosInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.biosInfoLabel.TabIndex = 6;
            this.biosInfoLabel.Text = "-";
            this.biosInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mbVendorInfoLabel
            // 
            this.mbVendorInfoLabel.AutoEllipsis = true;
            this.mbVendorInfoLabel.AutoSize = true;
            this.mbVendorInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mbVendorInfoLabel.Location = new System.Drawing.Point(74, 120);
            this.mbVendorInfoLabel.Name = "mbVendorInfoLabel";
            this.mbVendorInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.mbVendorInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.mbVendorInfoLabel.TabIndex = 5;
            this.mbVendorInfoLabel.Text = "-";
            this.mbVendorInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelInfoCpu
            // 
            this.labelInfoCpu.AutoSize = true;
            this.labelInfoCpu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelInfoCpu.Location = new System.Drawing.Point(3, 5);
            this.labelInfoCpu.Name = "labelInfoCpu";
            this.labelInfoCpu.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.labelInfoCpu.Size = new System.Drawing.Size(65, 23);
            this.labelInfoCpu.TabIndex = 0;
            this.labelInfoCpu.Text = "CPU";
            this.labelInfoCpu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 120);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label1.Size = new System.Drawing.Size(65, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "MB Vendor";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 235);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label2.Size = new System.Drawing.Size(65, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "SMU";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 166);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label3.Size = new System.Drawing.Size(65, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "BIOS";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cpuInfoLabel
            // 
            this.cpuInfoLabel.AutoEllipsis = true;
            this.cpuInfoLabel.AutoSize = true;
            this.cpuInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cpuInfoLabel.Location = new System.Drawing.Point(74, 5);
            this.cpuInfoLabel.Name = "cpuInfoLabel";
            this.cpuInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.cpuInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.cpuInfoLabel.TabIndex = 4;
            this.cpuInfoLabel.Text = "-";
            this.cpuInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(3, 143);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label4.Size = new System.Drawing.Size(65, 23);
            this.label4.TabIndex = 8;
            this.label4.Text = "MB Model";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mbModelInfoLabel
            // 
            this.mbModelInfoLabel.AutoEllipsis = true;
            this.mbModelInfoLabel.AutoSize = true;
            this.mbModelInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mbModelInfoLabel.Location = new System.Drawing.Point(74, 143);
            this.mbModelInfoLabel.Name = "mbModelInfoLabel";
            this.mbModelInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.mbModelInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.mbModelInfoLabel.TabIndex = 9;
            this.mbModelInfoLabel.Text = "-";
            this.mbModelInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(3, 28);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.label6.Size = new System.Drawing.Size(65, 23);
            this.label6.TabIndex = 10;
            this.label6.Text = "CPUID";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cpuIdLabel
            // 
            this.cpuIdLabel.AutoSize = true;
            this.cpuIdLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cpuIdLabel.Location = new System.Drawing.Point(74, 28);
            this.cpuIdLabel.Name = "cpuIdLabel";
            this.cpuIdLabel.Padding = new System.Windows.Forms.Padding(5);
            this.cpuIdLabel.Size = new System.Drawing.Size(363, 23);
            this.cpuIdLabel.TabIndex = 11;
            this.cpuIdLabel.Text = "-";
            this.cpuIdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label23.Location = new System.Drawing.Point(3, 212);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(65, 23);
            this.label23.TabIndex = 12;
            this.label23.Text = "Firmware";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // firmwareInfoLabel
            // 
            this.firmwareInfoLabel.AutoSize = true;
            this.firmwareInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.firmwareInfoLabel.Location = new System.Drawing.Point(74, 212);
            this.firmwareInfoLabel.Name = "firmwareInfoLabel";
            this.firmwareInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.firmwareInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.firmwareInfoLabel.TabIndex = 13;
            this.firmwareInfoLabel.Text = "-";
            this.firmwareInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label24.Location = new System.Drawing.Point(3, 51);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(65, 23);
            this.label24.TabIndex = 14;
            this.label24.Text = "Model";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label28.Location = new System.Drawing.Point(3, 74);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(65, 23);
            this.label28.TabIndex = 15;
            this.label28.Text = "Package";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // modelInfoLabel
            // 
            this.modelInfoLabel.AutoSize = true;
            this.modelInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.modelInfoLabel.Location = new System.Drawing.Point(74, 51);
            this.modelInfoLabel.Name = "modelInfoLabel";
            this.modelInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.modelInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.modelInfoLabel.TabIndex = 16;
            this.modelInfoLabel.Text = "-";
            this.modelInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // packageTypeInfoLabel
            // 
            this.packageTypeInfoLabel.AutoSize = true;
            this.packageTypeInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.packageTypeInfoLabel.Location = new System.Drawing.Point(74, 74);
            this.packageTypeInfoLabel.Name = "packageTypeInfoLabel";
            this.packageTypeInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.packageTypeInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.packageTypeInfoLabel.TabIndex = 17;
            this.packageTypeInfoLabel.Text = "-";
            this.packageTypeInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label29.Location = new System.Drawing.Point(3, 97);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(65, 23);
            this.label29.TabIndex = 18;
            this.label29.Text = "Config";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // configInfoLabel
            // 
            this.configInfoLabel.AutoSize = true;
            this.configInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.configInfoLabel.Location = new System.Drawing.Point(74, 97);
            this.configInfoLabel.Name = "configInfoLabel";
            this.configInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.configInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.configInfoLabel.TabIndex = 19;
            this.configInfoLabel.Text = "-";
            this.configInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelAgesa
            // 
            this.labelAgesa.AutoSize = true;
            this.labelAgesa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelAgesa.Location = new System.Drawing.Point(3, 189);
            this.labelAgesa.Name = "labelAgesa";
            this.labelAgesa.Padding = new System.Windows.Forms.Padding(0, 5, 5, 5);
            this.labelAgesa.Size = new System.Drawing.Size(65, 23);
            this.labelAgesa.TabIndex = 22;
            this.labelAgesa.Text = "AGESA";
            this.labelAgesa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // agesaInfoLabel
            // 
            this.agesaInfoLabel.AutoEllipsis = true;
            this.agesaInfoLabel.AutoSize = true;
            this.agesaInfoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.agesaInfoLabel.Location = new System.Drawing.Point(74, 189);
            this.agesaInfoLabel.Name = "agesaInfoLabel";
            this.agesaInfoLabel.Padding = new System.Windows.Forms.Padding(5);
            this.agesaInfoLabel.Size = new System.Drawing.Size(363, 23);
            this.agesaInfoLabel.TabIndex = 23;
            this.agesaInfoLabel.Text = "-";
            this.agesaInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabPageSettings
            // 
            this.tabPageSettings.Controls.Add(this.checkBoxShowFusedOffCores);
            this.tabPageSettings.Controls.Add(this.comboBoxDefaultTab);
            this.tabPageSettings.Controls.Add(this.labelDefaultTab);
            this.tabPageSettings.Controls.Add(this.buttonDiscardSettings);
            this.tabPageSettings.Controls.Add(this.buttonSaveSettings);
            this.tabPageSettings.Controls.Add(this.numericUpDownMaxVoltage);
            this.tabPageSettings.Controls.Add(this.labelMaxVoltage);
            this.tabPageSettings.Controls.Add(this.checkBoxStartupAllUsers);
            this.tabPageSettings.Controls.Add(this.checkBoxApplyCOStartup);
            this.tabPageSettings.Controls.Add(this.comboBoxDriverNotifications);
            this.tabPageSettings.Controls.Add(this.labelDriverNotifications);
            this.tabPageSettings.Controls.Add(this.checkBoxAutoUninstallDriver);
            this.tabPageSettings.Location = new System.Drawing.Point(4, 40);
            this.tabPageSettings.Name = "tabPageSettings";
            this.tabPageSettings.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSettings.Size = new System.Drawing.Size(451, 334);
            this.tabPageSettings.TabIndex = 10;
            this.tabPageSettings.Text = "Settings";
            this.tabPageSettings.UseVisualStyleBackColor = true;
            // 
            // checkBoxShowFusedOffCores
            // 
            this.checkBoxShowFusedOffCores.AutoSize = true;
            this.checkBoxShowFusedOffCores.Location = new System.Drawing.Point(9, 184);
            this.checkBoxShowFusedOffCores.Name = "checkBoxShowFusedOffCores";
            this.checkBoxShowFusedOffCores.Size = new System.Drawing.Size(218, 17);
            this.checkBoxShowFusedOffCores.TabIndex = 10;
            this.checkBoxShowFusedOffCores.Text = "Offer fused off cores in core control (test)";
            this.checkBoxShowFusedOffCores.UseVisualStyleBackColor = true;
            this.checkBoxShowFusedOffCores.CheckedChanged += new System.EventHandler(this.SettingsControl_Changed);
            // 
            // comboBoxDefaultTab
            // 
            this.comboBoxDefaultTab.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDefaultTab.FormattingEnabled = true;
            this.comboBoxDefaultTab.Location = new System.Drawing.Point(160, 151);
            this.comboBoxDefaultTab.Name = "comboBoxDefaultTab";
            this.comboBoxDefaultTab.Size = new System.Drawing.Size(120, 21);
            this.comboBoxDefaultTab.TabIndex = 7;
            this.comboBoxDefaultTab.SelectedIndexChanged += new System.EventHandler(this.SettingsControl_Changed);
            // 
            // labelDefaultTab
            // 
            this.labelDefaultTab.AutoSize = true;
            this.labelDefaultTab.Location = new System.Drawing.Point(9, 154);
            this.labelDefaultTab.Name = "labelDefaultTab";
            this.labelDefaultTab.Size = new System.Drawing.Size(59, 13);
            this.labelDefaultTab.TabIndex = 7;
            this.labelDefaultTab.Text = "Default tab";
            // 
            // buttonDiscardSettings
            // 
            this.buttonDiscardSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDiscardSettings.Enabled = false;
            this.buttonDiscardSettings.Location = new System.Drawing.Point(276, 303);
            this.buttonDiscardSettings.Name = "buttonDiscardSettings";
            this.buttonDiscardSettings.Size = new System.Drawing.Size(80, 25);
            this.buttonDiscardSettings.TabIndex = 8;
            this.buttonDiscardSettings.Text = "Discard";
            this.buttonDiscardSettings.UseVisualStyleBackColor = true;
            this.buttonDiscardSettings.Click += new System.EventHandler(this.ButtonDiscardSettings_Click);
            // 
            // buttonSaveSettings
            // 
            this.buttonSaveSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSaveSettings.Enabled = false;
            this.buttonSaveSettings.Location = new System.Drawing.Point(362, 303);
            this.buttonSaveSettings.Name = "buttonSaveSettings";
            this.buttonSaveSettings.Size = new System.Drawing.Size(80, 25);
            this.buttonSaveSettings.TabIndex = 9;
            this.buttonSaveSettings.Text = "Save";
            this.buttonSaveSettings.UseVisualStyleBackColor = true;
            this.buttonSaveSettings.Click += new System.EventHandler(this.ButtonSaveSettings_Click);
            // 
            // numericUpDownMaxVoltage
            // 
            this.numericUpDownMaxVoltage.DecimalPlaces = 3;
            this.numericUpDownMaxVoltage.Increment = new decimal(new int[] {
            5,
            0,
            0,
            196608});
            this.numericUpDownMaxVoltage.Location = new System.Drawing.Point(160, 121);
            this.numericUpDownMaxVoltage.Maximum = new decimal(new int[] {
            1550,
            0,
            0,
            196608});
            this.numericUpDownMaxVoltage.Minimum = new decimal(new int[] {
            800,
            0,
            0,
            196608});
            this.numericUpDownMaxVoltage.Name = "numericUpDownMaxVoltage";
            this.numericUpDownMaxVoltage.Size = new System.Drawing.Size(70, 20);
            this.numericUpDownMaxVoltage.TabIndex = 6;
            this.numericUpDownMaxVoltage.Value = new decimal(new int[] {
            1350,
            0,
            0,
            196608});
            this.numericUpDownMaxVoltage.ValueChanged += new System.EventHandler(this.NumericUpDownMaxVoltage_ValueChanged);
            // 
            // labelMaxVoltage
            // 
            this.labelMaxVoltage.AutoSize = true;
            this.labelMaxVoltage.Location = new System.Drawing.Point(9, 124);
            this.labelMaxVoltage.Name = "labelMaxVoltage";
            this.labelMaxVoltage.Size = new System.Drawing.Size(134, 13);
            this.labelMaxVoltage.TabIndex = 5;
            this.labelMaxVoltage.Text = "Manual OC voltage limit (V)";
            // 
            // checkBoxStartupAllUsers
            // 
            this.checkBoxStartupAllUsers.AutoSize = true;
            this.checkBoxStartupAllUsers.Enabled = false;
            this.checkBoxStartupAllUsers.Location = new System.Drawing.Point(27, 89);
            this.checkBoxStartupAllUsers.Name = "checkBoxStartupAllUsers";
            this.checkBoxStartupAllUsers.Size = new System.Drawing.Size(172, 17);
            this.checkBoxStartupAllUsers.TabIndex = 4;
            this.checkBoxStartupAllUsers.Text = "For all users (runs as SYSTEM)";
            this.checkBoxStartupAllUsers.UseVisualStyleBackColor = true;
            this.checkBoxStartupAllUsers.Click += new System.EventHandler(this.CheckBoxStartupAllUsers_Click);
            // 
            // checkBoxApplyCOStartup
            // 
            this.checkBoxApplyCOStartup.AutoSize = true;
            this.checkBoxApplyCOStartup.Location = new System.Drawing.Point(9, 66);
            this.checkBoxApplyCOStartup.Name = "checkBoxApplyCOStartup";
            this.checkBoxApplyCOStartup.Size = new System.Drawing.Size(214, 17);
            this.checkBoxApplyCOStartup.TabIndex = 3;
            this.checkBoxApplyCOStartup.Text = "Apply saved profile at logon and resume";
            this.checkBoxApplyCOStartup.UseVisualStyleBackColor = true;
            this.checkBoxApplyCOStartup.Click += new System.EventHandler(this.CheckBoxApplyCOStartup_CheckedChanged);
            // 
            // comboBoxDriverNotifications
            // 
            this.comboBoxDriverNotifications.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDriverNotifications.FormattingEnabled = true;
            this.comboBoxDriverNotifications.Location = new System.Drawing.Point(110, 32);
            this.comboBoxDriverNotifications.Name = "comboBoxDriverNotifications";
            this.comboBoxDriverNotifications.Size = new System.Drawing.Size(120, 21);
            this.comboBoxDriverNotifications.TabIndex = 2;
            this.comboBoxDriverNotifications.SelectedIndexChanged += new System.EventHandler(this.ComboBoxDriverNotifications_SelectedIndexChanged);
            // 
            // labelDriverNotifications
            // 
            this.labelDriverNotifications.AutoSize = true;
            this.labelDriverNotifications.Location = new System.Drawing.Point(27, 35);
            this.labelDriverNotifications.Name = "labelDriverNotifications";
            this.labelDriverNotifications.Size = new System.Drawing.Size(65, 13);
            this.labelDriverNotifications.TabIndex = 1;
            this.labelDriverNotifications.Text = "Notifications";
            // 
            // checkBoxAutoUninstallDriver
            // 
            this.checkBoxAutoUninstallDriver.AutoSize = true;
            this.checkBoxAutoUninstallDriver.Location = new System.Drawing.Point(9, 9);
            this.checkBoxAutoUninstallDriver.Name = "checkBoxAutoUninstallDriver";
            this.checkBoxAutoUninstallDriver.Size = new System.Drawing.Size(178, 17);
            this.checkBoxAutoUninstallDriver.TabIndex = 0;
            this.checkBoxAutoUninstallDriver.Text = "Remove inpoutx64 driver on exit";
            this.checkBoxAutoUninstallDriver.UseVisualStyleBackColor = true;
            this.checkBoxAutoUninstallDriver.CheckedChanged += new System.EventHandler(this.CheckBoxAutoUninstallDriver_CheckedChanged);
            // 
            // tableLayoutPanel11
            // 
            this.tableLayoutPanel11.ColumnCount = 1;
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel11.Controls.Add(this.textBoxResult, 0, 0);
            this.tableLayoutPanel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel11.Location = new System.Drawing.Point(0, 5);
            this.tableLayoutPanel11.Name = "tableLayoutPanel11";
            this.tableLayoutPanel11.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.tableLayoutPanel11.RowCount = 2;
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel11.Size = new System.Drawing.Size(292, 378);
            this.tableLayoutPanel11.TabIndex = 5;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(766, 410);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.statusStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "``";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SettingsForm_FormClosed);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPageCPU.ResumeLayout(false);
            this.tabPageCPU.PerformLayout();
            this.groupBoxCoreControl.ResumeLayout(false);
            this.groupBoxCoreControl.PerformLayout();
            this.panelX3D.ResumeLayout(false);
            this.panelManualCoreControl.ResumeLayout(false);
            this.panelManualCoreControl.PerformLayout();
            this.tableLayoutPanel15.ResumeLayout(false);
            this.tableLayoutPanel15.PerformLayout();
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            this.tabPageSmu.ResumeLayout(false);
            this.tabPageSmu.PerformLayout();
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textBoxCMD)).EndInit();
            this.tabPagePci.ResumeLayout(false);
            this.tabPagePci.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tabPageMsr.ResumeLayout(false);
            this.tabPageMsr.PerformLayout();
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel9.PerformLayout();
            this.tabPageCPUID.ResumeLayout(false);
            this.tabPageCPUID.PerformLayout();
            this.tableLayoutPanel10.ResumeLayout(false);
            this.tableLayoutPanel10.PerformLayout();
            this.tabPagePbo.ResumeLayout(false);
            this.tableLayoutPanel12.ResumeLayout(false);
            this.tableLayoutPanel12.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPpt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTdc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownEdc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownScalar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFmax)).EndInit();
            this.flowLayoutPanelPboActions.ResumeLayout(false);
            this.tabPageCS.ResumeLayout(false);
            this.tableLayoutPanel16.ResumeLayout(false);
            this.tableLayoutPanel16.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cs_min_high)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_min_med)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_min_low)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_low_low)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_low_med)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_low_high)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_med_low)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_med_med)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_med_high)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_high_low)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_high_med)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_high_high)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_max_low)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_max_med)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cs_max_high)).EndInit();
            this.tableLayoutPanelCsActions.ResumeLayout(false);
            this.tabPageWmi.ResumeLayout(false);
            this.tableLayoutPanel13.ResumeLayout(false);
            this.tableLayoutPanel13.PerformLayout();
            this.tabPagePstates.ResumeLayout(false);
            this.tabPagePstates.PerformLayout();
            this.tableLayoutPanelBclkInfo.ResumeLayout(false);
            this.tableLayoutPanelBclkInfo.PerformLayout();
            this.tableLayoutPanelBclkNotice.ResumeLayout(false);
            this.tableLayoutPanelBclkNotice.PerformLayout();
            this.tableLayoutPanelBclkDetails.ResumeLayout(false);
            this.tableLayoutPanelBclkDetails.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBclk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pstateDid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pstateFid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pstateVid)).EndInit();
            this.tabPageInfo.ResumeLayout(false);
            this.tabPageInfo.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tabPageSettings.ResumeLayout(false);
            this.tabPageSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxVoltage)).EndInit();
            this.tableLayoutPanel11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelCMDAddress;
        private System.Windows.Forms.Label labelRSP;
        private System.Windows.Forms.TextBox textBoxCMDAddress;
        private System.Windows.Forms.TextBox textBoxRSPAddress;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel labelStatus;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label labelARG0;
        private System.Windows.Forms.TextBox textBoxARG0;
        private System.Windows.Forms.Label labelCMD;
        private System.Windows.Forms.Label labelARGAddress;
        private System.Windows.Forms.TextBox textBoxARGAddress;
        private System.Windows.Forms.Button buttonApply;
        private System.Windows.Forms.Button buttonDefaults;
        private System.Windows.Forms.Button buttonProbe;
        private System.Windows.Forms.TabPage tabPageSmu;
        private System.Windows.Forms.TabPage tabPagePci;
        private System.Windows.Forms.TabPage tabPageInfo;
        private System.Windows.Forms.TabPage tabPageSettings;
        private System.Windows.Forms.CheckBox checkBoxAutoUninstallDriver;
        private System.Windows.Forms.CheckBox checkBoxShowFusedOffCores;
        private System.Windows.Forms.Label labelDriverNotifications;
        private System.Windows.Forms.ComboBox comboBoxDriverNotifications;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label labelInfoCpu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label smuInfoLabel;
        private System.Windows.Forms.Label biosInfoLabel;
        private System.Windows.Forms.Label labelAgesa;
        private System.Windows.Forms.Label agesaInfoLabel;
        private System.Windows.Forms.Label mbVendorInfoLabel;
        private System.Windows.Forms.Label cpuInfoLabel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label mbModelInfoLabel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxPciAddress;
        private System.Windows.Forms.Button buttonPciRead;
        private System.Windows.Forms.RichTextBox textBoxResult;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label cpuIdLabel;
        private System.Windows.Forms.Button buttonPciWrite;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxPciValue;
        private System.Windows.Forms.Button buttonExport;
        private System.Windows.Forms.CheckBox checkBoxReportScan;
        private ZenStatesDebugTool.HiddenHeaderTabControl tabControl1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox pstateIdBox;
        private System.Windows.Forms.TextBox pstateFrequency;
        private System.Windows.Forms.Label labelPstateVid;
        private System.Windows.Forms.NumericUpDown pstateVid;
        private System.Windows.Forms.NumericUpDown pstateDid;
        private System.Windows.Forms.TabPage tabPagePstates;
        private Label label12;
        private Label label13;
        private TextBox textBoxPciStartReg;
        private TextBox textBoxPciEndReg;
        private Button buttonPciScan;
        private TableLayoutPanel tableLayoutPanel6;
        private TableLayoutPanel tableLayoutPanel7;
        private NumericUpDown pstateFid;
        private TabPage tabPageCPU;
        private TableLayoutPanel tableLayoutPanel8;
        private Button buttonApplySC;
        private Button buttonApplyAC;
        private Label label14;
        private Label label16;
        private ComboBox comboBoxCore;
        private Label labelVid;
        private ComboBox comboBoxVid;
        private Label labelVidLimit;
        private Button buttonApplyVid;
        private Label labelMaxVoltage;
        private NumericUpDown numericUpDownMaxVoltage;
        private ComboBox comboBoxACF;
        private ComboBox comboBoxSCF;
        private CheckBox checkBoxOcMode;
        private Button buttonApplyOcMode;
        private Button buttonRefreshCpu;
        private TabPage tabPageMsr;
        private TableLayoutPanel tableLayoutPanel9;
        private Button buttonMsrWrite;
        private Label label15;
        private TextBox textBoxMsrAddress;
        private Button buttonMsrRead;
        private Label label17;
        private TextBox textBoxMsrEdx;
        private Label label18;
        private Label label19;
        private TextBox textBoxMsrStart;
        private TextBox textBoxMsrEnd;
        private Button buttonMsrScan;
        private Label label20;
        private TextBox textBoxMsrEax;
        private TabPage tabPageCPUID;
        private TableLayoutPanel tableLayoutPanel10;
        private Label label21;
        private TextBox textBoxCPUIDAddress;
        private Button buttonCPUIDRead;
        private Label label25;
        private TextBox textBoxCPUIDeax;
        private Label label22;
        private Label label26;
        private TextBox textBoxCPUIDedx;
        private Label label27;
        private TextBox textBoxCPUIDebx;
        private TextBox textBoxCPUIDecx;
        private Button buttonCPUIDScan;
        private TableLayoutPanel tableLayoutPanel11;
        private Button btnPstateWrite;
        private Button btnPstateRead;
        private Label label23;
        private Label firmwareInfoLabel;
        private Label label24;
        private Label label28;
        private Label modelInfoLabel;
        private Label packageTypeInfoLabel;
        private Label label29;
        private Label configInfoLabel;
        private Button buttonPMTable;
        private Button buttonSmuLog;
        private Label label30;
        private ComboBox comboBoxMailboxSelect;
        private NumericUpDown textBoxCMD;
        private TabPage tabPagePbo;
        private Button btnResetCO;
        private TableLayoutPanel tableLayoutPanel12;
        private System.Windows.Forms.TableLayoutPanel flowLayoutPanelPboActions;
        private CheckBox checkBoxProfileLimits;
        private FlowLayoutPanel flowLayoutPanelCcdActions;
        private FlowLayoutPanel flowLayoutPanelCOList;
        private Button buttonGetCO;
        private BindingSource bindingSource1;
        private TabPage tabPageWmi;
        private TableLayoutPanel tableLayoutPanel13;
        private Label label47;
        private ComboBox comboBoxAvailableCommands;
        private ComboBox comboBoxAvailableValues;
        private Label label48;
        private Label label49;
        private TextBox textBoxWmiArgument;
        private Button buttonWmiCmdSend;
        private Label labelBCLK;
        private Button buttonBCLKApply;
        private Label labelBclkInfo;
        private TableLayoutPanel tableLayoutPanelBclkInfo;
        private TableLayoutPanel tableLayoutPanelBclkNotice;
        private ZenStatesDebugTool.Theming.IconBox iconBoxBclkNotice;
        private TableLayoutPanel tableLayoutPanelBclkDetails;
        private Label labelBclkStrapCaption;
        private Label labelBclkEclkCaption;
        private Label labelBclkRefClkCaption;
        private Label labelBclkCpuCaption;
        private Label labelBclkMemCaption;
        private Label labelBclkStrap;
        private Label labelBclkEclk;
        private Label labelBclkRefClk;
        private Label labelBclkCpu;
        private Label labelBclkMem;
        private NumericUpDown numericUpDownBclk;
        private Label label50;
        private TextBox textBoxCpuid;
        private Button buttonCpuidDecode;
        private Button btnSaveCOProfile;
        private Button btnLoadCOProfile;
        private CheckBox checkBoxApplyCOStartup;
        private CheckBox checkBoxStartupAllUsers;
        private Button buttonSaveSettings;
        private Button buttonDiscardSettings;
        private Label labelDefaultTab;
        private ComboBox comboBoxDefaultTab;
        private Label labelDangerZone;
        private GroupBox groupBoxCoreControl;
        private TableLayoutPanel tableLayoutPanel15;
        private CheckBox checkBox7;
        private CheckBox checkBox6;
        private CheckBox checkBox5;
        private CheckBox checkBox4;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private CheckBox checkBox0;
        private Label labelCore0;
        private Label labelCore15;
        private Label labelCore14;
        private Label labelCore13;
        private Label labelCore12;
        private Label labelCore11;
        private Label labelCore10;
        private Label labelCore9;
        private Label labelCore8;
        private CheckBox checkBox15;
        private CheckBox checkBox14;
        private CheckBox checkBox13;
        private CheckBox checkBox12;
        private CheckBox checkBox11;
        private CheckBox checkBox10;
        private CheckBox checkBox9;
        private CheckBox checkBox8;
        private Label labelCore7;
        private Label labelCore6;
        private Label labelCore5;
        private Label labelCore4;
        private Label labelCore3;
        private Label labelCore2;
        private Label labelCore1;
        private Button buttonApplyCoreMap;
        private Label label67;
        private CheckBox checkBoxSMT;
        private Button button6;
        private Button button5;
        private RadioButton radioButtonX3D;
        private RadioButton radioButtonManualCoreControl;
        private Panel panelManualCoreControl;
        private Panel panelX3D;
        private ToolTip toolTip1;
        private Label label51;
        private NumericUpDown numericUpDownFmax;
        private Label labelPpt;
        private Label labelTdc;
        private Label labelEdc;
        private Label labelScalar;
        private NumericUpDown numericUpDownPpt;
        private NumericUpDown numericUpDownTdc;
        private NumericUpDown numericUpDownEdc;
        private NumericUpDown numericUpDownScalar;
        private Button buttonApplyPbo;
        private Button ButtonPCIRangeMonitor;
        private Label label52;
        private Label label53;
        private Label label54;
        private TextBox textBoxDumpStartAddress;
        private TextBox textBoxDumpEndAddress;
        private TextBox textBoxDumpName;
        private Button buttonDump;
        private TabPage tabPageCS;
        private TableLayoutPanel tableLayoutPanel16;
        private Label label33;
        private Label label32;
        private Label label31;
        private Label label38;
        private Label label37;
        private Label label36;
        private Label label35;
        private Label label34;
        private NumericUpDown cs_min_high;
        private NumericUpDown cs_min_med;
        private NumericUpDown cs_min_low;
        private NumericUpDown cs_low_low;
        private NumericUpDown cs_low_med;
        private NumericUpDown cs_low_high;
        private NumericUpDown cs_med_low;
        private NumericUpDown cs_med_med;
        private NumericUpDown cs_med_high;
        private NumericUpDown cs_high_low;
        private NumericUpDown cs_high_med;
        private NumericUpDown cs_high_high;
        private NumericUpDown cs_max_low;
        private NumericUpDown cs_max_med;
        private NumericUpDown cs_max_high;
        private Button buttonApplyCS;
        private Button buttonRefreshCS;
        private Button buttonResetCS;
        private Button buttonZeroCS;
        private TableLayoutPanel tableLayoutPanelCsActions;
        private Button buttonSaveCSProfile;
        private Button buttonLoadCSProfile;
        private Label labelCsInfo;
    }
}

