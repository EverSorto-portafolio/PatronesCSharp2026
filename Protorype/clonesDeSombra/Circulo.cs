using Protorype.Implementar;
using System;
using System.Collections.Generic;
using System.Text;

namespace Protorype.clonesDeSombra
{
    public class Circulo : ImplementoPrototype
    {
        public Circulo(string nombre)
        {
            Name = nombre;
        }
        public override void Dibujar()
        {
            Console.WriteLine($"Dibujo de tipo: circulo, {Id}, con nombre {Name}");
        }
    }
}
