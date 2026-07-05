using Promedios.Configuracion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Promedios
{
    public partial class IngresarDatos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public void Limpiar()
        {
            txtApellido.Text = "";
            txtNombre.Text = "";
            txtNota1.Text = "";
            txtNota2.Text = "";
            txtNota3.Text = "";
            txtRut.Text = "";
            txtRut.Focus();
        }
        public decimal Alumnos()
        {

            decimal prom;
            bool x;
            decimal n1 = Convert.ToDecimal (txtNota1.Text.Trim());
            decimal n2 = Convert.ToDecimal(txtNota2.Text.Trim());
            decimal n3 = Convert.ToDecimal(txtNota3.Text.Trim());
            if ((n1 >= 1 & n1 <= 7) & (n2 >= 1 & n2 <= 7) & (n3 >= 1 & n3 <= 7) )
            {
                 prom = (n1 + n2 + n3) / 3;    
                 return prom;
            }
            else
            {
                lblMensaje.Text = "DEBE ingresar notas entre 1 y 7";
                return 0;
            }

            
        }
        public void Insert()
        {
            Conexion.Conectar();
            Alumnos();
            if (Alumnos()==0)
            {
                return;
            }
            string sqlinsert = "INSERT INTO Alumnos (Rut, Nombre, Apellido, Nota_1, Nota_2, Nota_3, Promedio) VALUES(@Rut, @Nombre, @Apellido, @Nota_1, @Nota_2, @Nota_3, @Promedio)";
            SqlCommand cmd = new SqlCommand(sqlinsert, Conexion.Conectar());
            cmd.Parameters.AddWithValue("@Rut", txtRut.Text);
            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
            cmd.Parameters.AddWithValue("@Nota_1", txtNota1.Text);
            cmd.Parameters.AddWithValue("@Nota_2", txtNota2.Text);
            cmd.Parameters.AddWithValue("@Nota_3", txtNota3.Text);
            cmd.Parameters.AddWithValue("@Promedio", Convert.ToString(Alumnos()));
            cmd.ExecuteNonQuery();
            Limpiar();

        }
        protected void btnBorrar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        
        
          protected void btnAgregar_Click(object sender, EventArgs e)
        {
            
            if (txtRut.Text == "" || txtNombre.Text == "" || txtApellido.Text == "" ||
                txtNota1.Text == "" || txtNota2.Text == "" || txtNota3.Text == "")
            {
                lblMensaje.Text = "Complete todos los campos.";
                return;
            }

            decimal nota1, nota2, nota3;

            
            if (!decimal.TryParse(txtNota1.Text, out nota1) ||
                !decimal.TryParse(txtNota2.Text, out nota2) ||
                !decimal.TryParse(txtNota3.Text, out nota3))
            {
                lblMensaje.Text = "Las notas deben ser números.";
                return;
            }

            
            if (nota1 < 1 || nota1 > 7 ||
                nota2 < 1 || nota2 > 7 ||
                nota3 < 1 || nota3 > 7)
            {
                lblMensaje.Text = "Las notas deben estar entre 1 y 7.";
                return;
            }

            
            if (Existe(txtRut.Text))
            {
                return;
            }

            Insert();
        }
        
        public bool Existe(string rut)
        {
            bool x;
            Conexion.Conectar();
            string sql = "SELECT Nombre FROM Alumnos WHERE Rut = @Rut";
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand(sql, Conexion.Conectar());
            cmd.Parameters.AddWithValue("@Rut", rut);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                x = true;
                lblMensaje.Text = "el rut ya existe";
            }else
            {
                x = false;
            }
            return x;
        }


    }
}