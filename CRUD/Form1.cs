namespace CRUD
{
    public partial class Form1 : Form
    {
        // it is a DbContext [EF]
        // Responsible for COMMUNICATION with the DB
        CustomerContext customerDb;

        //list -> To store a collection of the Customers in the memory.
        List<Customer> customerList;

        // purpose: to hold the selected customer id for update operation
        private int _custUpdateId;


        private Customer? updateCust;
        public Form1()
        {
            // instance from CustomerContext
            customerDb = new CustomerContext();
            InitializeComponent();

            //LINQ
            //FROM WHERE SELECT
            ShowCustomers();
        }

        private void ShowCustomers()
        {
            //READ
            // instance from List<Customer> -> empty to put the customers in it
            customerList = customerDb.Customers.Select(c => c).ToList();
            lblresult.Text = "";

            cboCustId.Items.Clear();

            foreach (Customer customer in customerList)
            {
                lblresult.Text += customer.ToString();
                cboCustId.Items.Add(customer.CustomerId);
                cboUpdateById.Items.Add(customer.CustomerId);
            }
        }

        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            float minBudgetSearch = float.Parse(txtMinBudget.Text);

            customerList = customerDb.Customers
                                     .OrderBy(c => c.CustomerName)
                                     .Where(c => c.Budget > minBudgetSearch)
                                     .Select(c => c)
                                     .ToList();

            foreach (Customer customer in customerList)
            {
                lblMinBudgetCustomer.Text += customer.ToString();
            }

        }

        private void btnIdSearch_Click_1(object sender, EventArgs e)
        {
            int custId = int.Parse(txtCustId.Text);

            // NULLABLEABLE REFERENCE TYPE
            Customer? cust = customerDb.Customers.Where(c => c.CustomerId == custId)
                                                 .FirstOrDefault()!;
            if (cust != null)
            {
                lblCustId.Text = cust.ToString();
            }
        }

        //ADD
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Customer addCustomer = new() { CustomerName = txtAddName.Text, Budget = double.Parse(txtAddBudget.Text) };

            try
            {
                customerDb.Customers.Add(addCustomer);
                customerDb.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            ShowCustomers();
        }

        //DELETE
        private void btnDeleteCust_Click(object sender, EventArgs e)
        {
            int custIdToDelete = (int)cboCustId.SelectedItem;

            Customer? custToDelete = customerDb.Customers.Find(custIdToDelete);

            if (custToDelete != null)
            {
                try
                {

                    customerDb.Customers.Remove(custToDelete);
                    customerDb.SaveChanges();
                    ShowCustomers();
                }
                catch (Exception ex)
                {
                    //handel your erorrs!
                }
            }


        }

        //UPDATE
        private void cboUpdateById_SelectedIndexChanged(object sender, EventArgs e)
        {
            _custUpdateId = (int)cboUpdateById.SelectedItem;

            updateCust = customerDb.Customers.Find(_custUpdateId)!;

            if (updateCust != null)
            {
                txtUpdateName.Text = updateCust.CustomerName;
                txtUpdateBudget.Text = updateCust.Budget.ToString();
            }

            //lblUpdateCust.Text = _custUpdateId.ToString();
        }

        private void btnUpdateCust_Click(object sender, EventArgs e)
        {
            if (updateCust != null)
            {
                updateCust.CustomerName = txtUpdateName.Text;
                updateCust.Budget = double.Parse(txtUpdateBudget.Text);

                try
                {
                    customerDb.Customers.Update(updateCust);
                    customerDb.SaveChanges();
                    ShowCustomers();
                }
                catch (Exception ex)
                {
                    //handel your error here
                }
            }
        }
    }
}
