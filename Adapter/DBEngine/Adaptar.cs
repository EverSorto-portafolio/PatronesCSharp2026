using Adapter.interfazAdaptador;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter.DBEngine
{
    public  class Adaptar
    {
        public void add(IAdaptador adaptador, string Data){
            adaptador.Add(Data);  
        }

        public string retrive( IAdaptador adaptador) {

            return adaptador.Retrive();
        }
    }
}
