using System.Security.Cryptography.X509Certificates;

namespace OrganizadorDeArquivos.Classes;
public class Organizador
{
    public void Organiza(string Pasta)
    {
        try
        {
            Pasta.TrimEnd('/', '\\');
            if (!Directory.Exists(Pasta))
            {
                Console.WriteLine("\nErro: A pasta não existe!");
                return;
            }
            string[] Arquivos = Directory.GetFiles(Pasta);
            if (Arquivos.Length == 0)
            {
                Console.WriteLine("\nErro: Nenhum arquivo para organizar!");
                return;
            }
            foreach(var i in Arquivos)
            {
                string Extensao = Path.GetExtension(i);
                string NomePasta = Extensao.Trim('.');
                string NomeArquivo = Path.GetFileNameWithoutExtension(i);
                string PastaDestino = Path.Combine(Pasta,NomePasta);

                if (!Directory.Exists(PastaDestino))
                {
                    Directory.CreateDirectory(PastaDestino);
                }
                string ArquivoDestino = Path.Combine(PastaDestino, NomeArquivo + Extensao);
                int Contador = 1;
                while (File.Exists(ArquivoDestino))
                {
                    string NovoNome = NomeArquivo + $"({Contador})";
                    ArquivoDestino = Path.Combine(PastaDestino, NovoNome + Extensao);
                    Contador++;
                }
                File.Move(i, ArquivoDestino);
                
            }
            Console.WriteLine("\nArquivos Organizados com sucesso!");

        }
        catch(Exception E)
        {
            Console.WriteLine($"\nErro: {E.Message}");
        }
        
    }
}