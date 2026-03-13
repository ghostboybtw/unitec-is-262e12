public class Figura262E12
{
    // Método estático para calcular el Perímetro
    public static double Perimetro(double lado)
    {
        return 4 * lado;
    }

    // Método estático para calcular el Área
    public static double Area(double diagonalMayor, double diagonalMenor)
    {
        return (diagonalMayor * diagonalMenor) / 2;
    }
    public static double Volumen(double area, double altura)
    {
        return area * altura;
    }
}