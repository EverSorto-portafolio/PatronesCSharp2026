using Protorype.Implementar;
using System;
using System.Collections.Generic;
using System.Text;

namespace Protorype.clonesDeSombra
{
    public class Rectangulo : ImplementoPrototype
    {
        public Rectangulo(string nombre)
        {
            Name = nombre;
        }
        public override void Dibujar()
        {
            Console.WriteLine($"Dibujo de tipo: {this.GetType()}, {Id}, con nombre {Name}");

        }
    }
}
