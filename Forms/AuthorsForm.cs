using LibraryApp.Database;
using Npgsql;
using System.Data;

namespace LibraryApp.Forms;

public partial class AuthorsForm : Form {
    public AuthorsForm() {
        InitializeComponent();

        this.Load += (s, e) => LoadAuthors();
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnRefresh.Click += (s, e) => LoadAuthors();
        dgvAuthors.DoubleClick += BtnEdit_Click;

        dgvAuthors.Sorted += (s, e) => {
            foreach (DataGridViewColumn col in dgvAuthors.Columns) {
                col.HeaderText = col.HeaderText.Replace(" ▲", "").Replace(" ▼", "");
                if (col == dgvAuthors.SortedColumn)
                    col.HeaderText += dgvAuthors.SortOrder == SortOrder.Ascending ? " ▲" : " ▼";
            }
        };
    }

    private void LoadAuthors() {
        try {
            using var conn = DatabaseHelper.GetConnection();
            const string sql = @"
                SELECT
                    id AS ""ID"",
                    last_name AS ""Фамилия"",
                    first_name AS ""Имя"",
                    birth_year AS ""Год рождения""
                FROM authors
                ORDER BY id";

            using var cmd = new NpgsqlCommand(sql, conn);
            var adapter = new NpgsqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);

            dgvAuthors.DataSource = table;

            if (dgvAuthors.Columns.Count > 0) {
                dgvAuthors.Columns["ID"].Width = 50;
                dgvAuthors.Columns["Фамилия"].Width = 200;
                dgvAuthors.Columns["Имя"].Width = 200;
                dgvAuthors.Columns["Год рождения"].Width = 120;
            }

            lblStatus.Text = $"Всего авторов: {table.Rows.Count}";
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка загрузки авторов:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int? GetSelectedAuthorId() {
        if (dgvAuthors.CurrentRow == null) {
            MessageBox.Show("Выберите автора в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
        return Convert.ToInt32(dgvAuthors.CurrentRow.Cells["ID"].Value);
    }

    private void BtnAdd_Click(object sender, EventArgs e) {
        using var form = new AuthorEditForm();
        if (form.ShowDialog() == DialogResult.OK) {
            LoadAuthors();
            lblStatus.Text = "✓ Автор добавлен";
        }
    }

    private void BtnEdit_Click(object sender, EventArgs e) {
        int? id = GetSelectedAuthorId();
        if (id == null) return;

        using var form = new AuthorEditForm(id.Value);
        if (form.ShowDialog() == DialogResult.OK) {
            LoadAuthors();
            lblStatus.Text = "✓ Автор обновлён";
        }
    }

    private void BtnDelete_Click(object sender, EventArgs e) {
        int? id = GetSelectedAuthorId();
        if (id == null) return;

        string fullName = $"{dgvAuthors.CurrentRow!.Cells["Фамилия"].Value} {dgvAuthors.CurrentRow.Cells["Имя"].Value}".Trim();

        var confirm = MessageBox.Show(
            $"Удалить автора «{fullName}»?\nВнимание: связанные книги также могут быть удалены.",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        try {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand("DELETE FROM authors WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id.Value);
            int affected = cmd.ExecuteNonQuery();

            if (affected > 0) {
                LoadAuthors();
                lblStatus.Text = $"✓ Автор «{fullName}» удалён";
            }
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
