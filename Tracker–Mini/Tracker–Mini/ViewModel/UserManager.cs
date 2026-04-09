using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UserManager : BaseManager
    {
        protected override BaseEntity NewEntity()
        {
            return new User();
        }

        protected override BaseEntity CreateModel(BaseEntity baseEntity)
        {
            User user = baseEntity as User;

            user.Id = int.Parse(reader["id"].ToString());
            user.Username = reader["username"].ToString();
            user.Password = reader["password"].ToString();
            user.Email = reader["email"].ToString();
            user.Birthdate = DateTime.Parse(reader["birthdate"].ToString());

            return user;
        }

        public UserList SelectAll()
        {
            command.CommandText = "SELECT * FROM TableUsers";
            return new UserList(base.ExecuteCommand());
        }

        public User SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableUsers WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", id);

            UserList users = new UserList(base.ExecuteCommand());
            return users.Count == 0 ? null : users[0];
        }
        public User SelectByUsername(string username)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableUsers WHERE username = @username";
            command.Parameters.AddWithValue("@username", username);

            UserList users = new UserList(base.ExecuteCommand());
            return users.Count == 0 ? null : users[0];
        }
        public User Login(string username, string password)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM TableUsers WHERE Username = @Username AND Password = @Password";
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Password", password);
           
            UserList users = new UserList(base.ExecuteCommand());
            return users.Count == 0 ? null : users[0];
        }
        public override int Delete(BaseEntity baseEntity)
        {
            User user = baseEntity as User;

            command.Parameters.Clear();
            command.CommandText = "DELETE FROM TableUsers WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", user.Id);

            return base.ExecuteNonQuery();
        }

        public override int Insert(BaseEntity baseEntity)
        {
            User user = baseEntity as User;

            command.Parameters.Clear();
            command.CommandText =
                "INSERT INTO TableUsers (username, password, email, birthdate) " +
                "VALUES (@Username, @Password, @Email, @Birthdate)";

            command.Parameters.AddWithValue("@Username", user.Username);
            command.Parameters.AddWithValue("@Password", user.Password);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@Birthdate", user.Birthdate);

            return base.ExecuteNonQuery();
        }

        public override int Update(BaseEntity baseEntity)
        {
            User user = baseEntity as User;

            command.Parameters.Clear();
            command.CommandText =
                "UPDATE TableUsers SET username = @Username, password = @Password, " +
                "email = @Email, birthdate = @Birthdate WHERE id = @Id";

            command.Parameters.AddWithValue("@Username", user.Username);
            command.Parameters.AddWithValue("@Password", user.Password);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@Birthdate", user.Birthdate);
            command.Parameters.AddWithValue("@Id", user.Id);

            return base.ExecuteNonQuery();
        }

        public bool IsAdmin(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT TableUsers.* FROM TableUsers INNER JOIN TableAdmin ON TableUsers.id = TableAdmin.Id " +
                "WHERE (TableAdmin.Id =@Id)";
            command.Parameters.AddWithValue("@Id", id);

            UserList users = new UserList(base.ExecuteCommand());
            return users.Count != 0;
        }
        public int InsertAdmin(int id)
        {

            command.Parameters.Clear();
            command.CommandText =
                "INSERT INTO TableAdmin ([id]) " +
                "VALUES (@id)";
            command.Parameters.AddWithValue("@id",id);

            return base.ExecuteNonQuery();
        }
        public int DeleteAdmin(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "DELETE FROM TableAdmin WHERE id = @Id";
            command.Parameters.AddWithValue("@Id", id);

            return base.ExecuteNonQuery();
        }

    }
}

