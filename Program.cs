//declarando as variáveis
double valorUm = 0, valorDois = 0, resultado = 0;
String operacao;
bool continuar = false;

while (true)
{
    //solicitando os valores e a operação ao usuário
    if (!continuar)
    {
       Console.WriteLine("Digite o primeiro valor: ");
        valorUm = Convert.ToDouble(Console.ReadLine()); 
    }

    Console.WriteLine("Digite o segundo valor: ");
    valorDois = Convert.ToDouble(Console.ReadLine());

    //solicitando a operação ao usuário
    Console.WriteLine("Digite a operação (+, -, *, /): ");
    operacao = Console.ReadLine();

    //validando a operação digitada pelo usuário
    if (operacao != "+" && operacao != "-" && operacao != "*" && operacao != "/")
    {
        Console.WriteLine("Operação inválida! Digite uma operação válida.");
        continue;
    }
    else
    {
        calculo(operacao, valorUm, valorDois);
        Console.WriteLine("Deseja continuar? (S/N)");
        string resposta = Console.ReadLine().ToUpper();
        if (resposta == "S")
        {
            continuar = true;
        }
        else
        {
            break;
        }
    }
}


//realizando a operação escolhida pelo usuário
void calculo(string operacao, double valorUm, double valorDois)
{
    switch (operacao)
    {
        case "+":
            resultado = valorUm + valorDois;
            Console.WriteLine($"O resultado da soma é: {resultado}");
            break;
        case "-":
            resultado = valorUm - valorDois;
            Console.WriteLine($"O resultado da subtração é: {resultado}");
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
}