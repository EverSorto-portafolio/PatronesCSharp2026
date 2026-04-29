using Adapter.DBEngine;
using Adapter.interfazAdaptador;

IAdaptador database = new AdaptadorSQLServer();
NewSystem nuevaDB = new NewSystem(new LegasyDataBase());

Adaptar adapter = new Adaptar();

adapter.add(nuevaDB, "prueba");
