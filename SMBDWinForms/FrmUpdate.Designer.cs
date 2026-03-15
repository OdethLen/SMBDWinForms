namespace SMBDWinForms
{
    partial class FrmUpdate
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
            cbxSearchDB = new ComboBox();
            btnSave = new Button();
            cbxCategory = new ComboBox();
            txtPublisher = new TextBox();
            txtISBN = new TextBox();
            txtAuthor = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Title = new Label();
            txtTitle = new TextBox();
            dgvData = new DataGridView();
            btnSearch = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // cbxSearchDB
            // 
            cbxSearchDB.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbxSearchDB.FormattingEnabled = true;
            cbxSearchDB.Location = new Point(38, 41);
            cbxSearchDB.Name = "cbxSearchDB";
            cbxSearchDB.Size = new Size(193, 29);
            cbxSearchDB.TabIndex = 23;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(31, 342);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 48);
            btnSave.TabIndex = 22;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // cbxCategory
            // 
            cbxCategory.FormattingEnabled = true;
            cbxCategory.Location = new Point(162, 285);
            cbxCategory.Name = "cbxCategory";
            cbxCategory.Size = new Size(163, 23);
            cbxCategory.TabIndex = 21;
            cbxCategory.SelectedIndexChanged += cbxCategory_SelectedIndexChanged;
            // 
            // txtPublisher
            // 
            txtPublisher.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPublisher.Location = new Point(162, 232);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(163, 29);
            txtPublisher.TabIndex = 20;
            // 
            // txtISBN
            // 
            txtISBN.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtISBN.Location = new Point(162, 192);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(163, 29);
            txtISBN.TabIndex = 19;
            txtISBN.TextChanged += txtISBN_TextChanged;
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAuthor.Location = new Point(162, 147);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(163, 29);
            txtAuthor.TabIndex = 18;
            txtAuthor.TextChanged += txtAuthor_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(65, 240);
            label4.Name = "label4";
            label4.Size = new Size(75, 21);
            label4.TabIndex = 17;
            label4.Text = "Publisher";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(65, 285);
            label3.Name = "label3";
            label3.Size = new Size(73, 21);
            label3.TabIndex = 16;
            label3.Text = "Category";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(65, 200);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 15;
            label2.Text = "ISBN";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(65, 147);
            label1.Name = "label1";
            label1.Size = new Size(58, 21);
            label1.TabIndex = 14;
            label1.Text = "Author";
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Title.Location = new Point(65, 104);
            Title.Name = "Title";
            Title.Size = new Size(39, 21);
            Title.TabIndex = 13;
            Title.Text = "Title";
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTitle.Location = new Point(162, 101);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(163, 29);
            txtTitle.TabIndex = 12;
            txtTitle.TextChanged += txtTitle_TextChanged;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(356, 53);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(447, 326);
            dgvData.TabIndex = 24;
            dgvData.CellContentClick += dgvData_CellContentClick;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(249, 34);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(85, 38);
            btnSearch.TabIndex = 25;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(218, 342);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(107, 48);
            btnDelete.TabIndex = 26;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // FrmUpdate
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(833, 429);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(dgvData);
            Controls.Add(cbxSearchDB);
            Controls.Add(btnSave);
            Controls.Add(cbxCategory);
            Controls.Add(txtPublisher);
            Controls.Add(txtISBN);
            Controls.Add(txtAuthor);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Title);
            Controls.Add(txtTitle);
            Name = "FrmUpdate";
            Text = "FrmUpdate";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbxSearchDB;
        private Button btnSave;
        private ComboBox cbxCategory;
        private TextBox txtPublisher;
        private TextBox txtISBN;
        private TextBox txtAuthor;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label Title;
        private TextBox txtTitle;
        private DataGridView dgvData;
        private Button btnSearch;
        private Button btnDelete;
    }
}