namespace OrganizadorDeArquivos;
using OrganizadorDeArquivos.Classes;
class Program
{
    static void Main(string[] args)
    {
        Organizador O = new Organizador();
        int N = -1;
        do
        {
            Console.Clear();
            Console.WriteLine("--- Organizador de Arquivos ---\n");
            Console.WriteLine("1 - Organizar");
            Console.WriteLine("0 - Sair\n");

            Console.Write("Opção: ");

            try
            {
                N = int.Parse(Console.ReadLine());
                switch (N)
                {
                    case 1:
                        Console.WriteLine("Insira o caminho da pasta que deseja organizar\nEx: /home/seu_usuario/Downloads");
                        Console.Write("Caminho: ");
                        string Pasta = Console.ReadLine();
                        O.Organiza(Pasta);
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Erro: Número inválido\n");
                        break;
                }
            }
            catch (Exception E)
            {
                Console.WriteLine($"Erro: {E.Message}\n");
                
            }

            Console.Write("Insira qualquer tecla para prosseguir...");
            Console.ReadKey();

        }while(N!=0);
        
    }
}
