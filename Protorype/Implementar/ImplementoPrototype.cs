using Protorype.interfazProto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Protorype.Implementar
{
    public abstract class ImplementoPrototype : PrototypeClonar
    {
        // la principal diferencia entre las calses abstractas 
        // y la interfaz es qui en la interfaz no podemos colocar logica 
        // en las clases abstractas si


        public int Id { get; set; }
        public String Name { get; set; }

        public abstract void Dibujar();

        public object Clonar()
        {
            return this.MemberwiseClone();
        }
    }
}
