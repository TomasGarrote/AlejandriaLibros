using System;
using System.Collections.Generic;
using System.Text;
using BE;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class ClienteDAL : AbstractDAL<Cliente>
    {
        private void EstablecerContexto(string tipoOperacion, string usuarioActual, SqlTransaction? transaccion = null)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                EXEC sp_set_session_context @key = N'TipoOperacionCliente', @value = @TipoOp;
                EXEC sp_set_session_context @key = N'UsuarioActual', @value = @Usuario;", _sqlserver, transaccion))
            {
                cmd.Parameters.AddWithValue("@TipoOp", tipoOperacion);
                cmd.Parameters.AddWithValue("@Usuario", string.IsNullOrWhiteSpace(usuarioActual) ? "Sistema" : usuarioActual);
                cmd.ExecuteNonQuery();
            }
        }

        public void RegistrarCliente(Cliente cliente, string usuarioActual)
        {
            try
            {
                _sqlcommand.CommandText = @"INSERT INTO Cliente (Dni, Nombre, Apellido, Telefono, Email, Activo)
                        VALUES (@dni, @nombre, @apellido, @telefono, @email, @activo)";
                _sqlcommand.Parameters.Clear();
                _sqlcommand.Parameters.AddWithValue("@dni", cliente.DNI);
                _sqlcommand.Parameters.AddWithValue("@nombre", cliente.Nombre);
                _sqlcommand.Parameters.AddWithValue("@apellido", cliente.Apellido);
                _sqlcommand.Parameters.AddWithValue("@telefono", (object)cliente.Telefono ?? DBNull.Value);
                _sqlcommand.Parameters.AddWithValue("@email", (object)cliente.Email ?? DBNull.Value);
                _sqlcommand.Parameters.AddWithValue("@activo", 1);
                _sqlserver.Open();
                EstablecerContexto("Alta", usuarioActual);
                _sqlcommand.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }

        public void ModificarCliente(Cliente cliente, string tipoOperacion, string usuarioActual)
        {
            try
            {
                _sqlcommand.CommandText = @"UPDATE Cliente
                                            SET Nombre = @nombre, Apellido = @apellido, Telefono = @telefono, Email = @email, Activo = @activo
                                            WHERE Dni = @dni";
                _sqlcommand.Parameters.Clear();
                _sqlcommand.Parameters.AddWithValue("@dni", cliente.DNI);
                _sqlcommand.Parameters.AddWithValue("@nombre", cliente.Nombre);
                _sqlcommand.Parameters.AddWithValue("@apellido", cliente.Apellido);
                _sqlcommand.Parameters.AddWithValue("@telefono", (object)cliente.Telefono ?? DBNull.Value);
                _sqlcommand.Parameters.AddWithValue("@email", (object)cliente.Email ?? DBNull.Value);
                _sqlcommand.Parameters.AddWithValue("@activo", cliente.Activo);
                _sqlserver.Open();
                EstablecerContexto(tipoOperacion, usuarioActual);
                _sqlcommand.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }

        public void BorrarCliente(string Dni, string usuarioActual)
        {
            try
            {
                _sqlcommand.CommandText = @"UPDATE Cliente SET Activo = 0 WHERE Dni = @dni";
                _sqlcommand.Parameters.Clear();
                _sqlcommand.Parameters.AddWithValue("@dni", Dni);
                _sqlserver.Open();
                EstablecerContexto("Baja", usuarioActual);
                _sqlcommand.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }

        public List<Cliente> ListarClientes()
        {
            List<Cliente> clientes = new List<Cliente>();
            try
            {
                _sqlcommand.CommandText = @"SELECT c.Dni, c.Nombre, c.Apellido, c.Telefono, c.Email, c.Activo
                      FROM Cliente c WHERE c.Activo = 1";
                _sqlcommand.Parameters.Clear();
                _sqlserver.Open();

                using (var reader = _sqlcommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clientes.Add(new Cliente
                        {
                            DNI = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Apellido = reader.GetString(2),
                            Telefono = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            Email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                            Activo = reader.GetInt32(5)
                        });
                    }
                }

                return clientes;
            }
            catch
            {
                throw;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }
        public List<Cliente> ListarClientesDVH()
        {
            List<Cliente> clientes = new List<Cliente>();
            try
            {
                _sqlcommand.CommandText = @"SELECT c.Dni, c.Nombre, c.Apellido, c.Telefono, c.Email, c.Activo, c.DVH
                      FROM Cliente c";
                _sqlcommand.Parameters.Clear();
                _sqlserver.Open();

                using (var reader = _sqlcommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clientes.Add(new Cliente
                        {
                            DNI = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Apellido = reader.GetString(2),
                            Telefono = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            Email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                            Activo = reader.GetInt32(5),
                            DVH = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                        });
                    }
                }

                return clientes;
            }
            catch
            {
                throw;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }
        public Cliente RetornarCliente(string DNI)
        {
            try
            {
                _sqlcommand.CommandText = @"SELECT c.Dni, c.Nombre, c.Apellido, c.Telefono, c.Email, c.Activo, c.DVH
                      FROM Cliente c
                      WHERE c.Dni = @dni";
                _sqlcommand.Parameters.Clear();
                _sqlcommand.Parameters.AddWithValue("@dni", DNI);
                _sqlserver.Open();

                using (var reader = _sqlcommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Cliente
                        {
                            DNI = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Apellido = reader.GetString(2),
                            Telefono = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            Email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                            Activo = reader.GetInt32(5),
                            DVH = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                        };
                    }
                }

                return null;
            }
            catch
            {
                throw;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }

        public void ActualizarConContexto(Cliente cliente, string tipoOperacion, string usuarioActual)
        {
            try
            {
                _sqlserver.Open();
                using (var transaction = _sqlserver.BeginTransaction())
                {
                    try
                    {
                        EstablecerContexto(tipoOperacion, usuarioActual, transaction);

                        _sqlcommand.Connection = _sqlserver;
                        _sqlcommand.Transaction = transaction;
                        _sqlcommand.CommandText = @"
                            IF EXISTS (SELECT 1 FROM Cliente WHERE Dni = @Dni)
                                UPDATE Cliente
                                SET Nombre = @Nombre,
                                    Apellido = @Apellido,
                                    Email = @Email,
                                    Telefono = @Telefono,
                                    Activo = 1
                                WHERE Dni = @Dni;
                            ELSE
                                INSERT INTO Cliente (Dni, Nombre, Apellido, Telefono, Email, Activo)
                                VALUES (@Dni, @Nombre, @Apellido, @Telefono, @Email, 1);";
                        _sqlcommand.Parameters.Clear();
                        _sqlcommand.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                        _sqlcommand.Parameters.AddWithValue("@Apellido", cliente.Apellido);
                        _sqlcommand.Parameters.AddWithValue("@Email", (object)cliente.Email ?? DBNull.Value);
                        _sqlcommand.Parameters.AddWithValue("@Telefono", (object)cliente.Telefono ?? DBNull.Value);
                        _sqlcommand.Parameters.AddWithValue("@Dni", cliente.DNI);
                        _sqlcommand.ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en DAL al actualizar el cliente con contexto de sesión.", ex);
            }
            finally
            {
                _sqlcommand.Transaction = null;
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }

        public void ActualizarDVH(int dni, string dvhCalculado)
        {
            try
            {
                _sqlcommand.CommandText = @"UPDATE Cliente SET DVH = @DVH WHERE DNI = @dni";
                _sqlcommand.Parameters.Clear();
                _sqlcommand.Parameters.AddWithValue("@DVH", dvhCalculado);
                _sqlcommand.Parameters.AddWithValue("@dni", dni);
                _sqlserver.Open();
                _sqlcommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }
    }
}
