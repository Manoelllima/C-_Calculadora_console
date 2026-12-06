double valorUm, valorDois, resultado;
String operacao;

Console.WriteLine("Digite o primeiro valor: ");
valorUm = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite o segundo valor: ");
valorDois = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite a operação (+, -, *, /): ");
operacao = Console.ReadLine();

switch (operacao)
{
    case "+":
        resultado = valorUm + valorDois;
        Console.WriteLine($"O resultado da soma é: {resultado}");
        break;
    case "-":
        resultado = valorUm - valorDois;
        Console.WriteLine($"O resutado da subtração é: {resultado}");
        break;
    case "*":
        resultado = valorUm * valorDois;
        Console.WriteLine($"O resultado da multiplicação é: {resultado}");
        break;
    case "/":
        if (valorDois != 0)
        {
            resultado = valorUm / valorDois;
            Console.WriteLine($"O resultado da divisão é {resultado}");
        }
        else
        {
            Console.WriteLine("Não é possível dividir por zero!");
        }
        break;
}