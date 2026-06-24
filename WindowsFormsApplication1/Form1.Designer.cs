namespace WindowsFormsApplication1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.groupBoxConfig = new System.Windows.Forms.GroupBox();
            this.buttonSetup = new System.Windows.Forms.Button();
            this.numericM = new System.Windows.Forms.NumericUpDown();
            this.labelM = new System.Windows.Forms.Label();
            this.numericN = new System.Windows.Forms.NumericUpDown();
            this.labelN = new System.Windows.Forms.Label();
            this.groupBoxPi = new System.Windows.Forms.GroupBox();
            this.dataGridPi = new System.Windows.Forms.DataGridView();
            this.groupBoxA = new System.Windows.Forms.GroupBox();
            this.dataGridA = new System.Windows.Forms.DataGridView();
            this.groupBoxB = new System.Windows.Forms.GroupBox();
            this.dataGridB = new System.Windows.Forms.DataGridView();
            this.groupBoxO = new System.Windows.Forms.GroupBox();
            this.textBoxO = new System.Windows.Forms.TextBox();
            this.labelOHint = new System.Windows.Forms.Label();
            this.groupBoxAlgo = new System.Windows.Forms.GroupBox();
            this.labelAlgoHint = new System.Windows.Forms.Label();
            this.comboBoxAlgorithm = new System.Windows.Forms.ComboBox();
            this.buttonCompute = new System.Windows.Forms.Button();
            this.groupBoxResult = new System.Windows.Forms.GroupBox();
            this.richTextResult = new System.Windows.Forms.RichTextBox();
            this.panelHeader.SuspendLayout();
            this.groupBoxConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericN)).BeginInit();
            this.groupBoxPi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPi)).BeginInit();
            this.groupBoxA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridA)).BeginInit();
            this.groupBoxB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridB)).BeginInit();
            this.groupBoxO.SuspendLayout();
            this.groupBoxAlgo.SuspendLayout();
            this.groupBoxResult.SuspendLayout();
            this.SuspendLayout();

            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(46)))));
            this.panelHeader.Controls.Add(this.labelSubtitle);
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1152, 68);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);

            this.labelSubtitle.AutoSize = true;
            this.labelSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.labelSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.labelSubtitle.Location = new System.Drawing.Point(22, 46);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(311, 15);
            this.labelSubtitle.TabIndex = 1;
            this.labelSubtitle.Text = "Hidden Markov Model    |    Forward  ·  Backward  ·  Viterbi";
            this.labelSubtitle.Click += new System.EventHandler(this.labelSubtitle_Click);

            this.labelTitle.AutoSize = true;
            this.labelTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(18, 7);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(335, 32);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "HMM Probability Calculator";
            this.labelTitle.Click += new System.EventHandler(this.labelTitle_Click);

            this.groupBoxConfig.BackColor = System.Drawing.Color.White;
            this.groupBoxConfig.Controls.Add(this.buttonSetup);
            this.groupBoxConfig.Controls.Add(this.numericM);
            this.groupBoxConfig.Controls.Add(this.labelM);
            this.groupBoxConfig.Controls.Add(this.numericN);
            this.groupBoxConfig.Controls.Add(this.labelN);
            this.groupBoxConfig.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxConfig.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.groupBoxConfig.Location = new System.Drawing.Point(10, 76);
            this.groupBoxConfig.Name = "groupBoxConfig";
            this.groupBoxConfig.Size = new System.Drawing.Size(562, 62);
            this.groupBoxConfig.TabIndex = 1;
            this.groupBoxConfig.TabStop = false;
            this.groupBoxConfig.Text = " Model Configuration";

            this.buttonSetup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.buttonSetup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSetup.FlatAppearance.BorderSize = 0;
            this.buttonSetup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSetup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.buttonSetup.ForeColor = System.Drawing.Color.White;
            this.buttonSetup.Location = new System.Drawing.Point(366, 18);
            this.buttonSetup.Name = "buttonSetup";
            this.buttonSetup.Size = new System.Drawing.Size(148, 30);
            this.buttonSetup.TabIndex = 4;
            this.buttonSetup.Text = "Setup Matrices";
            this.buttonSetup.UseVisualStyleBackColor = false;
            this.buttonSetup.Click += new System.EventHandler(this.buttonSetup_Click);

            this.numericM.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericM.Location = new System.Drawing.Point(292, 22);
            this.numericM.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericM.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericM.Name = "numericM";
            this.numericM.Size = new System.Drawing.Size(56, 25);
            this.numericM.TabIndex = 3;
            this.numericM.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});

            this.labelM.AutoSize = true;
            this.labelM.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.labelM.Location = new System.Drawing.Point(162, 26);
            this.labelM.Name = "labelM";
            this.labelM.Size = new System.Drawing.Size(101, 15);
            this.labelM.TabIndex = 2;
            this.labelM.Text = "Observations (M):";

            this.numericN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericN.Location = new System.Drawing.Point(90, 22);
            this.numericN.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericN.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericN.Name = "numericN";
            this.numericN.Size = new System.Drawing.Size(56, 25);
            this.numericN.TabIndex = 1;
            this.numericN.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericN.ValueChanged += new System.EventHandler(this.numericN_ValueChanged);

            this.labelN.AutoSize = true;
            this.labelN.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.labelN.Location = new System.Drawing.Point(12, 26);
            this.labelN.Name = "labelN";
            this.labelN.Size = new System.Drawing.Size(61, 15);
            this.labelN.TabIndex = 0;
            this.labelN.Text = "States (N):";

            this.groupBoxPi.BackColor = System.Drawing.Color.White;
            this.groupBoxPi.Controls.Add(this.dataGridPi);
            this.groupBoxPi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxPi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.groupBoxPi.Location = new System.Drawing.Point(10, 148);
            this.groupBoxPi.Name = "groupBoxPi";
            this.groupBoxPi.Size = new System.Drawing.Size(562, 91);
            this.groupBoxPi.TabIndex = 2;
            this.groupBoxPi.TabStop = false;
            this.groupBoxPi.Text = " π  —  Initial State Distribution  [ 1 × N ]";

            this.dataGridPi.AllowUserToAddRows = false;
            this.dataGridPi.AllowUserToDeleteRows = false;
            this.dataGridPi.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(243)))));
            this.dataGridPi.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridPi.BackgroundColor = System.Drawing.Color.White;
            this.dataGridPi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridPi.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridPi.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridPi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridPi.ColumnHeadersHeight = 26;
            this.dataGridPi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridPi.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridPi.EnableHeadersVisualStyles = false;
            this.dataGridPi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.dataGridPi.Location = new System.Drawing.Point(10, 22);
            this.dataGridPi.MultiSelect = false;
            this.dataGridPi.Name = "dataGridPi";
            this.dataGridPi.RowHeadersVisible = false;
            this.dataGridPi.RowTemplate.Height = 30;
            this.dataGridPi.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.dataGridPi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridPi.Size = new System.Drawing.Size(540, 63);
            this.dataGridPi.TabIndex = 0;
            this.dataGridPi.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridPi_CellContentClick);

            this.groupBoxA.BackColor = System.Drawing.Color.White;
            this.groupBoxA.Controls.Add(this.dataGridA);
            this.groupBoxA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.groupBoxA.Location = new System.Drawing.Point(10, 245);
            this.groupBoxA.Name = "groupBoxA";
            this.groupBoxA.Size = new System.Drawing.Size(562, 207);
            this.groupBoxA.TabIndex = 3;
            this.groupBoxA.TabStop = false;
            this.groupBoxA.Text = " A  —  Transition Matrix  [ N × N ]";

            this.dataGridA.AllowUserToAddRows = false;
            this.dataGridA.AllowUserToDeleteRows = false;
            this.dataGridA.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(243)))));
            this.dataGridA.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridA.BackgroundColor = System.Drawing.Color.White;
            this.dataGridA.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridA.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridA.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridA.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridA.ColumnHeadersHeight = 28;
            this.dataGridA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridA.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridA.EnableHeadersVisualStyles = false;
            this.dataGridA.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.dataGridA.Location = new System.Drawing.Point(10, 22);
            this.dataGridA.MultiSelect = false;
            this.dataGridA.Name = "dataGridA";
            this.dataGridA.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridA.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridA.RowHeadersWidth = 44;
            this.dataGridA.RowTemplate.Height = 32;
            this.dataGridA.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridA.Size = new System.Drawing.Size(540, 192);
            this.dataGridA.TabIndex = 0;
            this.dataGridA.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridA_CellContentClick);

            this.groupBoxB.BackColor = System.Drawing.Color.White;
            this.groupBoxB.Controls.Add(this.dataGridB);
            this.groupBoxB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.groupBoxB.Location = new System.Drawing.Point(10, 462);
            this.groupBoxB.Name = "groupBoxB";
            this.groupBoxB.Size = new System.Drawing.Size(562, 222);
            this.groupBoxB.TabIndex = 4;
            this.groupBoxB.TabStop = false;
            this.groupBoxB.Text = " B  —  Emission Matrix  [ N × M ]";

            this.dataGridB.AllowUserToAddRows = false;
            this.dataGridB.AllowUserToDeleteRows = false;
            this.dataGridB.AllowUserToResizeRows = false;
            this.dataGridB.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridB.BackgroundColor = System.Drawing.Color.White;
            this.dataGridB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridB.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridB.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridB.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridB.ColumnHeadersHeight = 28;
            this.dataGridB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridB.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridB.EnableHeadersVisualStyles = false;
            this.dataGridB.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.dataGridB.Location = new System.Drawing.Point(10, 22);
            this.dataGridB.MultiSelect = false;
            this.dataGridB.Name = "dataGridB";
            this.dataGridB.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridB.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridB.RowHeadersWidth = 44;
            this.dataGridB.RowTemplate.Height = 32;
            this.dataGridB.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridB.Size = new System.Drawing.Size(540, 192);
            this.dataGridB.TabIndex = 0;
            this.dataGridB.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridB_CellContentClick);

            this.groupBoxO.BackColor = System.Drawing.Color.White;
            this.groupBoxO.Controls.Add(this.textBoxO);
            this.groupBoxO.Controls.Add(this.labelOHint);
            this.groupBoxO.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.groupBoxO.Location = new System.Drawing.Point(10, 694);
            this.groupBoxO.Name = "groupBoxO";
            this.groupBoxO.Size = new System.Drawing.Size(562, 72);
            this.groupBoxO.TabIndex = 5;
            this.groupBoxO.TabStop = false;
            this.groupBoxO.Text = " O  —  Observation Sequence";

            this.textBoxO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxO.Font = new System.Drawing.Font("Consolas", 11F);
            this.textBoxO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(42)))), ((int)(((byte)(56)))));
            this.textBoxO.Location = new System.Drawing.Point(10, 40);
            this.textBoxO.Name = "textBoxO";
            this.textBoxO.Size = new System.Drawing.Size(540, 25);
            this.textBoxO.TabIndex = 1;
            this.textBoxO.Text = "0,1,0";

            this.labelOHint.AutoSize = true;
            this.labelOHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.labelOHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelOHint.Location = new System.Drawing.Point(12, 20);
            this.labelOHint.Name = "labelOHint";
            this.labelOHint.Size = new System.Drawing.Size(244, 13);
            this.labelOHint.TabIndex = 0;
            this.labelOHint.Text = "Comma-separated 0-indexed integers  (e.g.  0, 1, 0)";

            this.groupBoxAlgo.BackColor = System.Drawing.Color.White;
            this.groupBoxAlgo.Controls.Add(this.labelAlgoHint);
            this.groupBoxAlgo.Controls.Add(this.comboBoxAlgorithm);
            this.groupBoxAlgo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxAlgo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.groupBoxAlgo.Location = new System.Drawing.Point(584, 76);
            this.groupBoxAlgo.Name = "groupBoxAlgo";
            this.groupBoxAlgo.Size = new System.Drawing.Size(556, 195);
            this.groupBoxAlgo.TabIndex = 6;
            this.groupBoxAlgo.TabStop = false;
            this.groupBoxAlgo.Text = " Select Algorithm";

            this.labelAlgoHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.labelAlgoHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelAlgoHint.Location = new System.Drawing.Point(10, 68);
            this.labelAlgoHint.Name = "labelAlgoHint";
            this.labelAlgoHint.Size = new System.Drawing.Size(534, 118);
            this.labelAlgoHint.TabIndex = 1;
            this.labelAlgoHint.Text = "Computes P(O | model) using forward variables α(t, i).\nRecursively sums all paths" +
                " left-to-right through\nthe state space.  Result = P(observation sequence).\n\nInpu" +
                "ts required:  π ,  A ,  B ,  O";

            this.comboBoxAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAlgorithm.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.comboBoxAlgorithm.FormattingEnabled = true;
            this.comboBoxAlgorithm.Items.AddRange(new object[] {
            "Forward",
            "Backward",
            "Viterbi"});
            this.comboBoxAlgorithm.Location = new System.Drawing.Point(10, 28);
            this.comboBoxAlgorithm.Name = "comboBoxAlgorithm";
            this.comboBoxAlgorithm.Size = new System.Drawing.Size(210, 28);
            this.comboBoxAlgorithm.TabIndex = 0;
            this.comboBoxAlgorithm.SelectedIndexChanged += new System.EventHandler(this.comboBoxAlgorithm_SelectedIndexChanged);

            this.buttonCompute.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.buttonCompute.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCompute.FlatAppearance.BorderSize = 0;
            this.buttonCompute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCompute.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.buttonCompute.ForeColor = System.Drawing.Color.White;
            this.buttonCompute.Location = new System.Drawing.Point(584, 281);
            this.buttonCompute.Name = "buttonCompute";
            this.buttonCompute.Size = new System.Drawing.Size(556, 58);
            this.buttonCompute.TabIndex = 7;
            this.buttonCompute.Text = "COMPUTE";
            this.buttonCompute.UseVisualStyleBackColor = false;
            this.buttonCompute.Click += new System.EventHandler(this.buttonCompute_Click);

            this.groupBoxResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(46)))));
            this.groupBoxResult.Controls.Add(this.richTextResult);
            this.groupBoxResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.groupBoxResult.Location = new System.Drawing.Point(584, 349);
            this.groupBoxResult.Name = "groupBoxResult";
            this.groupBoxResult.Size = new System.Drawing.Size(556, 417);
            this.groupBoxResult.TabIndex = 8;
            this.groupBoxResult.TabStop = false;
            this.groupBoxResult.Text = " Result";

            this.richTextResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.richTextResult.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextResult.Font = new System.Drawing.Font("Consolas", 10F);
            this.richTextResult.ForeColor = System.Drawing.Color.White;
            this.richTextResult.Location = new System.Drawing.Point(10, 22);
            this.richTextResult.Name = "richTextResult";
            this.richTextResult.ReadOnly = true;
            this.richTextResult.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richTextResult.Size = new System.Drawing.Size(536, 385);
            this.richTextResult.TabIndex = 0;
            this.richTextResult.Text = "";
            this.richTextResult.TextChanged += new System.EventHandler(this.richTextResult_TextChanged);
 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(1152, 780);
            this.Controls.Add(this.groupBoxResult);
            this.Controls.Add(this.buttonCompute);
            this.Controls.Add(this.groupBoxAlgo);
            this.Controls.Add(this.groupBoxO);
            this.Controls.Add(this.groupBoxB);
            this.Controls.Add(this.groupBoxA);
            this.Controls.Add(this.groupBoxPi);
            this.Controls.Add(this.groupBoxConfig);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "HMM Probability Calculator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.groupBoxConfig.ResumeLayout(false);
            this.groupBoxConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericN)).EndInit();
            this.groupBoxPi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPi)).EndInit();
            this.groupBoxA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridA)).EndInit();
            this.groupBoxB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridB)).EndInit();
            this.groupBoxO.ResumeLayout(false);
            this.groupBoxO.PerformLayout();
            this.groupBoxAlgo.ResumeLayout(false);
            this.groupBoxResult.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.GroupBox groupBoxConfig;
        private System.Windows.Forms.Label labelN;
        private System.Windows.Forms.NumericUpDown numericN;
        private System.Windows.Forms.Label labelM;
        private System.Windows.Forms.NumericUpDown numericM;
        private System.Windows.Forms.Button buttonSetup;
        private System.Windows.Forms.GroupBox groupBoxPi;
        private System.Windows.Forms.DataGridView dataGridPi;
        private System.Windows.Forms.GroupBox groupBoxA;
        private System.Windows.Forms.DataGridView dataGridA;
        private System.Windows.Forms.GroupBox groupBoxB;
        private System.Windows.Forms.DataGridView dataGridB;
        private System.Windows.Forms.GroupBox groupBoxO;
        private System.Windows.Forms.Label labelOHint;
        private System.Windows.Forms.TextBox textBoxO;
        private System.Windows.Forms.GroupBox groupBoxAlgo;
        private System.Windows.Forms.ComboBox comboBoxAlgorithm;
        private System.Windows.Forms.Label labelAlgoHint;
        private System.Windows.Forms.Button buttonCompute;
        private System.Windows.Forms.GroupBox groupBoxResult;
        private System.Windows.Forms.RichTextBox richTextResult;
    }
}