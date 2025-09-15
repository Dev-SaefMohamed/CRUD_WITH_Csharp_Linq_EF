namespace CRUD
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
            label1 = new Label();
            txtMinBudget = new TextBox();
            btnSearchCustomer = new Button();
            txtAddName = new TextBox();
            txtAddBudget = new TextBox();
            label4 = new Label();
            label5 = new Label();
            btnAddCustomer = new Button();
            lblresult = new Label();
            lblMinBudgetCustomer = new Label();
            label2 = new Label();
            txtCustId = new TextBox();
            btnIdSearch = new Button();
            lblCustId = new Label();
            cboCustId = new ComboBox();
            label3 = new Label();
            btnDeleteCust = new Button();
            label6 = new Label();
            cboUpdateById = new ComboBox();
            btnUpdateCust = new Button();
            label7 = new Label();
            label8 = new Label();
            txtUpdateBudget = new TextBox();
            txtUpdateName = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 48);
            label1.Name = "label1";
            label1.Size = new Size(183, 21);
            label1.TabIndex = 1;
            label1.Text = "Enter a Minimum Budget";
            // 
            // txtMinBudget
            // 
            txtMinBudget.Location = new Point(249, 45);
            txtMinBudget.Name = "txtMinBudget";
            txtMinBudget.Size = new Size(171, 29);
            txtMinBudget.TabIndex = 2;
            // 
            // btnSearchCustomer
            // 
            btnSearchCustomer.Location = new Point(426, 45);
            btnSearchCustomer.Name = "btnSearchCustomer";
            btnSearchCustomer.Size = new Size(94, 29);
            btnSearchCustomer.TabIndex = 3;
            btnSearchCustomer.Text = "Search";
            btnSearchCustomer.UseVisualStyleBackColor = true;
            btnSearchCustomer.Click += btnSearchCustomer_Click;
            // 
            // txtAddName
            // 
            txtAddName.Location = new Point(248, 168);
            txtAddName.Name = "txtAddName";
            txtAddName.Size = new Size(171, 29);
            txtAddName.TabIndex = 10;
            // 
            // txtAddBudget
            // 
            txtAddBudget.Location = new Point(248, 215);
            txtAddBudget.Name = "txtAddBudget";
            txtAddBudget.Size = new Size(171, 29);
            txtAddBudget.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(93, 173);
            label4.Name = "label4";
            label4.Size = new Size(113, 21);
            label4.TabIndex = 12;
            label4.Text = "Enter Ur Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(93, 218);
            label5.Name = "label5";
            label5.Size = new Size(120, 21);
            label5.TabIndex = 13;
            label5.Text = "Enter Ur Budget";
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.Location = new Point(284, 260);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(94, 29);
            btnAddCustomer.TabIndex = 14;
            btnAddCustomer.Text = "Add";
            btnAddCustomer.UseVisualStyleBackColor = true;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // lblresult
            // 
            lblresult.AutoSize = true;
            lblresult.Location = new Point(60, 332);
            lblresult.Name = "lblresult";
            lblresult.Size = new Size(0, 21);
            lblresult.TabIndex = 15;
            // 
            // lblMinBudgetCustomer
            // 
            lblMinBudgetCustomer.AutoSize = true;
            lblMinBudgetCustomer.Location = new Point(60, 89);
            lblMinBudgetCustomer.Name = "lblMinBudgetCustomer";
            lblMinBudgetCustomer.Size = new Size(0, 21);
            lblMinBudgetCustomer.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(633, 52);
            label2.Name = "label2";
            label2.Size = new Size(141, 21);
            label2.TabIndex = 17;
            label2.Text = "Enter Customer ID ";
            // 
            // txtCustId
            // 
            txtCustId.Location = new Point(819, 48);
            txtCustId.Name = "txtCustId";
            txtCustId.Size = new Size(171, 29);
            txtCustId.TabIndex = 18;
            // 
            // btnIdSearch
            // 
            btnIdSearch.Location = new Point(996, 48);
            btnIdSearch.Name = "btnIdSearch";
            btnIdSearch.Size = new Size(94, 29);
            btnIdSearch.TabIndex = 19;
            btnIdSearch.Text = "Search";
            btnIdSearch.UseVisualStyleBackColor = true;
            btnIdSearch.Click += btnIdSearch_Click_1;
            // 
            // lblCustId
            // 
            lblCustId.AutoSize = true;
            lblCustId.Location = new Point(672, 89);
            lblCustId.Name = "lblCustId";
            lblCustId.Size = new Size(0, 21);
            lblCustId.TabIndex = 20;
            // 
            // cboCustId
            // 
            cboCustId.FormattingEnabled = true;
            cboCustId.Location = new Point(819, 155);
            cboCustId.Name = "cboCustId";
            cboCustId.Size = new Size(171, 29);
            cboCustId.TabIndex = 21;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(633, 158);
            label3.Name = "label3";
            label3.Size = new Size(170, 21);
            label3.TabIndex = 22;
            label3.Text = "Delete Customer by ID ";
            // 
            // btnDeleteCust
            // 
            btnDeleteCust.Location = new Point(996, 155);
            btnDeleteCust.Name = "btnDeleteCust";
            btnDeleteCust.Size = new Size(94, 29);
            btnDeleteCust.TabIndex = 23;
            btnDeleteCust.Text = "Delete";
            btnDeleteCust.UseVisualStyleBackColor = true;
            btnDeleteCust.Click += btnDeleteCust_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(618, 263);
            label6.Name = "label6";
            label6.Size = new Size(176, 21);
            label6.TabIndex = 25;
            label6.Text = "Update Customer by ID ";
            // 
            // cboUpdateById
            // 
            cboUpdateById.FormattingEnabled = true;
            cboUpdateById.Location = new Point(816, 260);
            cboUpdateById.Name = "cboUpdateById";
            cboUpdateById.Size = new Size(171, 29);
            cboUpdateById.TabIndex = 24;
            cboUpdateById.SelectedIndexChanged += cboUpdateById_SelectedIndexChanged;
            // 
            // btnUpdateCust
            // 
            btnUpdateCust.Location = new Point(852, 406);
            btnUpdateCust.Name = "btnUpdateCust";
            btnUpdateCust.Size = new Size(94, 29);
            btnUpdateCust.TabIndex = 26;
            btnUpdateCust.Text = "Update";
            btnUpdateCust.UseVisualStyleBackColor = true;
            btnUpdateCust.Click += btnUpdateCust_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(618, 362);
            label7.Name = "label7";
            label7.Size = new Size(131, 21);
            label7.TabIndex = 30;
            label7.Text = "Customer Budget";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(618, 315);
            label8.Name = "label8";
            label8.Size = new Size(117, 21);
            label8.TabIndex = 29;
            label8.Text = "Cutomer Name";
            // 
            // txtUpdateBudget
            // 
            txtUpdateBudget.Location = new Point(816, 359);
            txtUpdateBudget.Name = "txtUpdateBudget";
            txtUpdateBudget.Size = new Size(171, 29);
            txtUpdateBudget.TabIndex = 28;
            // 
            // txtUpdateName
            // 
            txtUpdateName.Location = new Point(816, 312);
            txtUpdateName.Name = "txtUpdateName";
            txtUpdateName.Size = new Size(171, 29);
            txtUpdateName.TabIndex = 27;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1163, 559);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(txtUpdateBudget);
            Controls.Add(txtUpdateName);
            Controls.Add(btnUpdateCust);
            Controls.Add(label6);
            Controls.Add(cboUpdateById);
            Controls.Add(btnDeleteCust);
            Controls.Add(label3);
            Controls.Add(cboCustId);
            Controls.Add(lblCustId);
            Controls.Add(btnIdSearch);
            Controls.Add(txtCustId);
            Controls.Add(label2);
            Controls.Add(lblMinBudgetCustomer);
            Controls.Add(lblresult);
            Controls.Add(btnAddCustomer);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtAddBudget);
            Controls.Add(txtAddName);
            Controls.Add(btnSearchCustomer);
            Controls.Add(txtMinBudget);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private TextBox txtMinBudget;
        private Button btnSearchCustomer;
        private TextBox txtAddName;
        private TextBox txtAddBudget;
        private Label label4;
        private Label label5;
        private Button btnAddCustomer;
        private Label lblresult;
        private Label lblMinBudgetCustomer;
        private Label label2;
        private TextBox txtCustId;
        private Button btnIdSearch;
        private Label lblCustId;
        private ComboBox cboCustId;
        private Label label3;
        private Button btnDeleteCust;
        private Label label6;
        private ComboBox cboUpdateById;
        private Button btnUpdateCust;
        private Label label7;
        private Label label8;
        private TextBox txtUpdateBudget;
        private TextBox txtUpdateName;
    }
}
