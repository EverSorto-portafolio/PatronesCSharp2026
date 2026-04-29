using Adapter.interfazAdaptador;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter.DBEngine
{
    public class AdaptadorSQLServer : IAdaptador
    {
        public void Add(string data)
        {
            Console.WriteLine($" Se realiza  unallamda a la clase " +
                $"antigua desde el adaptador {data}");
        }

        public string Retrive()
        {
            return "Se realiza la llamada desde la clase antigua";
        }
    }
}
