using lightweight_Quiz;
using System;
using System.Text.Json;

namespace lightweightQuiz
{
    public partial class Form1 : Form
    {
        private List<QuizQuestion> _questions = new();
        private Button[] _optionButtons = Array.Empty<Button>();
        int questionNumber = 1;
        int score;
        int totalQuestions;
        public Form1()
        {
            InitializeComponent();
        }

        private void checkAnswerEvent(object sender, EventArgs e)
        {
            var senderObject = (Button)sender;
            QuizQuestion currentQuestion = _questions[questionNumber - 1];
            string selectedId = senderObject.Tag?.ToString() ?? string.Empty;
            if (currentQuestion.CorrectOptionIds.Contains(selectedId))
            {
                score++;
            }
            if (questionNumber == totalQuestions)
            {
                int percentage = (int)Math.Round((double)(score * 100) / totalQuestions);

                MessageBox.Show(
                    "Quiz ist zu Ende!" + Environment.NewLine +
                    "Du hast " + score + " Fragen richtig beantwortet." + Environment.NewLine +
                    "Deine Prozentzahl: " + percentage + "%" + Environment.NewLine +
                    "Klicke OK, um die Lösungen zu sehen."
                );

                string summary = string.Join(
                    Environment.NewLine,
                    _questions.Select(q => q.Question + ": " + string.Join(", ",
                        q.Options.Where(o => q.CorrectOptionIds.Contains(o.Id)).Select(o => o.Text)))
                );
                MessageBox.Show(summary, "Lösungen");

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
            QuizQuestion q = _questions[qnum - 1];
            lblQuestion.Text = q.Question;
            for (int i = 0; i < _optionButtons.Length; i++)
            {
                if (i < q.Options.Count)
                {
                    _optionButtons[i].Visible = true;
                    _optionButtons[i].Enabled = true;
                    _optionButtons[i].Text = q.Options[i].Text;
                    _optionButtons[i].Tag = q.Options[i].Id;
                }
                else
                {
                    _optionButtons[i].Visible = false;
                    _optionButtons[i].Enabled = false;
                    _optionButtons[i].Tag = null;
                }
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            returnToStart();
        }

        private void returnToStart()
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
            }
            else
            {
                this.BackColor = Color.White;
                foreach (Control c in this.Controls)
                {
                    c.BackColor = Color.White;
                }
            }

            string jsonPath = Path.Combine(AppContext.BaseDirectory, "questions.json");
            if (!File.Exists(jsonPath))
            {
                MessageBox.Show($"Could not find file at:\n{jsonPath}", "Missing File");
                returnToStart();
                return;
            }

            string jsonText = File.ReadAllText(jsonPath);
            QuizData? data;
            try
            {
                data = JsonSerializer.Deserialize<QuizData>(jsonText);
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"questions.json is not valid:\n{ex.Message}", "Invalid File");
                returnToStart();
                return;
            }

            if (data == null || data.Questions.Count == 0)
            {
                MessageBox.Show("questions.json contains no questions.", "Invalid File");
                returnToStart();
                return;
            }

            _questions = data.Questions;
            totalQuestions = _questions.Count;
            _optionButtons = new[] { btnA, btnB, btnC };
            askQuestion(questionNumber);
        }
    }
}
