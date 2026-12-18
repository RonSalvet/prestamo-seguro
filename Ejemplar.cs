// Contexto del patrón State: guarda el estado actual y le pasa cada pedido.
class Ejemplar
{
    private EstadoEjemplar estado = new EstadoDisponible();

    public string Titulo { get; }

    public Ejemplar(string titulo) { Titulo = titulo; }

    // Lo usan los estados para pasar de uno a otro.
    public void CambiarEstado(EstadoEjemplar nuevo) { estado = nuevo; }

    public void Prestar(string lector) { estado.Prestar(this, lector); }
    public void Devolver() { estado.Devolver(this); }
    public void EnviarAReparacion() { estado.EnviarAReparacion(this); }
    public void TerminarReparacion() { estado.TerminarReparacion(this); }

    // Cambio 1: solo se reserva un ejemplar que está libre.
    public void Reservar(string lector)
    {
        if (estado.EstaLibre)
        {
            CambiarEstado(new EstadoReservado(lector));
            Console.WriteLine($"Reservado para {lector}: {Titulo}");
        }
        else
        {
            Console.WriteLine($"No se puede reservar para {lector}: no está disponible");
        }
    }
}
