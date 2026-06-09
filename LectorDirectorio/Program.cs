using System.IO;

bool bandera = true;

do
{
    Console.WriteLine("Ingrese un path para analizar:");
    string? path = Console.ReadLine();
    if (Directory.Exists(path))
    {
        bandera = false;
        string[] carpetas = Directory.GetDirectories(path);
        string[] archivos = Directory.GetFiles(path);
        FileInfo[] info = new FileInfo[archivos.Length];
        Console.WriteLine("Carpetas en el path ingresado:");
        foreach (string c in carpetas)
        {
            string[] completo = c.Split("\\");
            Console.WriteLine(completo[completo.Length - 1]);
        }
        Console.WriteLine("Archivos en el path ingresado:");
        foreach (string a in archivos)
        {
            int i = 0;
            string[] completo = a.Split("\\");
            info[i] = new FileInfo(a);
            Console.WriteLine($"{completo[completo.Length - 1]}\tTamaño del archivo: {info[i].Length} KB");
            i++;
        }

    }
    else
    {
        Console.WriteLine("El path ingresado no existe.");
    }
} while (bandera);

