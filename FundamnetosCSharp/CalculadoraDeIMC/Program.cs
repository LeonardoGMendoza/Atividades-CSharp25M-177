//////switch Case

Console.WriteLine("==Calculcadora de IMC");

Console.Write("Digite seu Peso (kg)");

double peso = Convert.ToDouble(Console.ReadLine());

Console.Write("Digite sua altura (m)");

double altura = Convert.ToDouble(Console.ReadLine());

double imc = peso / (altura * altura);

if (imc <= 18.5)
{
    Console.WriteLine($"IMC de {imc:F2} clasificacao baixo peso");
}
else if (imc >= 18.6 && imc <= 24.9)
{
    Console.WriteLine($"IMC de {imc:F2} clasificacao Peso Normal");
}
else if (imc >= 25 && imc <= 29.9)
{
    Console.WriteLine($"IMC de {imc:F2} clasificacao Sobre Peso");
}
else if (imc >= 30 && imc <= 34.9)
{
    Console.WriteLine($"IMC de {imc:F2} clasificacao Obesidade Grau I");
}
else if (imc >= 35 && imc <= 39.9)
{
    Console.WriteLine($"IMC de {imc:F2} clasificacao Obesidade Grau II");
}
else
{
    Console.WriteLine($"IMC de {imc:F2} clasificacao Obesidade Grau III");
}




////Console.WriteLine("== Calculadora de IMC ==");

////Console.Write("Digite seu Peso (kg): ");
////double peso = Convert.ToDouble(Console.ReadLine());

////Console.Write("Digite sua Altura (m): ");
////double altura = Convert.ToDouble(Console.ReadLine());

////double imc = peso / (altura * altura);

////Console.WriteLine($"IMC de {imc:F2} - Classificação: ");

////if (imc <= 18.5)
////    Console.WriteLine("Baixo peso");
////else if (imc <= 24.9)
////    Console.WriteLine("Peso normal");
////else if (imc <= 29.9)
////    Console.WriteLine("Sobrepeso");
////else if (imc <= 34.9)
////    Console.WriteLine("Obesidade Grau I");
////else if (imc <= 39.9)
////    Console.WriteLine("Obesidade Grau II");
////else
////    Console.WriteLine("Obesidade Grau III");




////Console.WriteLine("== Calculadora de IMC ==");

////Console.Write("Digite seu peso (kg): ");
////double peso = Convert.ToDouble(Console.ReadLine());

////Console.Write("Digite sua altura (m): ");
////double altura = Convert.ToDouble(Console.ReadLine());

////double imc = peso / (altura * altura);

////Console.WriteLine($"Seu IMC é: {imc:F2}");

////switch (imc)
////{
////    case <= 18.5:
////        Console.WriteLine("Classificação: Abaixo do peso");
////        break;
////    case >= 18.5 and < 24.9:
////        Console.WriteLine("Classificação: Peso normal");
////        break;
////    case >= 25 and < 30:
////        Console.WriteLine("Classificação: Sobrepeso");
////        break;
////    case >= 30 and < 34.9:
////        Console.WriteLine("Classificação: Obesidade grau I");
////        break;
////    case >= 35 and < 39.9:
////        Console.WriteLine("Classificação: Obesidade grau II");
////        break;
////    case >= 40:
////        Console.WriteLine("Classificação: Obesidade grau III (mórbida)");
////        break;
////    default:
////        Console.WriteLine("Valor de IMC inválido.");
////        break;
////}





////Console.WriteLine("== Calculadora de IMC ==");

////Console.Write("Digite seu peso (kg): ");
////double peso = Convert.ToDouble(Console.ReadLine());

////Console.Write("Digite sua altura (m): ");
////double altura = Convert.ToDouble(Console.ReadLine());

////double imc = peso / (altura * altura);

////Console.WriteLine($"Seu IMC é: {imc:F2}");

////switch (imc)
////{
////    case <= 18.5:
////        Console.WriteLine("Classificação: Abaixo do peso");
////        break;
////    case >= 18.5 and < 24.9:
////        Console.WriteLine("Classificação: Peso normal");
////        break;
////    case >= 25 and < 30:
////        Console.WriteLine("Classificação: Sobrepeso");
////        break;
////    case >= 30 and < 34.9:
////        Console.WriteLine("Classificação: Obesidade grau I");
////        break;
////    case >= 35 and < 39.9:
////        Console.WriteLine("Classificação: Obesidade grau II");
////        break;
////    case >= 40:
////        Console.WriteLine("Classificação: Obesidade grau III (mórbida)");
////        break;
////    default:
////        Console.WriteLine("Valor de IMC inválido.");
////        break;
////}


//try
//{
//    Console.Write("Digite seu peso (kg): ");
//    double peso = Convert.ToDouble(Console.ReadLine());

//    Console.Write("Digite sua altura (m): ");
//    double altura = Convert.ToDouble(Console.ReadLine());

//    if (peso <= 0 || altura <= 0)
//    {
//        Console.WriteLine("Valor de IMC inválido.");
//        return;
//    }

//    double imc = peso / (altura * altura);
//    Console.WriteLine($"Seu IMC é: {imc:F2}");

//    switch (imc)
//    {
//        case <= 18.5:
//            Console.WriteLine("Classificação: Abaixo do peso");
//            break;
//        case >= 18.5 and < 24.9:
//            Console.WriteLine("Classificação: Peso normal");
//            break;
//        case >= 25 and < 30:
//            Console.WriteLine("Classificação: Sobrepeso");
//            break;
//        case >= 30 and < 34.9:
//            Console.WriteLine("Classificação: Obesidade grau I");
//            break;
//        case >= 35 and < 39.9:
//            Console.WriteLine("Classificação: Obesidade grau II");
//            break;
//        case >= 40:
//            Console.WriteLine("Classificação: Obesidade grau III (mórbida)");
//            break;
//        default:
//            Console.WriteLine("Valor de IMC inválido.");
//            break;
//    }
//}
//catch
//{
//    Console.WriteLine("Valor de IMC inválido.");
//}



