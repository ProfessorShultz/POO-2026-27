using System;
using System.Collections.Generic;
using System.Linq;

public class Sistema
{
    public List<Utilizador> Utilizadores { get; set; }
    public List<Espaco> Espacos { get; set; }
    public List<Reserva> Reservas { get; set; }

    // Utilizador com sessão iniciada (null = ninguém autenticado)
    public Utilizador? UtilizadorAtual { get; private set; }

    public Sistema()
    {
        Utilizadores = new List<Utilizador>();
        Espacos = new List<Espaco>();
        Reservas = new List<Reserva>();
    }

    public void RegistarUtilizador(Utilizador novo)
    {
        if (novo == null)
            throw new ArgumentException("Dados inválidos.");

        if (Utilizadores.Any(u => u.Email.Equals(novo.Email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Já existe um utilizador registado com esse email.");

        novo.Id = Utilizadores.Count > 0 ? Utilizadores.Max(u => u.Id) + 1 : 1;
        Utilizadores.Add(novo);
    }

    // 1) LOGIN INVÁLIDO
    public Utilizador Autenticar(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Dados inválidos: email e password são obrigatórios.");

        Utilizador? user = Utilizadores.FirstOrDefault(u => u.Login(email, password));
        if (user == null)
            throw new UnauthorizedAccessException("Login inválido: email ou password incorretos.");

        UtilizadorAtual = user;
        return user;
    }

    public void TerminarSessao()
    {
        UtilizadorAtual = null;
    }

    public void AdicionarEspaco(Espaco espaco)
    {
        if (espaco == null)
            throw new ArgumentException("Dados inválidos.");

        espaco.Id = Espacos.Count > 0 ? Espacos.Max(e => e.Id) + 1 : 1;
        Espacos.Add(espaco);
    }

    public void SolicitarReserva(Reserva novaReserva)
    {
        // 5) RESERVA SEM AUTENTICAÇÃO
        if (UtilizadorAtual == null || novaReserva == null || novaReserva.Utilizador == null)
            throw new UnauthorizedAccessException("Tentativa de reserva sem autenticação.");

        // 2) ESPAÇO INEXISTENTE
        if (novaReserva.Espaco == null)
            throw new KeyNotFoundException("Espaço inexistente.");

        Espaco? espacoReal = Espacos.FirstOrDefault(e => e.Id == novaReserva.Espaco.Id);
        if (espacoReal == null)
            throw new KeyNotFoundException("Espaço inexistente.");

        // 4) DADOS INVÁLIDOS
        if (novaReserva.HoraFim <= novaReserva.HoraInicio)
            throw new ArgumentException("Dados inválidos: a hora de fim tem de ser depois da hora de início.");

        if (espacoReal.Estado == EstadoEspaco.INDISPONIVEL)
            throw new InvalidOperationException("O espaço selecionado encontra-se indisponível.");

        // 3) CONFLITO DE HORÁRIOS
        novaReserva.Espaco = espacoReal;
        if (novaReserva.verificarConflitos(Reservas))
            throw new InvalidOperationException("Conflito de horários: já existe uma reserva para esse espaço nesse período.");

        novaReserva.Id = Reservas.Count > 0 ? Reservas.Max(r => r.Id) + 1 : 1;
        novaReserva.criarReserva();
        Reservas.Add(novaReserva);
    }

    public void aprovarReserva(int reservaId)
    {
        Reserva? r = Reservas.FirstOrDefault(res => res.Id == reservaId);
        if (r == null)
            throw new KeyNotFoundException("Reserva não encontrada.");

        r.Estado = EstadoReserva.CONFIRMADA;
    }

    public void gerirUtilizadores() { }
    public void gerirEspacos() { }
    public void gerarRelatorios() { }
}