using LibraryApp.Database;
using Npgsql;

namespace LibraryApp.Forms;

// Вспомогательный класс для хранения ID и имени в ComboBox
public class ComboItem {
    public int Id { get; set; }
    public string Name { get; set; }
    public ComboItem(int id, string name) { Id = id; Name = name; }
    public override string ToString() => Name;
}

public partial class BookForm : Form {
    public int? BookId { get; private set; }  // null = режим добавления

    public BookForm(int? bookId = null) {
        InitializeComponent();
        BookId = bookId;

        btnSave.Click += BtnSave_Click;
        btnCancel.Click += (s, e) => this.Close();

        LoadAuthorsAndGenres();

        if (bookId.HasValue) {
            this.Text = "Редактировать книгу";
            LoadBookData(bookId.Value);
        }
        else {
            this.Text = "Добавить книгу";
        }
    }

    // Заполнить выпадающие списки авторов и жанров
    private void LoadAuthorsAndGenres() {
        try {
            using var conn = DatabaseHelper.GetConnection();

            // Авторы
            using (var cmd = new NpgsqlCommand("SELECT id, last_name || ' ' || first_name AS name " + "FROM authors ORDER BY last_name", conn))
            using (var reader = cmd.ExecuteReader()) {
                cmbAuthor.Items.Clear();
                while (reader.Read()) {
                    cmbAuthor.Items.Add(new ComboItem(
                    reader.GetInt32(0),
                    reader.GetString(1)));
                }
            }

            // Жанры
            using (var cmd = new NpgsqlCommand("SELECT id, name FROM genres ORDER BY name", conn))
            using (var reader = cmd.ExecuteReader()) {
                cmbGenre.Items.Add(new ComboItem(0, "— без жанра —"));
                while (reader.Read()) {
                    cmbGenre.Items.Add(new ComboItem(reader.GetInt32(0), reader.GetString(1)));
                }
            }

            if (cmbGenre.Items.Count > 0) cmbGenre.SelectedIndex = 0;
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Для редактирования: загрузить данные книги
    private void LoadBookData(int bookId) {
        using var conn = DatabaseHelper.GetConnection();
        using var cmd = new NpgsqlCommand("SELECT title, author_id, genre_id, price, year_published, available " + "FROM books WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", bookId);

        using var reader = cmd.ExecuteReader();
        if (reader.Read()) {
            txtTitle.Text = reader.GetString(0);
            txtPrice.Text = reader.IsDBNull(3) ? "" : reader.GetDecimal(3).ToString("F2");
            txtYear.Text = reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString();
            chkAvailable.Checked = reader.GetBoolean(5);

            // Выбрать нужного автора в ComboBox
            int authorId = reader.GetInt32(1);
            for (int i = 0; i < cmbAuthor.Items.Count; i++)
                if (((ComboItem)cmbAuthor.Items[i]).Id == authorId) {
                    cmbAuthor.SelectedIndex = i;
                    break;
                }

            // Выбрать нужный жанр
            int? genreId = reader.IsDBNull(2) ? null : reader.GetInt32(2);
            for (int i = 0; i < cmbGenre.Items.Count; i++)
                if (((ComboItem)cmbGenre.Items[i]).Id == (genreId ?? 0)) {
                    cmbGenre.SelectedIndex = i;
                    break;
                }
        }
    }

    private void BtnSave_Click(object sender, EventArgs e) {
        // Валидация
        if (string.IsNullOrWhiteSpace(txtTitle.Text)) {
            MessageBox.Show("Введите название книги.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return;
        }
        if (cmbAuthor.SelectedItem == null) {
            MessageBox.Show("Выберите автора.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try {
            int authorId = ((ComboItem)cmbAuthor.SelectedItem).Id;
            int? genreId = ((ComboItem)cmbGenre.SelectedItem!).Id == 0 ? null : ((ComboItem)cmbGenre.SelectedItem).Id;
            decimal? price = decimal.TryParse(txtPrice.Text, out var p) ? p : null;
            int? year = int.TryParse(txtYear.Text, out var y) ? y : null;

            using var conn = DatabaseHelper.GetConnection();

            if (BookId == null)
                InsertBook(conn, txtTitle.Text, authorId, genreId, price, year);
            else
                UpdateBook(conn, BookId.Value, txtTitle.Text, authorId, genreId, price, year, chkAvailable.Checked);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex) {
            MessageBox.Show(DatabaseHelper.GetFriendlyError(ex), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void InsertBook(NpgsqlConnection conn, string title, int authorId, int? genreId, decimal? price, int? year) {
        const string sql = @"
            INSERT INTO books (title, author_id, genre_id, price, year_published)
            VALUES (@title, @author, @genre, @price, @year)";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("title", title);
        cmd.Parameters.AddWithValue("author", authorId);
        cmd.Parameters.AddWithValue("genre", (object?)genreId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("price", (object?)price ?? DBNull.Value);
        cmd.Parameters.AddWithValue("year", (object?)year ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    private static void UpdateBook(NpgsqlConnection conn, int bookId, string title, int authorId, int? genreId, decimal? price, int? year, bool available) {
        const string sql = @"
            UPDATE books
            SET title = @title, author_id = @author, genre_id = @genre, price = @price, year_published = @year, available = @available
            WHERE id = @id";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", bookId);
        cmd.Parameters.AddWithValue("title", title);
        cmd.Parameters.AddWithValue("author", authorId);
        cmd.Parameters.AddWithValue("genre", (object?)genreId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("price", (object?)price ?? DBNull.Value);
        cmd.Parameters.AddWithValue("year", (object?)year ?? DBNull.Value);
        cmd.Parameters.AddWithValue("available", available);
        cmd.ExecuteNonQuery();
    }
}
