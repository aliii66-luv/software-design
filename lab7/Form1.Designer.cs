namespace lab7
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
            buttonImport = new Button();
            buttonSearch = new Button();
            textBoxSearchBox = new TextBox();
            buttonExport = new Button();
            buttonAdd = new Button();
            textBoxAuthorsName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            textBoxBookTitle = new TextBox();
            listBox1 = new ListBox();
            buttonNextPage = new Button();
            buttonPrev = new Button();
            labelPageNumber = new Label();
            SuspendLayout();
            // 
            // buttonImport
            // 
            buttonImport.Location = new Point(71, 511);
            buttonImport.Margin = new Padding(4);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new Size(118, 36);
            buttonImport.TabIndex = 33;
            buttonImport.Text = "Import";
            buttonImport.UseVisualStyleBackColor = true;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(190, 146);
            buttonSearch.Margin = new Padding(4);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(118, 36);
            buttonSearch.TabIndex = 32;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            // 
            // textBoxSearchBox
            // 
            textBoxSearchBox.Location = new Point(4, 146);
            textBoxSearchBox.Margin = new Padding(4);
            textBoxSearchBox.Name = "textBoxSearchBox";
            textBoxSearchBox.PlaceholderText = "Search for Book title";
            textBoxSearchBox.Size = new Size(176, 31);
            textBoxSearchBox.TabIndex = 31;
            // 
            // buttonExport
            // 
            buttonExport.Location = new Point(196, 511);
            buttonExport.Margin = new Padding(4);
            buttonExport.Name = "buttonExport";
            buttonExport.Size = new Size(118, 36);
            buttonExport.TabIndex = 30;
            buttonExport.Text = "Export";
            buttonExport.UseVisualStyleBackColor = true;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(196, 282);
            buttonAdd.Margin = new Padding(4);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(118, 36);
            buttonAdd.TabIndex = 29;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // textBoxAuthorsName
            // 
            textBoxAuthorsName.Location = new Point(136, 203);
            textBoxAuthorsName.Margin = new Padding(4);
            textBoxAuthorsName.Name = "textBoxAuthorsName";
            textBoxAuthorsName.Size = new Size(176, 31);
            textBoxAuthorsName.TabIndex = 28;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(2, 245);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 27;
            label2.Text = "Book Title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 203);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(127, 25);
            label1.TabIndex = 26;
            label1.Text = "Authors Name";
            // 
            // textBoxBookTitle
            // 
            textBoxBookTitle.Location = new Point(136, 241);
            textBoxBookTitle.Margin = new Padding(4);
            textBoxBookTitle.Name = "textBoxBookTitle";
            textBoxBookTitle.Size = new Size(176, 31);
            textBoxBookTitle.TabIndex = 25;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(321, 36);
            listBox1.Margin = new Padding(4);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(665, 529);
            listBox1.TabIndex = 24;
            // 
            // buttonNextPage
            // 
            buttonNextPage.Location = new Point(156, 83);
            buttonNextPage.Margin = new Padding(4);
            buttonNextPage.Name = "buttonNextPage";
            buttonNextPage.Size = new Size(118, 36);
            buttonNextPage.TabIndex = 23;
            buttonNextPage.Text = "Next Page";
            buttonNextPage.UseVisualStyleBackColor = true;
            // 
            // buttonPrev
            // 
            buttonPrev.Location = new Point(14, 83);
            buttonPrev.Margin = new Padding(4);
            buttonPrev.Name = "buttonPrev";
            buttonPrev.Size = new Size(118, 36);
            buttonPrev.TabIndex = 22;
            buttonPrev.Text = "Prev Page";
            buttonPrev.UseVisualStyleBackColor = true;
            // 
            // labelPageNumber
            // 
            labelPageNumber.AutoSize = true;
            labelPageNumber.Location = new Point(17, 32);
            labelPageNumber.Margin = new Padding(4, 0, 4, 0);
            labelPageNumber.Name = "labelPageNumber";
            labelPageNumber.Size = new Size(120, 25);
            labelPageNumber.TabIndex = 21;
            labelPageNumber.Text = "Page Number";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(999, 802);
            Controls.Add(buttonImport);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearchBox);
            Controls.Add(buttonExport);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxAuthorsName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxBookTitle);
            Controls.Add(listBox1);
            Controls.Add(buttonNextPage);
            Controls.Add(buttonPrev);
            Controls.Add(labelPageNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonImport;
        private Button buttonSearch;
        private TextBox textBoxSearchBox;
        private Button buttonExport;
        private Button buttonAdd;
        private TextBox textBoxAuthorsName;
        private Label label2;
        private Label label1;
        private TextBox textBoxBookTitle;
        private ListBox listBox1;
        private Button buttonNextPage;
        private Button buttonPrev;
        private Label labelPageNumber;
    }
}
