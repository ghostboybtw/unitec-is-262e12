// Archivo: ./src/ConsoleApp2XXE00/Program.cs

// 1. Declaración de variables
double lado = 5;
double diagonalMayor = 8;
double diagonalMenor = 6;
double altura = 10;


// 2. Cálculos del Rombo
double perimetro = Figura262E12.Perimetro(lado);
double area = Figura262E12.Area(diagonalMayor,diagonalMenor);
double volumen = Figura262E12.Volumen(area,altura);

// 3. Salida en Consola
Console.WriteLine($"El perímetro del rombo con lado {lado} cm es {perimetro} cm");
Console.WriteLine($"El área del rombo con diagonales {diagonalMayor} cm y {diagonalMenor} cm es {area} cm2");
Console.WriteLine($"El volumen del romboedro con altura {altura} cm2 es {volumen} cm3");