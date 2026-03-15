namespace SMBDWinForms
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
            btnSearch = new Button();
            cbxSearchDB = new ComboBox();
            dgvData = new DataGridView();
            cbxSearchTable = new ComboBox();
            btnCreate = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(593, 43);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 38);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // cbxSearchDB
            // 
            cbxSearchDB.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbxSearchDB.FormattingEnabled = true;
            cbxSearchDB.Location = new Point(61, 49);
            cbxSearchDB.Name = "cbxSearchDB";
            cbxSearchDB.Size = new Size(193, 29);
            cbxSearchDB.TabIndex = 1;
            cbxSearchDB.SelectedIndexChanged += cbxSearchDB_SelectedIndexChanged;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(61, 119);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(660, 218);
            dgvData.TabIndex = 2;
            dgvData.CellContentClick += dgvData_CellContentClick;
            // 
            // cbxSearchTable
            // 
            cbxSearchTable.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbxSearchTable.FormattingEnabled = true;
            cbxSearchTable.Location = new Point(335, 49);
            cbxSearchTable.Name = "cbxSearchTable";
            cbxSearchTable.Size = new Size(193, 29);
            cbxSearchTable.TabIndex = 4;
            cbxSearchTable.SelectedIndexChanged += cbxSearchTable_SelectedIndexChanged;
            // 
            // btnCreate
            // 
            btnCreate.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreate.Location = new Point(61, 366);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(110, 38);
            btnCreate.TabIndex = 5;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(236, 366);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 38);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(405, 366);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 38);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 472);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnCreate);
            Controls.Add(cbxSearchTable);
            Controls.Add(dgvData);
            Controls.Add(cbxSearchDB);
            Controls.Add(btnSearch);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnSearch;
        private ComboBox cbxSearchDB;
        private DataGridView dgvData;
        private ComboBox cbxSearchTable;
        private Button btnCreate;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
