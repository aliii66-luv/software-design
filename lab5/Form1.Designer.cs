namespace lab5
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
            label = new Label();
            textBoxBookId = new TextBox();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            buttonAdd = new Button();
            listBox1 = new ListBox();
            buttonRead = new Button();
            label2 = new Label();
            label1 = new Label();
            textBoxBookTitle = new TextBox();
            textBoxAuthorsName = new TextBox();
            SuspendLayout();
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(42, 107);
            label.Margin = new Padding(4, 0, 4, 0);
            label.Name = "label";
            label.Size = new Size(76, 25);
            label.TabIndex = 21;
            label.Text = "Book ID";
            // 
            // textBoxBookId
            // 
            textBoxBookId.Location = new Point(180, 107);
            textBoxBookId.Margin = new Padding(4);
            textBoxBookId.Name = "textBoxBookId";
            textBoxBookId.Size = new Size(234, 31);
            textBoxBookId.TabIndex = 20;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(298, 387);
            buttonDelete.Margin = new Padding(4);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(118, 36);
            buttonDelete.TabIndex = 19;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(298, 344);
            buttonUpdate.Margin = new Padding(4);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(118, 36);
            buttonUpdate.TabIndex = 18;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(298, 256);
            buttonAdd.Margin = new Padding(4);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(118, 36);
            buttonAdd.TabIndex = 17;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(475, 149);
            listBox1.Margin = new Padding(4);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(428, 379);
            listBox1.TabIndex = 16;
            // 
            // buttonRead
            // 
            buttonRead.Location = new Point(298, 300);
            buttonRead.Margin = new Padding(4);
            buttonRead.Name = "buttonRead";
            buttonRead.Size = new Size(118, 36);
            buttonRead.TabIndex = 15;
            buttonRead.Text = "Read";
            buttonRead.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 203);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 14;
            label2.Text = "Book Title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 153);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(127, 25);
            label1.TabIndex = 13;
            label1.Text = "Authors Name";
            // 
            // textBoxBookTitle
            // 
            textBoxBookTitle.Location = new Point(180, 199);
            textBoxBookTitle.Margin = new Padding(4);
            textBoxBookTitle.Name = "textBoxBookTitle";
            textBoxBookTitle.Size = new Size(234, 31);
            textBoxBookTitle.TabIndex = 12;
            // 
            // textBoxAuthorsName
            // 
            textBoxAuthorsName.Location = new Point(180, 149);
            textBoxAuthorsName.Margin = new Padding(4);
            textBoxAuthorsName.Name = "textBoxAuthorsName";
            textBoxAuthorsName.Size = new Size(234, 31);
            textBoxAuthorsName.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(944, 634);
            Controls.Add(label);
            Controls.Add(textBoxBookId);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(listBox1);
            Controls.Add(buttonRead);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxBookTitle);
            Controls.Add(textBoxAuthorsName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label;
        private TextBox textBoxBookId;
        private Button buttonDelete;
        private Button buttonUpdate;
        private Button buttonAdd;
        private ListBox listBox1;
        private Button buttonRead;
        private Label label2;
        private Label label1;
        private TextBox textBoxBookTitle;
        private TextBox textBoxAuthorsName;
    }
}
