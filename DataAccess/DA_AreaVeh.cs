using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.MonthCalendar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ControlExtintores.DataAccess
{
    public class DA_AreaVeh
    {
        private SqlConnection _connection;
        public DA_AreaVeh()
        {
            string conn = Properties.Settings.Default.ConnString;
            _connection = new SqlConnection(conn);
        }
        public string ReturnConnection()
        {
            SqlConnectionStringBuilder cnnStr = new SqlConnectionStringBuilder(Properties.Settings.Default.ConnString);
            return string.Format("Server: {0} \t Database:{1} \t Conected: {2}", cnnStr.DataSource, cnnStr.InitialCatalog, Environment.MachineName);
        }

        public DataTable GetLugarAdv(int compId, int tipeComp, string addin)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query =string.Format( @"SELECT cav.AreaVehId, cce.CompId, cav.TipoAV, cav.NombreAV FROM CE_AreaVehExt AS cav
                                LEFT JOIN CE_CompaniaExt AS cce ON cav.CompId_FK = cce.CompId
                                WHERE cce.CompId = @compId AND cce.TipeComp = @tipeComp
                                AND cav.TipoAV IN ({0})
                                AND cav.Eliminar = 0",addin);

                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@tipeComp", tipeComp);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable GetLugarEas(int compId, int tipeComp)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cav.AreaVehId, cce.CompId, cav.TipoAV, cav.NombreAV FROM CE_AreaVehExt AS cav
                                    LEFT JOIN CE_CompaniaExt AS cce ON cav.CompId_FK = cce.CompId
                                    WHERE cce.CompId = @compId AND cce.TipeComp = @tipeComp
                                    AND cav.Eliminar = 0";

                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@tipeComp", tipeComp);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable getExtAsigned(string compId, string areaVehId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cea.AsingId, cea.NumExt, cav.AreaVehId, cav.NombreAV, ce.ExtId, ce.TipoExt, ce.CapacidadKg, cea.NotaExt FROM CE_ExtAsignado AS cea
                                    LEFT JOIN CE_AreaVehExt AS cav ON cea.AreaVehId_FK = cav.AreaVehId
                                    LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                    WHERE cav.AreaVehId = @areaVehId
                                    AND cav.CompId_FK = @compId
                                    AND cea.Baja = 0
                                    AND cea.Eliminar =0";

                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@areaVehId", areaVehId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable getRegRevision(string areaVehId, string compId, string selectedyear)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT crr.RegRevId, crr.RegAreaId_FK, crr.AsingId_FK, crr.YearRegRev, crr.CodeBar, cea.NumExt, cav.AreaVehId, cav.NombreAV, ce.ExtId, ce.TipoExt, ce.CapacidadKg, crr.DueDate, crr.MonthValD, crr.MonthND, crr.DateTest, crr.MonthValT, crr.MonthNT, crr.NextDateT, crr.NextMonthVT, crr.NextMonthNT, crr.Eliminar FROM CE_RegRevision AS crr
                                    LEFT JOIN CE_RegAreaVeh As cra ON crr.RegAreaId_FK = cra.RegAreaId
                                    LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                    LEFT JOIN CE_AreaVehExt AS cav ON cea.AreaVehId_FK = cav.AreaVehId
                                    LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                    WHERE cav.AreaVehId = @areaVehId
                                    AND cav.CompId_FK = @compId
                                    AND cra.YearReg = @selectedyear
                                    AND crr.Eliminar = 0
                                    AND cra.Eliminar = 0";
                cmd.Parameters.AddWithValue("@areaVehId", areaVehId);
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@selectedyear", selectedyear);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable getnewregasignados(string compId, string areaVehId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT CAST (1 AS BIT) AS ToSave, cea.AsingId, cea.NumExt FROM CE_ExtAsignado AS cea
                                    LEFT JOIN CE_AreaVehExt AS cav ON cea.AreaVehId_FK = cav.AreaVehId
                                    LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                    WHERE cav.AreaVehId = @areaVehId
                                    AND cav.CompId_FK = @compId
                                    AND cea.Baja = 0
                                    AND cea.Eliminar =0";

                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@areaVehId", areaVehId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public bool createRegRev(DataRow[] dataRow, string areaVehId, string selectedyear)
        {
            SqlTransaction transaction;
            int months = dataRow.Length;
            try
            {
                _connection.Open();
                //Part of uploaded files
                if (months > 0)
                {
                    transaction = _connection.BeginTransaction();
                    using (SqlCommand comando = new SqlCommand())
                    {
                        comando.Connection = _connection;
                        comando.CommandTimeout = 300;
                        comando.Transaction = transaction;
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.CommandText = @"CEAddNew_RegRev";
                        comando.Parameters.Add("@AreaVehId_FK", SqlDbType.Int);
                        comando.Parameters.Add("@YearReg", SqlDbType.VarChar, 50);
                        comando.Parameters.Add("@AsingId_FK", SqlDbType.Int);
                        comando.Parameters.Add("@NumExt", SqlDbType.VarChar, 50);
                        foreach (DataRow row in dataRow)
                        {
                            comando.Parameters["@AreaVehId_FK"].Value = areaVehId;
                            comando.Parameters["@YearReg"].Value = selectedyear;
                            comando.Parameters["@AsingId_FK"].Value = row["AsingId"];
                            comando.Parameters["@NumExt"].Value = row["NumExt"];
                            comando.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally { _connection.Close(); }
        }

        public DataTable getAllAreas()
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cav.AreaVehId, cav.TipoAV, cav.ReferenciaAV,cav.NombreAV, cce.CompId, cce.TipeComp, cce.Lugar FROM CE_AreaVehExt AS cav
                                    LEFT JOIN CE_CompaniaExt AS cce ON cav.CompId_FK = cce.CompId
                                    WHERE cav.Eliminar = 0";
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable getAllExtintor(int compId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT ce.ExtId, ce.CapacidadKg, ce.TipoExt, COUNT(cea.ExtId_FK) AS Cantidad, ce.ReservaExt FROM CE_ExtAsignado AS cea
                                    LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                    LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                    LEFT JOIN CE_CompaniaExt AS cce ON cae.CompId_FK = cce.CompId
                                    WHERE cce.CompId = @compId
                                    AND ce.Eliminar = 0
                                    GROUP BY ce.ExtId,ce.CapacidadKg, ce.TipoExt, ce.ReservaExt
                                    ORDER BY ce.TipoExt DESC";
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable getDetRegRev(string regRevId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cdrr.DetRRevId, cdrr.RegRevId_FK, cdrr.FechaRev, cdrr.MonthValue, cdrr.MonthName, cdrr.YearRevision, 
                                    CASE WHEN cdrr.Ubicacion = 1 THEN 'P' WHEN cdrr.Ubicacion = 2 THEN 'Prestamo' ELSE 'O' END AS Ubicacion, 
                                    CASE WHEN cdrr.SenArea = 1 THEN 'P' WHEN cdrr.SenArea = 2 THEN 'Prestamo' ELSE 'O' END AS SenArea, 
                                    CASE WHEN cdrr.SenEquipo = 1 THEN 'P' WHEN cdrr.SenEquipo = 2 THEN 'Prestamo' ELSE 'O' END AS SenEquipo, 
                                    CASE WHEN cdrr.SegPasador = 1 THEN 'P' WHEN cdrr.SegPasador = 2 THEN 'Prestamo' ELSE 'O' END AS SegPasador, 
                                    CASE WHEN cdrr.CondFisica = 1 THEN 'P' WHEN cdrr.CondFisica = 2 THEN 'Prestamo' ELSE 'O' END AS CondFisica, 
                                    CASE WHEN cdrr.Etiqueta = 1 THEN 'P' WHEN cdrr.Etiqueta = 2 THEN 'Prestamo' ELSE 'O' END AS Etiqueta, 
                                    CASE WHEN cdrr.Collarrin = 1 THEN 'P' WHEN cdrr.Collarrin = 2 THEN 'Prestamo' ELSE 'O' END AS Collarrin, 
                                    CASE WHEN cdrr.ResultRev = 1 THEN 'P' WHEN cdrr.ResultRev = 2 THEN 'Prestamo' ELSE 'O' END AS ResultRev, cdrr.DetResRev, 
                                    CASE WHEN cdrr.Anomalia = 1 THEN 'P' WHEN cdrr.Anomalia = 2 THEN 'Prestamo' ELSE 'O' END AS Anomalia, cdrr.DetAnom, cdrr.IsRevised, cdrr.UserId_FK, su.UserName, cdrr.Eliminar FROM CE_DetRegRevision AS cdrr
                                    LEFT JOIN CE_RegRevision AS crr ON cdrr.RegRevId_FK = crr.RegRevId
									LEFT JOIN SGAUsers AS su ON cdrr.UserId_FK = su.UserId
                                    WHERE crr.RegRevId = @regRevId
                                    AND cdrr.Eliminar = 0
                                    AND crr.Eliminar = 0
									ORDER BY cdrr.FechaRev";
                cmd.Parameters.AddWithValue("@regRevId", regRevId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DA_AreaVehInfo getInfo(string regRevId, string yearRegRev, string compId)
        {
            DA_AreaVehInfo dt = new DA_AreaVehInfo();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"SELECT cce.Lugar, cae.NombreAV, cea.NumExt, ce.TipoExt, ce.CapacidadKg, crr.CodeBar, crr.DueDate, crr.DateTest, crr.NextDateT  FROM CE_RegRevision AS crr
                                            LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                            LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                            LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                            LEFT JOIN CE_CompaniaExt AS cce ON cae.CompId_FK = cce.CompId
                                            WHERE crr.RegRevId = @regRevId
                                            AND crr.YearRegRev = @yearRegRev
                                            AND cae.CompId_FK = @compId";

                    cmd.Parameters.AddWithValue("@regRevId", regRevId);
                    cmd.Parameters.AddWithValue("@yearRegRev", yearRegRev);
                    cmd.Parameters.AddWithValue("@compId", compId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.Ubicacion = reader["Lugar"].ToString();
                            dt.AreaVeh = reader["NombreAV"].ToString();
                            dt.NumExt = reader["NumExt"].ToString();
                            dt.TipoExt = reader["TipoExt"].ToString();
                            dt.CapacidadExt = reader["CapacidadKg"].ToString();
                            dt.CodeBar = reader["CodeBar"].ToString();
                            dt.DueDate = reader["DueDate"].ToString();
                            dt.DateTest = reader["DateTest"].ToString();
                            dt.NextDateT = reader["NextDateT"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { _connection.Close(); }
            return dt;
        }

        public bool updateFechasDetRegRev(string regRevId, string regAreaId_FK, string nduedate, string monthvalD, string monthND, string ndatetes, string monthvalT, string monthNT, string nnextdate, string nextMonthVT, string nextMonthNT)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE CE_RegRevision SET DueDate = @nduedate, MonthvalD = @monthvalD, MonthND = @monthND, DateTest = @ndatetes, MonthValT = @monthvalT, MonthNT = @monthNT, NextDateT = @nnextdate, NextMonthVT = @nextMonthVT, NextMonthNT = @nextMonthNT, Updated_at = GETDATE() WHERE RegRevId = @regRevId AND RegAreaId_FK = @regAreaId_FK";
                    cmd.Parameters.AddWithValue("@regRevId", regRevId);
                    cmd.Parameters.AddWithValue("@regAreaId_FK", regAreaId_FK);
                    cmd.Parameters.AddWithValue("@nduedate", nduedate);
                    cmd.Parameters.AddWithValue("@monthvalD", monthvalD);
                    cmd.Parameters.AddWithValue("@monthND", monthND);
                    cmd.Parameters.AddWithValue("@ndatetes", ndatetes);
                    cmd.Parameters.AddWithValue("@monthvalT", monthvalT);
                    cmd.Parameters.AddWithValue("@monthNT", monthNT);
                    cmd.Parameters.AddWithValue("@nnextdate", nnextdate);
                    cmd.Parameters.AddWithValue("@nextMonthVT", nextMonthVT);
                    cmd.Parameters.AddWithValue("@nextMonthNT", nextMonthNT);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally { _connection.Close(); }

        }

        public bool addNewRegRev(int rb1post, int rb2post, int rb3post, int rb4post, int rb5post, int rb6post, int rb7post, int rb8post, int rb9post, string resultpost, string anompost, string fechapost, string monthval, string monthN, string regRevId, string yearRegRev, string userId, string dateTest)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = @"CE_AddNewDetRegRev";
                    cmd.Parameters.Add("@RegRevId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@UserId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@FechaRev", SqlDbType.Date);
                    cmd.Parameters.Add("@MonthValue", SqlDbType.Int);
                    cmd.Parameters.Add("@MonthName", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add("@YearRevision", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add("@Ubicacion", SqlDbType.Int);
                    cmd.Parameters.Add("@SenArea", SqlDbType.Int);
                    cmd.Parameters.Add("@SenEquipo", SqlDbType.Int);
                    cmd.Parameters.Add("@DateTest", SqlDbType.Date);
                    cmd.Parameters.Add("@SegPasador", SqlDbType.Int);
                    cmd.Parameters.Add("@CondFisica", SqlDbType.Int);
                    cmd.Parameters.Add("@Etiqueta", SqlDbType.Int);
                    cmd.Parameters.Add("@Collarin", SqlDbType.Int);
                    cmd.Parameters.Add("@ResultRev", SqlDbType.Int);
                    cmd.Parameters.Add("@DetResRev", SqlDbType.VarChar, 500);
                    cmd.Parameters.Add("@Anomalia", SqlDbType.Int);
                    cmd.Parameters.Add("@DetAnom", SqlDbType.VarChar, 500);

                    cmd.Parameters["@RegRevId_FK"].Value = regRevId;
                    cmd.Parameters["@UserId_FK"].Value = userId;
                    cmd.Parameters["@FechaRev"].Value = fechapost;
                    cmd.Parameters["@MonthValue"].Value = monthval;
                    cmd.Parameters["@MonthName"].Value = monthN;
                    cmd.Parameters["@YearRevision"].Value = yearRegRev;
                    cmd.Parameters["@Ubicacion"].Value = rb1post;
                    cmd.Parameters["@SenArea"].Value = rb2post;
                    cmd.Parameters["@SenEquipo"].Value = rb3post;
                    if(!string.IsNullOrEmpty(dateTest)) { cmd.Parameters["@DateTest"].Value = dateTest; } else
                    {
                        cmd.Parameters["@DateTest"].Value = DBNull.Value;
                    }
                    cmd.Parameters["@SegPasador"].Value = rb4post;
                    cmd.Parameters["@CondFisica"].Value = rb5post;
                    cmd.Parameters["@Etiqueta"].Value = rb6post;
                    cmd.Parameters["@Collarin"].Value = rb7post;
                    cmd.Parameters["@ResultRev"].Value = rb8post;
                    cmd.Parameters["@DetResRev"].Value = resultpost;
                    cmd.Parameters["@Anomalia"].Value = rb9post;
                    cmd.Parameters["@DetAnom"].Value = anompost;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public DataTable getExtRegRev(string areaVehId, string selectedYear)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT CAST(1 AS BIT) AS ToSave, crr.RegRevId, crr.RegAreaId_FK, crr.YearRegRev,cea.NumExt, ce.TipoExt, ce.CapacidadKg,  crr.DueDate, crr.DateTest, crr.NextDateT  FROM CE_RegRevision AS crr
                                            LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                            LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                            LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                            LEFT JOIN CE_CompaniaExt AS cce ON cae.CompId_FK = cce.CompId
											WHERE cae.AreaVehId = @areaVehId
											AND crr.YearRegRev = @selectedYear
											AND crr.Eliminar = 0";
                cmd.Parameters.AddWithValue("@areaVehId", areaVehId);
                cmd.Parameters.AddWithValue("@selectedYear", selectedYear);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public bool addNewRegRevS(int rb1post, int rb2post, int rb3post, int rb4post, int rb5post, int rb6post, int rb7post, int rb8post, int rb9post, string resultpost, string anompost, string fechapost, string monthval, string monthN, DataRow[] dataRow, string userId, string selectedYear)
        {
            SqlTransaction transaction;
            int months = dataRow.Length;
            try
            {
                _connection.Open();
                //Part of uploaded files
                if (months > 0)
                {
                    transaction = _connection.BeginTransaction();
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = _connection;
                        cmd.CommandTimeout = 300;
                        cmd.Transaction = transaction;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = @"CE_AddNewDetRegRev";
                        cmd.Parameters.Add("@RegRevId_FK", SqlDbType.Int);
                        cmd.Parameters.Add("@UserId_FK", SqlDbType.Int);
                        cmd.Parameters.Add("@FechaRev", SqlDbType.Date);
                        cmd.Parameters.Add("@MonthValue", SqlDbType.Int);
                        cmd.Parameters.Add("@MonthName", SqlDbType.VarChar, 50);
                        cmd.Parameters.Add("@YearRevision", SqlDbType.VarChar, 50);
                        cmd.Parameters.Add("@Ubicacion", SqlDbType.Int);
                        cmd.Parameters.Add("@SenArea", SqlDbType.Int);
                        cmd.Parameters.Add("@SenEquipo", SqlDbType.Int);
                        cmd.Parameters.Add("@DateTest", SqlDbType.Date);
                        cmd.Parameters.Add("@SegPasador", SqlDbType.Int);
                        cmd.Parameters.Add("@CondFisica", SqlDbType.Int);
                        cmd.Parameters.Add("@Etiqueta", SqlDbType.Int);
                        cmd.Parameters.Add("@Collarin", SqlDbType.Int);
                        cmd.Parameters.Add("@ResultRev", SqlDbType.Int);
                        cmd.Parameters.Add("@DetResRev", SqlDbType.VarChar, 500);
                        cmd.Parameters.Add("@Anomalia", SqlDbType.Int);
                        cmd.Parameters.Add("@DetAnom", SqlDbType.VarChar, 500);
                        foreach (DataRow row in dataRow)
                        {
                            cmd.Parameters["@RegRevId_FK"].Value = row["RegRevId"];
                            cmd.Parameters["@UserId_FK"].Value = userId;
                            cmd.Parameters["@FechaRev"].Value = fechapost;
                            cmd.Parameters["@MonthValue"].Value = monthval;
                            cmd.Parameters["@MonthName"].Value = monthN;
                            cmd.Parameters["@YearRevision"].Value = selectedYear;
                            cmd.Parameters["@Ubicacion"].Value = rb1post;
                            cmd.Parameters["@SenArea"].Value = rb2post;
                            cmd.Parameters["@SenEquipo"].Value = rb3post;
                            cmd.Parameters["@DateTest"].Value = row["DateTest"];
                            cmd.Parameters["@SegPasador"].Value = rb4post;
                            cmd.Parameters["@CondFisica"].Value = rb5post;
                            cmd.Parameters["@Etiqueta"].Value = rb6post;
                            cmd.Parameters["@Collarin"].Value = rb7post;
                            cmd.Parameters["@ResultRev"].Value = rb8post;
                            cmd.Parameters["@DetResRev"].Value = resultpost;
                            cmd.Parameters["@Anomalia"].Value = rb9post;
                            cmd.Parameters["@DetAnom"].Value = anompost;
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally { _connection.Close(); }
            return true;
        }

        public bool DeleteResValue(string regRevId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE CE_RegRevision SET Eliminar = 1, Updated_at = GETDATE() WHERE RegRevId = @regRevId";
                    cmd.Parameters.AddWithValue("@regRevId", regRevId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool BajaExtAsing(string asingId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE CE_ExtAsignado SET Baja = 1, Updated_at = GETDATE() WHERE AsingId = @asingId";
                    cmd.Parameters.AddWithValue("@asingId", asingId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool DeleteExtAsing(string asingId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE CE_ExtAsignado SET Eliminar = 1, Updated_at = GETDATE() WHERE AsingId = @asingId";
                    cmd.Parameters.AddWithValue("@asingId", asingId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public DataTable get_extintor()
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT ce.ExtId, (ce.TipoExt+' - '+ CASE WHEN ce.TipoExt = 'PQS' THEN CAST(CAST(ce.CapacidadKg AS decimal(18,0)) AS varchar) ELSE CAST(CAST(ce.CapacidadKg AS decimal(18,1)) AS varchar) END + ' KG') AS TipoExtint FROM CE_Extintor AS ce
                                    WHERE ce.Eliminar =0";
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public bool AddNewAsingExt(string areaVehId, string tipoExt, string numExt, string haveSub, string subNumExt, string notaExt)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"INSERT INTO CE_ExtAsignado (ExtId_FK,AreaVehId_FK,NumExt,HaveSub,SubNumExt,NotaExt,Baja,Eliminar) VALUES (@tipoExt,@areaVehId,@numExt,@haveSub,@subNumExt,@notaExt,0,0)";
                    cmd.Parameters.AddWithValue("@areaVehId", areaVehId);
                    cmd.Parameters.AddWithValue("@tipoExt", tipoExt);
                    cmd.Parameters.AddWithValue("@numExt", numExt);
                    cmd.Parameters.AddWithValue("@haveSub", haveSub);
                    cmd.Parameters.AddWithValue("@subNumExt", subNumExt);
                    cmd.Parameters.AddWithValue("@notaExt", notaExt);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally { _connection.Close(); }
        }

        public bool DeleteAreaReg(string areaVehId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE CE_AreaVehExt SET Eliminar = 1, Updated_at = GETDATE() WHERE AreaVehId = @areaVehId";
                    cmd.Parameters.AddWithValue("@areaVehId", areaVehId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public DataTable get_company()
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cce.CompId, (cce.Lugar + ' - ' + cce.NombreComp) AS Lugar FROM CE_CompaniaExt AS cce
                                    WHERE cce.Eliminar = 0";
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public bool AddNewAreaVeh(string compId, string tipoAv, string referenciaAV, string nombreAV)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"INSERT INTO CE_AreaVehExt(CompId_FK,TipoAV,ReferenciaAV,NombreAV,Eliminar) VALUES (@compId,@tipoAv,@referenciaAV,@nombreAV,0)";
                    cmd.Parameters.AddWithValue("@compId", compId);
                    cmd.Parameters.AddWithValue("@tipoAv", tipoAv);
                    cmd.Parameters.AddWithValue("@referenciaAV", referenciaAV);
                    cmd.Parameters.AddWithValue("@nombreAV", nombreAV);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally { _connection.Close(); }
        }

        public bool UpdateReservaExt(string extId, string columnName, object afterEdit)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = string.Format(@"UPDATE CE_Extintor SET {0} = @afterEdit, Updated_at = GETDATE() WHERE ExtId = @extId", columnName);
                    cmd.Parameters.AddWithValue("@afterEdit", afterEdit);
                    cmd.Parameters.AddWithValue("@extId", extId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool UpdateNotaAsingExt(string asingId, string columnName, object afterEdit)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = string.Format(@"UPDATE CE_ExtAsignado SET {0} = @afterEdit, Updated_at = GETDATE() WHERE AsingId = @asingId", columnName);
                    cmd.Parameters.AddWithValue("@afterEdit", afterEdit);
                    cmd.Parameters.AddWithValue("@asingId", asingId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public DataTable get_yearAreaVeh(string areaVehId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT DISTINCT cra.RegAreaId, cra.YearReg FROM CE_RegAreaVeh AS cra
                                    WHERE cra.AreaVehId_FK = @areaVehId
                                    AND cra.Eliminar = 0
                                    ORDER BY cra.YearReg";
                cmd.Parameters.AddWithValue("@areaVehId", areaVehId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                DataRow drtitle = dt.NewRow();
                drtitle["RegAreaId"] = 1000000;
                drtitle["YearReg"] = "- Select a Option -";
                dt.Rows.InsertAt(drtitle, 0);
                _connection.Close();
                return dt;
            }
        }

        public DataTable get_MesAreaVeh(string regAreaId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT DISTINCT cdrr.MonthValue, cdrr.MonthName FROM CE_DetRegRevision AS cdrr
                                    LEFT JOIN CE_RegRevision AS crr ON cdrr.RegRevId_FK = crr.RegRevId
                                    LEFT JOIN CE_RegAreaVeh AS cra ON crr.RegAreaId_FK = cra.RegAreaId
                                    WHERE cra.RegAreaId = @regAreaId
                                    AND crr.Eliminar = 0
									AND cdrr.Eliminar = 0
                                    ORDER BY cdrr.MonthValue";
                cmd.Parameters.AddWithValue("@regAreaId", regAreaId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                DataRow drtitle = dt.NewRow();
                drtitle["MonthValue"] = 100;
                drtitle["MonthName"] = "- Select a Option -";
                dt.Rows.InsertAt(drtitle, 0);
                _connection.Close();
                return dt;
            }
        }

        public DataTable get_DiaAreaVeh(string regAreaId, string monthvalue)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT DISTINCT DATEPART(DD, cdrr.FechaRev) AS Dia FROM CE_DetRegRevision AS cdrr
                                    LEFT JOIN CE_RegRevision AS crr ON cdrr.RegRevId_FK = crr.RegRevId
                                    LEFT JOIN CE_RegAreaVeh AS cra ON crr.RegAreaId_FK = cra.RegAreaId
                                    WHERE cra.RegAreaId = @regAreaId
                                    AND cdrr.MonthValue = @monthvalue
                                    AND cdrr.Eliminar = 0
                                    ORDER BY DATEPART(DD, cdrr.FechaRev)";
                cmd.Parameters.AddWithValue("@regAreaId", regAreaId);
                cmd.Parameters.AddWithValue("@monthvalue", monthvalue);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable Get_RevisionExtAreaVeh(string regAreaId, string monthvalue, string dayValue)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT  cea.AreaVehId_FK,cea.NumExt, cdrr.Ubicacion, cdrr.SenArea, cdrr.SenEquipo, ce.CapacidadKg, crr.DueDate, ce.TipoExt, cdrr.SegPasador, cdrr.CondFisica, cdrr.Etiqueta, cdrr.Collarrin, cdrr.ResultRev, cdrr.Anomalia FROM CE_DetRegRevision AS cdrr
                                        LEFT JOIN CE_RegRevision AS crr ON cdrr.RegRevId_FK = crr.RegRevId
                                        LEFT JOIN CE_RegAreaVeh AS cra ON crr.RegAreaId_FK = cra.RegAreaId
                                        LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                        LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                        WHERE cra.RegAreaId = @regAreaId
                                        AND cdrr.MonthValue = @monthvalue
                                        AND DATEPART(DD, cdrr.FechaRev) = @dayValue
                                        AND cdrr.Eliminar = 0 
                                        AND crr.Eliminar = 0";
                cmd.Parameters.AddWithValue("@regAreaId", regAreaId);
                cmd.Parameters.AddWithValue("@monthvalue", monthvalue);
                cmd.Parameters.AddWithValue("@dayValue", dayValue);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable get_companyCb()
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cce.CompId, cce.Lugar FROM CE_CompaniaExt AS cce
                                    WHERE cce.Eliminar = 0";
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                DataRow drtitle = dt.NewRow();
                drtitle["CompId"] = 1000000;
                drtitle["Lugar"] = "- Select a Option -";
                dt.Rows.InsertAt(drtitle, 0);
                _connection.Close();
                return dt;
            }
        }

        public DataTable get_yearAreaComp(string compId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT DISTINCT cea.CompId_FK, cra.YearReg FROM CE_RegAreaVeh AS cra
                                    LEFT JOIN CE_AreaVehExt AS cea ON cra.AreaVehId_FK = AreaVehId
                                    WHERE CompId_FK = @compId
                                    AND cea.Eliminar = 0
									AND cra.Eliminar = 0
									ORDER BY cra.YearReg";
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@compId", compId);
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                DataRow drtitle = dt.NewRow();
                drtitle["YearReg"] = 1000000;
                drtitle["YearReg"] = "- Select a Option -";
                dt.Rows.InsertAt(drtitle, 0);
                _connection.Close();
                return dt;
            }
        }

        public DataTable get_MesAreaComp(string compId, string yearReg)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT DISTINCT cdrr.MonthValue, cdrr.MonthName FROM CE_DetRegRevision AS cdrr
                                    LEFT JOIN CE_RegRevision AS crr ON cdrr.RegRevId_FK = crr.RegRevId
                                    LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                    LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                    WHERE crr.YearRegRev = @yearReg
                                    AND cae.CompId_FK = @compId
                                    AND cae.Eliminar = 0
									AND crr.Eliminar = 0
									AND cdrr.Eliminar = 0
                                    ORDER BY cdrr.MonthValue";
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@yearReg", yearReg);
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                DataRow drtitle = dt.NewRow();
                drtitle["MonthValue"] = 1000000;
                drtitle["MonthName"] = "- Select a Option -";
                dt.Rows.InsertAt(drtitle, 0);
                _connection.Close();
                return dt;
            }
        }

        public DataTable get_DayAreaComp(string compId, string yearReg, string monthvalue)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT DISTINCT DATEPART(DD, cdrr.FechaRev) AS Dia FROM CE_DetRegRevision AS cdrr
                                    LEFT JOIN CE_RegRevision AS crr ON cdrr.RegRevId_FK = crr.RegRevId
                                    LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                    LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                    WHERE crr.YearRegRev = @yearReg
                                    AND cdrr.MonthValue = @monthvalue
                                    AND cae.CompId_FK = @compId
                                    AND cae.Eliminar = 0
                                    AND crr.Eliminar = 0
                                    AND cdrr.Eliminar = 0
                                    ORDER BY DATEPART(DD, cdrr.FechaRev)";
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@yearReg", yearReg);
                cmd.Parameters.AddWithValue("@monthvalue", monthvalue);
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable Get_RevisionExtAreaComp(string compId, string yearReg, string monthvalue, string dayValue)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cea.AreaVehId_FK,cea.NumExt, cdrr.Ubicacion, cdrr.SenArea, cdrr.SenEquipo, ce.CapacidadKg, crr.DueDate, ce.TipoExt, cdrr.SegPasador, cdrr.CondFisica, cdrr.Etiqueta, cdrr.Collarrin, cdrr.ResultRev, cdrr.Anomalia FROM CE_DetRegRevision AS cdrr
                                    LEFT JOIN CE_RegRevision AS crr ON cdrr.RegRevId_FK = crr.RegRevId
                                    LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                    LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                    LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                    WHERE crr.YearRegRev = @yearReg
                                    AND cdrr.MonthValue = @monthvalue
                                    AND DATEPART(DD, cdrr.FechaRev) = @dayValue
                                    AND cae.CompId_FK = @compId
                                    AND cdrr.Eliminar = 0 
                                    AND crr.Eliminar = 0
                                    ORDER BY cea.AreaVehId_FK, cea.AsingId";
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@yearReg", yearReg);
                cmd.Parameters.AddWithValue("@monthvalue", monthvalue);
                cmd.Parameters.AddWithValue("@dayValue", dayValue);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }
        public DataTable Get_AreasDispComp(string compId, string yearReg, string monthvalue, string dayValue)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT DISTINCT cea.AreaVehId_FK, cae.NombreAV FROM CE_DetRegRevision AS cdrr
                                    LEFT JOIN CE_RegRevision AS crr ON cdrr.RegRevId_FK = crr.RegRevId
                                    LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                    LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                    LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                    WHERE crr.YearRegRev = @yearReg
                                    AND cdrr.MonthValue = @monthvalue
                                    AND DATEPART(DD, cdrr.FechaRev) = @dayValue
                                    AND cae.CompId_FK = @compId
                                    AND cdrr.Eliminar = 0 
                                    AND crr.Eliminar = 0";
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@yearReg", yearReg);
                cmd.Parameters.AddWithValue("@monthvalue", monthvalue);
                cmd.Parameters.AddWithValue("@dayValue", dayValue);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public bool UpdateNotaDetRevExt(string detRRevId, string columnName, object afterEdit)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = string.Format(@"UPDATE CE_DetRegRevision SET {0} = @afterEdit, Updated_at = GETDATE() WHERE DetRRevId = @detRRevId", columnName);
                    cmd.Parameters.AddWithValue("@afterEdit", afterEdit);
                    cmd.Parameters.AddWithValue("@detRRevId", detRRevId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool DeleteDetRegRev(string detRRevId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE CE_DetRegRevision SET Eliminar = 1, Updated_at = GETDATE() WHERE DetRRevId = @detRRevId";
                    cmd.Parameters.AddWithValue("@detRRevId", detRRevId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool UpdateDateRegRevS(DataRow[] dataRow, string fechaduedate, string monthvalDD, string monthNDD, string fechadatetest, string monthvalDT, string monthNDT, string fechanextdate, string monthvalND, string monthNND)
        {
            SqlTransaction transaction;
            int months = dataRow.Length;
            try
            {
                _connection.Open();
                //Part of uploaded files
                if (months > 0)
                {
                    transaction = _connection.BeginTransaction();
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = _connection;
                        cmd.CommandTimeout = 300;
                        cmd.Transaction = transaction;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = @"CE_UpdateDateRegRevS";
                        cmd.Parameters.Add("@RegRevId", SqlDbType.Int);
                        cmd.Parameters.Add("@RegAreaId_FK", SqlDbType.Int);
                        cmd.Parameters.Add("@DueDate", SqlDbType.Date);
                        cmd.Parameters.Add("@MonthValD", SqlDbType.Int);
                        cmd.Parameters.Add("@MonthND", SqlDbType.VarChar, 50);
                        cmd.Parameters.Add("@DateTest", SqlDbType.Date);
                        cmd.Parameters.Add("@MonthValT", SqlDbType.Int);
                        cmd.Parameters.Add("@MonthNT", SqlDbType.VarChar, 50);
                        cmd.Parameters.Add("@NextDateT", SqlDbType.Date);
                        cmd.Parameters.Add("@NextMonthVT", SqlDbType.Int);
                        cmd.Parameters.Add("@NextMonthNT", SqlDbType.VarChar, 50);
                        foreach (DataRow row in dataRow)
                        {
                            cmd.Parameters["@RegRevId"].Value = row["RegRevId"];
                            cmd.Parameters["@RegAreaId_FK"].Value = row["RegAreaId_FK"];
                            cmd.Parameters["@DueDate"].Value = fechaduedate;
                            cmd.Parameters["@MonthValD"].Value = monthvalDD;
                            cmd.Parameters["@MonthND"].Value = monthNDD;
                            cmd.Parameters["@DateTest"].Value = fechadatetest;
                            cmd.Parameters["@MonthValT"].Value = monthvalDT;
                            cmd.Parameters["@MonthNT"].Value = monthNDT;
                            cmd.Parameters["@NextDateT"].Value = fechanextdate;
                            cmd.Parameters["@NextMonthVT"].Value = monthvalND;
                            cmd.Parameters["@NextMonthNT"].Value = monthNND;
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally { _connection.Close(); }
            return true;
        }
    }
    public class DA_AreaVehInfo
    {
        public string Ubicacion { get; set; }
        public string AreaVeh { get; set; }
        public string NumExt { get; set; }
        public string TipoExt { get; set; }
        public string CapacidadExt { get; set; }
        public string CodeBar { get; set; }
        public string DueDate { get; set; }
        public string DateTest { get; set; }
        public string NextDateT { get; set; }
    }
}
