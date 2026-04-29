using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter.DBEngine
{
    public  class LegasyDataBase
    {
        public void InsertarData(string data) {
            Console.WriteLine($"se realiza el " +
                $"llamado desde la clase nueva a la antigua {data}");
        }


        public String  getData()
        {
            return "se realiza el llamado desde la clase nueva a la clase antigua";
        }
    }
}
