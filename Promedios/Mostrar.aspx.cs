using Promedios.Configuracion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Promedios
{
    public partial class Mostrar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Conexion.Conectar();
            dgvAlumnos.DataSource = Index();
            dgvAlumnos.DataBind();
        }        
        public  DataTable Index()
        {
            Conexion.Conectar();
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM Alumnos";
            SqlCommand cmd = new SqlCommand(sql, Conexion.Conectar());
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }


    }
}