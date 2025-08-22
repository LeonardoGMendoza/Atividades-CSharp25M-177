
//        // Solicita o primeiro número
//        Console.Write("Digite o primeiro número: ");
//        double numero1 = Convert.ToDouble(Console.ReadLine());

//        // Solicita o segundo número
//        Console.Write("Digite o segundo número: ");
//        double numero2 = Convert.ToDouble(Console.ReadLine());

//        // Solicita a operação desejada
//        Console.Write("Digite a operação desejada (+, -, *, /): ");
//        string operacao = Console.ReadLine();

//        double resultado;
//        bool operacaoValida = true;

//        // Estrutura condicional para identificar a operação
//        switch (operacao)
//        {
//            case "+":
//                resultado = numero1 + numero2;
//                Console.WriteLine($"Resultado: {numero1} + {numero2} = {resultado}");
//                break;

//            case "-":
//                resultado = numero1 - numero2;
//                Console.WriteLine($"Resultado: {numero1} - {numero2} = {resultado}");
//                break;

//            case "*":
//                resultado = numero1 * numero2;
//                Console.WriteLine($"Resultado: {numero1} * {numero2} = {resultado}");
//                break;

//            case "/":
//                if (numero2 == 0)
//                {
//                    Console.WriteLine("Erro: divisão por zero não é permitida.");
//                }
//                else
//                {
//                    resultado = numero1 / numero2;
//                    Console.WriteLine($"Resultado: {numero1} / {numero2} = {resultado}");
//                }
//                break;

//            default:
//                Console.WriteLine("Operação inválida.");
//                operacaoValida = false;
//                break;
//        }

//        // Finaliza o programa
//        if (operacaoValida)
//        {
//            Console.WriteLine("Operação concluída com sucesso.");
//        }

//        Console.WriteLine("Pressione qualquer tecla para sair...");
//        Console.ReadKey();


////sistema simple de mercado

//        // Lista de produtos disponíveis no mercado
//        Dictionary<int, (string nome, double preco)> produtos = new Dictionary<int, (string, double)>()
//        {
//            {1, ("Arroz", 5.99)},
//            {2, ("Feijão", 6.49)},
//            {3, ("Macarrão", 3.75)},
//            {4, ("Leite", 4.89)},
//            {5, ("Açúcar", 3.99)}
//        };

//        double total = 0;
//        string continuar;

//        Console.WriteLine("=== Bem-vindo ao Mercado ===");

//        do
//        {
//            Console.WriteLine("\nProdutos disponíveis:");
//            foreach (var item in produtos)
//            {
//                Console.WriteLine($"{item.Key} - {item.Value.nome} - R$ {item.Value.preco:F2}");
//            }

//            Console.Write("\nDigite o número do produto que deseja comprar: ");
//            int codigoProduto;
//            bool produtoValido = int.TryParse(Console.ReadLine(), out codigoProduto);

//            if (produtoValido && produtos.ContainsKey(codigoProduto))
//            {
//                Console.Write("Digite a quantidade: ");
//                int quantidade = Convert.ToInt32(Console.ReadLine());

//                double subtotal = produtos[codigoProduto].preco * quantidade;
//                total += subtotal;

//                Console.WriteLine($"Adicionado: {quantidade} x {produtos[codigoProduto].nome} = R$ {subtotal:F2}");
//            }
//            else
//            {
//                Console.WriteLine("Produto inválido!");
//            }

//            Console.Write("\nDeseja comprar outro produto? (s/n): ");
//            continuar = Console.ReadLine().ToLower();

//        } while (continuar == "s");

//        Console.WriteLine($"\nTotal da compra: R$ {total:F2}");
//        Console.WriteLine("Obrigado pela compra!");
//        Console.WriteLine("Pressione qualquer tecla para sair...");
//        Console.ReadKey();

//DESAFIO
//Desenvolva uma calculadora em C# que utilize **estruturas condicionais** para realizar operações matemáticas.
//O programa deve:

//1.Solicitar ao usuário dois números.
//2. Solicitar ao usuário a operação desejada (`+`, `-`, `*`, `/`).
//3. Usar estruturas condicionais (`if/else` ou `switch`) para identificar a operação escolhida.
//4. Exibir o resultado da operação.
//5. Tratar divisões por zero, exibindo uma mensagem de erro adequada.

//ENTREGA
//Arquivo entregue deve estar no formato **.cs** contendo o código-fonte do programa.

//CRITÉRIOS DE AVALIAÇÃO

//1. O programa solicita dois números ao usuário?
//2. O programa solicita a operação desejada (`+`, `-`, `*`, `/`)?
//3. Utilizou estruturas condicionais para identificar a operação escolhida?
//4. Exibiu corretamente o resultado da operação?
//5. Tratou a divisão por zero de forma adequada?
//6. O código está organizado e de fácil leitura?

        try
        {
            // 1. Solicita o primeiro número
            Console.Write("Digite o primeiro número: ");
            double numero1 = Convert.ToDouble(Console.ReadLine());

            // 2. Solicita o segundo número
            Console.Write("Digite o segundo número: ");
            double numero2 = Convert.ToDouble(Console.ReadLine());

            // 3. Solicita a operação desejada
            Console.Write("Digite a operação desejada (+, -, *, /): ");
            string operacao = Console.ReadLine();

            double resultado;
            bool operacaoValida = true;

            // 4. Estrutura condicional para identificar a operação
            if (operacao == "+")
            {
                resultado = numero1 + numero2;
                Console.WriteLine($"Resultado: {numero1} + {numero2} = {resultado}");
            }
            else if (operacao == "-")
            {
                resultado = numero1 - numero2;
                Console.WriteLine($"Resultado: {numero1} - {numero2} = {resultado}");
            }
            else if (operacao == "*")
            {
                resultado = numero1 * numero2;
                Console.WriteLine($"Resultado: {numero1} * {numero2} = {resultado}");
            }
            else if (operacao == "/")
            {
                // 5. Trata divisão por zero
                if (numero2 == 0)
                {
                    Console.WriteLine("Erro: divisão por zero não é permitida.");
                    operacaoValida = false;
                }
                else
                {
                    resultado = numero1 / numero2;
                    Console.WriteLine($"Resultado: {numero1} / {numero2} = {resultado}");
                }
            }
            else
            {
                Console.WriteLine("Operação inválida.");
                operacaoValida = false;
            }

            // 6. Mensagem final
            if (operacaoValida)
            {
                Console.WriteLine("Operação concluída com sucesso.");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Erro: Entrada inválida. Certifique-se de digitar números válidos.");
        }

        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();

