

using System.Text.Json;

public class Persistencia
{
    private readonly string caminhoFicheiro;

    public Persistencia(string caminhoFicheiro = "dados.json")
    {
        if (string.IsNullOrWhiteSpace(caminhoFicheiro))
            throw new ArgumentException("Dados inválidos: caminho do ficheiro em falta.");

        this.caminhoFicheiro = caminhoFicheiro;
    }

    private sealed class DadosSistema
    {
        public List<Utilizador> Utilizadores { get; set; } = new();
        public List<Espaco> Espacos { get; set; } = new();
        public List<Reserva> Reservas { get; set; } = new();
    }

    // Guardar os dados do sistema
    public void GuardarDados(Sistema sistema)
    {
        if (sistema == null)
            throw new ArgumentException("Dados inválidos: sistema nulo.");

        var dados = new DadosSistema
        {
            Utilizadores = sistema.Utilizadores,
            Espacos = sistema.Espacos,
            Reservas = sistema.Reservas
        };

        try
        {
            string json = JsonSerializer.Serialize(dados, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(caminhoFicheiro, json);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new IOException("Não foi possível guardar o ficheiro '" + caminhoFicheiro + "': " + ex.Message, ex);
        }
    }

    // 6) Ficheiros Inexistentes ou Corrompidos 
    public void CarregarDados(Sistema sistema)
    {
        if (sistema == null)
            throw new ArgumentException("Dados inválidos: sistema nulo.");

        if (!File.Exists(caminhoFicheiro))
            throw new FileNotFoundException("Ficheiro inexistente: " + caminhoFicheiro, caminhoFicheiro);

        string json;
        try
        {
            json = File.ReadAllText(caminhoFicheiro);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new IOException("Não foi possível ler o ficheiro '" + caminhoFicheiro + "': " + ex.Message, ex);
        }

        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidDataException("Ficheiro corrompido: está vazio.");

        DadosSistema? dados;
        try
        {
            dados = JsonSerializer.Deserialize<DadosSistema>(json);
        }
        catch (Exception ex)
        {
            throw new InvalidDataException("Ficheiro corrompido ou com dados inválidos: " + ex.Message, ex);
        }

        if (dados == null)
            throw new InvalidDataException("Ficheiro corrompido: sem dados válidos.");

        sistema.Utilizadores = dados.Utilizadores ?? new List<Utilizador>();
        sistema.Espacos = dados.Espacos ?? new List<Espaco>();
        sistema.Reservas = dados.Reservas ?? new List<Reserva>();
    }

    
    public void GuardarUtilizador(Utilizador utilizador)
    {
        if (utilizador == null)
            throw new ArgumentException("Dados inválidos: utilizador nulo.");
        // (por implementar: usar GuardarDados para persistir tudo)
    }
}