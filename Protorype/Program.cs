using Protorype.clonesDeSombra;

Circulo circulo = new Circulo("Raul");
circulo.Id = 15;

Rectangulo rectangulo = new Rectangulo("objeto en movimiento");
rectangulo.Id = 17;

Triangulo triangulo = new Triangulo("Raul");
triangulo.Id = 415;


Circulo copia = ( Circulo )circulo.Clonar();

circulo.Dibujar();
copia.Dibujar();

// Cuadrado 
// Rombo 