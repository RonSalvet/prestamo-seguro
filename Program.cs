// Valoración 02 - Caso 3: Biblioteca universitaria (préstamo de ejemplares)
// El programa funciona. El problema es lo que cuesta cambiarlo.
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
Console.WriteLine($"Multa estudiante, 5 días: Bs {multas.Multa("ESTUDIANTE", 5):0.00}");
Console.WriteLine($"Multa docente, 5 días: Bs {multas.Multa("DOCENTE", 5):0.00}");
Console.WriteLine($"Multa externo, 5 días: Bs {multas.Multa("EXTERNO", 5):0.00}");

class Ejemplar
{
    private readonly string titulo;
    private string estado = "DISPONIBLE";

    public Ejemplar(string titulo) { this.titulo = titulo; }

    public void Prestar(string lector)
    {
        if (estado == "DISPONIBLE")
        {
            estado = "PRESTADO";
            Console.WriteLine($"Prestado a {lector}: {titulo}");
        }
        else if (estado == "PRESTADO")
        {
            Console.WriteLine($"No se puede prestar a {lector}: ya está prestado");
        }
        else if (estado == "EN_REPARACION")
        {
            Console.WriteLine($"No se puede prestar a {lector}: está en reparación");
        }
    }

    public void Devolver()
    {
        if (estado == "PRESTADO")
        {
            estado = "DISPONIBLE";
            Console.WriteLine($"Devuelto: {titulo}");
        }
        else if (estado == "DISPONIBLE")
        {
            Console.WriteLine("No se puede devolver: no está prestado");
        }
        else if (estado == "EN_REPARACION")
        {
            Console.WriteLine("No se puede devolver: está en reparación");
        }
    }

    public void EnviarAReparacion()
    {
        if (estado == "DISPONIBLE")
        {
            estado = "EN_REPARACION";
            Console.WriteLine($"Enviado a reparación: {titulo}");
        }
        else if (estado == "PRESTADO")
        {
            Console.WriteLine("No se puede reparar: está prestado");
        }
        else if (estado == "EN_REPARACION")
        {
            Console.WriteLine("Ya está en reparación");
        }
    }

    public void TerminarReparacion()
    {
        if (estado == "EN_REPARACION")
        {
            estado = "DISPONIBLE";
            Console.WriteLine($"Reparado y disponible: {titulo}");
        }
        else
        {
            Console.WriteLine("No estaba en reparación");
        }
    }
}

class CalculadoraMultas
{
    public decimal Multa(string tipoLector, int diasDeAtraso)
    {
        if (tipoLector == "ESTUDIANTE") return diasDeAtraso * 1.00m;
        else if (tipoLector == "DOCENTE") return 0;
        else if (tipoLector == "EXTERNO") return diasDeAtraso * 3.00m + 10;   // más Bs 10 de gastos
        else throw new ArgumentException("Tipo de lector desconocido");
    }
}
