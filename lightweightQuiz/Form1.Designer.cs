namespace lightweightQuiz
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

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            lblQuestion = new Label();
            btnC = new Button();
            btnA = new Button();
            btnB = new Button();
            btnReturn = new Button();
            SuspendLayout();
            // 
            // lblQuestion
            // 
            lblQuestion.Anchor = AnchorStyles.Top;
            lblQuestion.Font = new Font("Microsoft New Tai Lue", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuestion.Location = new Point(97, 65);
            lblQuestion.Margin = new Padding(6, 0, 6, 0);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(254, 78);
            lblQuestion.TabIndex = 16;
            lblQuestion.Text = "label1";
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnC
            // 
            btnC.Location = new Point(97, 274);
            btnC.Margin = new Padding(6);
            btnC.Name = "btnC";
            btnC.Size = new Size(254, 48);
            btnC.TabIndex = 14;
            btnC.Tag = "3";
            btnC.Text = "button1";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += checkAnswerEvent;
            // 
            // btnA
            // 
            btnA.Location = new Point(97, 160);
            btnA.Margin = new Padding(6);
            btnA.Name = "btnA";
            btnA.Size = new Size(254, 48);
            btnA.TabIndex = 13;
            btnA.Tag = "1";
            btnA.Text = "button1";
            btnA.UseVisualStyleBackColor = true;
            btnA.Click += checkAnswerEvent;
            // 
            // btnB
            // 
            btnB.Location = new Point(97, 217);
            btnB.Margin = new Padding(6);
            btnB.Name = "btnB";
            btnB.Size = new Size(254, 48);
            btnB.TabIndex = 18;
            btnB.Tag = "2";
            btnB.Text = "button1";
            btnB.UseVisualStyleBackColor = true;
            btnB.Click += checkAnswerEvent;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(274, 449);
            btnReturn.Margin = new Padding(4, 3, 4, 3);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(169, 32);
            btnReturn.TabIndex = 22;
            btnReturn.Text = "Return to Start";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 503);
            Controls.Add(btnReturn);
            Controls.Add(btnB);
            Controls.Add(lblQuestion);
            Controls.Add(btnC);
            Controls.Add(btnA);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnReturn;
    }
}
