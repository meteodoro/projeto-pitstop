namespace projeto_oficina;

class Program
{
    static List<int> Codigos = new List<int>();
    static List<string> Nomes = new List<string>();
    static List<int> Quantidades = new List<int>();
    static List<double> Custos = new List<double>();
    static double TotalGastosDia = 0;
    static int TotalPedidosDia = 0;
    
    static void Main(string[] args)
    {
        AddItem("Jogo de Pneus Macios", 8, 500.00);
        AddItem("Jogo de Pneus Médios", 6, 450.00);
        AddItem("Jogo de Pneus Duros", 4, 400.00);
        AddItem("Asa Dianteira", 2, 1200.00);
        AddItem("Fluido de Motor", 15, 150.00);
        AddItem("Pastilhas de Freio", 5, 350.00);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- CONTROLE DE PIT STOP ---");
            Console.WriteLine("Selecione uma opção:");
            Console.WriteLine("1 - Menu administrativo");
            Console.WriteLine("2 - Iniciar requisição de pedidos para Pit Stop");
            Console.WriteLine("0 - Sair");
            if (!int.TryParse(Console.ReadLine(), out int menu))
            {
                Console.WriteLine("Opção inválida.");
                Console.ReadKey();
                continue;
            }

            if (menu == 0) break;

            switch (menu)
            {
                case 1: MenuAdministrativo(); break;
                case 2: RequisicaoPitStop(); break;
                default:
                    Console.WriteLine("Opção inválida.");
                    Console.ReadKey();
                    break;
            }
        }
    }
    
    static void AddItem(string nome, int quantidade, double custo)
    {
        Codigos.Add(Codigos.Count + 1);
        Nomes.Add(nome);
        Quantidades.Add(quantidade);
        Custos.Add(custo);
        
    }

    static void MenuAdministrativo()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- ADMINISTRAÇÃO DO ESTOQUE - PIT STOP ---");
            Console.WriteLine("Selecione uma opção:");
            Console.WriteLine("1 - Listar inventário");
            Console.WriteLine("2 - Consultar inventário");
            Console.WriteLine("3 - Entrada de peças");
            Console.WriteLine("4 - Relatório geral - movimentações do dia");
            Console.WriteLine("0 - Sair");
            if (!int.TryParse(Console.ReadLine(), out int menu))
            {
                Console.WriteLine("Opção inválida.");
                Console.ReadKey();
                continue;
            }

            if (menu == 0) break;

            switch (menu)
            {
                case 1: 
                    Console.Clear();
                    ListarInventario(); 
                    Console.ReadKey(); 
                    break;
                case 2: ConsultarInventario(); break;
                case 3: EntradaEstoque(); break;
                case 4: RelatorioGeral(); break;
                default:
                    Console.WriteLine("Opção inválida.");
                    Console.ReadKey();
                    break;
            }
        }
    }
    
    static void ListarInventario()
    {
        Console.WriteLine("--- INVENTÁRIO ---");
        Console.WriteLine("Código | Nome                   | Qtd. em estoque | Custo");
        Console.WriteLine("------------------------------------------------------------");

        for (int i = 0; i < Codigos.Count; i++)
        {
            Console.WriteLine($"{Codigos[i],-6} | " + $"{Nomes[i],-22} | " + $"{Quantidades[i],-16} | " + $"{Custos[i],-7} CC");
        }
    }

    static void ConsultarInventario()
    {
        Console.Clear();
        Console.WriteLine("--- CONSULTAR ---");
        Console.Write("Digite o código do produto para consultar a quantidade em estoque: ");
        if (!int.TryParse(Console.ReadLine(), out int codigo))
        {
            Console.WriteLine("Digite um código válido!");
            Console.ReadKey();
            return;
        }
        
        int indice = Codigos.IndexOf(codigo);
        
        if (indice == -1)
        {
            Console.WriteLine("Produto não encontrado, código inválido.");
        }
        else
        {
            Console.WriteLine($"\nNome: {Nomes[indice]}");
            Console.WriteLine($"Quantidade em estoque: {Quantidades[indice]}");
            if (Quantidades[indice] < 4)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Alerta: Estoque crítico para a corrida!");
                Console.ResetColor();
            }
        }
        Console.ReadKey();
    }

    static void EntradaEstoque()
    {
        int codigo = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- ENTRADA DE PEÇAS ---");
            Console.WriteLine("(Digite 0 para voltar ao menu principal)");
            Console.Write("Digite o código do produto para adicionar nova quantidade ao estoque: ");
            if (!int.TryParse(Console.ReadLine(), out codigo))
            {
                Console.WriteLine("Digite um código válido!");
                Console.ReadKey();
                continue;
            }
            if (codigo == 0) return;
            
            int indice = Codigos.IndexOf(codigo);

            if (indice == -1)
            {
                Console.WriteLine("Produto não encontrado, código inválido.");
                Console.ReadKey();
            }
            else
            {
                int novaQuantidade = 0;
                Console.WriteLine($"\nNome: {Nomes[indice]}");
                Console.WriteLine($"Quantidade atual em estoque: {Quantidades[indice]}");
                Console.Write("Digite a quantidade de peças a ser adicionada ao estoque: ");
                if (!int.TryParse(Console.ReadLine(), out novaQuantidade) || novaQuantidade <= 0)
                {
                    Console.WriteLine("Digite uma quantidade válida!");
                    Console.ReadKey();
                    continue;
                }

                Quantidades[indice] += novaQuantidade;
                Console.WriteLine("\nEstoque atualizado!");
                Console.WriteLine($"Nova quantidade em estoque: {Quantidades[indice]}");
                Console.ReadKey();
                break;
            }
        }
    }

    static void RequisicaoPitStop()
    {
        while (true)
        {
            List<int> codigosPedido = new List<int>();
            List<int> quantidadePedido = new List<int>();
            
            Console.Clear();
            Console.WriteLine("--- REQUISIÇÃO DE PIT STOP ---");
            Console.WriteLine("Selecione o carro desejado:");
            Console.WriteLine("1 - Carro 1");
            Console.WriteLine("2 - Carro 2");
            Console.WriteLine("0 - Voltar ao menu principal");
            if (!int.TryParse(Console.ReadLine(), out int carro) || (carro < 0 || carro > 2))
            {
                Console.WriteLine("Digite uma opção válida!");
                Console.ReadKey();
                continue;
            }

            if (carro == 0) break;
            int codigo = 0;
            int quantidade = 0;
            bool fechouPedido = false;
            
            while(true)
            {
                Console.Clear();
                ListarInventario();
                Console.WriteLine("\nDigite 0 para concluir o pedido.");
                Console.Write("Digite o código da peça desejada: ");
                if (!int.TryParse(Console.ReadLine(), out codigo))
                {
                    Console.WriteLine("Digite um código válido!");
                    Console.ReadKey();
                    continue;
                }
                if (codigo == 0)
                {
                    fechouPedido = true;
                    break;
                }
            
                int indice = Codigos.IndexOf(codigo);
               
                if (indice == -1)
                {
                    Console.WriteLine("Produto não encontrado, código inválido.");
                    Console.ReadKey();
                }
                else
                {
                    Console.Write($"Digite a quantidade desejada de {Nomes[indice]} (Disponível: {Quantidades[indice]}): ");
                    if (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade <= 0 || quantidade > Quantidades[indice])
                    {
                        Console.WriteLine("Quantidade inválida ou estoque insuficiente!");
                        Console.ReadKey();
                        continue;
                    }
                
                    codigosPedido.Add(codigo);
                    quantidadePedido.Add(quantidade);
                    Quantidades[indice] -= quantidade;
                    
                    Console.WriteLine("Produto adicionado ao pedido com sucesso.");
                    Console.ReadKey();
                }
            }
            
            if (fechouPedido && codigosPedido.Count > 0)
            {
                Console.Clear();
                Console.WriteLine($"--- REQUISIÇÃO FINALIZADA COM SUCESSO PARA O CARRO {carro} ---");
                Console.WriteLine("\nPressione qualquer tecla para ir ao orçamento...");
                Console.ReadKey();
                Orcamento(carro, codigosPedido, quantidadePedido);
            }
        }
    }

    static void Orcamento(int carro, List<int> codigosPedido, List<int> quantidadePedido)
    {
        double custoTotal = 0;
        string desconto = "";

        for (var i = 0; i < codigosPedido.Count; i++)
        {
            int indiceProduto = Codigos.IndexOf(codigosPedido[i]);
            double valorItem = Custos[indiceProduto] * quantidadePedido[i];
            custoTotal += valorItem;
        }

        while (true)
        {
            double custoFinal = 0;
            Console.Clear();
            Console.WriteLine("--- ORÇAMENTO DE PIT STOP ---");
            Console.WriteLine("Escolha o motivo da parada:");
            Console.WriteLine("1 - Parada de emergência (acidente, danos na pista)");
            Console.WriteLine("2 - Parada planejada");
            Console.WriteLine("0 - Cancelar pedido");
            if (!int.TryParse(Console.ReadLine(), out int parada) || (parada < 0 || parada > 2))
            {
                Console.WriteLine("Digite uma opção válida!");
                Console.ReadKey();
                continue;
            }

            if (parada == 0)
            {
                for (int i = 0; i < codigosPedido.Count; i++)
                {
                    int indice = Codigos.IndexOf(codigosPedido[i]);
                    Quantidades[indice] += quantidadePedido[i];
                }

                Console.WriteLine("\nPedido cancelado com sucesso.");
                Console.ReadKey();
                break;
            }

            if (parada == 1)
            {
                desconto = "+ 20% (Taxa devido ao caráter de emergência)";
                custoFinal = custoTotal * 1.2;
            }
            else
            {
                desconto = "- 5% (Desconto por solicitação antecipada)";
                custoFinal = custoTotal * 0.95;
            }
            Manifesto(carro, codigosPedido, quantidadePedido, desconto, custoTotal, custoFinal);
            break;
        }
    }

    static void Manifesto(int carro, List<int> codigosPedido, List<int> quantidadePedido, string desconto, double custoTotal, double custoFinal)
    {
        Console.Clear();
        Console.WriteLine("--- MANIFESTO DE PIT STOP ---");
        Console.WriteLine($"Carro escolhido: Carro {carro}");
        Console.WriteLine("\nItens instalados:");
        
        for (int i = 0; i < codigosPedido.Count; i++)
        {
            int indice = Codigos.IndexOf(codigosPedido[i]);
            Console.WriteLine($"Item: {Nomes[indice]} \tQuantidade: {quantidadePedido[i]} \tCusto: {Custos[indice]} CC");
        }

        Console.WriteLine($"Custo total das peças: {custoTotal} CC");
        Console.WriteLine(desconto);
        Console.WriteLine($"Custo final da requisição: {custoFinal} CC");
        
        TotalGastosDia += custoFinal;
        TotalPedidosDia++;
        
        Console.ReadKey();
    }

    static void RelatorioGeral()
    {
        Console.Clear();
        Console.WriteLine("--- RELATÓRIO GERAL DE MOVIMENTAÇÕES ---");
        Console.WriteLine($"Total de créditos gastos no dia até agora: {TotalGastosDia} CC");
        Console.WriteLine($"Total de requisições atendidas no dia até agora: {TotalPedidosDia}");
        Console.WriteLine("\nPressione qualquer tecla para retornar ao menu...");
        Console.ReadKey();
    }
}