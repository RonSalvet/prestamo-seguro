// Patrón Strategy: una forma de calcular la multa por atraso.
interface ITarifaMulta
{
    decimal Calcular(int diasDeAtraso);
}
