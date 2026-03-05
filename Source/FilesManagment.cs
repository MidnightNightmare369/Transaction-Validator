using System.Globalization;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace AppLecturaTxt;


public class FilesManagment
{
	private String path = string.Empty;
	private List<Row> rowList = new List<Row>();
	private String dateFormat = "yyyy-MM-dd";
	private HashSet<string> viewedIds = new HashSet<string>();
	private HashSet<string> viewedSequences = new HashSet<string>();
	private String rejectedReportText = String.Empty;
	private String rejectedFilePath = String.Empty;
	private Int32 acceptedRegistersCount = 0;
	private Int32 rejectedRegistersCount = 0;

	/// <summary>
	/// Constructor
	/// </summary>
	/// <param name="path"></param>
	public FilesManagment(String path)
	{
		this.path = path;
	}

	/// <summary>
	/// Genera un resumen en formato JSON con estadísticas de los registros procesados.
	/// </summary>
	/// <remarks>
	/// Crea un archivo de resumen que contiene:
	/// - Fecha de generación
	/// - Conteos de registros (total, aceptados, rechazados)
	/// - Nombre del archivo de rechazos
	/// - Sumatoria de CashValue agrupada por fecha (solo aceptados)
	/// - Sumatoria de CashValue agrupada por cajero (todos los estados)
	/// Si ocurre un error durante la creación del archivo, se muestra el mensaje de error en consola.
	/// </remarks>
	public void GenerateResume()
	{
		try
		{
			String reportPath = $"Resumen{path}";
			String savePath = String.Empty;
			String rejectedFileName = (!String.IsNullOrEmpty(rejectedFilePath)) ? Path.GetFileName(rejectedFilePath) : "No se ha generado reporte de rechazos";

			var cashSumByDate = rowList
				.Where(row => row.ServiceState.Equals("Accepted"))
				.GroupBy(row => row.DateSettlement)
				.Select(group => new
				{
					Date = group.Key,
					SumCashValue = group.Sum(r => r.CashValue)
				});
			var cashSumByTeller = rowList
				.GroupBy(row => row.TellerId)
				.Select(group => new
				{
					TellerId = group.Key,
					CashValue = group.Sum(r => r.CashValue)
				});

			String cashSumByDateMsg = String.Join(",", cashSumByDate.Select(row => $"\n\t{{ \"fecha\": \"{row.Date.ToShortDateString()}\", \"sumaCashValue\": {row.SumCashValue} }}"));
			String cashSumByTellerMsg = String.Join(",", cashSumByTeller.Select(row => $"\n\t{{ \"tellerId\": \"{row.TellerId}\", \"cashvalueTotal\": \"{row.CashValue}\" }}"));
			
			using (FileStream fs = new FileStream(reportPath, FileMode.OpenOrCreate, FileAccess.Write))
			using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
			{				
				writer.WriteLine("{\n" +
					$"\"fechaGenerado\": \"{DateTime.Now.ToString()}\",\n" +
					$"\"totalRegistros\": {acceptedRegistersCount + rejectedRegistersCount},\n" +
					$"\"registrosAceptados\": {acceptedRegistersCount},\n" +
					$"\"registrosRechazados\": {rejectedRegistersCount},\n" +
					$"\"nombreArchivoRechazos\": \"{rejectedFileName}\",\n" +
					$"\"sumatoriaCashValuePorFecha\": [{cashSumByDateMsg}\n],\n" +
					$"\"sumatoriaCashPorCajero\": [{cashSumByTellerMsg}\n]\n" +
					"}");
				savePath = fs.Name;
			}
			Console.WriteLine($"Resumen generado exitosamente en la ruta:\n\t{savePath}");
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Ha ocurrido un error inesperado {ex.Message}");
		}
	}

