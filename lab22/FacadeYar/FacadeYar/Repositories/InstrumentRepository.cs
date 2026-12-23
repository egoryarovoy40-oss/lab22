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
    public class InstrumentRepository
    {
        public List<Instrument> GetAll()
        {
            var list = new List<Instrument>();
            using var conn = new SqlConnection(InstrumentsConnection.ConnectionString);
            using var cmd = new SqlCommand("SELECT Id, Name, Type, Price FROM dbo.Instruments", conn);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Instrument
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Type = r.GetString(2),
                    Price = r.GetDecimal(3)
                });
            return list;
        }
        public void Add(Instrument i)
        {
            using var conn = new SqlConnection(InstrumentsConnection.ConnectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.Instruments(Name, Type, Price) VALUES(@n,@t,@p)", conn);
            cmd.Parameters.AddWithValue("@n", i.Name);
            cmd.Parameters.AddWithValue("@t", i.Type);
            cmd.Parameters.AddWithValue("@p", i.Price);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
