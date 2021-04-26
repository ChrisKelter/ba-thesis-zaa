namespace WinFormsClient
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.formLoginButton = new System.Windows.Forms.Button();
            this.winAuthLoginButton = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // formLoginButton
            // 
            this.formLoginButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.formLoginButton.Location = new System.Drawing.Point(16, 96);
            this.formLoginButton.Name = "formLoginButton";
            this.formLoginButton.Size = new System.Drawing.Size(1007, 80);
            this.formLoginButton.TabIndex = 0;
            this.formLoginButton.Text = "Login with form";
            this.formLoginButton.UseVisualStyleBackColor = true;
            this.formLoginButton.Click += new System.EventHandler(this.FormLoginButtonClick);
            // 
            // winAuthLoginButton
            // 
            this.winAuthLoginButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.winAuthLoginButton.Location = new System.Drawing.Point(16, 16);
            this.winAuthLoginButton.Name = "winAuthLoginButton";
            this.winAuthLoginButton.Size = new System.Drawing.Size(1007, 80);
            this.winAuthLoginButton.TabIndex = 1;
            this.winAuthLoginButton.Text = "Login with Windows Auth";
            this.winAuthLoginButton.UseVisualStyleBackColor = true;
            this.winAuthLoginButton.Click += new System.EventHandler(this.WinAuthButtonClick);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Info;
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.textBox1.Location = new System.Drawing.Point(16, 268);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(1007, 300);
            this.textBox1.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1039, 584);
            this.Controls.Add(this.formLoginButton);
            this.Controls.Add(this.winAuthLoginButton);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();
        }


        private System.Windows.Forms.TextBox textBox1;

        private System.Windows.Forms.Button winAuthLoginButton;

        private System.Windows.Forms.Button formLoginButton;

        #endregion
    }
}