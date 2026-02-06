namespace POSAPP5
{
    partial class TableSeating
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.inputPaxSize = new System.Windows.Forms.NumericUpDown();
            this.inputName = new System.Windows.Forms.TextBox();
            this.inputWaitress = new System.Windows.Forms.ComboBox();
            this.employeesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hovSedhepDatabaseDataSet = new POSAPP5.HovSedhepDatabaseDataSet();
            this.label1 = new System.Windows.Forms.Label();
            this.employeesTableAdapter = new POSAPP5.HovSedhepDatabaseDataSetTableAdapters.EmployeesTableAdapter();
            this.fillByIdToolStrip = new System.Windows.Forms.ToolStrip();
            this.idToolStripLabel = new System.Windows.Forms.ToolStripLabel();
            this.idToolStripTextBox = new System.Windows.Forms.ToolStripTextBox();
            this.fillByIdToolStripButton = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.inputPaxSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hovSedhepDatabaseDataSet)).BeginInit();
            this.fillByIdToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(232, 164);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(107, 30);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Cancel Table";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(45, 164);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(107, 30);
            this.btnOk.TabIndex = 14;
            this.btnOk.Text = "Finish Table";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(42, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "Pax Size";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(42, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "Customer Name";
            // 
            // inputPaxSize
            // 
            this.inputPaxSize.Location = new System.Drawing.Point(162, 115);
            this.inputPaxSize.Name = "inputPaxSize";
            this.inputPaxSize.Size = new System.Drawing.Size(177, 20);
            this.inputPaxSize.TabIndex = 11;
            // 
            // inputName
            // 
            this.inputName.Location = new System.Drawing.Point(162, 66);
            this.inputName.Name = "inputName";
            this.inputName.Size = new System.Drawing.Size(177, 20);
            this.inputName.TabIndex = 10;
            // 
            // inputWaitress
            // 
            this.inputWaitress.DataSource = this.employeesBindingSource;
            this.inputWaitress.DisplayMember = "Name";
            this.inputWaitress.FormattingEnabled = true;
            this.inputWaitress.Location = new System.Drawing.Point(162, 22);
            this.inputWaitress.Name = "inputWaitress";
            this.inputWaitress.Size = new System.Drawing.Size(177, 21);
            this.inputWaitress.TabIndex = 9;
            this.inputWaitress.ValueMember = "EmployeeID";
            // 
            // employeesBindingSource
            // 
            this.employeesBindingSource.DataMember = "Employees";
            this.employeesBindingSource.DataSource = this.hovSedhepDatabaseDataSet;
            // 
            // hovSedhepDatabaseDataSet
            // 
            this.hovSedhepDatabaseDataSet.DataSetName = "HovSedhepDatabaseDataSet";
            this.hovSedhepDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(42, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "Waitress";
            // 
            // employeesTableAdapter
            // 
            this.employeesTableAdapter.ClearBeforeFill = true;
            // 
            // fillByIdToolStrip
            // 
            this.fillByIdToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.idToolStripLabel,
            this.idToolStripTextBox,
            this.fillByIdToolStripButton});
            this.fillByIdToolStrip.Location = new System.Drawing.Point(0, 0);
            this.fillByIdToolStrip.Name = "fillByIdToolStrip";
            this.fillByIdToolStrip.Size = new System.Drawing.Size(382, 25);
            this.fillByIdToolStrip.TabIndex = 16;
            this.fillByIdToolStrip.Text = "fillByIdToolStrip";
            // 
            // idToolStripLabel
            // 
            this.idToolStripLabel.Name = "idToolStripLabel";
            this.idToolStripLabel.Size = new System.Drawing.Size(20, 22);
            this.idToolStripLabel.Text = "id:";
            // 
            // idToolStripTextBox
            // 
            this.idToolStripTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.idToolStripTextBox.Name = "idToolStripTextBox";
            this.idToolStripTextBox.Size = new System.Drawing.Size(100, 25);
            // 
            // fillByIdToolStripButton
            // 
            this.fillByIdToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.fillByIdToolStripButton.Name = "fillByIdToolStripButton";
            this.fillByIdToolStripButton.Size = new System.Drawing.Size(49, 22);
            this.fillByIdToolStripButton.Text = "FillById";
            this.fillByIdToolStripButton.Click += new System.EventHandler(this.fillByIdToolStripButton_Click);
            // 
            // TableSeating
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 219);
            this.Controls.Add(this.fillByIdToolStrip);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.inputPaxSize);
            this.Controls.Add(this.inputName);
            this.Controls.Add(this.inputWaitress);
            this.Controls.Add(this.label1);
            this.Name = "TableSeating";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TableSeating";
            this.Load += new System.EventHandler(this.TableSeating_Load);
            ((System.ComponentModel.ISupportInitialize)(this.inputPaxSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hovSedhepDatabaseDataSet)).EndInit();
            this.fillByIdToolStrip.ResumeLayout(false);
            this.fillByIdToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown inputPaxSize;
        private System.Windows.Forms.TextBox inputName;
        private System.Windows.Forms.ComboBox inputWaitress;
        private System.Windows.Forms.Label label1;
        private HovSedhepDatabaseDataSet hovSedhepDatabaseDataSet;
        private System.Windows.Forms.BindingSource employeesBindingSource;
        private HovSedhepDatabaseDataSetTableAdapters.EmployeesTableAdapter employeesTableAdapter;
        private System.Windows.Forms.ToolStrip fillByIdToolStrip;
        private System.Windows.Forms.ToolStripLabel idToolStripLabel;
        private System.Windows.Forms.ToolStripTextBox idToolStripTextBox;
        private System.Windows.Forms.ToolStripButton fillByIdToolStripButton;
    }
}