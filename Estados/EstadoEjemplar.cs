// Patrón State: lo que un ejemplar sabe hacer en cada estado.
// Cada estado concreto decide qué responder y a qué estado se pasa después.
abstract class EstadoEjemplar
{
    // Indica si el ejemplar está libre. Solo el estado disponible responde que sí.
    public virtual bool EstaLibre => false;

    public abstract void Prestar(Ejemplar ejemplar, string lector);
    public abstract void Devolver(Ejemplar ejemplar);
    public abstract void EnviarAReparacion(Ejemplar ejemplar);

    // Respuesta común: solo el estado en reparación la cambia.
    public virtual void TerminarReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("No estaba en reparación");
    }
}
