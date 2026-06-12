using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace Prova;

public partial class MainWindow : Window
{
    private int cont = 0;
    private readonly string _connectionString = "Data Source=projeto.db";

    public MainWindow()
    {
        InitializeComponent();
        CriarTabelaSeNaoExistir();
        ApagarRegistrosAntigos();
    }

    private void CriarTabelaSeNaoExistir()
    {
        try
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    CREATE TABLE IF NOT EXISTS StatusSistema (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        dataHora TEXT NOT NULL,
                        sistemaOperacional TEXT NOT NULL
                    );";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao inicializar a tabela: {ex.Message}");
        }
    }

    public void Btn_BotaoClicado(object sender, RoutedEventArgs e)
    {
        cont++;
        if (cont > 3)
        {
            cont = 1;
            ApagarRegistrosAntigos();
        }

        if (cont == 1)
        {
            string data = DateTime.Now.ToString("dd/MM/yyyy");
            SalvarNoBanco("Data da Execução", data);
        }
        else if (cont == 2)
        {
            string hora = DateTime.Now.ToString("HH:mm:ss");
            SalvarNoBanco("Hora da Execução", hora); 
        }
        else if (cont == 3)
        {
            string statusSistema = $"OS:{Environment.OSVersion} | CPU:{Environment.ProcessorCount}";
            SalvarNoBanco("Status do Sistema", statusSistema);
        }
    }

    private void SalvarNoBanco(string tipoInformacao, string valorInformacao)
    {
        try
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "INSERT INTO StatusSistema(dataHora, sistemaOperacional) VALUES (@tipo, @valor);";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tipo", tipoInformacao);
                    cmd.Parameters.AddWithValue("@valor", valorInformacao);
                    cmd.ExecuteNonQuery();
                }
                Console.WriteLine("Sucesso, informação salva!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao salvar no banco {ex.Message}");
        }
    }

    public void Btn_CarregarRegistros(object sender, RoutedEventArgs e)
    {
        List<string> itensDoBanco = new List<string>();

        try
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT dataHora, sistemaOperacional FROM StatusSistema ORDER BY id DESC;";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string tipo = reader.GetString(0);
                            string valor = reader.GetString(1);

                            string linhaFormatada = $"[{tipo}] ➡️ {valor}";
                            itensDoBanco.Add(linhaFormatada);
                        }
                    }
                }
            }

            ListaRegistros.ItemsSource = itensDoBanco;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao carregar registros: {ex.Message}");
        }
    }

    private void ApagarRegistrosAntigos()
    {
        try
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM StatusSistema;";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                Console.WriteLine("Banco limpo para o início do novo ciclo!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao limpar o banco: {ex.Message}");
        }
    }
}