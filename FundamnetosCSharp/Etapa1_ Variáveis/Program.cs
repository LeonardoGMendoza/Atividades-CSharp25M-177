////**Objetivo:** entender declaração e atribuição de valores.
////**Atividade 1.1 * *

//using System.Runtime.ConstrainedExecution;
//using System.Threading.Channels;

//string nome = "Leonardo";
//int idade = 47;
//double altura = 1.72;

//Console.WriteLine($"Ola {nome}");
//Console.WriteLine($"tua idade e: {idade}");
//Console.WriteLine($"Tua altura e: {altura}");


////Atividade 1.2
////Crie variáveis para armazenar:
//string nomes = "Notebook";
//int quantidade = 100;
//double preco = 3.000;

//Console.WriteLine($"O nome do Produto e: {nomes}");
//Console.WriteLine($"Sua quantidade em estoque e: {quantidade}");
//Console.WriteLine($"Seu Preco unitario e: {preco}");


////### **Etapa 2 — Entrada de Dados**

////**Objetivo:**ler valores do teclado.

////**Atividade 2.1**
////Peça para o usuário informar seu nome e idade, e armazene nas variáveis correspondentes.

//Console.Write("Informe seu nome e idade");

//string name = Console.ReadLine();
//int old = int.Parse(Console.ReadLine());

////**Atividade 2.2**

////Peça para o usuário informar:

////-O nome de um produto
////- O preço
////- A quantidade em estoque

////Não precisa fazer cálculos ainda, apenas armazene.


//Console.Write("Informar o nome do poduto");

//string nameProduct = Console.ReadLine();
//int quantidades = int.Parse(Console.ReadLine());
//double precos = double.Parse(Console.ReadLine());


////etapa 3 — Saída de Dados
////Objetivo: exibir informações formatadas no console.
////Atividade 3.1
////Usando os dados da Atividade 2.1, exiba a frase:
////Olá, [nome]! Você tem [idade] anos.


//Console.WriteLine("Ola," + name + "!" + "Voce tem " + old + "anos");


////Usando os dados da Atividade 2.2, exiba a frase:
////O produto [nome] custa R$[preço] e temos [quantidade] em estoque.

//Console.WriteLine("O Produro: " + name + "custa R$ :" + precos + "e temos :" + quantidades + "em estoque");

////### **Etapa 4 — Operadores Matemáticos**

////**Objetivo:**aplicar soma, subtração, multiplicação e divisão.

////**Atividade 4.1**

////Peça dois números inteiros e exiba:

////-A soma
////- A subtração
////- A multiplicação
////- A divisão

////Coleta o segundo numero da soma
//Console.WriteLine("Digite 2 numeros inteiros");
//int num1 = int.Parse(Console.ReadLine());
//int num2 = int.Parse(Console.ReadLine());

////faz a soma 
//int soma = num1 + num2;

//Console.WriteLine("O resultado da soma e =" + soma);

////faz a subtracao
//int subtracao = num1 - num2;

//Console.WriteLine("O resultado da soma e =" + subtracao);

////faz a Multiplicacao
//int multiplicacao = num1 * num2;

//Console.WriteLine("O resultado da soma e =" + multiplicacao);

////faz a divisao
//int divisao = num1 / num2;

//Console.WriteLine("O resultado da soma e =" + divisao);


////Etapa 1 — Variáveis
////Atividade 1.1
//string nome = "João";
//int idade = 25;
//double altura = 1.75;
//Console.WriteLine($"Ola {nome}, com {idade} ano(s) de idade e {altura} de altura");

////Console.WriteLine("Nome: " + nome);
////Console.WriteLine("Idade: " + idade);
////Console.WriteLine("Altura: " + altura + "m");

////Atividade 1.2
//string produto = "Caneta";
//int quantidadeEstoque = 150;
//double precoUnitario = 2.50;

//Console.WriteLine("Produto: " + produto);
//Console.WriteLine("Quantidade em estoque: " + quantidadeEstoque);
//Console.WriteLine("Preço unitário: R$" + precoUnitario);

////Etapa 2 — Entrada de Dados
////Atividade 2.1
//Console.Write("Informe seu nome: ");
//string nomeUsuario = Console.ReadLine();

//Console.Write("Informe sua idade: ");
//int idadeUsuario = int.Parse(Console.ReadLine());

////Atividade 2.2
//Console.Write("Informe o nome do produto: ");
//string nomeProduto = Console.ReadLine();

//Console.Write("Informe o preço do produto: ");
//double precoProduto = double.Parse(Console.ReadLine());

//Console.Write("Informe a quantidade em estoque: ");
//int quantidadeProduto = int.Parse(Console.ReadLine());

