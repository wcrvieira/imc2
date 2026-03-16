// Calculadora de IMC

System.Console.WriteLine("Informe seu peso: ");
double peso = Convert.ToDouble(Console.ReadLine());

System.Console.WriteLine("Digite sua altura: ");
double altura = Convert.ToDouble(Console.ReadLine());

double imc = peso / Math.Pow(altura, 2);

System.Console.WriteLine($"Sua altura é {altura}, seu peso é {peso}");
System.Console.WriteLine($"Seu IMC é {imc:F}");                     


