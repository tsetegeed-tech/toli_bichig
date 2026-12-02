
using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace toli_bichig_ahin_hiiv
{
    public partial class Form1 : Form
    {
        TextBox txtSearch = new TextBox();
        TextBox txtEnglish = new TextBox();
        TextBox txtMongolian = new TextBox();
        TextBox txtRussian = new TextBox();

        ComboBox cmbLanguage = new ComboBox();
        DataGridView dgvWords = new DataGridView();
        ListBox lstSaved = new ListBox();

        DataTable table = new DataTable();

        public Form1()
        {
            InitializeComponent();
            CreateDesign();

            this.Shown += async (s, e) =>
            {
                try
                {
                    this.Enabled = false;

                    await System.Threading.Tasks.Task.Run(
                        () => Database.Initialize());

                    LoadWords();
                    LoadSavedWords();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.ToString(), "Database алдаа");

                    this.Close();
                }
                finally
                {
                    if (!IsDisposed)
                        this.Enabled = true;
                }
            };
        }

        // Программын дизайн
        private void CreateDesign()
        {
            Controls.Clear();

            Text = "Гурван хэлний толь бичиг";
            ClientSize = new Size(880, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(238, 238, 238);
            Font = new Font("Segoe UI", 9);

            // Хайх хэсэг
            AddLabel("Хайх:", 12, 15);

            txtSearch.Location = new Point(55, 10);
            txtSearch.Size = new Size(460, 25);
            txtSearch.PlaceholderText = "Хайх үг...";
            Controls.Add(txtSearch);

            AddLabel("Хэл:", 525, 15);

            cmbLanguage.Location = new Point(570, 10);
            cmbLanguage.Size = new Size(100, 25);
            cmbLanguage.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbLanguage.Items.AddRange(
                new string[]
                {
                    "Бүгд",
                    "Англи",
                    "Монгол",
                    "Орос"
                });

            cmbLanguage.SelectedIndex = 0;
            Controls.Add(cmbLanguage);

            // Үгийн хүснэгт
            dgvWords.Location = new Point(10, 55);
            dgvWords.Size = new Size(475, 195);
            dgvWords.BackgroundColor = Color.White;
            dgvWords.BorderStyle = BorderStyle.FixedSingle;
            dgvWords.RowHeadersVisible = false;
            dgvWords.AllowUserToAddRows = false;
            dgvWords.AllowUserToDeleteRows = false;
            dgvWords.ReadOnly = true;
            dgvWords.MultiSelect = false;

            dgvWords.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvWords.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(dgvWords);

            // Санасан үгс
            Label lblSaved = new Label();

            lblSaved.Text = "Санасан үгс";
            lblSaved.Location = new Point(495, 55);
            lblSaved.Size = new Size(200, 20);
            lblSaved.BackColor = Color.LightGreen;

            Controls.Add(lblSaved);

            lstSaved.Location = new Point(495, 75);
            lstSaved.Size = new Size(200, 150);
            lstSaved.HorizontalScrollbar = true;

            Controls.Add(lstSaved);

            // Үг оруулах хэсэг
            AddLabel("Англи", 12, 280);

            txtEnglish.Location = new Point(72, 275);
            txtEnglish.Size = new Size(160, 25);
            Controls.Add(txtEnglish);

            AddLabel("Монгол", 248, 280);

            txtMongolian.Location = new Point(315, 275);
            txtMongolian.Size = new Size(160, 25);
            Controls.Add(txtMongolian);

            AddLabel("Орос", 495, 280);

            txtRussian.Location = new Point(550, 275);
            txtRussian.Size = new Size(145, 25);
            Controls.Add(txtRussian);

            // Товчлуурууд
            Button btnAdd =
                AddButton("Нэмэх", 10, 305, 82);

            Button btnEdit =
                AddButton("Засах", 100, 305, 92);

            Button btnDelete =
                AddButton("Устгах", 200, 305, 92);

            Button btnClear =
                AddButton("Цэвэрлэх", 300, 305, 92);

            Button btnSave =
                AddButton("Санах", 400, 305, 82);
            Button btnAbout =
    AddButton("Тайлбар", 490, 305, 100);

            btnAbout.BackColor = Color.LightSkyBlue;

            btnAbout.Click += (s, e) =>
            {
                MessageBox.Show(
                    "Гурван хэлний толь бичиг\n\n" +
                    "Эзэмшигч: Goo maral\n\n" +
                    "Англи - Монгол - Орос\n" +
                    "Өгөгдлийн сан: SQLite\n" +
                    "Хувилбар: 1.0",
                    "Программын тухай",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            // Товчлуурын үйлдлүүд
            btnAdd.Click += (s, e) => SafeAction(AddWord);
            btnEdit.Click += (s, e) => SafeAction(EditWord);
            btnDelete.Click += (s, e) => SafeAction(DeleteWord);
            btnClear.Click += (s, e) => ClearText();
            btnSave.Click += (s, e) => SafeAction(SaveWord);

            txtSearch.TextChanged +=
                (s, e) => SearchWord();

            cmbLanguage.SelectedIndexChanged +=
                (s, e) => SearchWord();

            dgvWords.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    SelectWord();
            };
        }

        // Label үүсгэх
        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label();

            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;

            Controls.Add(label);
        }

        // Button үүсгэх
        private Button AddButton(
            string text, int x, int y, int width)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(width, 26);
            button.BackColor = Color.White;

            Controls.Add(button);

            return button;
        }

        // Үйлдлийн алдаа шалгах
        private void SafeAction(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Алдаа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SQLite-аас үгс унших
        private void LoadWords()
        {
            table = Database.Read(
                @"SELECT Id,
                  English AS [Англи],
                  Mongolian AS [Монгол],
                  Russian AS [Орос]
                  FROM Words
                  ORDER BY Id");

            dgvWords.DataSource = table;

            dgvWords.Columns["Id"].Visible = false;

            SearchWord();
        }

        // Санасан үгсийг унших
        private void LoadSavedWords()
        {
            lstSaved.Items.Clear();

            DataTable saved = Database.Read(
                @"SELECT w.English,
                         w.Mongolian,
                         w.Russian
                  FROM SavedWords s
                  JOIN Words w ON s.WordId = w.Id
                  ORDER BY s.Id");

            foreach (DataRow row in saved.Rows)
            {
                lstSaved.Items.Add(
                    row["English"] + " — " +
                    row["Mongolian"] + " — " +
                    row["Russian"]);
            }
        }

        // Сонгосон үгийн ID
        private int SelectedId()
        {
            if (dgvWords.CurrentRow == null ||
                !dgvWords.Columns.Contains("Id"))
            {
                return -1;
            }

            object value =
                dgvWords.CurrentRow.Cells["Id"].Value;

            if (value == null || value == DBNull.Value)
                return -1;

            return Convert.ToInt32(value);
        }

        // Үг хайх
        private void SearchWord()
        {
            if (!table.Columns.Contains("Англи"))
                return;

            string word = txtSearch.Text.Trim();

            string escaped = "";

            foreach (char c in word)
            {
                switch (c)
                {
                    case '\'':
                        escaped += "''";
                        break;

                    case '[':
                        escaped += "[[]";
                        break;

                    case ']':
                        escaped += "[]]";
                        break;

                    case '%':
                        escaped += "[%]";
                        break;

                    case '*':
                        escaped += "[*]";
                        break;

                    default:
                        escaped += c;
                        break;
                }
            }

            string language = cmbLanguage.Text;

            if (string.IsNullOrEmpty(word))
            {
                table.DefaultView.RowFilter = "";
                return;
            }

            if (language == "Бүгд" ||
                string.IsNullOrEmpty(language))
            {
                table.DefaultView.RowFilter =
                    $"[Англи] LIKE '%{escaped}%' OR " +
                    $"[Монгол] LIKE '%{escaped}%' OR " +
                    $"[Орос] LIKE '%{escaped}%'";
            }
            else
            {
                table.DefaultView.RowFilter =
                    $"[{language}] LIKE '%{escaped}%'";
            }
        }

        // Үгс бүрэн бичигдсэн эсэх
        private bool CheckWords()
        {
            if (string.IsNullOrWhiteSpace(txtEnglish.Text) ||
                string.IsNullOrWhiteSpace(txtMongolian.Text) ||
                string.IsNullOrWhiteSpace(txtRussian.Text))
            {
                MessageBox.Show(
                    "Гурван хэлний үгийг бүрэн оруулна уу.");

                return false;
            }

            return true;
        }

        // Үг нэмэх
        private void AddWord()
        {
            if (!CheckWords())
                return;

            Database.Execute(
                @"INSERT INTO Words
                  (English, Mongolian, Russian)
                  VALUES (@en, @mn, @ru)",

                new SqliteParameter(
                    "@en", txtEnglish.Text.Trim()),

                new SqliteParameter(
                    "@mn", txtMongolian.Text.Trim()),

                new SqliteParameter(
                    "@ru", txtRussian.Text.Trim()));

            LoadWords();
            ClearText();

            MessageBox.Show("Үг амжилттай нэмэгдлээ.");
        }

        // Хүснэгтээс үг сонгох
        private void SelectWord()
        {
            if (SelectedId() == -1)
                return;

            txtEnglish.Text =
                dgvWords.CurrentRow.Cells["Англи"]
                .Value?.ToString() ?? "";

            txtMongolian.Text =
                dgvWords.CurrentRow.Cells["Монгол"]
                .Value?.ToString() ?? "";

            txtRussian.Text =
                dgvWords.CurrentRow.Cells["Орос"]
                .Value?.ToString() ?? "";
        }

        // Үг засах
        private void EditWord()
        {
            int id = SelectedId();

            if (id == -1)
            {
                MessageBox.Show("Засах үгээ сонгоно уу.");
                return;
            }

            if (!CheckWords())
                return;

            Database.Execute(
                @"UPDATE Words
                  SET English = @en,
                      Mongolian = @mn,
                      Russian = @ru
                  WHERE Id = @id",

                new SqliteParameter(
                    "@en", txtEnglish.Text.Trim()),

                new SqliteParameter(
                    "@mn", txtMongolian.Text.Trim()),

                new SqliteParameter(
                    "@ru", txtRussian.Text.Trim()),

                new SqliteParameter("@id", id));

            LoadWords();
            LoadSavedWords();
            ClearText();

            MessageBox.Show("Үг амжилттай засагдлаа.");
        }

        // Үг устгах
        private void DeleteWord()
        {
            int id = SelectedId();

            if (id == -1)
            {
                MessageBox.Show("Устгах үгээ сонгоно уу.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Энэ үгийг устгах уу?",
                "Баталгаажуулах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            Database.Execute(
                @"DELETE FROM SavedWords
                  WHERE WordId = @id;

                  DELETE FROM Words
                  WHERE Id = @id;",

                new SqliteParameter("@id", id));

            ClearText();

            MessageBox.Show("Үг амжилттай устгагдлаа.");
        }

        // Үг санах
        private void SaveWord()
        {
            int id = SelectedId();

            if (id == -1)
            {
                MessageBox.Show("Санах үгээ сонгоно уу.");
                return;
            }

            Database.Execute(
                @"INSERT OR IGNORE INTO SavedWords
                  (WordId)
                  VALUES (@id)",

                new SqliteParameter("@id", id));

            LoadSavedWords();
        }

        // Текст цэвэрлэх
        private void ClearText()
        {
            txtEnglish.Clear();
            txtMongolian.Clear();
            txtRussian.Clear();

            dgvWords.ClearSelection();
            dgvWords.CurrentCell = null;
        }
    }
}
