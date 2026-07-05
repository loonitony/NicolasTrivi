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
    public partial class Buscar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) ;
        }
        public DataTable Traer()
        {
            Conexion.Conectar();
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM Alumnos where rut = @Rut";
            SqlCommand cmd = new SqlCommand(sql, Conexion.Conectar());
            cmd.Parameters.AddWithValue("@Rut", txtBuscarRut.Text);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvBuscar.DataSource= Traer();
            dgvBuscar.DataBind();
        }

         public void Traer(string query)
         {
             Conexion.Conectar();
             DataTable dt = new DataTable();
             SqlCommand cmd = new SqlCommand(query, Conexion.Conectar());
             cmd.Parameters.AddWithValue("@Rut", txtBuscarRut.Text);
             SqlDataAdapter adapter = new SqlDataAdapter(cmd);
             adapter.Fill(dt);
         }


    }

    
}
