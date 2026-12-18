// Valoración 02 - Caso 3: Biblioteca universitaria (préstamo de ejemplares)
// Versión reorganizada con los patrones State y Strategy.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var ejemplar = new Ejemplar("Patrones de diseño (Gamma)");
ejemplar.Prestar("Carla");
ejemplar.Prestar("Diego");
ejemplar.Devolver();
ejemplar.EnviarAReparacion();
ejemplar.Prestar("Diego");
ejemplar.TerminarReparacion();
ejemplar.Prestar("Diego");

var multas = new CalculadoraMultas();
multas.Registrar("ESTUDIANTE", new TarifaEstudiante());
multas.Registrar("DOCENTE", new TarifaDocente());
multas.Registrar("EXTERNO", new TarifaExterno());
Console.WriteLine($"Multa estudiante, 5 días: Bs {multas.Multa("ESTUDIANTE", 5):0.00}");
Console.WriteLine($"Multa docente, 5 días: Bs {multas.Multa("DOCENTE", 5):0.00}");
Console.WriteLine($"Multa externo, 5 días: Bs {multas.Multa("EXTERNO", 5):0.00}");

// Cambio 1: estado RESERVADO. El ejemplar sigue prestado a Diego.
ejemplar.Reservar("Carla");
ejemplar.Devolver();
ejemplar.Reservar("Carla");
ejemplar.Prestar("Diego");
ejemplar.Prestar("Carla");

// Cambio 2: tipo de lector EGRESADO, Bs 2 por día.
multas.Registrar("EGRESADO", new TarifaEgresado());
Console.WriteLine($"Multa egresado, 5 días: Bs {multas.Multa("EGRESADO", 5):0.00}");
