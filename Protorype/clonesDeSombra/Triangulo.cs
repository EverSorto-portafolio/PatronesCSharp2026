using Protorype.Implementar;
using System;
using System.Collections.Generic;
using System.Text;

namespace Protorype.clonesDeSombra
{
    internal class Triangulo : ImplementoPrototype
    {
        public Triangulo(string nombre)
        {
            Name = nombre;
        }
        public override void Dibujar()
        {
            Console.WriteLine($"Dibujo de tipo: {this.GetType()}, {Id}, con nombre {Name}");
        }
    }
}
