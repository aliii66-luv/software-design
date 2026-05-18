namespace lab3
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
            listBoxBooks = new ListBox();
            btnLoadBooks = new Button();
            SuspendLayout();
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 25;
            listBoxBooks.Location = new Point(340, 50);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(423, 329);
            listBoxBooks.TabIndex = 0;
            // 
            // btnLoadBooks
            // 
            btnLoadBooks.Location = new Point(170, 50);
            btnLoadBooks.Name = "btnLoadBooks";
            btnLoadBooks.Size = new Size(154, 36);
            btnLoadBooks.TabIndex = 1;
            btnLoadBooks.Text = "Load Books";
            btnLoadBooks.UseVisualStyleBackColor = true;
            btnLoadBooks.Click += btnLoadBooks_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoadBooks);
            Controls.Add(listBoxBooks);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxBooks;
        private Button btnLoadBooks;
    }
}
