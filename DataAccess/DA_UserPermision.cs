using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ControlExtintores.DataAccess
{
    public class DA_UserPermision
    {
        private User _User;
        private SqlConnection _connection;
        public DA_UserPermision()
        {
            string conn = Properties.Settings.Default.ConnString;
            _connection = new SqlConnection(conn);
        }
        public string ReturnConnection()
        {
            SqlConnectionStringBuilder cnnStr = new SqlConnectionStringBuilder(Properties.Settings.Default.ConnString);
            return string.Format("Domain: {0} \t Server: {1} \t Database: {2} \t Conected: {3}", Environment.UserDomainName, cnnStr.DataSource, cnnStr.InitialCatalog, Environment.MachineName);
        }

        public User Login(string user, string pass)
        {
            _User = new User();
            using (SqlCommand comando = new SqlCommand())
            {
                //Ejecute Command for BD, in this case use stored procedure
                comando.Connection = _connection;
                _connection.Open();
                string sql = @"SGALoginSesion";
                comando.CommandText = sql;
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@UserId", SqlDbType.Int);
                comando.Parameters.Add("@UserName", SqlDbType.VarChar, 50);
                comando.Parameters.Add("@Password", SqlDbType.VarChar, 50);
                comando.Parameters.Add("@Sucess", SqlDbType.Bit);
                comando.Parameters.Add("@message", SqlDbType.VarChar, 150);
                comando.Parameters.Add("@updatePass", SqlDbType.Bit);
                comando.Parameters["@UserName"].Value = user;
                comando.Parameters["@Password"].Value = pass;
                comando.Parameters["@UserId"].Direction = ParameterDirection.Output;
                comando.Parameters["@Sucess"].Direction = ParameterDirection.Output;
                comando.Parameters["@message"].Direction = ParameterDirection.Output;
                comando.Parameters["@updatePass"].Direction = ParameterDirection.Output;

                comando.ExecuteNonQuery();

                _User.userId = comando.Parameters["@UserId"].Value.ToString();
                _User.success = (bool)comando.Parameters["@Sucess"].Value;
                _User.message = comando.Parameters["@message"].Value.ToString();
                _User.updatePass = (bool)comando.Parameters["@updatePass"].Value;
                _User.UserName = user;

                _connection.Close();
                return _User;
            }
        }
        public User_MSG ChangePassword(string userid, string password)
        {
            User_MSG msg = new User_MSG();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = @"SGAUpdatePass";
                    cmd.Parameters.Add("@UserId", SqlDbType.Int);
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add("@sucess", SqlDbType.Bit);
                    cmd.Parameters.Add("@message", SqlDbType.VarChar, 150);

                    cmd.Parameters["@UserId"].Value = userid;
                    cmd.Parameters["@Password"].Value = password;
                    cmd.Parameters["@sucess"].Direction = ParameterDirection.Output;
                    cmd.Parameters["@message"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();

                    //MessageBox.Show(userid, password);
                    msg.success = (bool)cmd.Parameters["@sucess"].Value;
                    msg.message = cmd.Parameters["@message"].Value.ToString();
                }

            }
            catch (SqlException exc)
            {
                if (exc.Number == 547)
                {
                    msg.success = false;
                    msg.message = "La contraseña debe tener minimo 8 Caracteres";
                }
                else
                {
                    msg.success = false;
                    msg.message = exc.Message;
                }
            }
            finally { _connection.Close(); }
            return msg;
        }

        public GetProfile getProfile(string userId)
        {
            GetProfile dt = new GetProfile();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"SELECT u.EnvUserName, u.Password FROM SGAUsers AS u WHERE u.UserId = @userId";

                    cmd.Parameters.AddWithValue("@userId", userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.UserName = reader["EnvUserName"].ToString();
                            dt.LastPass = reader["Password"].ToString();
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

        public DataTable getpermision(string userId)
        {
            DataTable dtnews = new DataTable();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT m.ModuleId, m.NumModule, m.ModuleName, m.MudolesDesc, um.IsDisabled FROM SGAUSerModules AS um
                                    LEFT JOIN SGAModules AS m ON um.ModuleId_FK = m.ModuleId
                                    WHERE um.UserId_FK =@userId";
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                return dtnews;
            }
        }

        public DataTable get_usuarios()
        {
            DataTable dtnews = new DataTable();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT u.UserId, u.UserName, u.EnvUserName FROM SGAUsers as U";

                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                DataRow drtitle = dtnews.NewRow();
                drtitle["UserId"] = "0000";
                drtitle["UserName"] = "--- Seleccione una opcion ---";
                dtnews.Rows.InsertAt(drtitle, 0);
                return dtnews;
            }
        }

        public object getModules(string idUsuario)
        {
            DataTable dtnews = new DataTable();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT CAST(1 AS BIT) AS Loaded,m.ModuleId, m.NumModule, m.ModuleName, m.MudolesDesc, CAST((CASE WHEN um.UserId_FK = @idUsuario THEN um.IsDisabled ELSE 0 END) AS BIT) AS IsDisabled FROM SGAModules AS m
                                    LEFT JOIN SGAUSerModules AS um ON m.ModuleId = um.ModuleId_FK AND um.UserId_FK = @idUsuario
                                    WHERE um.UserId_FK = @idUsuario
                                    OR um.UserId_FK IS NULL
                                    ORDER BY m.NumModule";
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                return dtnews;
            }
        }

        public bool SaveModuleUser(string idUsuario, DataRow[] dataRow)
        {
            SqlTransaction transaction;
            int rows = dataRow.Length;
            try
            {
                _connection.Open();
                if (rows > 0)
                {
                    string idusuario = idUsuario;
                    transaction = _connection.BeginTransaction();
                    using (SqlCommand comando = new SqlCommand())
                    {
                        comando.Connection = _connection;
                        comando.CommandTimeout = 300;
                        comando.Transaction = transaction;
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.CommandText = @"SGAUpdateModulesUsers";
                        comando.Parameters.Add("@IdUser_FK", SqlDbType.Int);
                        comando.Parameters.Add("@IdModule_FK", SqlDbType.Int);
                        comando.Parameters.Add("@IsDisabled", SqlDbType.Bit);
                        foreach (DataRow row in dataRow)
                        {
                            comando.Parameters["@IdUser_FK"].Value = idusuario;
                            comando.Parameters["@IdModule_FK"].Value = row["ModuleId"];
                            comando.Parameters["@IsDisabled"].Value = row["IsDisabled"];
                            comando.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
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

        public DataTable getMenuName(string idmenu)
        {
            DataTable dtnews = new DataTable();
            if (idmenu == "3")
            {
                MessageBox.Show("No se requieren permisos especificos para usar este menu.");
            }
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT mn.MenuNameId, mn.ModuleId_FK, mn.NameMenuDesc, mn.NameMenu FROM SGAMenuName AS mn
                                    WHERE mn.ModuleType = 1
                                    AND mn.IdMenu = @idmenu";
                cmd.Parameters.AddWithValue("@idmenu", idmenu);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                return dtnews;
            }
        }

        public DataTable getSubMenuName(string moduleIdFK)
        {
            DataTable dtnews = new DataTable();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT mn.MenuNameId, mn.ModuleId_FK, mn.NameMenuDesc, mn.NameMenu FROM SGAMenuName AS mn
                                    WHERE mn.ModuleId_FK = @moduleIdFK AND mn.ModuleType = 2";
                cmd.Parameters.AddWithValue("@moduleIdFK", moduleIdFK);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                return dtnews;
            }
        }

        public DataTable getDescPerm(string menuNameId)
        {
            DataTable dtnews = new DataTable();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT om.OptionMenuId, om.MenuNameId_FK, om.OptionDesc, om.OptionName FROM SGAOptionMenu AS om 
                                        WHERE om.MenuNameId_FK = @menuNameId ";
                cmd.Parameters.AddWithValue("@menuNameId", menuNameId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                return dtnews;
            }
        }

        public DataTable getSubDescPerm(string menuNameId)
        {
            DataTable dtnews = new DataTable();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT om.OptionMenuId, om.MenuNameId_FK, om.OptionDesc, om.OptionName FROM SGAOptionMenu AS om 
                                        WHERE om.MenuNameId_FK = @menuNameId ";
                cmd.Parameters.AddWithValue("@menuNameId", menuNameId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                return dtnews;
            }
        }

        public bool ValidateUsuarioPermModMenu(string idUser, string idModulo, string idMenuName, string idOptionMenu)
        {
            DataTable dtnews = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT * FROM SGAUserPerm AS up
                                    WHERE up.UserId_FK = @idUser 
                                    AND up.ModuleId_FK = @idModulo 
                                    AND MenuNameId_FK = @idMenuName 
                                    AND up.OptionMenuId_FK = @idOptionMenu";

                cmd.Parameters.AddWithValue("@idUser", idUser);
                cmd.Parameters.AddWithValue("@idModulo", idModulo);
                cmd.Parameters.AddWithValue("@idMenuName", idMenuName);
                cmd.Parameters.AddWithValue("@idOptionMenu", idOptionMenu);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                if (dtnews.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public UserPermModMenu getStatusPerMod(string idUser, string idModulo, string idMenuName, string idOptionMenu)
        {
            UserPermModMenu dt = new UserPermModMenu();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    string query = @"SELECT up.UserPermId, up.IsEnabled FROM SGAUserPerm AS up
                                    WHERE up.UserId_FK = @idUser 
                                    AND up.ModuleId_FK = @idModulo 
                                    AND MenuNameId_FK = @idMenuName 
                                    AND up.OptionMenuId_FK = @idOptionMenu";

                    cmd.Parameters.AddWithValue("@idUser", idUser);
                    cmd.Parameters.AddWithValue("@idModulo", idModulo);
                    cmd.Parameters.AddWithValue("@idMenuName", idMenuName);
                    cmd.Parameters.AddWithValue("@idOptionMenu", idOptionMenu);
                    cmd.CommandText = query;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.UserPermId = reader["UserPermId"].ToString();
                            dt.IsEnabled = bool.Parse(reader["IsEnabled"].ToString());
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

        public void EnablePermModUs(string idUser, string idModulo, string idMenuName, string idOptionMenu, int isEnabled)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandText = @"SGAUpdatePermModUs";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@UserId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@ModuleId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@MenuNameId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@OptionMenuId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@IsEnabled", SqlDbType.Bit);

                    cmd.Parameters["@UserId_FK"].Value = idUser;
                    cmd.Parameters["@ModuleId_FK"].Value = idModulo;
                    cmd.Parameters["@MenuNameId_FK"].Value = idMenuName;
                    cmd.Parameters["@OptionMenuId_FK"].Value = idOptionMenu;
                    cmd.Parameters["@IsEnabled"].Value = isEnabled;

                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException exc)
            {
                MessageBox.Show(exc.Message);
            }
            finally { _connection.Close(); }
        }

        public DataTable getPermisosUsuario(string userId, string moduloId)
        {
            DataTable dtnews = new DataTable();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT u.UserId, u.EnvUserName, u.UserName, m.ModuleId, m.NumModule, m.ModuleName, m.MudolesDesc, mn.MenuNameId, mn.NameMenu, mn.NameMenuDesc, om.OptionMenuId, om.OptionName, om.OptionDesc, up.IsENabled FROM SGAUserPerm AS up
                                    LEFT JOIN SGAUsers AS u ON up.UserId_FK = u.UserId
                                    LEFT JOIN SGAModules AS m ON up.ModuleId_FK = m.ModuleId
                                    LEFT JOIN SGAMenuName AS mn ON up.MenuNameId_FK = mn.MenuNameId
                                    LEFT JOIN SGAOptionMenu AS om ON up.OptionMenuId_FK = om.OptionMenuId
                                    WHERE u.UserId = @userId AND m.ModuleId = @moduloId ";
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@moduloId", moduloId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtnews);
                }
                _connection.Close();
                return dtnews;
            }
        }
    }
    public class User
    {
        public string UserName { get; set; }
        public string userId { get; set; }
        public bool updatePass { get; set; }
        public bool success { get; set; }
        public string message { get; set; }
    }
    public class GetProfile
    {
        public string UserName { get; set; }
        public string LastPass { get; set; }
    }
    public class User_MSG
    {

        public bool success { get; set; }
        public string message { get; set; }
    }
    public class UserPermModMenu
    {
        public string UserPermId { get; set; }
        public bool IsEnabled { get; set; }
    }
}
