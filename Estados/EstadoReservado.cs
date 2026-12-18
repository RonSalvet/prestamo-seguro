// Cambio 1: estado nuevo. Las clases de los demás estados no se modificaron.
class EstadoReservado : EstadoEjemplar
{
    private readonly string reservadoPara;

    public EstadoReservado(string lector) { reservadoPara = lector; }

    public override void Prestar(Ejemplar ejemplar, string lector)
    {
        if (lector == reservadoPara)
        {
            ejemplar.CambiarEstado(new EstadoPrestado());
            Console.WriteLine($"Prestado a {lector}: {ejemplar.Titulo}");
        }
        else
        {
            Console.WriteLine($"No se puede prestar a {lector}: está reservado para {reservadoPara}");
        }
    }

    public override void Devolver(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede devolver: está reservado");
    }

    public override void EnviarAReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede reparar: está reservado");
    }
}
