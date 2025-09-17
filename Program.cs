using System.Threading;

namespace First
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Шлях до текстового файлу
            Console.WriteLine("Enter the way to txt");
            string inputPath = Console.ReadLine() ?? "";

            // Якщо файлу нема
            if (!File.Exists(inputPath))
            {
                Console.WriteLine("File not found");
                return;
            }

            Console.Write("Enter the key (num distance) ");

            //Помилковий ключ
            if (!int.TryParse(Console.ReadLine(), out int shift)) 
            {
                Console.WriteLine("invalid key");
                return;
            }
            // Шифрування
            string outputPath = Path.Combine(
                Path.GetDirectoryName(inputPath)!,
                Path.GetFileName(inputPath) + "_endcrypted" + Path.GetExtension(inputPath)
                );

            var cts = new CancellationTokenSource();

            Thread thread = new Thread(() =>

            {
                EncryptFile(inputPath, outputPath, shift, cts.Token);
            });
            Console.WriteLine("Start coding in thread");
            thread.Start();

            Console.WriteLine("Enter any key, for cancel coding");
            Console.ReadKey();
            cts.Cancel();

            thread.Join();
            Console.WriteLine("Program has end the work");
            Console.ReadKey();
        }
        static void EncryptFile(string input, string output, int shift, CancellationToken token)
        {
            try
            {
                string text = File.ReadAllText(input);
                char[] result = new char[text.Length];


                for (int i = 0; i < text.Length; i++)
                {
                    //Відміна шифру
                    if (token.IsCancellationRequested)
                    {
                        Console.WriteLine("\n coding canceled");
                        return;
                    }

                    char c = text[i];
                    if (char.IsLetter(c))
                    {
                        char baseChar = char.IsUpper(c) ? 'A' : 'a';
                        c = (char)(((c + shift - baseChar + 26) % 26) + baseChar);
                    }
                    result[i] = c;

                    Thread.Sleep(1);
                }
                //код зашифрованно
                File.WriteAllText(output, new string(result));
                Console.WriteLine($"\n File coded! Safe : {output}");
            }
            //помилка
            catch (Exception ex)
            {
                Console.WriteLine($"\n problem: {ex.Message}");
            }
        }
    }

}
