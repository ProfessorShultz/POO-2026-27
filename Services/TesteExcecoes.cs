public static class TesteExcecoes
{
    public static void Executar()
    {
        var sistema = new Sistema();
        sistema.RegistarUtilizador(new Utilizador(0, "pessoa", "pessoa@mail.pt", "1234", Perfil.UTILIZADOR_NORMAL));
        sistema.AdicionarEspaco(new Espaco(0, "Sala 1", "Sala de aula", "Piso 1", 30, EstadoEspaco.DISPONIVEL));

        // 5) Reserva sem autenticação
        try
        {
            var r = new Reserva(0, sistema.Utilizadores[0], sistema.Espacos[0], DateTime.Today,
                                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), EstadoReserva.PENDENTE);
            sistema.SolicitarReserva(r); // ainda sem login
        }
        catch (UnauthorizedAccessException ex) { Console.WriteLine("[Sem autenticação] " + ex.Message); }

        // 1) Login inválido
        try { sistema.Autenticar("pessoa@mail.pt", "errada"); }
        catch (UnauthorizedAccessException ex) { Console.WriteLine("[Login] " + ex.Message); }

        sistema.Autenticar("pessoa@mail.pt", "1234"); // login correto

        // 2) Espaço inexistente
        try
        {
            var inexistente = new Espaco(99, "Fantasma", "Sala", "Piso 9", 10, EstadoEspaco.DISPONIVEL);
            var r = new Reserva(0, sistema.UtilizadorAtual!, inexistente, DateTime.Today,
                                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), EstadoReserva.PENDENTE);
            sistema.SolicitarReserva(r);
        }
        catch (KeyNotFoundException ex) { Console.WriteLine("[Espaço] " + ex.Message); }

        // Reserva válida (para depois provocar o conflito)
        sistema.SolicitarReserva(new Reserva(0, sistema.UtilizadorAtual!, sistema.Espacos[0], DateTime.Today,
                                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), EstadoReserva.PENDENTE));

        // 3) Conflito de horários
        try
        {
            sistema.SolicitarReserva(new Reserva(0, sistema.UtilizadorAtual!, sistema.Espacos[0], DateTime.Today,
                                new TimeSpan(10, 30, 0), new TimeSpan(11, 30, 0), EstadoReserva.PENDENTE));
        }
        catch (InvalidOperationException ex) { Console.WriteLine("[Conflito] " + ex.Message); }

        // 4) Dados inválidos
        try
        {
            new Reserva(0, sistema.UtilizadorAtual!, sistema.Espacos[0], DateTime.Today,
                        new TimeSpan(15, 0, 0), new TimeSpan(14, 0, 0), EstadoReserva.PENDENTE);
        }
        catch (ArgumentException ex) { Console.WriteLine("[Dados inválidos] " + ex.Message); }

        // 6) Ficheiro inexistente
        try { new Persistencia("nao_existe.json").CarregarDados(sistema); }
        catch (FileNotFoundException ex) { Console.WriteLine("[Ficheiro] " + ex.Message); }

        // 6) Ficheiro corrompido
        try
        {
            File.WriteAllText("corrompido.json", "{ isto nao e json valido");
            new Persistencia("corrompido.json").CarregarDados(sistema);
        }
        catch (InvalidDataException ex) { Console.WriteLine("[Ficheiro] " + ex.Message); }
    }
}