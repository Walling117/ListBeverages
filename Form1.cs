namespace ListBeverages
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Stop the grid from making a column for every property in the class
            dgCoffee.AutoGenerateColumns = false;
            dgCoffee.MultiSelect = false; // only select one
            dgCoffee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            //add (Name)
            DataGridViewTextBoxColumn nameColumn = new DataGridViewTextBoxColumn();
            nameColumn.DataPropertyName = "Name";
            nameColumn.HeaderText = "Coffee Name";
            dgCoffee.Columns.Add(nameColumn);

            //add (flavor)
            DataGridViewTextBoxColumn roastColumn = new DataGridViewTextBoxColumn();
            roastColumn.DataPropertyName = "Flavor";
            roastColumn.HeaderText = "Flavor";
            dgCoffee.Columns.Add(roastColumn);


            //point to data
            dgCoffee.DataSource = Data.coffees;
            dgCoffee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        //When user selects a different row, show panel
        private void dgCoffee_SelectionChanged(object sender, EventArgs e)
        {
            if (dgCoffee.SelectedRows.Count > 0)
            {
                panel2.Hide();
                panel1.Visible = true;
                DataGridViewRow selectedRow = dgCoffee.SelectedRows[0];
                //get coffee id
                //int selectedId = int.Parse(selectedRow.Cells["Id"].Value.ToString());
                int selectedId = (dgCoffee.CurrentRow.Index);
                var row = Data.coffees.Find(c => c.Id == selectedId + 1); // Find and get slected coffee

                try 
                {
                    lbBean.Text = row.GetBeanData();
                    lbMetrics.Text = row.GetMetrics();
                    lbInstructions.Text = $"Ingrediants needed:\n{row.GetIngrediants().ToString()}\n\nInstructions:\n{row.Instructions}";
                }
                catch (Exception error){ }


                    
                
            }
        }

        private void dgCoffee_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbRoast.DataSource = Enum.GetValues(typeof(Roast));
            cbGrindSize.DataSource = Enum.GetValues(typeof(GrindSize));
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            dgCoffee.ClearSelection();
            dgCoffee.CurrentCell = null;

            // Hide both panels
            this.ActiveControl = null;
            panel1.Hide();
            panel2.Hide();
        }


        // Add button events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            panel1.Hide(); // hide data
            panel2.Show(); // show add coffee panel
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                //Get roast
                Roast roast = (Roast)Enum.Parse(typeof(Roast), cbRoast.Text);
                //Get ingrediants and convert to array
                string ingrediants = tbIngrediants.Text;
                string[] ingrediantsArray = ingrediants.Split(' ');
                Data.coffees.Add(new Coffee(tbName.Text, float.Parse(tbOunces.Text), bool.Parse(cbCaffine.Text), tbInstructions.Text, tbFlavor.Text, roast, ingrediantsArray));
                //refresh
                dgCoffee.DataSource = null;
                dgCoffee.DataSource = Data.coffees;

                MessageBox.Show("Coffee recipe created!");
                panel2.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show("Are you sure you want to delete this?", "Warning!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    Data.coffees.RemoveAt(dgCoffee.CurrentRow.Index);
                    dgCoffee.DataSource = null;
                    dgCoffee.DataSource = Data.coffees;
                }
            }
            catch (Exception exception) { MessageBox.Show(exception.Message); }

        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            panel1.Hide();
            panel2.Hide();
        }
    }
}
