public class Espaco
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string TipoEspaco { get; set; }
    public string Localizacao { get; set; }
    public int CapacidadeMaxima { get; set; }
    public EstadoEspaco Estado { get; set; }

    public List<Equipamento> ListaE { get; set; }

    // Construtor
    public Espaco(int id, string nome, string tipoEspaco,
                  string localizacao, int capacidadeMaxima,
                  EstadoEspaco estado)
    {
        // Dados inválidos
        if (string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(tipoEspaco) ||
            string.IsNullOrWhiteSpace(localizacao))
            throw new ArgumentException("Dados inválidos: nome, tipo e localização do espaço são obrigatórios.");

        if (capacidadeMaxima <= 0)
            throw new ArgumentException("Dados inválidos: a capacidade máxima tem de ser superior a zero.");

        Id = id;
        Nome = nome;
        TipoEspaco = tipoEspaco;
        Localizacao = localizacao;
        CapacidadeMaxima = capacidadeMaxima;
        Estado = estado;
        ListaE = new List<Equipamento>();
    }

    public void AdicionarEspaco()
    {
    }

    public void AlterarEspaco()
    {
    }

    public void RemoverEspaco()
    {
    }

    public void adicionarEquipamento()
    {
    }

    public void removerEquipamento()
    {
    }
}