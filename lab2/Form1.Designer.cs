namespace lab2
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
            txtNumber = new TextBox();
            lblResult = new Label();
            txtArrayInput = new TextBox();
            btnCalculateSum = new Button();
            lblSumResult = new Label();
            lblFib = new Label();
            btnFib = new Button();
            txtFib = new TextBox();
            lblPower = new Label();
            btnPower = new Button();
            txtExponent = new TextBox();
            txtBase = new TextBox();
            SuspendLayout();
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(64, 36);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(183, 31);
            txtNumber.TabIndex = 0;
            txtNumber.Text = "Calculate Factorial";
            txtNumber.TextChanged += txtNumber_TextChanged;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(64, 70);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(63, 25);
            lblResult.TabIndex = 1;
            lblResult.Text = "Result:";
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(68, 150);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(176, 31);
            txtArrayInput.TabIndex = 2;
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(75, 191);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(157, 34);
            btnCalculateSum.TabIndex = 3;
            btnCalculateSum.Text = "Calculate Sum";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click;
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(75, 228);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(52, 25);
            lblSumResult.TabIndex = 4;
            lblSumResult.Text = "Sum:";
            // 
            // lblFib
            // 
            lblFib.AutoSize = true;
            lblFib.Location = new Point(394, 107);
            lblFib.Name = "lblFib";
            lblFib.Size = new Size(63, 25);
            lblFib.TabIndex = 7;
            lblFib.Text = "Result;";
            // 
            // btnFib
            // 
            btnFib.Location = new Point(394, 70);
            btnFib.Name = "btnFib";
            btnFib.Size = new Size(157, 34);
            btnFib.TabIndex = 6;
            btnFib.Text = "Calculate fib";
            btnFib.UseVisualStyleBackColor = true;
            btnFib.Click += btnFib_Click;
            // 
            // txtFib
            // 
            txtFib.Location = new Point(387, 29);
            txtFib.Name = "txtFib";
            txtFib.Size = new Size(176, 31);
            txtFib.TabIndex = 5;
            // 
            // lblPower
            // 
            lblPower.AutoSize = true;
            lblPower.Location = new Point(401, 286);
            lblPower.Name = "lblPower";
            lblPower.Size = new Size(63, 25);
            lblPower.TabIndex = 10;
            lblPower.Text = "Result;";
            // 
            // btnPower
            // 
            btnPower.Location = new Point(401, 249);
            btnPower.Name = "btnPower";
            btnPower.Size = new Size(157, 34);
            btnPower.TabIndex = 9;
            btnPower.Text = "Calculate power";
            btnPower.UseVisualStyleBackColor = true;
            btnPower.Click += btnPower_Click;
            // 
            // txtExponent
            // 
            txtExponent.Location = new Point(394, 208);
            txtExponent.Name = "txtExponent";
            txtExponent.Size = new Size(176, 31);
            txtExponent.TabIndex = 8;
            // 
            // txtBase
            // 
            txtBase.Location = new Point(394, 171);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(176, 31);
            txtBase.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtBase);
            Controls.Add(lblPower);
            Controls.Add(btnPower);
            Controls.Add(txtExponent);
            Controls.Add(lblFib);
            Controls.Add(btnFib);
            Controls.Add(txtFib);
            Controls.Add(lblSumResult);
            Controls.Add(btnCalculateSum);
            Controls.Add(txtArrayInput);
            Controls.Add(lblResult);
            Controls.Add(txtNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumber;
        private Label lblResult;
        private TextBox txtArrayInput;
        private Button btnCalculateSum;
        private Label lblSumResult;
        private Label lblFib;
        private Button btnFib;
        private TextBox txtFib;
        private Label lblPower;
        private Button btnPower;
        private TextBox txtExponent;
        private TextBox txtBase;
    }
}