////Etapa 3 — Saída de Dados
////Atividade 3.1
//Console.WriteLine($"Olá, {nomeUsuario}! Você tem {idadeUsuario} anos.");

////Atividade 3.2
//Console.WriteLine($"O produto {nomeProduto} custa R${precoProduto} e temos {quantidadeProduto} em estoque.");

////Etapa 4 — Operadores Matemáticos
////Atividade 4.1
//Console.Write("Digite o primeiro número inteiro: ");
//int num1 = int.Parse(Console.ReadLine());

//Console.Write("Digite o segundo número inteiro: ");
//int num2 = int.Parse(Console.ReadLine());

//Console.WriteLine("Soma: " + (num1 + num2));
//Console.WriteLine("Subtração: " + (num1 - num2));
//Console.WriteLine("Multiplicação: " + (num1 * num2));
//Console.WriteLine("Divisão: " + ((double)num1 / num2));

////Atividade 4.2
//Console.Write("Digite o preço do produto: ");
//double precoCompra = double.Parse(Console.ReadLine());

//Console.Write("Digite a quantidade comprada: ");
//int quantidadeCompra = int.Parse(Console.ReadLine());

//double valorTotal = precoCompra * quantidadeCompra;
//Console.WriteLine("Valor total da compra: R$" + valorTotal);

////Atividade 4.3
//Console.Write("Digite a primeira nota: ");
//double nota1 = double.Parse(Console.ReadLine());

//Console.Write("Digite a segunda nota: ");
//double nota2 = double.Parse(Console.ReadLine());

//Console.Write("Digite a terceira nota: ");
//double nota3 = double.Parse(Console.ReadLine());

//double media = (nota1 + nota2 + nota3) / 3;
//Console.WriteLine("Média das notas: " + media);

//Etapa 1 — Variáveis
//Atividade 1.1
string nome = "João";
int idade = 25;
double altura = 1.75;
Console.WriteLine($"Ola {nome}, com {idade} ano(s) de idade e {altura} de altura");

//Console.WriteLine("Nome: " + nome);
//Console.WriteLine("Idade: " + idade);
//Console.WriteLine("Altura: " + altura + "m");

//Atividade 1.2
string produto = "Caneta";
int quantidadeEstoque = 150;
double precoUnitario = 2.50;

Console.WriteLine("Produto: " + produto);
Console.WriteLine("Quantidade em estoque: " + quantidadeEstoque);
Console.WriteLine("Preço unitário: R$" + precoUnitario);

//Etapa 2 — Entrada de Dados
//Atividade 2.1
Console.Write("Informe seu nome: ");
string nomeUsuario = Console.ReadLine();

Console.Write("Informe sua idade: ");
int idadeUsuario = int.Parse(Console.ReadLine());

//Atividade 2.2
Console.Write("Informe o nome do produto: ");
string nomeProduto = Console.ReadLine();

Console.Write("Informe o preço do produto: ");
double precoProduto = double.Parse(Console.ReadLine());

Console.Write("Informe a quantidade em estoque: ");
int quantidadeProduto = int.Parse(Console.ReadLine());

//Etapa 3 — Saída de Dados
//Atividade 3.1
Console.WriteLine($"Olá, {nomeUsuario}! Você tem {idadeUsuario} anos.");

//Atividade 3.2
Console.WriteLine($"O produto {nomeProduto} custa R${precoProduto} e temos {quantidadeProduto} em estoque.");

//Etapa 4 — Operadores Matemáticos
//Atividade 4.1
Console.Write("Digite o primeiro número inteiro: ");
int num1 = int.Parse(Console.ReadLine());

Console.Write("Digite o segundo número inteiro: ");
int num2 = int.Parse(Console.ReadLine());

Console.WriteLine("Soma: " + (num1 + num2));
Console.WriteLine("Subtração: " + (num1 - num2));
Console.WriteLine("Multiplicação: " + (num1 * num2));
Console.WriteLine("Divisão: " + ((double)num1 / num2));

//Atividade 4.2
Console.Write("Digite o preço do produto: ");
double precoCompra = double.Parse(Console.ReadLine());

Console.Write("Digite a quantidade comprada: ");
int quantidadeCompra = int.Parse(Console.ReadLine());

double valorTotal = precoCompra * quantidadeCompra;
Console.WriteLine("Valor total da compra: R$" + valorTotal);

//Atividade 4.3
Console.Write("Digite a primeira nota: ");
double nota1 = double.Parse(Console.ReadLine());

Console.Write("Digite a segunda nota: ");
double nota2 = double.Parse(Console.ReadLine());

Console.Write("Digite a terceira nota: ");
double nota3 = double.Parse(Console.ReadLine());

double media = (nota1 + nota2 + nota3) / 3;
Console.WriteLine("Média das notas: " + media);







