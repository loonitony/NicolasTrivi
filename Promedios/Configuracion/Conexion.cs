using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Promedios.Configuracion
{
    public class Conexion
    {
        public static SqlConnection Conectar()
        {
            SqlConnection conect = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\vikll\\Downloads\\NicolasT\\Promedios\\Promedios\\App_Data\\PRUEBA4.mdf;Integrated Security=True");
            conect.Open();
            return conect;
        }
    }
}