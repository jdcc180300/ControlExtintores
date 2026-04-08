using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace ControlExtintores.DataAccess
{
    public class DA_ExportReports
    {
        private SqlConnection _connection;
        public DA_ExportReports()
        {
            string conn = Properties.Settings.Default.ConnString;
            _connection = new SqlConnection(conn);
        }
        public string ReturnConnection()
        {
            SqlConnectionStringBuilder cnnStr = new SqlConnectionStringBuilder(Properties.Settings.Default.ConnString);
            return string.Format("Server: {0} \t Database:{1} \t Conected: {2}", cnnStr.DataSource, cnnStr.InitialCatalog, Environment.MachineName);
        }

        public DataTable getnewregasignados(string areaAsingId, string yearTrack)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cae.CompId_FK, cce.Lugar, crr.RegRevId, crr.CodeBar, cea.NumExt, (CAST(cae.CompId_FK AS VARCHAR)+'_'+CAST(crr.CodeBar AS VARCHAR) + '_' + cea.NumExt + '_' + crr.YearRegRev) AS FileNameQR FROM CE_RegRevision AS crr
                                    LEFT JOIN CE_RegAreaVeh AS crav ON crr.RegAreaId_FK = crav.RegAreaId
                                    LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                    LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                    LEFT JOIN CE_CompaniaExt AS cce ON cae.CompId_FK = cce.CompId
                                    WHERE crr.RegAreaId_FK = @areaAsingId
                                    AND crav.YearReg = @yearTrack
                                    AND crr.Eliminar = 0
                                    AND crav.Eliminar = 0";

                cmd.Parameters.AddWithValue("@areaAsingId", areaAsingId);
                cmd.Parameters.AddWithValue("@yearTrack", yearTrack);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable getallRegAsingQR(string compId, string yearReg)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT cae.CompId_FK, cae.AreaVehId, cce.Lugar, crr.RegRevId, crr.CodeBar, cea.NumExt, (CAST(cae.CompId_FK AS VARCHAR)+'_'+CAST(crr.CodeBar AS VARCHAR) + '_' + cea.NumExt + '_' + crr.YearRegRev) AS FileNameQR FROM CE_RegRevision AS crr
                                    LEFT JOIN CE_RegAreaVeh AS crav ON crr.RegAreaId_FK = crav.RegAreaId
                                    LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                    LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                    LEFT JOIN CE_CompaniaExt AS cce ON cae.CompId_FK = cce.CompId
                                    WHERE cae.CompId_FK = @compId
                                    AND crr.YearRegRev = @yearReg
                                    AND crr.Eliminar = 0
                                    AND crav.Eliminar = 0
                                    ORDER BY cae.AreaVehId,cea.AsingId, cea.NumExt";

                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@yearReg", yearReg);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable getAllAreaComp(string compId, string yearReg)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT DISTINCT cea.AreaVehId_FK, cae.NombreAV FROM CE_RegRevision AS crr
                                    LEFT JOIN CE_ExtAsignado AS cea ON crr.AsingId_FK = cea.AsingId
                                    LEFT JOIN CE_AreaVehExt AS cae ON cea.AreaVehId_FK = cae.AreaVehId
                                    LEFT JOIN CE_Extintor AS ce ON cea.ExtId_FK = ce.ExtId
                                    WHERE crr.YearRegRev = @yearReg
                                    AND cae.CompId_FK = @compId
                                    AND crr.Eliminar = 0
									ORDER BY cea.AreaVehId_FK";

                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@yearReg", yearReg);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }
    }
    public class DA_ExportInfo
    {
        public string RegRevId { get; set; }
        public string CodeBar { get; set; }
        public string FileNameQR { get; set; }
    }
}
