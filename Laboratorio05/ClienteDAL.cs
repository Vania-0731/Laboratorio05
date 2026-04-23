using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

public class ClienteDAL
{
    public List<Cliente> ListarClientes()
    {
        List<Cliente> lista = new List<Cliente>();
        using (SqlConnection con = new SqlConnection(Conexion.Conectar()))
        {
            SqlCommand cmd = new SqlCommand("USP_LIST_CLIENTES", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {

                    Cliente obj = new Cliente();
                    obj.IdCliente = dr["idCliente"].ToString();
                    obj.NombreCompañia = dr["NombreCompañia"].ToString();
                    obj.NombreContacto = dr["NombreContacto"]?.ToString() ?? "";
                    obj.CargoContacto = dr["CargoContacto"]?.ToString() ?? "";
                    obj.Direccion = dr["Direccion"]?.ToString() ?? "";
                    obj.Ciudad = dr["Ciudad"]?.ToString() ?? "";
                    obj.Pais = dr["Pais"]?.ToString() ?? "";
                    obj.Telefono = dr["Telefono"]?.ToString() ?? "";
                    lista.Add(obj);
                }
            }
        }
        return lista;
    }

    public int RegistrarCliente(Cliente c)
    {
        using (SqlConnection con = new SqlConnection(Conexion.Conectar()))
        {
            SqlCommand cmd = new SqlCommand("USP_INSERT_CLIENTES", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@idCliente", c.IdCliente);
            cmd.Parameters.AddWithValue("@NombreCompañia", c.NombreCompañia);
            cmd.Parameters.AddWithValue("@NombreContacto", (object)c.NombreContacto ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CargoContacto", (object)c.CargoContacto ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Direccion", (object)c.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Ciudad", (object)c.Ciudad ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Pais", (object)c.Pais ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Telefono", (object)c.Telefono ?? DBNull.Value);
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}