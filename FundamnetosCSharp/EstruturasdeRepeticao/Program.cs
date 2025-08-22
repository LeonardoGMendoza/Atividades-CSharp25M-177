//int i = 0;

//while ( i < 5)
//{
//    Console.WriteLine("Numero" + i);
//    i++;
//}

//int i = 0;

//do
//{
//    Console.WriteLine("Numero" + i);
//    i++;
//}while(


//for (int i = 0; i < 5; i++)
//{
//    Console.WriteLine("Numero" + i);
//}


//////switch Case

//Console.WriteLine("==Calculcadora de IMC");
//bool calculcarNovamente = false;

////executar uma vez:  do while
//do
//{
//    Console.Write("Digite seu Peso (kg)");

//    double peso = Convert.ToDouble(Console.ReadLine());

//    Console.Write("Digite sua altura (m)");

//    double altura = Convert.ToDouble(Console.ReadLine());

//    double imc = peso / (altura * altura);

//    if (imc <= 18.5)
//    {
//        Console.WriteLine($"IMC de {imc:F2} clasificacao baixo peso");
//    }
//    else if (imc >= 18.6 && imc <= 24.9)
//    {
//        Console.WriteLine($"IMC de {imc:F2} clasificacao Peso Normal");
//    }
//    else if (imc >= 25 && imc <= 29.9)
//    {
//        Console.WriteLine($"IMC de {imc:F2} clasificacao Sobre Peso");
//    }
//    else if (imc >= 30 && imc <= 34.9)
//    {
//        Console.WriteLine($"IMC de {imc:F2} clasificacao Obesidade Grau I");
//    }
//    else if (imc >= 35 && imc <= 39.9)
//    {
//        Console.WriteLine($"IMC de {imc:F2} clasificacao Obesidade Grau II");
//    }
//    else
//    {
//        Console.WriteLine($"IMC de {imc:F2} clasificacao Obesidade Grau III");
//    }
//    Console.WriteLine("Dseja calculcar o IMC novamente? ( 1 = sim , 2 = nao)");
//    int descisao = Convert.ToInt32(Console.ReadLine());

//    switch (descisao)
//    {
//        case 1:
//            calculcarNovamente = true; break;
//        case 2:
//            calculcarNovamente = false; break;
//        default:
//            Console.WriteLine("Numero invalido digite novamente");
//            break;
//    }
//} while (calculcarNovamente == true);


bool calcularNovamente;

do
{
    Console.WriteLine("== Calculadora de IMC ==");

    // Entrada de dados
    Console.Write("Digite seu peso (kg): ");
    double peso = Convert.ToDouble(Console.ReadLine());

    Console.Write("Digite sua altura (m): ");
    double altura = Convert.ToDouble(Console.ReadLine());

    // Cálculo do IMC
    double imc = peso / (altura * altura);
    Console.WriteLine($"Seu IMC é: {imc:F2}");

    // Classificação
    if (imc < 18.5)
        Console.WriteLine("Classificação: Abaixo do peso");
    else if (imc < 25)
        Console.WriteLine("Classificação: Peso normal");
    else if (imc < 30)
        Console.WriteLine("Classificação: Sobrepeso");
    else if (imc < 35)
        Console.WriteLine("Classificação: Obesidade Grau I");
    else if (imc < 40)
        Console.WriteLine("Classificação: Obesidade Grau II");
    else
        Console.WriteLine("Classificação: Obesidade Grau III");

    // Pergunta se deseja calcular novamente
    bool decisaoValida = false;
    calcularNovamente = false;

    do
    {
        Console.WriteLine("\nDeseja calcular o IMC novamente? (1 = sim, 2 = não)");
        int decisao = Convert.ToInt32(Console.ReadLine());

        switch (decisao)
        {
            case 1:
                calcularNovamente = true;
                decisaoValida = true;
                break;

            case 2:
                calcularNovamente = false;
                decisaoValida = true;
                break;

            default:
                Console.WriteLine("Opção inválida. Digite 1 para sim ou 2 para não.");
                break;
        }

    } while (!decisaoValida);

} while (calcularNovamente);
    