using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter.interfazAdaptador
{
    public  interface IAdaptador
    {
        void Add(string data);
        string Retrive();
    }
}
