// Cambio 2: tipo de lector nuevo. CalculadoraMultas no se modificó.
class TarifaEgresado : ITarifaMulta
{
    public decimal Calcular(int diasDeAtraso) { return diasDeAtraso * 2.00m; }
}
