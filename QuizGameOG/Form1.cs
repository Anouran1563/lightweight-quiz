using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizGameOG
{
    public partial class Form1 : Form
    {
        int correctAnswer;
        int questionNumber = 1;
        int score;
        int percentage;
        int totalQuestions = 5;
        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            askQuestion(questionNumber);
        }
        
        private void checkAnswerEvent(object sender, EventArgs e)
        {
            var senderObject = (Button)sender;
            int btnTag = Convert.ToInt32(senderObject.Tag);
            if (btnTag == correctAnswer)
            {
                score++;
            }
            if (questionNumber == totalQuestions)
            {
                percentage = (int)Math.Round((double)(score * 100) / totalQuestions);

                MessageBox.Show(
                    "Quiz ist zu Ende!" + Environment.NewLine +
                    "Du hast " + score + " Fragen richtig beantwortet." + Environment.NewLine +
                    "Deine Prozentzahl: " + percentage + "%" + Environment.NewLine +
                    "Klicke OK, um die Lösungen zu sehen."
                );

                MessageBox.Show(
                    "Wer malte die Mona Lisa? = B Leonardo da Vinci" + Environment.NewLine +
                    "Was ist das seltenste Mineral? = C Kyawthuit" + Environment.NewLine +
                    "Was kam zuerst? Huhn oder Ei = A Ei" + Environment.NewLine +
                    "Welche Buchstaben nutzt die Geometrie = B Griechische?" + Environment.NewLine +
                    "Was ist das seltenste Material im Universum aus den unteren Antworten? = A Holz"
                );

                score = 0;
                questionNumber = 1;
                askQuestion(questionNumber);
                return;
            }

            questionNumber++;
            askQuestion(questionNumber);
        }
        private void askQuestion(int qnum)
        {
            btnC.Visible = true;
            switch (qnum)
            {
                case 1:
                    lblQuestion.Text = "Wer malte die MonaLisa?";
                    btnA.Text = "Leonardo Davinchi";
                    btnB.Text = "Leonardo Davinci";
                    btnC.Text = "Vincent van Gogh";
                    correctAnswer = 2;
                    break;
                case 2:
                    lblQuestion.Text = "Was ist das seltenste Mineral?";
                    btnA.Text = "Citrin";
                    btnB.Text = "Amethyst";
                    btnC.Text = "Kyawthuit";
                    correctAnswer = 3;
                    break;
                case 3:
                    lblQuestion.Text = "Was kam Zuerst? Huhn oder Ei";
                    btnA.Text = "Ei";
                    btnB.Text = "Huhn";
                    btnC.Visible = false;
                    correctAnswer = 1;
                    break;

                case 4:
                    lblQuestion.Text = "Welche Buchstaben werden in der Geometrie verwendet?";
                    btnA.Text = "Deutsche";
                    btnB.Text = "Griechische";
                    btnC.Text = "Englische";
                    correctAnswer = 2;
                    break;
                case 5:
                    lblQuestion.Text = "Was ist das seltenste Material?";
                    btnA.Text = "Holz";
                    btnB.Text = "Platin";
                    btnC.Text = "Nullitin";
                    correctAnswer = 1;
                    break;
            }
            string[] words = lblQuestion.Text.Split(' ');
            var sb = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(i % 3 == 0 ? "\n" : " ");
                }
                sb.Append(words[i]);
            }
            lblQuestion.Text = sb.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (FormStart.dark)
            {
                this.BackColor = Color.DimGray;
                foreach (Control c in this.Controls)
                {
                    c.BackColor = Color.DimGray;
                }
            }else if (!FormStart.dark)
            {
                this.BackColor = Color.White;
                foreach (Control c in this.Controls)
                {
                    c.BackColor = Color.White;
                }
            }

            //    string jsonPath = Path.Combine(AppContext.BaseDirectory, "questions.json");
            //if (!File.Exists(jsonPath))
            //{
            //    MessageBox.Show($"Could not find file at:\n{jsonPath}", "Missing File");
            //    return;
            //}
            //string jsonText = File.ReadAllText(jsonPath);
        }
    }
}
