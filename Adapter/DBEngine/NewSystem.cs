using Adapter.interfazAdaptador;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter.DBEngine
{
    public class NewSystem : IAdaptador
    {

        private readonly LegasyDataBase _legasyDB;

        public NewSystem(LegasyDataBase legasyDB)
        {
            _legasyDB = legasyDB;
        }

        public void Add(string data)
        {
            _legasyDB.InsertarData(data);
        }

        public string Retrive()
        {
            return _legasyDB.getData();
        }
    }
}
