using LibraryApp.Database;
using Npgsql;
using System.Data;
using System.Globalization;
using System.Text;

namespace LibraryApp.Forms;

public partial class MainForm : Form {
    public MainForm() {
        InitializeComponent();

        // Привязка обработчиков событий
        this.Load += MainForm_Load;
        btnSearch.Click += BtnSearch_Click;
        btnClear.Click += BtnClear_Click;
        btnAdd.Click += BtnAdd_Click;
        btnImport.Click += BtnImport_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnRefresh.Click += (s, e) => { LoadBooks(); LoadFilterGenres(); };
        btnExport.Click += BtnExport_Click;
        btnAuthors.Click += BtnAuthors_Click;

        // Двойной клик по строке = редактировать
        dgvBooks.DoubleClick += BtnEdit_Click;

        //При нажатии Enter в поле поиска тоже запускаем поиск
        txtSearch.KeyDown += (s, e) => {
            if (e.KeyCode == Keys.Enter)
                BtnSearch_Click(s, e);
        };

        LoadFilterGenres();
        srchGenre.SelectedIndexChanged += SrchGenre_SelectedIndexChanged;

        dgvBooks.Sorted += (s, e) => {
            foreach (DataGridViewColumn col in dgvBooks.Columns) {
                col.HeaderText = col.HeaderText.Replace(" ▲", "").Replace(" ▼", "");
                if (col == dgvBooks.SortedColumn)
                    col.HeaderText += dgvBooks.SortOrder == SortOrder.Ascending ? " ▲" : " ▼";
            }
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
                    b.price AS ""Цена"",
                    b.year_published AS ""Год"",
                    CASE WHEN b.available THEN 'Да' ELSE 'Нет' END AS ""Доступна""
                FROM books b
                JOIN authors a ON b.author_id = a.id
                LEFT JOIN genres g ON b.genre_id = g.id
                WHERE (@search = ''
                    OR LOWER(b.title) LIKE '%' || LOWER(@search) || '%'
                    OR LOWER(a.last_name) LIKE '%' || LOWER(@search) || '%'
                    OR LOWER(g.name)  LIKE '%' ||  LOWER(@search) || '%')
                ORDER BY b.id";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("search", searchText);

            // NpgsqlDataAdapter заполняет DataTable одной командой
            var adapter = new NpgsqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);

            dgvBooks.DataSource = table;

            // Настройка столбцов после загрузки
            if (dgvBooks.Columns.Count > 0) {
                dgvBooks.Columns["ID"].Width = 40;
                dgvBooks.Columns["Название"].Width = 150;
                dgvBooks.Columns["Автор"].Width = 150;
                dgvBooks.Columns["Жанр"].Width = 80;
                dgvBooks.Columns["Цена"].HeaderText = "Цена, руб.";
                dgvBooks.Columns["Цена"].Width = 80;
                dgvBooks.Columns["Год"].Width = 60;
                dgvBooks.Columns["Доступна"].Width = 80;
            }

            lblStatus.Text = "";
            lblCount.Text = $"Кол-во книг: {table.Rows.Count}";

            var prices = table.AsEnumerable().Where(row => !row.IsNull("Цена")).Select(row => Convert.ToDecimal(row["Цена"]));

            decimal avgPrice = prices.Any() ? prices.Average() : 0;
            lblPrice.Text = $"Ср. цена: {avgPrice:F2} руб.";

            int availableCount = table.AsEnumerable().Count(row => row.Field<string>("Доступна") == "Да");

            lblAvailable.Text = $"Кол-во доступных книг: {availableCount}";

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

    // Добавить фильтр по жанру
    private void LoadFilterGenres() {
        try {
            int previousId = srchGenre.SelectedItem is ComboItem current ? current.Id : 0;

            srchGenre.BeginUpdate();
            srchGenre.Items.Clear();
            srchGenre.Items.Add(new ComboItem(0, "Выберите фильтр по жанру..."));

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand("SELECT id, name FROM genres ORDER BY name", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) {
                srchGenre.Items.Add(new ComboItem(reader.GetInt32(0), reader.GetString(1)));
            }

            srchGenre.SelectedIndex = 0;
            for (int i = 0; i < srchGenre.Items.Count; i++) {
                if (srchGenre.Items[i] is ComboItem item && item.Id == previousId) {
                    srchGenre.SelectedIndex = i;
                    break;
                }
            }
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally {
            srchGenre.EndUpdate();
        }
    }

    private void SrchGenre_SelectedIndexChanged(object sender, EventArgs e) {
        if (srchGenre.SelectedItem is ComboItem selectedGenre) {
            string filter = selectedGenre.Id == 0 ? "" : selectedGenre.Name;
            LoadBooks(filter);
        }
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

    private int GetOrCreateAuthorId(NpgsqlConnection conn, string fullName) {
        var nameParts = fullName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string lastName = nameParts.Length > 0 ? nameParts[0] : "Неизвестен";
        string firstName = nameParts.Length > 1 ? nameParts[1] : "";

        using (var findCmd = new NpgsqlCommand("SELECT id FROM authors WHERE last_name = @ln AND first_name = @fn LIMIT 1", conn)) {
            findCmd.Parameters.AddWithValue("ln", lastName);
            findCmd.Parameters.AddWithValue("fn", firstName);
            var result = findCmd.ExecuteScalar();
            if (result != null) return Convert.ToInt32(result);
        }

        using (var insCmd = new NpgsqlCommand("INSERT INTO authors (last_name, first_name) VALUES (@ln, @fn) RETURNING id", conn)) {
            insCmd.Parameters.AddWithValue("ln", lastName);
            insCmd.Parameters.AddWithValue("fn", firstName);
            return Convert.ToInt32(insCmd.ExecuteScalar());
        }
    }

    private int GetOrCreateGenreId(NpgsqlConnection conn, string genreName) {
        using (var findCmd = new NpgsqlCommand("SELECT id FROM genres WHERE name = @name LIMIT 1", conn)) {
            findCmd.Parameters.AddWithValue("name", genreName);
            var result = findCmd.ExecuteScalar();
            if (result != null) return Convert.ToInt32(result);
        }

        using (var insCmd = new NpgsqlCommand("INSERT INTO genres (name) VALUES (@name) RETURNING id", conn)) {
            insCmd.Parameters.AddWithValue("name", genreName);
            return Convert.ToInt32(insCmd.ExecuteScalar());
        }
    }

    private void BtnImport_Click(object sender, EventArgs e) {
        using var openDialog = new OpenFileDialog { Filter = "CSV-файлы (*.csv)|*.csv", Title = "Выберите файл для импорта" };

        if (openDialog.ShowDialog() != DialogResult.OK) return;

        int importedCount = 0;

        try {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            using var reader = new StreamReader(openDialog.FileName, Encoding.GetEncoding(1251));
            using var conn = DatabaseHelper.GetConnection();

            // Пропускаем первую строку (заголовки столбцов)
            reader.ReadLine();

            while (reader.ReadLine() is { } line) {
                if (string.IsNullOrWhiteSpace(line)) continue;

                // Разбиваем по ';' и убираем кавычки, которые добавил экспорт
                var parts = line.Split(';').Select(p => p.Trim().Trim('"')).ToArray();

                if (parts.Length < 7) continue;

                string title = parts[1];
                string authorFullName = parts[2];
                string genreName = parts[3];

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(authorFullName)) continue;

                if (!decimal.TryParse(parts[4].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price)) continue;

                int? year = int.TryParse(parts[5], out int parsedYear) ? parsedYear : null;
                bool available = parts[6].Equals("Да", StringComparison.OrdinalIgnoreCase);
                int authorId = GetOrCreateAuthorId(conn, authorFullName);  // Получаем ID автора (или создаём нового, если его нет в базе)
                int? genreId = (genreName == "—" || string.IsNullOrWhiteSpace(genreName)) ? null : GetOrCreateGenreId(conn, genreName);  // Получаем ID жанра (если указан не прочерк "—")

                const string insertSql = @"
                    INSERT INTO books (title, author_id, genre_id, price, year_published, available)
                    VALUES (@title, @authorId, @genreId, @price, @year, @available)";

                using var cmd = new NpgsqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("title", title);
                cmd.Parameters.AddWithValue("authorId", authorId);
                cmd.Parameters.AddWithValue("genreId", (object?)genreId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("price", price);
                cmd.Parameters.AddWithValue("year", (object?)year ?? DBNull.Value);
                cmd.Parameters.AddWithValue("available", available);

                cmd.ExecuteNonQuery();
                importedCount++;
            }

            LoadBooks();
            LoadFilterGenres();

            MessageBox.Show($"Импорт завершён!", "Импорт", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblStatus.Text = $"✓ Импортировано {importedCount} строк";
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка импорта:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAuthors_Click(object sender, EventArgs e) {
        using var form = new AuthorsForm();
        form.ShowDialog();
        LoadBooks(txtSearch.Text.Trim());
    }
}
