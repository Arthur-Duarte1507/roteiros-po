using System;
using System.Windows.Forms;
using Npgsql;

namespace WinFormsPostgres;

public partial class Form1 : Form
{
    private readonly string connString =
        "Host=localhost;Username=postgres;Password=123456;Database=teste_db";

    public Form1()
    {
        InitializeComponent();
    }

    private void btnSalvar_Click(object sender, EventArgs e)
    {
        string nome = txtNome.Text?.Trim() ?? string.Empty;
        string sobrenome = txtSobrenome.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(sobrenome))
        {
            MessageBox.Show("Digite nome e sobrenome.");
            return;
        }

        try
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string insertSql = "INSERT INTO usuarios (nome, sobrenome) VALUES (@nome, @sobrenome)";
                using (var cmd = new NpgsqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("nome", nome);
                    cmd.Parameters.AddWithValue("sobrenome", sobrenome);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Usuario salvo com sucesso!");
            txtNome.Clear();
            txtSobrenome.Clear();
            txtNome.Focus();
            CarregarUsuarios();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao salvar: {ex.Message}");
        }
    }

    private void btnListar_Click(object sender, EventArgs e)
    {
        CarregarUsuarios();
    }

    private void btnExcluir_Click(object sender, EventArgs e)
    {
        if (listUsuarios.SelectedItem is not UsuarioListItem selecionado)
        {
            MessageBox.Show("Selecione um usuario para excluir.");
            return;
        }

        try
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string deleteSql = "DELETE FROM usuarios WHERE id = @id";
                using (var cmd = new NpgsqlCommand(deleteSql, conn))
                {
                    cmd.Parameters.AddWithValue("id", selecionado.Id);
                    int apagados = cmd.ExecuteNonQuery();
                    if (apagados > 0)
                    {
                        MessageBox.Show("Usuario excluido.");
                    }
                    else
                    {
                        MessageBox.Show("Usuario nao encontrado.");
                    }
                }
            }

            CarregarUsuarios();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao excluir: {ex.Message}");
        }
    }

    private void CarregarUsuarios()
    {
        listUsuarios.Items.Clear();

        try
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "SELECT id, nome, sobrenome FROM usuarios ORDER BY id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nome = reader.GetString(1);
                        string sobrenome = reader.GetString(2);
                        listUsuarios.Items.Add(new UsuarioListItem(id, nome, sobrenome));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao listar: {ex.Message}");
        }
    }

    private class UsuarioListItem
    {
        public UsuarioListItem(int id, string nome, string sobrenome)
        {
            Id = id;
            Nome = nome;
            Sobrenome = sobrenome;
        }

        public int Id { get; }
        public string Nome { get; }
        public string Sobrenome { get; }

        public override string ToString()
        {
            return $"{Id} - {Nome} {Sobrenome}";
        }
    }
}
