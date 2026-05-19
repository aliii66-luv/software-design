namespace lab6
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
            progressBar1 = new ProgressBar();
            buttonDelete = new Button();
            buttonSearch = new Button();
            label3 = new Label();
            textBoxBookSearch = new TextBox();
            Update = new Button();
            label2 = new Label();
            label1 = new Label();
            textBoxBookTitle = new TextBox();
            textBoxAuthorName = new TextBox();
            buttonAdd = new Button();
            listBox1 = new ListBox();
            btnFetchBooks = new Button();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(525, 85);
            progressBar1.Margin = new Padding(4);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(430, 36);
            progressBar1.TabIndex = 25;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(219, 306);
            buttonDelete.Margin = new Padding(4);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(118, 36);
            buttonDelete.TabIndex = 24;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(400, 50);
            buttonSearch.Margin = new Padding(4);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(118, 36);
            buttonSearch.TabIndex = 23;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 60);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(64, 25);
            label3.TabIndex = 22;
            label3.Text = "Search";
            // 
            // textBoxBookSearch
            // 
            textBoxBookSearch.Location = new Point(179, 52);
            textBoxBookSearch.Margin = new Padding(4);
            textBoxBookSearch.Name = "textBoxBookSearch";
            textBoxBookSearch.PlaceholderText = "BookTitle";
            textBoxBookSearch.Size = new Size(198, 31);
            textBoxBookSearch.TabIndex = 21;
            // 
            // Update
            // 
            Update.Location = new Point(219, 263);
            Update.Margin = new Padding(4);
            Update.Name = "Update";
            Update.Size = new Size(118, 36);
            Update.TabIndex = 20;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 134);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(85, 25);
            label2.TabIndex = 19;
            label2.Text = "BookTitle";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 96);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(131, 25);
            label1.TabIndex = 18;
            label1.Text = "Author's Name";
            // 
            // textBoxBookTitle
            // 
            textBoxBookTitle.Location = new Point(179, 134);
            textBoxBookTitle.Margin = new Padding(4);
            textBoxBookTitle.Name = "textBoxBookTitle";
            textBoxBookTitle.Size = new Size(198, 31);
            textBoxBookTitle.TabIndex = 17;
            // 
            // textBoxAuthorName
            // 
            textBoxAuthorName.Location = new Point(179, 93);
            textBoxAuthorName.Margin = new Padding(4);
            textBoxAuthorName.Name = "textBoxAuthorName";
            textBoxAuthorName.Size = new Size(198, 31);
            textBoxAuthorName.TabIndex = 16;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(219, 175);
            buttonAdd.Margin = new Padding(4);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(118, 36);
            buttonAdd.TabIndex = 15;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(400, 134);
            listBox1.Margin = new Padding(4);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(554, 354);
            listBox1.TabIndex = 14;
            // 
            // btnFetchBooks
            // 
            btnFetchBooks.Location = new Point(219, 219);
            btnFetchBooks.Margin = new Padding(4);
            btnFetchBooks.Name = "btnFetchBooks";
            btnFetchBooks.Size = new Size(118, 36);
            btnFetchBooks.TabIndex = 13;
            btnFetchBooks.Text = "Get Data";
            btnFetchBooks.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1023, 600);
            Controls.Add(progressBar1);
            Controls.Add(buttonDelete);
            Controls.Add(buttonSearch);
            Controls.Add(label3);
            Controls.Add(textBoxBookSearch);
            Controls.Add(Update);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxBookTitle);
            Controls.Add(textBoxAuthorName);
            Controls.Add(buttonAdd);
            Controls.Add(listBox1);
            Controls.Add(btnFetchBooks);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar1;
        private Button buttonDelete;
        private Button buttonSearch;
        private Label label3;
        private TextBox textBoxBookSearch;
        private Button Update;
        private Label label2;
        private Label label1;
        private TextBox textBoxBookTitle;
        private TextBox textBoxAuthorName;
        private Button buttonAdd;
        private ListBox listBox1;
        private Button btnFetchBooks;
    }
}