	/// <summary>
	/// Genera un reporte de rechazos y lo guarda en un archivo.
	/// </summary>
	/// <remarks>
	/// Crea un archivo de texto con los datos de rechazos acumulados durante el procesamiento.
	/// El archivo se genera con un encabezado que incluye la fecha y hora de generación.
	/// Si ocurre un error durante la creación del archivo, se muestra el mensaje de error en consola.
	/// </remarks>
	public void GenerateReporOftRejections()
	{
		try
		{
			String reportPath = $"Rechazos{path}";
			using (FileStream fs = new FileStream(reportPath, FileMode.OpenOrCreate, FileAccess.Write))
			using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
			{
				writer.WriteLine($"================= Archivo generado el: {DateTime.Now.ToString()} =================");
				writer.WriteLine(rejectedReportText);
				rejectedFilePath = fs.Name;
			}
			Console.WriteLine($"Reporte generado exitosamente en la ruta:\n\t{rejectedFilePath}");
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Ha ocurrido un error inesperado {ex.Message}");
		}
	}

	/// <summary>
	/// Muestra las filas de la tabla en un formato "espaciado" por tabs
	/// </summary>
	/// <remarks>Si la lista esta vacia, se muestra un mensaje indicado que no hay datos.</remarks>
	public void ShowAllRows()
	{
		try
		{
			if (rowList.Count == 0) { Console.WriteLine("No hay datos en la lista, compruebe que el archivo se cargo correctamente"); }
			Console.WriteLine("\nId|Sequence|ServiceName|ServiceState|CashValue|TellerId|DateSettlement|");
			foreach (Row row in rowList)
			{
				Console.Write($"{row.Id}\t{row.Sequence}\t{row.ServiceName}\t{row.ServiceState}\t{row.CashValue}\t{row.TellerId}\t{row.DateSettlement.ToShortDateString()}\n");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Ha ocurrido un error inesperado {ex.Message}");
		}		
	}

	/// <summary>
	/// Muestra los detalles de una fila seleccionada por el usuario.
	/// </summary>
	/// <remarks>Muestra un mensaje de error en consola si el indice no existe.</remarks>
	/// <param name="number">indice a consultar.</param>
	public void ShowsSingleRow(Int16 number)
	{
		try
		{		
			if (number == 0)
			{
				Console.WriteLine("\nId|Sequence|ServiceName|ServiceState|CashValue|TellerId|DateSettlement|\n");
				return;
			}
			if (number >= rowList.Count)
			{
				Console.WriteLine("El indice no existe");
				return;
			}
			Console.WriteLine("\nId|Sequence|ServiceName|ServiceState|CashValue|TellerId|DateSettlement|");
			Console.WriteLine($"{rowList[number - 1].Id}\t{rowList[number - 1].Sequence}\t{rowList[number - 1].ServiceName}\t{rowList[number - 1].ServiceState}\t{rowList[number - 1].CashValue}\t{rowList[number - 1].TellerId}\t{rowList[number - 1].DateSettlement.ToShortDateString()}\n");
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Ha ocurrido un error inesperado {ex.Message}");
		}		
	}

	/// <summary>
	/// Lee y retorna el contenido del archivo especificado en el path
	/// </summary>
	/// <returns>Una cadena que contiene el contenido del archivo, o una cadena vacía si la ruta no es válida, el archivo no existe, está vacío o se produce un error..</returns>
	public String LoadFile()
	{		
		try
		{
			String content = String.Empty;
			if (String.IsNullOrEmpty(path))
			{
				Console.WriteLine("Ruta invalida, la ruta esta vacia");
				return String.Empty;
			}

			if (!File.Exists(path))
			{
				Console.WriteLine("El archivo no existe");
				return String.Empty;
			}

			content = File.ReadAllText(path);
			Console.WriteLine("Archivo cargado correctamente");

			if (String.IsNullOrEmpty(content))
			{
				Console.WriteLine("El archivo se encuentra vacio");
				return String.Empty;
			}

			return content;
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Se ha producido un error inesperado: {ex.Message}");
			return String.Empty;
		}
	}

	/// <summary>
	/// Parses una cadena delimitada por '|' y agrega filas válidas a la colección de registros.
	/// </summary>
	/// <remarks>
	/// Valida cada campo del registro según reglas específicas:
	/// - ID y Sequence: deben ser números enteros válidos
	/// - ServiceName: no puede estar vacío
	/// - ServiceState: solo acepta "Accepted" o "Rejected"
	/// - CashValue: debe ser un decimal válido (formato es-ES)
	/// - TellerId: debe ser exactamente 3 dígitos numéricos
	/// - DateSettlement: debe cumplir con el formato "yyyy-MM-dd"
	/// - Regla especial: Si ServiceState es "Rejected", CashValue debe ser 0
	/// - No se permiten IDs ni Sequences duplicadas
	/// Los registros rechazados se acumulan en el reporte de rechazos.
	/// </remarks>
	/// <param name="rawText">Una cadena de datos separada por '|', donde cada 7 elementos forman un registro.</param>
	public void GetList(String rawText)
	{
		try
		{
			
			String[] text = rawText.Split('|');
			List<String> testList = text.ToList();

			for (int i = 0; i < testList.Count; i += 7)
			{				
				if (i + 6 >= testList.Count)
				{
					break;
				}

				String mensajeRechazo = String.Empty;
				int rowNumber = (i / 7);

				String id = testList[i].Trim();
				String sequence = testList[i + 1].Trim();
				String serviceName = testList[i + 2].Trim();
				String serviceState = testList[i + 3].Trim();
				String cashValue = testList[i + 4].Trim();
				String tellerId = testList[i + 5].Trim();
				String dateSettlement = testList[i + 6].Trim();

				if (String.IsNullOrEmpty(id) || !Int32.TryParse(id, out Int32 idParsed))
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tEl campo \"ID\" tiene que ser un número y no puede ser nulo o estar vacío\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}
				
				if (String.IsNullOrEmpty(sequence) || !Int32.TryParse(sequence, out Int32 sequenceParsed))
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tEl campo \"Sequence\" tiene que ser un número y no puede ser nulo o estar vacío\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}

				if (String.IsNullOrEmpty(serviceName))
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tEl campo \"Service Name\" no puede estar vacio\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}
				
				if (!serviceState.Equals("Accepted") && !serviceState.Equals("Rejected"))
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tEl campo \"Service State\" solo puede ser \"Accepted\" o \"Rejected\"\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}
				
				if (!Decimal.TryParse(cashValue, new CultureInfo("es-ES"), out Decimal cashValueParsed))
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tEl campo \"Cash Value\" debe ser un decimal valido\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}
				
				if (!Int32.TryParse(tellerId, out _) || tellerId.Length != 3)
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tEl campo \"Teller ID\" debe ser exactamente 3 dígitos numéricos\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}
				
				if (!DateTime.TryParseExact(dateSettlement, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime x))
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tEl campo \"DateSettlement\" No es un formato de fecha valido\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}

				if (serviceState.Equals("Rejected") && cashValueParsed != 0)
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tSi \"Service State\" es \"Rejected\", \"Cash Value\" TIENE que ser 0\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}
				
				Boolean validateId = viewedIds.Add(id);
				Boolean validateSequence = viewedSequences.Add(sequence);
				if (!validateId && !validateSequence)
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tId Y Sequence duplicados: {id} | {sequence}\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}
				else if (!validateId)
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tId duplicado: {id}\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}
				else if (!validateSequence)
				{
					mensajeRechazo = $"ERROR AL MOMENTO DE LEER UNA FILA:\n\tSequence duplicado: {sequence}\n\tSe descarta la anexion de esta fila. Fila original: {rowNumber}";
					Console.WriteLine(mensajeRechazo);
					rejectedReportText = $"{rejectedReportText}\n{mensajeRechazo}";
					mensajeRechazo = String.Empty;
					rejectedRegistersCount++;
					continue;
				}


				rowList.Add(new Row(
					Convert.ToInt32(id),
					Convert.ToInt32(sequence),
					serviceName,
					serviceState,
					Convert.ToDecimal(cashValue, new CultureInfo("es-ES")),
					Convert.ToInt32(tellerId),
					DateTime.Parse(dateSettlement)
					));

				acceptedRegistersCount++;
			}						
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Ha ocurrido un error inesperado {ex.Message}");
		}
	}
	
}