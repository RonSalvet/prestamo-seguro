class EstadoDisponible : EstadoEjemplar
{
    public override bool EstaLibre => true;

    public override void Prestar(Ejemplar ejemplar, string lector)
    {
        ejemplar.CambiarEstado(new EstadoPrestado());
        Console.WriteLine($"Prestado a {lector}: {ejemplar.Titulo}");
    }

    public override void Devolver(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede devolver: no está prestado");
    }

    public override void EnviarAReparacion(Ejemplar ejemplar)
    {
        ejemplar.CambiarEstado(new EstadoEnReparacion());
        Console.WriteLine($"Enviado a reparación: {ejemplar.Titulo}");
    }
}
