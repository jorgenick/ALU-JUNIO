using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace ClasesBase.service
{
    public class AlumnoService
    {

        public static DataTable CargarBd() {

            SqlConnection conection = new SqlConnection(ClasesBase.Properties.Settings.Default.AlumnoConnection);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SELECT * FROM Alumno";
            cmd.CommandType = CommandType.Text;
            cmd.Connection = conection;

            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
            DataTable tablaAlumnos = new DataTable();


            conection.Open();
            adaptador.Fill(tablaAlumnos);

            conection.Close();


            return tablaAlumnos;
        }



        public static void CargarBaseDeDatos(string nombre, string apellido) {

            SqlConnection conection = new SqlConnection(ClasesBase.Properties.Settings.Default.AlumnoConnection);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "INSERT INTO Alumno( NOMBRE, APELLIDO) VALUES (@nom, @ape)";
            cmd.CommandType = CommandType.Text;
            cmd.Connection = conection;

            cmd.Parameters.AddWithValue("@nom", nombre);
            cmd.Parameters.AddWithValue("@ape", apellido);

            conection.Open();
            cmd.ExecuteNonQuery();
            conection.Close();

        }

    }
}
