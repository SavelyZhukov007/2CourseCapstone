using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace AnkeTester
{
    public class TestQuestion
    {
        public string QuestionText { get; set; } = string.Empty;
        public bool IsMultipleChoice { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public List<int> CorrectAnswers { get; set; } = new List<int>();
    }

    public class SavedTest
    {
        public string Title { get; set; } = "Новый тест";
        public int TimeLimitMinutes { get; set; } = 30;
        public List<TestQuestion> Questions { get; set; } = new List<TestQuestion>();

        public string FileName => $"{SanitizeFileName(Title)}.json";

        private static string SanitizeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Replace(" ", "_");
        }

        public override string ToString() => Title;
    }

    public static class TestStorage
    {
        public static readonly string TestsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tests");

        static TestStorage()
        {
            if (!Directory.Exists(TestsFolder))
                Directory.CreateDirectory(TestsFolder);
        }

        public static List<SavedTest> LoadAllTests()
        {
            var tests = new List<SavedTest>();
            foreach (var file in Directory.GetFiles(TestsFolder, "*.json"))
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var test = JsonSerializer.Deserialize<SavedTest>(json);
                    if (test != null) tests.Add(test);
                }
                catch { }
            }
            return tests;
        }

        public static void SaveTest(SavedTest test, string? oldFileName = null)
        {
            if (oldFileName != null && oldFileName != test.FileName)
            {
                var oldPath = Path.Combine(TestsFolder, oldFileName);
                if (File.Exists(oldPath)) File.Delete(oldPath);
            }
            var path = Path.Combine(TestsFolder, test.FileName);
            var json = JsonSerializer.Serialize(test, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public static void DeleteTest(string fileName)
        {
            var path = Path.Combine(TestsFolder, fileName);
            if (File.Exists(path)) File.Delete(path);
        }
    }

    // ====================== ФОРМА ПРОХОЖДЕНИЯ ТЕСТА ======================
    public partial class tester : Form
    {
        private readonly SavedTest _currentTest;
        private int _currentQuestionIndex = 0;
        private readonly Dictionary<int, List<int>> _userAnswers = new();
        private int _timeLeftSeconds;
        private readonly System.Windows.Forms.Timer _timer = new();

        public tester(SavedTest test)
        {
            _currentTest = test;
            InitializeComponent();
            this.Text = $"AnkeTester — {_currentTest.Title}";
            _timeLeftSeconds = _currentTest.TimeLimitMinutes * 60;
            UpdateTimerLabel();

            _timer.Interval = 1000;
            _timer.Tick += Timer_Tick;
            _timer.Start();

            if (_currentTest.Questions.Count == 0)
            {
                MessageBox.Show("В выбранном тесте нет вопросов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            LoadQuestion(0);
        }

        private void UpdateTimerLabel()
        {
            lblTimer.Text = $"Осталось: {TimeSpan.FromSeconds(_timeLeftSeconds):mm\\:ss}";
            lblTimer.ForeColor = _timeLeftSeconds <= 60 ? Color.DarkRed : Color.Red;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _timeLeftSeconds--;
            UpdateTimerLabel();
            if (_timeLeftSeconds <= 0)
            {
                _timer.Stop();
                MessageBox.Show("Время вышло! Тест будет завершён автоматически.", "Время вышло", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SaveCurrentAnswer();
                ShowResults();
            }
        }

        private void LoadQuestion(int index)
        {
            if (index < 0 || index >= _currentTest.Questions.Count) return;
            _currentQuestionIndex = index;
            var q = _currentTest.Questions[index];

            lblQuestionNumber.Text = $"Вопрос {index + 1} из {_currentTest.Questions.Count}" +
                                     (q.IsMultipleChoice ? "  [несколько правильных]" : "  [один правильный]");
            lblQuestion.Text = q.QuestionText;
            panelAnswers.Controls.Clear();

            var savedAnswers = _userAnswers.ContainsKey(index) ? _userAnswers[index] : new List<int>();

            for (int i = 0; i < q.Options.Count; i++)
            {
                if (q.IsMultipleChoice)
                {
                    var cb = new CheckBox
                    {
                        Text = q.Options[i],
                        Tag = i,
                        AutoSize = false,
                        Size = new Size(590, 28),
                        Location = new Point(10, i * 35 + 5),
                        Checked = savedAnswers.Contains(i),
                        Font = new Font("Segoe UI", 10F)
                    };
                    panelAnswers.Controls.Add(cb);
                }
                else
                {
                    var rb = new RadioButton
                    {
                        Text = q.Options[i],
                        Tag = i,
                        AutoSize = false,
                        Size = new Size(590, 28),
                        Location = new Point(10, i * 35 + 5),
                        Checked = savedAnswers.Contains(i),
                        Font = new Font("Segoe UI", 10F)
                    };
                    panelAnswers.Controls.Add(rb);
                }
            }

            btnPrevious.Enabled = index > 0;
            btnNext.Enabled = index < _currentTest.Questions.Count - 1;
        }

        private void SaveCurrentAnswer()
        {
            var selected = new List<int>();
            foreach (Control c in panelAnswers.Controls)
            {
                if (c is CheckBox cb && cb.Checked) selected.Add((int)cb.Tag!);
                if (c is RadioButton rb && rb.Checked) selected.Add((int)rb.Tag!);
            }
            if (selected.Count > 0)
                _userAnswers[_currentQuestionIndex] = selected;
            else
                _userAnswers.Remove(_currentQuestionIndex);
        }

        private void btnNext_Click(object sender, EventArgs e) { SaveCurrentAnswer(); LoadQuestion(_currentQuestionIndex + 1); }
        private void btnPrevious_Click(object sender, EventArgs e) { SaveCurrentAnswer(); LoadQuestion(_currentQuestionIndex - 1); }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            int unanswered = _currentTest.Questions.Count - _userAnswers.Count;
            if (_userAnswers.ContainsKey(_currentQuestionIndex))
                unanswered = _currentTest.Questions.Count - _userAnswers.Count;

            SaveCurrentAnswer();
            unanswered = _currentTest.Questions.Count - _userAnswers.Count;

            if (unanswered > 0)
            {
                var res = MessageBox.Show(
                    $"Есть {unanswered} вопрос(ов) без ответа. Завершить тест?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res != DialogResult.Yes) return;
            }

            _timer.Stop();
            ShowResults();
        }

        private void ShowResults()
        {
            int correct = 0;
            var details = new System.Text.StringBuilder();

            for (int i = 0; i < _currentTest.Questions.Count; i++)
            {
                var q = _currentTest.Questions[i];
                bool isCorrect = false;

                if (_userAnswers.TryGetValue(i, out var userAns))
                {
                    isCorrect = userAns.OrderBy(x => x).SequenceEqual(q.CorrectAnswers.OrderBy(x => x));
                }

                if (isCorrect) correct++;
                details.AppendLine($"Вопрос {i + 1}: {(isCorrect ? "✓" : "✗")} — {q.QuestionText}");
            }

            int total = _currentTest.Questions.Count;
            double percent = total > 0 ? Math.Round((double)correct / total * 100) : 0;
            string grade = percent >= 90 ? "Отлично" : percent >= 75 ? "Хорошо" : percent >= 60 ? "Удовлетворительно" : "Неудовлетворительно";

            var resultForm = new Form
            {
                Text = "Результат теста",
                Size = new Size(520, 460),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false
            };

            var lblResult = new Label
            {
                Text = $"Тест «{_currentTest.Title}» завершён!\n\n" +
                       $"Правильных ответов: {correct} из {total}\n" +
                       $"Результат: {percent}%\n" +
                       $"Оценка: {grade}",
                Location = new Point(20, 20),
                Size = new Size(470, 100),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };

            var txtDetails = new TextBox
            {
                Text = details.ToString(),
                Location = new Point(20, 130),
                Size = new Size(470, 240),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9F)
            };

            var btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(190, 385),
                Size = new Size(130, 40)
            };
            btnClose.Click += (s, ev) => { resultForm.Close(); this.Close(); };

            resultForm.Controls.AddRange(new Control[] { lblResult, txtDetails, btnClose });
            resultForm.ShowDialog();
        }
    }

    // ====================== ФОРМА ВЫБОРА ТЕСТА ======================
    public class TestSelectorForm : Form
    {
        private ListBox lstTests;
        private Button btnSelect, btnNew, btnDelete, btnEdit;
        private Label lblInfo;

        public TestSelectorForm()
        {
            InitializeUI();
            RefreshTestList();
        }

        private void InitializeUI()
        {
            this.Text = "AnkeTester — Выбор теста";
            this.Size = new Size(620, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblHeader = new Label
            {
                Text = "Доступные тесты:",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            lstTests = new ListBox
            {
                Location = new Point(20, 40),
                Size = new Size(570, 300),
                Font = new Font("Segoe UI", 11F)
            };
            lstTests.DoubleClick += (s, e) => SelectTest();
            lstTests.SelectedIndexChanged += (s, e) => UpdateInfo();

            lblInfo = new Label
            {
                Location = new Point(20, 350),
                Size = new Size(570, 50),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Text = "Выберите тест для начала прохождения"
            };

            btnSelect = new Button { Text = "▶ Начать тест", Location = new Point(20, 415), Size = new Size(150, 45) };
            btnSelect.Click += (s, e) => SelectTest();

            btnNew = new Button { Text = "+ Создать тест", Location = new Point(180, 415), Size = new Size(150, 45) };
            btnNew.Click += (s, e) => OpenConstructor(null);

            btnEdit = new Button { Text = "✎ Редактировать", Location = new Point(340, 415), Size = new Size(120, 45) };
            btnEdit.Click += (s, e) => EditSelectedTest();

            btnDelete = new Button { Text = "✕ Удалить", Location = new Point(470, 415), Size = new Size(120, 45), ForeColor = Color.DarkRed };
            btnDelete.Click += (s, e) => DeleteSelectedTest();

            this.Controls.AddRange(new Control[] { lblHeader, lstTests, lblInfo, btnSelect, btnNew, btnEdit, btnDelete });
        }

        private void UpdateInfo()
        {
            if (lstTests.SelectedItem is SavedTest t)
                lblInfo.Text = $"Вопросов: {t.Questions.Count}  |  Время: {t.TimeLimitMinutes} мин";
            else
                lblInfo.Text = "Выберите тест для начала прохождения";
        }

        private void RefreshTestList()
        {
            lstTests.Items.Clear();
            var tests = TestStorage.LoadAllTests();
            foreach (var test in tests)
                lstTests.Items.Add(test);
            if (tests.Count == 0)
                lblInfo.Text = "Тестов нет. Создайте первый тест.";
        }

        private void SelectTest()
        {
            if (lstTests.SelectedItem is not SavedTest selected) return;
            if (selected.Questions.Count == 0)
            {
                MessageBox.Show("В тесте нет вопросов. Сначала добавьте вопросы через редактор.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.Hide();
            new tester(selected).ShowDialog();
            this.Show();
            RefreshTestList();
        }

        private void OpenConstructor(SavedTest? test)
        {
            this.Hide();
            new TestConstructor(test).ShowDialog();
            this.Show();
            RefreshTestList();
        }

        private void EditSelectedTest()
        {
            if (lstTests.SelectedItem is SavedTest selected)
                OpenConstructor(selected);
            else
                MessageBox.Show("Выберите тест для редактирования.", "Подсказка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteSelectedTest()
        {
            if (lstTests.SelectedItem is not SavedTest selected) return;
            if (MessageBox.Show($"Удалить тест «{selected.Title}»? Это действие необратимо.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                TestStorage.DeleteTest(selected.FileName);
                RefreshTestList();
            }
        }
    }

    // ====================== КОНСТРУКТОР ТЕСТОВ ======================
    public class TestConstructor : Form
    {
        private SavedTest _currentTest;
        private readonly string? _originalFileName;
        private int _selectedQuestionIndex = -1;

        private TextBox txtTitle;
        private ComboBox cmbTime;
        private ListBox lstQuestions;
        private TextBox txtQuestionText;
        private RadioButton rbSingle, rbMultiple;
        private Panel panelOptions;
        private TextBox txtNewOption;
        private Button btnAddOption, btnRemoveOption, btnMoveUp, btnMoveDown;
        private Button btnAddQuestion, btnDeleteQuestion, btnSave;
        private Label lblCorrectHint;

        // Для режима "один вариант" — RadioButton'ы как правильный ответ
        // Для режима "несколько" — CheckBox'ы как правильные ответы
        // Все они хранятся в panelOptions

        public TestConstructor(SavedTest? existingTest = null)
        {
            _currentTest = existingTest != null
                ? JsonSerializer.Deserialize<SavedTest>(JsonSerializer.Serialize(existingTest))!
                : new SavedTest();
            _originalFileName = existingTest?.FileName;
            InitializeUI();
            RefreshQuestionList();
            if (_currentTest.Questions.Count > 0)
            {
                lstQuestions.SelectedIndex = 0;
            }
        }

        private void InitializeUI()
        {
            this.Text = "AnkeTester — Конструктор тестов";
            this.Size = new Size(980, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // ── Шапка ──
            var lblTitle = new Label { Text = "Название теста:", Location = new Point(20, 18), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtTitle = new TextBox { Text = _currentTest.Title, Location = new Point(155, 16), Width = 430, Font = new Font("Segoe UI", 10F) };

            var lblTime = new Label { Text = "Время:", Location = new Point(600, 18), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cmbTime = new ComboBox { Location = new Point(650, 16), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            for (int i = 5; i <= 90; i += 5) cmbTime.Items.Add($"{i} мин");
            cmbTime.SelectedItem = $"{_currentTest.TimeLimitMinutes} мин";
            if (cmbTime.SelectedIndex == -1) cmbTime.SelectedIndex = 5;

            // ── Левая колонка: список вопросов ──
            var lblQList = new Label { Text = "Вопросы:", Location = new Point(20, 55), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            lstQuestions = new ListBox { Location = new Point(20, 78), Size = new Size(290, 500), Font = new Font("Segoe UI", 10F) };
            lstQuestions.SelectedIndexChanged += (s, e) => LoadSelectedQuestion();

            btnAddQuestion = new Button { Text = "+ Добавить вопрос", Location = new Point(20, 590), Size = new Size(140, 36) };
            btnAddQuestion.Click += (s, e) => AddNewQuestion();

            btnDeleteQuestion = new Button { Text = "✕ Удалить вопрос", Location = new Point(170, 590), Size = new Size(140, 36), ForeColor = Color.DarkRed };
            btnDeleteQuestion.Click += (s, e) => DeleteQuestion();

            // ── Правая колонка: редактор вопроса ──
            var lblQText = new Label { Text = "Текст вопроса:", Location = new Point(330, 55), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            txtQuestionText = new TextBox { Location = new Point(330, 78), Size = new Size(620, 65), Multiline = true, Font = new Font("Segoe UI", 10F) };
            txtQuestionText.Leave += (s, e) => SaveQuestionTextAndType();

            rbSingle = new RadioButton { Text = "Один правильный ответ", Location = new Point(330, 155), AutoSize = true, Font = new Font("Segoe UI", 10F), Checked = true };
            rbMultiple = new RadioButton { Text = "Несколько правильных ответов", Location = new Point(510, 155), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            rbSingle.CheckedChanged += (s, e) => { if (rbSingle.Checked) OnAnswerTypeChanged(); };
            rbMultiple.CheckedChanged += (s, e) => { if (rbMultiple.Checked) OnAnswerTypeChanged(); };

            lblCorrectHint = new Label
            {
                Location = new Point(330, 183),
                Size = new Size(620, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray,
                Text = "Выберите правильный ответ (RadioButton)"
            };

            // панель вариантов ответов
            var lblOpts = new Label { Text = "Варианты ответов:", Location = new Point(330, 210), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            panelOptions = new Panel
            {
                Location = new Point(330, 233),
                Size = new Size(620, 300),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };

            txtNewOption = new TextBox { Location = new Point(330, 545), Width = 440, Font = new Font("Segoe UI", 10F) };
            txtNewOption.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) AddOption(); };

            btnAddOption = new Button { Text = "Добавить вариант", Location = new Point(780, 543), Width = 170 };
            btnAddOption.Click += (s, e) => AddOption();

            btnRemoveOption = new Button { Text = "Удалить выбранный", Location = new Point(780, 580), Width = 170, ForeColor = Color.DarkRed };
            btnRemoveOption.Click += (s, e) => RemoveSelectedOption();

            btnMoveUp = new Button { Text = "↑ Вверх", Location = new Point(330, 580), Width = 100 };
            btnMoveUp.Click += (s, e) => MoveOption(-1);

            btnMoveDown = new Button { Text = "↓ Вниз", Location = new Point(440, 580), Width = 100 };
            btnMoveDown.Click += (s, e) => MoveOption(1);

            btnSave = new Button
            {
                Text = "💾 Сохранить тест",
                Location = new Point(780, 640),
                Size = new Size(170, 45),
                BackColor = Color.LightGreen,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnSave.Click += (s, e) => SaveCurrentTest();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle, lblTime, cmbTime,
                lblQList, lstQuestions, btnAddQuestion, btnDeleteQuestion,
                lblQText, txtQuestionText, rbSingle, rbMultiple, lblCorrectHint,
                lblOpts, panelOptions, txtNewOption, btnAddOption, btnRemoveOption,
                btnMoveUp, btnMoveDown, btnSave
            });

            UpdateEditorEnabled(false);
        }

        private void UpdateEditorEnabled(bool enabled)
        {
            txtQuestionText.Enabled = enabled;
            rbSingle.Enabled = enabled;
            rbMultiple.Enabled = enabled;
            panelOptions.Enabled = enabled;
            txtNewOption.Enabled = enabled;
            btnAddOption.Enabled = enabled;
            btnRemoveOption.Enabled = enabled;
            btnMoveUp.Enabled = enabled;
            btnMoveDown.Enabled = enabled;
        }

        private void RefreshQuestionList()
        {
            lstQuestions.Items.Clear();
            for (int i = 0; i < _currentTest.Questions.Count; i++)
            {
                var q = _currentTest.Questions[i];
                var preview = q.QuestionText.Length > 30 ? q.QuestionText.Substring(0, 30) + "…" : q.QuestionText;
                lstQuestions.Items.Add($"{i + 1}. {preview}");
            }
        }

        private void LoadSelectedQuestion()
        {
            if (lstQuestions.SelectedIndex < 0 || lstQuestions.SelectedIndex >= _currentTest.Questions.Count)
            {
                UpdateEditorEnabled(false);
                return;
            }

            _selectedQuestionIndex = lstQuestions.SelectedIndex;
            var q = _currentTest.Questions[_selectedQuestionIndex];

            txtQuestionText.Text = q.QuestionText;
            rbSingle.Checked = !q.IsMultipleChoice;
            rbMultiple.Checked = q.IsMultipleChoice;

            RebuildOptionsPanel(q);
            UpdateEditorEnabled(true);
            UpdateHint();
        }

        private void RebuildOptionsPanel(TestQuestion q)
        {
            panelOptions.Controls.Clear();

            for (int i = 0; i < q.Options.Count; i++)
            {
                var row = BuildOptionRow(q, i);
                panelOptions.Controls.Add(row);
            }
        }

        private Panel BuildOptionRow(TestQuestion q, int i)
        {
            var row = new Panel { Location = new Point(0, i * 38), Size = new Size(600, 36), Tag = i };

            if (!q.IsMultipleChoice)
            {
                var rb = new RadioButton
                {
                    Text = "",
                    Location = new Point(4, 8),
                    Size = new Size(20, 20),
                    Tag = i,
                    Checked = q.CorrectAnswers.Contains(i)
                };
                rb.CheckedChanged += (s, e) =>
                {
                    if (rb.Checked && _selectedQuestionIndex >= 0)
                    {
                        _currentTest.Questions[_selectedQuestionIndex].CorrectAnswers.Clear();
                        _currentTest.Questions[_selectedQuestionIndex].CorrectAnswers.Add((int)rb.Tag!);
                    }
                };
                // Группируем RadioButton'ы одним GroupBox (нет GroupBox — нужен один родитель, поэтому используем Tag)
                rb.AutoCheck = true;
                row.Controls.Add(rb);
            }
            else
            {
                var cb = new CheckBox
                {
                    Text = "",
                    Location = new Point(4, 8),
                    Size = new Size(20, 20),
                    Tag = i,
                    Checked = q.CorrectAnswers.Contains(i)
                };
                cb.CheckedChanged += (s, e) =>
                {
                    if (_selectedQuestionIndex < 0) return;
                    int idx = (int)cb.Tag!;
                    var correct = _currentTest.Questions[_selectedQuestionIndex].CorrectAnswers;
                    if (cb.Checked && !correct.Contains(idx)) correct.Add(idx);
                    else if (!cb.Checked) correct.Remove(idx);
                };
                row.Controls.Add(cb);
            }

            var txt = new TextBox
            {
                Text = q.Options[i],
                Location = new Point(30, 7),
                Size = new Size(555, 22),
                Tag = i,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };
            txt.Leave += (s, e) =>
            {
                int idx = (int)txt.Tag!;
                if (_selectedQuestionIndex >= 0 && idx < _currentTest.Questions[_selectedQuestionIndex].Options.Count)
                    _currentTest.Questions[_selectedQuestionIndex].Options[idx] = txt.Text;
            };
            row.Controls.Add(txt);

            return row;
        }

        private void OnAnswerTypeChanged()
        {
            if (_selectedQuestionIndex < 0) return;
            SaveQuestionTextAndType();
            var q = _currentTest.Questions[_selectedQuestionIndex];
            q.CorrectAnswers.Clear();
            RebuildOptionsPanel(q);
            UpdateHint();
        }

        private void SaveQuestionTextAndType()
        {
            if (_selectedQuestionIndex < 0) return;
            var q = _currentTest.Questions[_selectedQuestionIndex];
            q.QuestionText = txtQuestionText.Text.Trim();
            q.IsMultipleChoice = rbMultiple.Checked;
            RefreshQuestionList();
            lstQuestions.SelectedIndex = _selectedQuestionIndex;
        }

        private void UpdateHint()
        {
            lblCorrectHint.Text = rbSingle.Checked
                ? "Отметьте один правильный ответ (●)"
                : "Отметьте все правильные ответы (☑)";
        }

        private void AddNewQuestion()
        {
            var q = new TestQuestion { QuestionText = "Новый вопрос", IsMultipleChoice = false };
            _currentTest.Questions.Add(q);
            RefreshQuestionList();
            lstQuestions.SelectedIndex = _currentTest.Questions.Count - 1;
        }

        private void DeleteQuestion()
        {
            if (_selectedQuestionIndex < 0) return;
            if (MessageBox.Show("Удалить этот вопрос?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            _currentTest.Questions.RemoveAt(_selectedQuestionIndex);
            _selectedQuestionIndex = -1;
            RefreshQuestionList();
            panelOptions.Controls.Clear();
            txtQuestionText.Text = "";
            UpdateEditorEnabled(false);
        }

        private void AddOption()
        {
            if (_selectedQuestionIndex < 0) return;
            var text = txtNewOption.Text.Trim();
            if (string.IsNullOrEmpty(text)) { txtNewOption.Focus(); return; }

            _currentTest.Questions[_selectedQuestionIndex].Options.Add(text);
            txtNewOption.Clear();
            RebuildOptionsPanel(_currentTest.Questions[_selectedQuestionIndex]);
            txtNewOption.Focus();
        }

        private void RemoveSelectedOption()
        {
            if (_selectedQuestionIndex < 0) return;
            var q = _currentTest.Questions[_selectedQuestionIndex];

            // Определяем выбранный ряд: ищем фокус внутри панели
            int focusedIdx = GetFocusedOptionIndex();
            if (focusedIdx < 0)
            {
                MessageBox.Show("Кликните на вариант, который хотите удалить, а затем нажмите кнопку.", "Подсказка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            q.Options.RemoveAt(focusedIdx);
            q.CorrectAnswers.Remove(focusedIdx);
            q.CorrectAnswers = q.CorrectAnswers.Select(x => x > focusedIdx ? x - 1 : x).ToList();
            RebuildOptionsPanel(q);
        }

        private int GetFocusedOptionIndex()
        {
            foreach (Control row in panelOptions.Controls)
            {
                foreach (Control c in row.Controls)
                {
                    if (c.Focused && c.Tag is int idx) return idx;
                }
                if (row.Focused && row.Tag is int ridx) return ridx;
            }
            return -1;
        }

        private void MoveOption(int direction)
        {
            if (_selectedQuestionIndex < 0) return;
            int idx = GetFocusedOptionIndex();
            if (idx < 0) return;
            var q = _currentTest.Questions[_selectedQuestionIndex];
            int newIdx = idx + direction;
            if (newIdx < 0 || newIdx >= q.Options.Count) return;

            (q.Options[idx], q.Options[newIdx]) = (q.Options[newIdx], q.Options[idx]);

            var correct = q.CorrectAnswers;
            bool idxWasCorrect = correct.Contains(idx);
            bool newIdxWasCorrect = correct.Contains(newIdx);
            if (idxWasCorrect) { correct.Remove(idx); correct.Add(newIdx); }
            if (newIdxWasCorrect) { correct.Remove(newIdx); correct.Add(idx); }

            RebuildOptionsPanel(q);
        }

        private void SaveCurrentTest()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название теста!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (_currentTest.Questions.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один вопрос!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Принудительно сохранить текущий редактируемый вопрос
            if (_selectedQuestionIndex >= 0)
                SaveQuestionTextAndType();

            var errors = new System.Text.StringBuilder();
            for (int i = 0; i < _currentTest.Questions.Count; i++)
            {
                var q = _currentTest.Questions[i];
                if (string.IsNullOrWhiteSpace(q.QuestionText))
                    errors.AppendLine($"• Вопрос {i + 1}: нет текста вопроса");
                if (q.Options.Count < 2)
                    errors.AppendLine($"• Вопрос {i + 1}: нужно минимум 2 варианта ответа");
                if (q.CorrectAnswers.Count == 0)
                    errors.AppendLine($"• Вопрос {i + 1}: не отмечен правильный ответ");
                if (!q.IsMultipleChoice && q.CorrectAnswers.Count > 1)
                    errors.AppendLine($"• Вопрос {i + 1}: для «один правильный» выбрано несколько");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show("Исправьте следующие ошибки:\n\n" + errors, "Ошибки валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentTest.Title = txtTitle.Text.Trim();
            _currentTest.TimeLimitMinutes = int.Parse(cmbTime.SelectedItem!.ToString()!.Replace(" мин", ""));

            TestStorage.SaveTest(_currentTest, _originalFileName);
            MessageBox.Show($"Тест «{_currentTest.Title}» успешно сохранён!\nВопросов: {_currentTest.Questions.Count}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}