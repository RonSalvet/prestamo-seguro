class TarifaEstudiante : ITarifaMulta
{
    public decimal Calcular(int diasDeAtraso) { return diasDeAtraso * 1.00m; }
}
