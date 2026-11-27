using LibraryApp.Database;
using Npgsql;
using System.Data;
using System.Diagnostics.Metrics;

namespace LibraryApp.Forms;

public partial class MainForm : Form {
    public MainForm() {
        InitializeComponent();

        // Привязка обработчиков событий
        this.Load += MainForm_Load;
        btnSearch.Click += BtnSearch_Click;
        btnClear.Click += BtnClear_Click;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnRefresh.Click += (s, e) => LoadBooks();
        btnExport.Click += BtnExport_Click;
        //btnAuthors.Click += BtnAuthors_Click;

        // Двойной клик по строке = редактировать
        dgvBooks.DoubleClick += BtnEdit_Click;

        //При нажатии Enter в поле поиска тоже запускаем поиск
        txtSearch.KeyDown += (s, e) => {
            if (e.KeyCode == Keys.Enter)
                BtnSearch_Click(s, e);
        };

    }

    private void MainForm_Load(object sender, EventArgs e) {
        // Проверка соединения при запуске
        if (!DatabaseHelper.TestConnection(out string error)) {
            MessageBox.Show($"Не удалось подключиться к базе данных:\n{error}", "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Close();
            return;
        }

        LoadBooks();
    }

    /// <summary>
    /// Загрузить все книги в DataGridView.
    /// </summary>
    private void LoadBooks(string searchText = "") {
        try {
            using var conn = DatabaseHelper.GetConnection();

            // SQL-запрос: JOIN для получения имён автора и жанра
            string sql = @"
                SELECT
                    b.id AS ""ID"",
                    b.title AS ""Название"",
                    a.last_name || ' ' || a.first_name AS ""Автор"",
                    COALESCE(g.name, '—') AS ""Жанр"",
                    b.price AS ""Цена, руб."",
                    b.year_published AS ""Год"",
                    CASE WHEN b.available THEN 'Да' ELSE 'Нет' END AS ""Доступна""
                FROM books b
                JOIN authors a ON b.author_id = a.id
                LEFT JOIN genres g ON b.genre_id = g.id
                WHERE (@search = ''
                    OR LOWER(b.title) LIKE '%' || LOWER(@search) || '%'
                    OR LOWER(a.last_name) LIKE '%' || LOWER(@search) || '%')
                ORDER BY b.title";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("search", searchText);

            // NpgsqlDataAdapter заполняет DataTable одной командой
            var adapter = new NpgsqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);

            dgvBooks.DataSource = table;

            // Настройка ширины столбцов после загрузки
            if (dgvBooks.Columns.Count > 0) {
                dgvBooks.Columns["ID"].Width = 50;
                dgvBooks.Columns["Название"].Width = 280;
                dgvBooks.Columns["Автор"].Width = 160;
                dgvBooks.Columns["Жанр"].Width = 100;
                dgvBooks.Columns["Цена, руб."].Width = 90;
                dgvBooks.Columns["Год"].Width = 60;
                dgvBooks.Columns["Доступна"].Width = 80;
            }

            lblStatus.Text = $"Всего записей: {table.Rows.Count}";
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSearch_Click(object sender, EventArgs e) => LoadBooks(txtSearch.Text.Trim());

    private void BtnClear_Click(object sender, EventArgs e) {
        txtSearch.Clear();
        LoadBooks();
    }

    // Вспомогательный метод: получить ID выбранной строки
    private int? GetSelectedBookId() {
        if (dgvBooks.CurrentRow == null) {
            MessageBox.Show("Выберите книгу в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
        return Convert.ToInt32(dgvBooks.CurrentRow.Cells["ID"].Value);
    }

    private void BtnAdd_Click(object sender, EventArgs e) {
        using var form = new BookForm();
        if (form.ShowDialog() == DialogResult.OK) {
            LoadBooks();
            lblStatus.Text = "✓ Книга добавлена";
        }
    }

    private void BtnEdit_Click(object sender, EventArgs e) {
        int? id = GetSelectedBookId();
        if (id == null) return;

        using var form = new BookForm(id.Value);
        if (form.ShowDialog() == DialogResult.OK) {
            LoadBooks(txtSearch.Text.Trim());
            lblStatus.Text = "✓ Книга обновлена";
        }
    }

    private void BtnDelete_Click(object sender, EventArgs e) {
        int? id = GetSelectedBookId();
        if (id == null) return;

        // Получить название удаляемой книги
        string title = dgvBooks.CurrentRow!.Cells["Название"].Value.ToString()!;

        var confirm = MessageBox.Show($"Удалить книгу «{title}»?\nЭто действие нельзя отменить.", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        try {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand("DELETE FROM books WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id.Value);
            int affected = cmd.ExecuteNonQuery();

            if (affected > 0) {
                LoadBooks(txtSearch.Text.Trim());
                lblStatus.Text = $"✓ Книга «{title}» удалена";
            }
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExport_Click(object sender, EventArgs e) {
        if (dgvBooks.Rows.Count == 0) {
            MessageBox.Show("Нет данных для экспорта.");
            return;
        }

        using var saveDialog = new SaveFileDialog {
            Filter = "CSV файлы (*.csv)|*.csv",
            FileName = $"books_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            Title = "Сохранить экспорт"
        };

        if (saveDialog.ShowDialog() != DialogResult.OK) return;

        try {
            using var writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8);

            // Заголовок: имена столбцов
            var headers = dgvBooks.Columns.Cast<DataGridViewColumn>().Select(c => $"\"{c.HeaderText}\"");
            writer.WriteLine(string.Join(";", headers));

            // Строки
            foreach (DataGridViewRow row in dgvBooks.Rows) {
                var cells = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value}\"");
                writer.WriteLine(string.Join(";", cells));
            }

            MessageBox.Show($"Экспорт завершён!\nФайл сохранён:\n{saveDialog.FileName}", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblStatus.Text = $"✓ Экспортировано {dgvBooks.Rows.Count} строк";
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка экспорта:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
