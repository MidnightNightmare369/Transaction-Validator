using AppLecturaTxt;
using System.Text.Json;
using System.Text.Json.Nodes;

public class Program
{
	static void Main(string[] args)
	{
		try
		{
			String path = "archivo_prueba.txt";
			FilesManagment fileManager = new FilesManagment(path); 
			Console.WriteLine("Cargando archivo...");
			var loadedFile = fileManager.LoadFile();
			fileManager.GetList(loadedFile);


			Boolean op = true;
			do
			{
				Console.WriteLine("\n========================== Bienvenido al menu ==========================");

				Console.WriteLine("Seleccione una opcion:\n1-Ver todas las filas\n2-Ver una fila\n3-Generar archivo de rechazos\n4-Generar reporte de resumen\n========================================================================");
				String choosedOp = Console.ReadLine() ?? "0";

				if (choosedOp == "1")
				{
					fileManager.ShowAllRows();
				}
				else if (choosedOp == "2")
				{
					Console.Write("Ingrese el indice de la fila que desea imprimir: ");
					Int16 nRow = Convert.ToInt16(Console.ReadLine());					
					fileManager.ShowsSingleRow(nRow);
				}else if (choosedOp == "3")
				{
					fileManager.GenerateReporOftRejections(); 
				}else if (choosedOp == "4")
				{
					fileManager.GenerateResume();
				}

				Console.WriteLine("Desea ejecutar otra opcion? s/n");
				if (Console.ReadLine() == "n")
				{
					op = false;
				}
			} while (op);
		}
		catch (InvalidDataException ex)
		{
			Console.WriteLine($"ERROR,la opcion seleccionada es invalida: {ex.Message}");
		}

		Console.WriteLine("========================== Fin de la ejecucion ==========================");
		Console.ReadKey();

	}

}

