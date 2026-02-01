using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Exceptions;
using Core.Domain.Shared;
using Infrastructure.DataAccess.Factory;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess.AccommodationRepository
{
    public class CostRepository : IRepository<Cost>
    {
        private readonly IConnectionFactory _connectionFactory;

        public CostRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public Cost Add(Cost entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }      

        public IEnumerable<Cost> GetAll()
        {
            string query = "SELECT * FROM Area52.cost;";
            var costs = new List<Cost>();

            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var id = reader.GetInt32("id");
                                var accommodationType = Enum.Parse<AccommodationType>(reader.GetString("accommodation_type"), true);
                                var costType = reader.GetString("cost_type");
                                var cost = reader.GetDecimal("cost");

                                Cost newCost = new Cost(id, accommodationType, costType, cost);

                                costs.Add(newCost);
                            }
                        }
                    }
                }
                return costs;
            }
            catch (MySqlException ex)
            {
                throw new DatabaseException("Er is iets mis gegaan met de verbinding. Probeer het later opnieuw.", ex);
            }

        }

        public Cost GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Cost entity)
        {
            throw new NotImplementedException();
        }
    }
}
