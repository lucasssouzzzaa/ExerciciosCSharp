namespace C_;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!");

        // int idade = 25;
        // double altura = 1.75;
        // string nome = "Lucas";
        // bool ativo = true;

        // Console.WriteLine(idade);
        // Console.WriteLine(altura);
        // Console.Write(nome);
        // Console.Write(ativo);

// // Entrada de dados
//  Console.WriteLine("Digite seu nome:");
//  // nome recebe o que foi digitando e armazena
//  string nome = Console.ReadLine();

//  Console.WriteLine("Digite sua idade: ");
// // // pega o resultado digitado, que é uma string, e coverte para int.
//  int idade = int.Parse(Console.ReadLine());

// // //Concatenação dos dados:
//  Console.WriteLine("nome:" + nome);
//  Console.WriteLine("idade:" + idade);

// // Interpolação de dados
//  Console.WriteLine($"Olá, eu sou {nome}, tenho {idade} anos.");

// // //adição
//  int n1 = 10;
//  int n2 = 5;
//  int soma = n1 + n2;

// Console.WriteLine("soma:" + soma);

//  //Operadores Matemáticos
//  // soma -> int soma = a + b
//  //subtração -> int sub = a - b
//  // multiplicação -> int mult = a * b
//  // divisão -> int div = a / b
//  // resto da divisão -> int resto = a % b

// // // Operadores Relacionais
// // // retorna sempre booleano (verdadeiro ou falso)
// // // Igual -> num1 == num2 
// // // Diferente num1 != num2 
// // // Maior -> num1 > num2
// // // MaiorOuIgual -> num1 >= num2
// // // Menor -> num1 < num2
// // // MenorOuIgual -> num1 <= num2

//  int idade = 18;

//  bool maiorDeIdade = idade >= 18;
//  bool menorDeIdade = idade < 18;


//  Console.WriteLine("Maior de idade: " + maiorDeIdade);
//  Console.WriteLine("Menor de idade: " + menorDeIdade);


// // Operadores Lógicos
// /*
//  -> valida se todas as condições forem verdadeiras, se forem, ele retorna true - caso contrario, retorna false.
//  -> amarelo && branco   -> false
//  -> branco && branco   -> true

//  Operador OR(OU) -> ||
//  -> valida se pelo menos uma condição é verdadeira, se for, retorna true, se as duas fore, falsas, retorna falso.
//  -> hoje == "Sexta" || hoje == "Sábado"      -> true
//  -> hoje == "Segunda" || hoje == "Sábado"     -> false

//  Operador NOT (NÃO) -> !
//  -> inverte  a condição, se for true vira false e se for false vira true.
//  -> !true  -> false
//  -> !false  -> true
// */

//  bool condicao1 = true;
//  bool condicao2 = false;

//  Console.WriteLine(condicao1 && condicao2); //false
//  Console.WriteLine(condicao1 || condicao2); //true
//  Console.WriteLine(!condicao1); //false

//  int idade = 20;
//  bool possuiCarteira = false;

//  bool podeDirigir = idade >= 18 && possuiCarteira;
//  Console.WriteLine("Pode dirigir: " + podeDirigir); //false


//  int numero = 5; 

//  bool resultado = numero < 0 || numero > 10;

//  Console.WriteLine("Fora do intervalo 0 a 10: " + resultado); // false

// bool estaChovendo = false;

// Console.WriteLine(!estaChovendo); // true


// EX 1
// int num = int.Parse(Console.ReadLine());
// Console.WriteLine(num * 2);

// //EX 2
// int a = int.Parse(Console.ReadLine());
// int b = int.Parse(Console.ReadLine());
// Console.WriteLine(a + b);

// //EX 3
// int num = int.Parse(Console.ReadLine());
// if (num % 2 == 0);
// Console.WriteLine("par");
// else 
// Console.WriteLine("impar");

 // EX 4 
// int a = int.Parse(Console.ReadLine());
// int b = int.Parse(Console.ReadLine());

// if (a > b)
// Console.WriteLine(a);

// else
// Console.WriteLine(b);

// //EX 5

// int idade = int.Parse(Console.ReadLine());

// if (idade >= 18)
// Console.WriteLine("Maior de idade");
// else
// Console.WriteLine("Menor de idade");

    }
}