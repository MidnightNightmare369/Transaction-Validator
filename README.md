# Aplicación de Lectura y Procesamiento de Archivos de Transacciones

## Descripción

Aplicación de consola desarrollada en **C# 12** con **.NET 8** que procesa archivos de texto delimitados para validar y gestionar registros de transacciones de servicios bancarios/comerciales.

### Características principales

- **Validación exhaustiva de datos**: Verifica integridad de campos (ID, Sequence, ServiceName, ServiceState, CashValue, TellerId, DateSettlement)
- **Detección de duplicados**: Utiliza HashSet para evitar IDs y Sequences duplicadas
- **Reporte de rechazos**: Genera archivo detallado con todos los registros descartados y motivos
- **Reporte de resumen**: Crea archivo JSON con estadísticas procesadas:
  - Conteo de registros (aceptados/rechazados)
  - Sumatoria de CashValue agrupada por fecha
  - Sumatoria de CashValue agrupada por cajero (TellerId)
- **Visualización de datos**: Muestra registros en consola de forma formateada
- **Manejo robusto de errores**: Try-catch en todos los métodos

### Validaciones implementadas

1. **ID y Sequence**: Deben ser números enteros válidos
2. **ServiceName**: No puede estar vacío
3. **ServiceState**: Solo acepta "Accepted" o "Rejected"
4. **CashValue**: Decimal válido con formato es-ES
5. **TellerId**: Exactamente 3 dígitos numéricos
6. **DateSettlement**: Formato "yyyy-MM-dd"
7. **Regla de negocio**: Si ServiceState es "Rejected", CashValue debe ser 0
8. **Unicidad**: No se permiten IDs ni Sequences duplicadas

### Estructura del proyecto

### Clases principales

- **FilesManagment**: Maneja carga, validación y procesamiento de archivos
  - `LoadFile()`: Lee contenido del archivo
  - `GetList()`: Valida y procesa registros
  - `GenerateReporOftRejections()`: Crea reporte de rechazos
  - `GenerateResume()`: Crea reporte JSON con estadísticas
  - `ShowAllRows()`: Muestra todos los registros en consola
  - `ShowsSingleRow()`: Muestra un registro específico

- **Row**: Modelo que representa un registro individual
