namespace lightweight_quiz
{
    partial class FormStart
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
            this.btnStart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDm = new System.Windows.Forms.Button();
            this.btnLm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.SystemColors.Window;
            this.btnStart.Location = new System.Drawing.Point(87, 101);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(143, 55);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.Window;
            this.btnExit.Location = new System.Drawing.Point(87, 259);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(143, 55);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnDm
            // 
            this.btnDm.BackColor = System.Drawing.SystemColors.Window;
            this.btnDm.Location = new System.Drawing.Point(87, 177);
            this.btnDm.Name = "btnDm";
            this.btnDm.Size = new System.Drawing.Size(143, 55);
            this.btnDm.TabIndex = 2;
            this.btnDm.Text = "Enable dark mode";
            this.btnDm.UseVisualStyleBackColor = false;
            this.btnDm.Click += new System.EventHandler(this.btnDm_Click);
            // 
            // btnLm
            // 
            this.btnLm.BackColor = System.Drawing.SystemColors.Window;
            this.btnLm.Location = new System.Drawing.Point(237, 177);
            this.btnLm.Name = "btnLm";
            this.btnLm.Size = new System.Drawing.Size(117, 55);
            this.btnLm.TabIndex = 3;
            this.btnLm.Text = "Enable light mode";
            this.btnLm.UseVisualStyleBackColor = false;
            this.btnLm.Click += new System.EventHandler(this.btnLm_Click);
            // 
            // FormStart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(394, 436);
            this.Controls.Add(this.btnLm);
            this.Controls.Add(this.btnDm);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnStart);
            this.Name = "FormStart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormStart";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDm;
        private System.Windows.Forms.Button btnLm;
    }
}