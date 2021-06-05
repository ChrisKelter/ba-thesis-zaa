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
            this.id_token = new System.Windows.Forms.TextBox();
            this.idTokenLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.acccess_token = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // formLoginButton
            // 
            this.formLoginButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.formLoginButton.Location = new System.Drawing.Point(27, 184);
            this.formLoginButton.Margin = new System.Windows.Forms.Padding(5);
            this.formLoginButton.Name = "formLoginButton";
            this.formLoginButton.Size = new System.Drawing.Size(1678, 154);
            this.formLoginButton.TabIndex = 0;
            this.formLoginButton.Text = "Login with form";
            this.formLoginButton.UseVisualStyleBackColor = true;
            this.formLoginButton.Click += new System.EventHandler(this.FormLoginButtonClick);
            // 
            // winAuthLoginButton
            // 
            this.winAuthLoginButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.winAuthLoginButton.Location = new System.Drawing.Point(27, 30);
            this.winAuthLoginButton.Margin = new System.Windows.Forms.Padding(5);
            this.winAuthLoginButton.Name = "winAuthLoginButton";
            this.winAuthLoginButton.Size = new System.Drawing.Size(1678, 154);
            this.winAuthLoginButton.TabIndex = 1;
            this.winAuthLoginButton.Text = "Login with Windows Auth";
            this.winAuthLoginButton.UseVisualStyleBackColor = true;
            this.winAuthLoginButton.Click += new System.EventHandler(this.WinAuthButtonClick);
            // 
            // id_token
            // 
            this.id_token.BackColor = System.Drawing.SystemColors.Info;
            this.id_token.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.id_token.Location = new System.Drawing.Point(27, 819);
            this.id_token.Margin = new System.Windows.Forms.Padding(5);
            this.id_token.Multiline = true;
            this.id_token.Name = "id_token";
            this.id_token.ReadOnly = true;
            this.id_token.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.id_token.Size = new System.Drawing.Size(1678, 274);
            this.id_token.TabIndex = 2;
            this.id_token.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // idTokenLabel
            // 
            this.idTokenLabel.AutoSize = true;
            this.idTokenLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.idTokenLabel.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.idTokenLabel.Location = new System.Drawing.Point(27, 781);
            this.idTokenLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.idTokenLabel.Name = "idTokenLabel";
            this.idTokenLabel.Size = new System.Drawing.Size(191, 38);
            this.idTokenLabel.TabIndex = 4;
            this.idTokenLabel.Text = "Identity Token";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(27, 469);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 38);
            this.label1.TabIndex = 6;
            this.label1.Text = "Access Token";
            // 
            // acccess_token
            // 
            this.acccess_token.BackColor = System.Drawing.SystemColors.Info;
            this.acccess_token.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.acccess_token.Location = new System.Drawing.Point(27, 507);
            this.acccess_token.Margin = new System.Windows.Forms.Padding(5);
            this.acccess_token.Multiline = true;
            this.acccess_token.Name = "acccess_token";
            this.acccess_token.ReadOnly = true;
            this.acccess_token.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.acccess_token.Size = new System.Drawing.Size(1678, 274);
            this.acccess_token.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1732, 1123);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.acccess_token);
            this.Controls.Add(this.idTokenLabel);
            this.Controls.Add(this.formLoginButton);
            this.Controls.Add(this.winAuthLoginButton);
            this.Controls.Add(this.id_token);
            this.ImeMode = System.Windows.Forms.ImeMode.On;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(27, 30, 27, 30);
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        private System.Windows.Forms.TextBox id_token;

        private System.Windows.Forms.Button winAuthLoginButton;

        private System.Windows.Forms.Button formLoginButton;

        #endregion

        private System.Windows.Forms.Label idTokenLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox acccess_token;
    }
}