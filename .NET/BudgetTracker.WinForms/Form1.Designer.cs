// Form1.Designer.cs
namespace BudgetTracker.WinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.gridExpenses = new System.Windows.Forms.DataGridView();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.cbFilterCategory = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.chkFrom = new System.Windows.Forms.CheckBox();
            this.chkTo = new System.Windows.Forms.CheckBox();
            this.chkCat = new System.Windows.Forms.CheckBox();

            this.lblTotal = new System.Windows.Forms.Label();
            this.lblByCategory = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.gridExpenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.SuspendLayout();

            // 
            // gridExpenses
            // 
            this.gridExpenses.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                                    | System.Windows.Forms.AnchorStyles.Right)));
            this.gridExpenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridExpenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridExpenses.Location = new System.Drawing.Point(12, 12);
            this.gridExpenses.MultiSelect = false;
            this.gridExpenses.Name = "gridExpenses";
            this.gridExpenses.ReadOnly = true;
            this.gridExpenses.RowHeadersVisible = false;
            this.gridExpenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridExpenses.Size = new System.Drawing.Size(860, 300);
            this.gridExpenses.TabIndex = 0;

            // ------- Add / Edit row -------
            // dtDate
            this.dtDate.Location = new System.Drawing.Point(12, 325);
            this.dtDate.Name = "dtDate";
            this.dtDate.Size = new System.Drawing.Size(160, 23);
            this.dtDate.TabIndex = 1;

            // cbCategory
            this.cbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategory.Location = new System.Drawing.Point(178, 325);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(140, 23);
            this.cbCategory.TabIndex = 2;

            // txtDescription
            this.txtDescription.Location = new System.Drawing.Point(324, 325);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.PlaceholderText = "Description";
            this.txtDescription.Size = new System.Drawing.Size(240, 23);
            this.txtDescription.TabIndex = 3;

            // numAmount
            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numAmount.Minimum = new decimal(new int[] { 1, 0, 0, 131072 }); // 0.01
            this.numAmount.Location = new System.Drawing.Point(570, 325);
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(100, 23);
            this.numAmount.TabIndex = 4;
            this.numAmount.Value = new decimal(new int[] { 100, 0, 0, 131072 });  // 1.00

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(676, 324);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(60, 25);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;

            // btnUpdate
            this.btnUpdate.Location = new System.Drawing.Point(742, 324);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(60, 25);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(808, 324);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(64, 25);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;

            // ------- Filters row -------
            // chkFrom
            this.chkFrom.AutoSize = true;
            this.chkFrom.Location = new System.Drawing.Point(12, 365);
            this.chkFrom.Name = "chkFrom";
            this.chkFrom.Size = new System.Drawing.Size(55, 19);
            this.chkFrom.TabIndex = 8;
            this.chkFrom.Text = "From";
            this.chkFrom.UseVisualStyleBackColor = true;

            // dtFrom
            this.dtFrom.Location = new System.Drawing.Point(73, 362);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(160, 23);
            this.dtFrom.TabIndex = 9;

            // chkTo
            this.chkTo.AutoSize = true;
            this.chkTo.Location = new System.Drawing.Point(239, 365);
            this.chkTo.Name = "chkTo";
            this.chkTo.Size = new System.Drawing.Size(40, 19);
            this.chkTo.TabIndex = 10;
            this.chkTo.Text = "To";
            this.chkTo.UseVisualStyleBackColor = true;

            // dtTo
            this.dtTo.Location = new System.Drawing.Point(285, 362);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(160, 23);
            this.dtTo.TabIndex = 11;

            // chkCat
            this.chkCat.AutoSize = true;
            this.chkCat.Location = new System.Drawing.Point(451, 365);
            this.chkCat.Name = "chkCat";
            this.chkCat.Size = new System.Drawing.Size(74, 19);
            this.chkCat.TabIndex = 12;
            this.chkCat.Text = "Category";
            this.chkCat.UseVisualStyleBackColor = true;

            // cbFilterCategory
            this.cbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterCategory.Location = new System.Drawing.Point(531, 362);
            this.cbFilterCategory.Name = "cbFilterCategory";
            this.cbFilterCategory.Size = new System.Drawing.Size(140, 23);
            this.cbFilterCategory.TabIndex = 13;

            // btnFilter
            this.btnFilter.Location = new System.Drawing.Point(677, 361);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(60, 25);
            this.btnFilter.TabIndex = 14;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = true;

            // btnClearFilters
            this.btnClearFilters.Location = new System.Drawing.Point(743, 361);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(129, 25);
            this.btnClearFilters.TabIndex = 15;
            this.btnClearFilters.Text = "Clear Filters";
            this.btnClearFilters.UseVisualStyleBackColor = true;

            // ------- Summary -------
            // lblTotal
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left))));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(12, 405);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(86, 15);
            this.lblTotal.TabIndex = 16;
            this.lblTotal.Text = "Total: $0.00";

            // lblByCategory
            this.lblByCategory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left))));
            this.lblByCategory.AutoSize = true;
            this.lblByCategory.Location = new System.Drawing.Point(12, 430);
            this.lblByCategory.Name = "lblByCategory";
            this.lblByCategory.Size = new System.Drawing.Size(88, 15);
            this.lblByCategory.TabIndex = 17;
            this.lblByCategory.Text = "By Category:";

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.Controls.Add(this.gridExpenses);

            this.Controls.Add(this.dtDate);
            this.Controls.Add(this.cbCategory);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.numAmount);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);

            this.Controls.Add(this.chkFrom);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.chkTo);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.chkCat);
            this.Controls.Add(this.cbFilterCategory);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.btnClearFilters);

            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblByCategory);

            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "💸 Budget Tracker";

            ((System.ComponentModel.ISupportInitialize)(this.gridExpenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView gridExpenses;

        private System.Windows.Forms.DateTimePicker dtDate;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.ComboBox cbFilterCategory;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.CheckBox chkFrom;
        private System.Windows.Forms.CheckBox chkTo;
        private System.Windows.Forms.CheckBox chkCat;

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblByCategory;
    }
}
