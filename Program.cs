// See https://aka.ms/new-console-template for more information
using System.Formats.Asn1;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Hello, World!");
        int anoNascimento = 1997;
        int anoAtual = 2026;
        int idade = anoAtual - anoNascimento;
        Console.WriteLine($"A idade é: {idade} anos");


        int valorRecebido = 500;
        bool doacaoAnonima = true;
        char contaPoupanca = 'P'; // 'P' para pessoa física, 'J' para pessoa jurídica
        char contaCorrente = 'C'; // 'C' para conta corrente, 'P' para conta poupança


        Console.WriteLine($"Valor recebido: {valorRecebido} ");

        Console.WriteLine($"Doação anônima: {doacaoAnonima} ");

        if (valorRecebido > 500)
        {
            Console.WriteLine("A conta é corrente");
        }
        else Console.WriteLine("A conta é poupança");


        //float milha = 1.60934f; // 1 milha é aproximadamente 1.60934 quilômetros
        //float valorDasMilhas;
        //Console.WriteLine("Digite o valor das milhas: ");

        //float quilometros = milha * 1.60934; 

        //valorDasMilhas = Convert.ToInt32(Console.ReadLine());
        //Console.WriteLine($"O valor das milhas é de: {valorDasMilhas}");

        double milhas = 10.0;
        double quilometros = milhas * 1.60934;
        Console.WriteLine(milhas + "milhas equivalem a " + quilometros + "quilometros");


        //----------------------------------------------------------------------------

        double largura = 10.5;
        double comprimento = 20.3;

        double area = largura * comprimento;
        Console.WriteLine($"A área do terreno é : {area} ");


        //----------------------------------------------------------------------------


        float aluno1 = 7.2f;
        float aluno2 = 8.3f;
        float aluno3 = 9.1f;

        float media = (aluno1 + aluno2 + aluno3) / 3;
        Console.WriteLine($"A média das notas é: {media}");

        //----------------------------------------------------------------------------

        float pesoContainer = 18.75f;
        float pesoContainer2 = 11.5f;
        float pesoContainer3 = 25.0f;

        int mediaPeso = Convert.ToInt32((pesoContainer + pesoContainer2 + pesoContainer3) / 3);
        Console.WriteLine($"A média dos pesos é: {mediaPeso}");

    }
}
