class TarifaExterno : ITarifaMulta
{
    // Bs 3 por día más Bs 10 de gastos.
    public decimal Calcular(int diasDeAtraso) { return diasDeAtraso * 3.00m + 10; }
}
