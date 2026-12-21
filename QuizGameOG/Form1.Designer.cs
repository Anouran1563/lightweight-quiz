namespace QuizGameOG
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblQuestion = new System.Windows.Forms.Label();
            this.btnC = new System.Windows.Forms.Button();
            this.btnA = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Font = new System.Drawing.Font("Microsoft New Tai Lue", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestion.Location = new System.Drawing.Point(90, 71);
            this.lblQuestion.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(78, 32);
            this.lblQuestion.TabIndex = 16;
            this.lblQuestion.Text = "label1";
            this.lblQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnC
            // 
            this.btnC.Location = new System.Drawing.Point(96, 274);
            this.btnC.Margin = new System.Windows.Forms.Padding(5);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(218, 42);
            this.btnC.TabIndex = 14;
            this.btnC.Tag = "3";
            this.btnC.Text = "button1";
            this.btnC.UseVisualStyleBackColor = true;
            this.btnC.Click += new System.EventHandler(this.checkAnswerEvent);
            // 
            // btnA
            // 
            this.btnA.Location = new System.Drawing.Point(96, 160);
            this.btnA.Margin = new System.Windows.Forms.Padding(5);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(218, 42);
            this.btnA.TabIndex = 13;
            this.btnA.Tag = "1";
            this.btnA.Text = "button1";
            this.btnA.UseVisualStyleBackColor = true;
            this.btnA.Click += new System.EventHandler(this.checkAnswerEvent);
            // 
            // btnB
            // 
            this.btnB.Location = new System.Drawing.Point(96, 217);
            this.btnB.Margin = new System.Windows.Forms.Padding(5);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(218, 42);
            this.btnB.TabIndex = 18;
            this.btnB.Tag = "2";
            this.btnB.Text = "button1";
            this.btnB.UseVisualStyleBackColor = true;
            this.btnB.Click += new System.EventHandler(this.checkAnswerEvent);
            // 
            // btnReturn
            // 
            this.btnReturn.Location = new System.Drawing.Point(246, 405);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(145, 28);
            this.btnReturn.TabIndex = 22;
            this.btnReturn.Text = "Return to Start";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 436);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnB);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.btnC);
            this.Controls.Add(this.btnA);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnReturn;
    }
}

