namespace ListBeverages
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgCoffee = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            label1 = new Label();
            panel1 = new Panel();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            lbBean = new Label();
            lbMetrics = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lbInstructions = new Label();
            panel2 = new Panel();
            btnCreate = new Button();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            cbRoast = new ComboBox();
            cbGrindSize = new ComboBox();
            cbCaffine = new ComboBox();
            tbInstructions = new TextBox();
            label12 = new Label();
            tbIngrediants = new TextBox();
            label11 = new Label();
            tbGrindAmount = new TextBox();
            label10 = new Label();
            tbOrgin = new TextBox();
            label9 = new Label();
            tbTemp = new TextBox();
            label8 = new Label();
            tbOunces = new TextBox();
            label7 = new Label();
            tbFlavor = new TextBox();
            label6 = new Label();
            tbName = new TextBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgCoffee).BeginInit();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dgCoffee
            // 
            dgCoffee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgCoffee.Location = new Point(409, 262);
            dgCoffee.Name = "dgCoffee";
            dgCoffee.Size = new Size(710, 231);
            dgCoffee.TabIndex = 0;
            dgCoffee.CellContentClick += dataGridView1_CellContentClick;
            dgCoffee.DataBindingComplete += dgCoffee_DataBindingComplete;
            dgCoffee.SelectionChanged += dgCoffee_SelectionChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(602, 511);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(105, 55);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(813, 511);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(105, 55);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(673, 176);
            label1.Name = "label1";
            label1.Size = new Size(130, 38);
            label1.TabIndex = 3;
            label1.Text = "Coffee";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(1213, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(403, 813);
            panel1.TabIndex = 4;
            panel1.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Stencil", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(54, 398);
            label4.Name = "label4";
            label4.Size = new Size(276, 42);
            label4.TabIndex = 4;
            label4.Text = "Instructions";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(199, 4);
            label3.Name = "label3";
            label3.Size = new Size(172, 42);
            label3.TabIndex = 3;
            label3.Text = "Metrics";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(32, 4);
            label2.Name = "label2";
            label2.Size = new Size(111, 42);
            label2.TabIndex = 2;
            label2.Text = "Bean";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(lbBean, 0, 0);
            tableLayoutPanel2.Controls.Add(lbMetrics, 1, 0);
            tableLayoutPanel2.Location = new Point(3, 57);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 97.8022F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 2.19780231F));
            tableLayoutPanel2.Size = new Size(387, 340);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // lbBean
            // 
            lbBean.AutoSize = true;
            lbBean.Font = new Font("Stencil", 14.25F);
            lbBean.Location = new Point(3, 0);
            lbBean.Name = "lbBean";
            lbBean.Size = new Size(77, 22);
            lbBean.TabIndex = 0;
            lbBean.Text = "label5";
            // 
            // lbMetrics
            // 
            lbMetrics.AutoSize = true;
            lbMetrics.Font = new Font("Stencil", 14.25F);
            lbMetrics.Location = new Point(196, 0);
            lbMetrics.Name = "lbMetrics";
            lbMetrics.Size = new Size(77, 22);
            lbMetrics.TabIndex = 1;
            lbMetrics.Text = "label6";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 97.80822F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.19178081F));
            tableLayoutPanel1.Controls.Add(lbInstructions, 0, 0);
            tableLayoutPanel1.Location = new Point(6, 442);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 97.80822F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 2.19178081F));
            tableLayoutPanel1.Size = new Size(384, 341);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // lbInstructions
            // 
            lbInstructions.AutoSize = true;
            lbInstructions.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbInstructions.Location = new Point(3, 0);
            lbInstructions.Name = "lbInstructions";
            lbInstructions.Size = new Size(98, 29);
            lbInstructions.TabIndex = 0;
            lbInstructions.Text = "label5";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(btnCreate);
            panel2.Controls.Add(label17);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(cbRoast);
            panel2.Controls.Add(cbGrindSize);
            panel2.Controls.Add(cbCaffine);
            panel2.Controls.Add(tbInstructions);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(tbIngrediants);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(tbGrindAmount);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(tbOrgin);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(tbTemp);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(tbOunces);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(tbFlavor);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(tbName);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(335, 813);
            panel2.TabIndex = 5;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(102, 763);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(75, 21);
            btnCreate.TabIndex = 12;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Stencil", 26.25F, FontStyle.Bold);
            label17.Location = new Point(54, 44);
            label17.Name = "label17";
            label17.Size = new Size(172, 42);
            label17.TabIndex = 23;
            label17.Text = "Metrics";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Stencil", 26.25F, FontStyle.Bold);
            label16.Location = new Point(76, 450);
            label16.Name = "label16";
            label16.Size = new Size(111, 42);
            label16.TabIndex = 22;
            label16.Text = "Bean";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(17, 657);
            label15.Name = "label15";
            label15.Size = new Size(71, 14);
            label15.TabIndex = 21;
            label15.Text = "Grind Size";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(17, 613);
            label14.Name = "label14";
            label14.Size = new Size(44, 14);
            label14.TabIndex = 20;
            label14.Text = "Roast";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(17, 564);
            label13.Name = "label13";
            label13.Size = new Size(61, 14);
            label13.TabIndex = 19;
            label13.Text = "Caffine?";
            // 
            // cbRoast
            // 
            cbRoast.FormattingEnabled = true;
            cbRoast.Location = new Point(139, 606);
            cbRoast.Name = "cbRoast";
            cbRoast.Size = new Size(121, 22);
            cbRoast.TabIndex = 9;
            // 
            // cbGrindSize
            // 
            cbGrindSize.FormattingEnabled = true;
            cbGrindSize.Location = new Point(137, 650);
            cbGrindSize.Name = "cbGrindSize";
            cbGrindSize.Size = new Size(121, 22);
            cbGrindSize.TabIndex = 10;
            // 
            // cbCaffine
            // 
            cbCaffine.AllowDrop = true;
            cbCaffine.FormattingEnabled = true;
            cbCaffine.Items.AddRange(new object[] { "true", "false" });
            cbCaffine.Location = new Point(139, 560);
            cbCaffine.Name = "cbCaffine";
            cbCaffine.Size = new Size(121, 22);
            cbCaffine.TabIndex = 8;
            // 
            // tbInstructions
            // 
            tbInstructions.Location = new Point(126, 397);
            tbInstructions.Name = "tbInstructions";
            tbInstructions.Size = new Size(100, 22);
            tbInstructions.TabIndex = 6;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 399);
            label12.Name = "label12";
            label12.Size = new Size(92, 14);
            label12.TabIndex = 14;
            label12.Text = "Instructions";
            // 
            // tbIngrediants
            // 
            tbIngrediants.Location = new Point(126, 335);
            tbIngrediants.Name = "tbIngrediants";
            tbIngrediants.Size = new Size(100, 22);
            tbIngrediants.TabIndex = 5;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 338);
            label11.Name = "label11";
            label11.Size = new Size(84, 14);
            label11.TabIndex = 12;
            label11.Text = "Ingrediants";
            // 
            // tbGrindAmount
            // 
            tbGrindAmount.Location = new Point(139, 699);
            tbGrindAmount.Name = "tbGrindAmount";
            tbGrindAmount.Size = new Size(100, 22);
            tbGrindAmount.TabIndex = 11;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(19, 702);
            label10.Name = "label10";
            label10.Size = new Size(93, 14);
            label10.TabIndex = 10;
            label10.Text = "Grind amount";
            // 
            // tbOrgin
            // 
            tbOrgin.Location = new Point(139, 511);
            tbOrgin.Name = "tbOrgin";
            tbOrgin.Size = new Size(100, 22);
            tbOrgin.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(19, 514);
            label9.Name = "label9";
            label9.Size = new Size(76, 14);
            label9.TabIndex = 8;
            label9.Text = "Bean Orgin";
            // 
            // tbTemp
            // 
            tbTemp.Location = new Point(126, 289);
            tbTemp.Name = "tbTemp";
            tbTemp.Size = new Size(100, 22);
            tbTemp.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 292);
            label8.Name = "label8";
            label8.Size = new Size(38, 14);
            label8.TabIndex = 6;
            label8.Text = "Temp";
            // 
            // tbOunces
            // 
            tbOunces.Location = new Point(126, 231);
            tbOunces.Name = "tbOunces";
            tbOunces.Size = new Size(100, 22);
            tbOunces.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 233);
            label7.Name = "label7";
            label7.Size = new Size(52, 14);
            label7.TabIndex = 4;
            label7.Text = "Ounces";
            // 
            // tbFlavor
            // 
            tbFlavor.Location = new Point(126, 176);
            tbFlavor.Name = "tbFlavor";
            tbFlavor.Size = new Size(100, 22);
            tbFlavor.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 179);
            label6.Name = "label6";
            label6.Size = new Size(50, 14);
            label6.TabIndex = 2;
            label6.Text = "Flavor";
            // 
            // tbName
            // 
            tbName.Location = new Point(126, 124);
            tbName.Name = "tbName";
            tbName.Size = new Size(100, 22);
            tbName.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 127);
            label5.Name = "label5";
            label5.Size = new Size(38, 14);
            label5.TabIndex = 0;
            label5.Text = "Name";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1616, 813);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dgCoffee);
            DoubleBuffered = true;
            Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Coffee :)";
            Load += Form1_Load;
            Shown += Form1_Shown;
            MouseClick += Form1_MouseClick;
            ((System.ComponentModel.ISupportInitialize)dgCoffee).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgCoffee;
        private Button btnAdd;
        private Button btnDelete;
        private Label label1;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label4;
        private Label label3;
        private Label label2;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lbBean;
        private Label lbMetrics;
        private Label lbInstructions;
        private Panel panel2;
        private Label label5;
        private ComboBox cbRoast;
        private ComboBox cbGrindSize;
        private ComboBox cbCaffine;
        private TextBox tbInstructions;
        private Label label12;
        private TextBox tbIngrediants;
        private Label label11;
        private TextBox tbGrindAmount;
        private Label label10;
        private TextBox tbOrgin;
        private Label label9;
        private TextBox tbTemp;
        private Label label8;
        private TextBox tbOunces;
        private Label label7;
        private TextBox tbFlavor;
        private Label label6;
        private TextBox tbName;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label17;
        private Label label16;
        private Button btnCreate;
    }
}
