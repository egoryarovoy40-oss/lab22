using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using FacadeYar.Connections;
using FacadeYar.Models;

namespace FacadeYar.Repositories
{
    public class CarRepository
    {
        public List<Car> GetAll()
        {
            var list = new List<Car>();
            using var conn = new SqlConnection(CarsConnection.ConnectionString);
            using var cmd = new SqlCommand("SELECT Id, Brand, Model, Year, Price FROM dbo.Cars", conn);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Car
                {
                    Id = r.GetInt32(0),
                    Brand = r.GetString(1),
                    Model = r.GetString(2),
                    Year = r.GetInt32(3),
                    Price = r.GetDecimal(4)
                });
            return list;
        }

        public void Add(Car car)
        {
            using var conn = new SqlConnection(CarsConnection.ConnectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.Cars(Brand, Model, Year, Price) VALUES(@b,@m,@y,@p)", conn);
            cmd.Parameters.AddWithValue("@b", car.Brand);
            cmd.Parameters.AddWithValue("@m", car.Model);
            cmd.Parameters.AddWithValue("@y", car.Year);
            cmd.Parameters.AddWithValue("@p", car.Price);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
