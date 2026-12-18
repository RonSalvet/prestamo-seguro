class EstadoEnReparacion : EstadoEjemplar
{
    public override void Prestar(Ejemplar ejemplar, string lector)
    {
        Console.WriteLine($"No se puede prestar a {lector}: está en reparación");
    }

    public override void Devolver(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede devolver: está en reparación");
    }

    public override void EnviarAReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("Ya está en reparación");
    }

    public override void TerminarReparacion(Ejemplar ejemplar)
    {
        ejemplar.CambiarEstado(new EstadoDisponible());
        Console.WriteLine($"Reparado y disponible: {ejemplar.Titulo}");
    }
}
