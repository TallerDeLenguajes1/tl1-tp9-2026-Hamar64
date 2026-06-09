using System.IO;

bool bandera = true;
float KB = 1024;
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
        int i = 0;
        foreach (string a in archivos)
        {
            string[] completo = a.Split("\\");
            info[i] = new FileInfo(a);
            Console.WriteLine($"{completo[completo.Length - 1]}\tTamaño del archivo: {(info[i].Length / KB):F2} KB");
            i++;
        }
        path = path + "\\reporte_archivos.csv";

        if (!Directory.Exists(path))
        {
            FileStream fs = new FileStream(path, FileMode.Create);
            fs.Close();
        }
        File.AppendAllText(path, $"Nombre del archivo;Tamano del archivo;Fecha de modificacion\n");
        for (int j = 0; j < info.Length; j++)
        {
            File.AppendAllText(path, $"{info[j].Name};{(info[j].Length / KB):F2}KB;{info[j].LastWriteTime}");
            if (j != info.Length - 1)
            {
                File.AppendAllText(path, "\n");
            }
        }
    }
    else
    {
        Console.WriteLine("El path ingresado no existe.");
    }
} while (bandera);

