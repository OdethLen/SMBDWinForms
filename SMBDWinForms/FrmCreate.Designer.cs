namespace SMBDWinForms
{
    partial class FrmCreate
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
            txtTitle = new TextBox();
            Title = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtAuthor = new TextBox();
            txtISBN = new TextBox();
            txtPublisher = new TextBox();
            cbxCategory = new ComboBox();
            btnSave = new Button();
            cbxSearchDB = new ComboBox();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTitle.Location = new Point(137, 94);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(163, 29);
            txtTitle.TabIndex = 0;
            txtTitle.TextChanged += textBox1_TextChanged;
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Title.Location = new Point(40, 97);
            Title.Name = "Title";
            Title.Size = new Size(39, 21);
            Title.TabIndex = 1;
            Title.Text = "Title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(40, 140);
            label1.Name = "label1";
            label1.Size = new Size(58, 21);
            label1.TabIndex = 2;
            label1.Text = "Author";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(40, 193);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 3;
            label2.Text = "ISBN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(40, 278);
            label3.Name = "label3";
            label3.Size = new Size(73, 21);
            label3.TabIndex = 4;
            label3.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(40, 233);
            label4.Name = "label4";
            label4.Size = new Size(75, 21);
            label4.TabIndex = 5;
            label4.Text = "Publisher";
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAuthor.Location = new Point(137, 140);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(163, 29);
            txtAuthor.TabIndex = 6;
            txtAuthor.TextChanged += txtAuthor_TextChanged;
            // 
            // txtISBN
            // 
            txtISBN.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtISBN.Location = new Point(137, 185);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(163, 29);
            txtISBN.TabIndex = 7;
            txtISBN.TextChanged += txtISBN_TextChanged;
            // 
            // txtPublisher
            // 
            txtPublisher.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPublisher.Location = new Point(137, 225);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(163, 29);
            txtPublisher.TabIndex = 8;
            txtPublisher.TextChanged += txtPublisher_TextChanged;
            // 
            // cbxCategory
            // 
            cbxCategory.FormattingEnabled = true;
            cbxCategory.Location = new Point(137, 278);
            cbxCategory.Name = "cbxCategory";
            cbxCategory.Size = new Size(163, 23);
            cbxCategory.TabIndex = 9;
            cbxCategory.SelectedIndexChanged += cbxCategory_SelectedIndexChanged;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(149, 333);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 48);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // cbxSearchDB
            // 
            cbxSearchDB.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbxSearchDB.FormattingEnabled = true;
            cbxSearchDB.Location = new Point(40, 33);
            cbxSearchDB.Name = "cbxSearchDB";
            cbxSearchDB.Size = new Size(193, 29);
            cbxSearchDB.TabIndex = 11;
            cbxSearchDB.SelectedIndexChanged += cbxSearchDB_SelectedIndexChanged;
            // 
            // FrmCreate
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 394);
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
            Name = "FrmCreate";
            Text = "FrmCreate";
            Load += FrmCreate_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private Label Title;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtAuthor;
        private TextBox txtISBN;
        private TextBox txtPublisher;
        private ComboBox cbxCategory;
        private Button btnSave;
        private ComboBox cbxSearchDB;
    }
}