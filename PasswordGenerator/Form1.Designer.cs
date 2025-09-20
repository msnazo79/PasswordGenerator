namespace PasswordGenerator
{
    partial class Form1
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
            this.chkSymbols = new System.Windows.Forms.CheckBox();
            this.txtSymbols = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNumbers = new System.Windows.Forms.TextBox();
            this.chkNumbers = new System.Windows.Forms.CheckBox();
            this.txtLower = new System.Windows.Forms.TextBox();
            this.chkLower = new System.Windows.Forms.CheckBox();
            this.txtUpper = new System.Windows.Forms.TextBox();
            this.chkUpper = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // chkSymbols
            // 
            this.chkSymbols.AutoSize = true;
            this.chkSymbols.Checked = true;
            this.chkSymbols.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSymbols.Location = new System.Drawing.Point(125, 51);
            this.chkSymbols.Name = "chkSymbols";
            this.chkSymbols.Size = new System.Drawing.Size(67, 17);
            this.chkSymbols.TabIndex = 0;
            this.chkSymbols.Text = "!@#$%^";
            this.chkSymbols.UseVisualStyleBackColor = true;
            // 
            // txtSymbols
            // 
            this.txtSymbols.Location = new System.Drawing.Point(223, 49);
            this.txtSymbols.Name = "txtSymbols";
            this.txtSymbols.Size = new System.Drawing.Size(100, 20);
            this.txtSymbols.TabIndex = 1;
            this.txtSymbols.Text = "1";
            this.txtSymbols.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(137, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Characters";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(243, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Numbers";
            // 
            // txtNumbers
            // 
            this.txtNumbers.Location = new System.Drawing.Point(223, 172);
            this.txtNumbers.Name = "txtNumbers";
            this.txtNumbers.Size = new System.Drawing.Size(100, 20);
            this.txtNumbers.TabIndex = 4;
            this.txtNumbers.Text = "3";
            this.txtNumbers.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkNumbers
            // 
            this.chkNumbers.AutoSize = true;
            this.chkNumbers.Checked = true;
            this.chkNumbers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNumbers.Location = new System.Drawing.Point(125, 174);
            this.chkNumbers.Name = "chkNumbers";
            this.chkNumbers.Size = new System.Drawing.Size(59, 17);
            this.chkNumbers.TabIndex = 3;
            this.chkNumbers.Text = "1234...";
            this.chkNumbers.UseVisualStyleBackColor = true;
            // 
            // txtLower
            // 
            this.txtLower.Location = new System.Drawing.Point(223, 131);
            this.txtLower.Name = "txtLower";
            this.txtLower.Size = new System.Drawing.Size(100, 20);
            this.txtLower.TabIndex = 6;
            this.txtLower.Text = "3";
            this.txtLower.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkLower
            // 
            this.chkLower.AutoSize = true;
            this.chkLower.Checked = true;
            this.chkLower.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLower.Location = new System.Drawing.Point(125, 133);
            this.chkLower.Name = "chkLower";
            this.chkLower.Size = new System.Drawing.Size(59, 17);
            this.chkLower.TabIndex = 5;
            this.chkLower.Text = "abcd...";
            this.chkLower.UseVisualStyleBackColor = true;
            // 
            // txtUpper
            // 
            this.txtUpper.Location = new System.Drawing.Point(223, 89);
            this.txtUpper.Name = "txtUpper";
            this.txtUpper.Size = new System.Drawing.Size(100, 20);
            this.txtUpper.TabIndex = 8;
            this.txtUpper.Text = "3";
            this.txtUpper.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkUpper
            // 
            this.chkUpper.AutoSize = true;
            this.chkUpper.Checked = true;
            this.chkUpper.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUpper.Location = new System.Drawing.Point(125, 91);
            this.chkUpper.Name = "chkUpper";
            this.chkUpper.Size = new System.Drawing.Size(64, 17);
            this.chkUpper.TabIndex = 7;
            this.chkUpper.Text = "ABCD...";
            this.chkUpper.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(78, 228);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(293, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "Generate";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(95, 274);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(259, 20);
            this.txtResult.TabIndex = 10;
            this.txtResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(78, 330);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(293, 23);
            this.btnCopy.TabIndex = 11;
            this.btnCopy.Text = "Copy To Clipboard";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(433, 382);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtUpper);
            this.Controls.Add(this.chkUpper);
            this.Controls.Add(this.txtLower);
            this.Controls.Add(this.chkLower);
            this.Controls.Add(this.txtNumbers);
            this.Controls.Add(this.chkNumbers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSymbols);
            this.Controls.Add(this.chkSymbols);
            this.Name = "Form1";
            this.Text = "Password Generator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkSymbols;
        private System.Windows.Forms.TextBox txtSymbols;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNumbers;
        private System.Windows.Forms.CheckBox chkNumbers;
        private System.Windows.Forms.TextBox txtLower;
        private System.Windows.Forms.CheckBox chkLower;
        private System.Windows.Forms.TextBox txtUpper;
        private System.Windows.Forms.CheckBox chkUpper;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnCopy;
    }
}

