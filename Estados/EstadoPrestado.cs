class EstadoPrestado : EstadoEjemplar
{
    public override void Prestar(Ejemplar ejemplar, string lector)
    {
        Console.WriteLine($"No se puede prestar a {lector}: ya está prestado");
    }

    public override void Devolver(Ejemplar ejemplar)
    {
        ejemplar.CambiarEstado(new EstadoDisponible());
        Console.WriteLine($"Devuelto: {ejemplar.Titulo}");
    }

    public override void EnviarAReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede reparar: está prestado");
    }
}
