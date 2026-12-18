// Contexto del patrón Strategy: busca la tarifa del lector y le pide el cálculo.
// No conoce las fórmulas, así que un tipo de lector nuevo no la modifica.
class CalculadoraMultas
{
    private readonly Dictionary<string, ITarifaMulta> tarifas = new();

    public void Registrar(string tipoLector, ITarifaMulta tarifa)
    {
        tarifas[tipoLector] = tarifa;
    }

    public decimal Multa(string tipoLector, int diasDeAtraso)
    {
        if (!tarifas.TryGetValue(tipoLector, out var tarifa))
            throw new ArgumentException("Tipo de lector desconocido");

        return tarifa.Calcular(diasDeAtraso);
    }
}
