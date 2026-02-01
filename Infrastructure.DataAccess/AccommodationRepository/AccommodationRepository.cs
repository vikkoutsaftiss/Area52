using Core.Domain.Accommodations.Factory.AccommodationFactory;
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
using Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory;

namespace Infrastructure.DataAccess.AccommodationRepository
{
    public class AccommodationRepository : IRepository<Accommodation>
    {
        private readonly IRepository<Cost> _costRepository;
        private readonly IAccommodationFactory _accommodationFactory;
        private readonly IConnectionFactory _connectionFactory;

        public AccommodationRepository(IAccommodationFactory accommodationFactory, IRepository<Cost> costRepository, IConnectionFactory connectionFactory)
        {
            _accommodationFactory = accommodationFactory;
            _costRepository = costRepository;
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Accommodation> GetAll()
        {
            string query = "SELECT * FROM Area52.accommodation;";
            var accommodations = new List<Accommodation>();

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

                                accommodations.Add(GetAccommodation(reader));
                            }
                        }
                    }
                }
                return accommodations;
            }
            catch (MySqlException ex)
            {
                throw new DatabaseException("Er is iets mis gegaan met de verbinding. Probeer het later opnieuw.", ex);
            }            
        }

        public Accommodation GetById(int id)
        {
            string query = "SELECT * FROM Area52.accommodation WHERE id = @id;";

            try 
            {
                using (var connection = _connectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var acId = reader.GetInt32("id");
                                var name = reader.GetString("name");
                                var capacity = reader.GetInt32("capacity");
                                var type = Enum.Parse<AccommodationType>(reader.GetString("type"), true);
                                var basePrice = reader.GetDecimal("base_price");

                                Cost matchedCost = null;

                                var costs = _costRepository.GetAll();
                                foreach (Cost cost in costs)
                                {
                                    if (cost.AccommodationType == type)
                                    {
                                        matchedCost = cost;
                                    }
                                }

                                var accommodation = GetAccommodation(reader);

                                return accommodation;
                            }
                        }
                    }
                }
                return null;
            }
            catch (MySqlException ex)
            {
                
                throw new DatabaseException("Er is iets mis gegaan met de verbinding. Probeer het later opnieuw.", ex);
            }

        }

        public Accommodation Add(Accommodation accommodation)
        {
            string query = "INSERT INTO accommodation (capacity, name, type, base_price) VALUES (@capacity, @name, @type, @base_price)";
            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@capacity", accommodation.Capacity);
                        cmd.Parameters.AddWithValue("name", accommodation.Name);
                        cmd.Parameters.AddWithValue("type", accommodation.Type.ToString());
                        cmd.Parameters.AddWithValue("base_price", accommodation.BasePrice);

                        cmd.ExecuteNonQuery();

                        accommodation.SetID((int)cmd.LastInsertedId);

                    }
                }
                return accommodation;
            }
            catch (MySqlException ex)
            {
                throw new DatabaseException("Er is iets mis gegaan met de verbinding. Probeer het later opnieuw.", ex);
            }
            
        }

        public void Update(Accommodation accommodation)
        {

        }

        public void Delete(int id)
        {

        }

        public Accommodation GetAccommodation(MySqlDataReader reader)
        {

            var id = reader.GetInt32("id");
            var name = reader.GetString("name");
            var capacity = reader.GetInt32("capacity");
            var type = Enum.Parse<AccommodationType>(reader.GetString("type"), true);
            var basePrice = reader.GetDecimal("base_price");

            Cost matchedCost = null;

            var costs = _costRepository.GetAll();
            foreach (Cost cost in costs)
            {
                if (cost.AccommodationType == type)
                {
                    matchedCost = cost;
                }
            }

            var accommodation = _accommodationFactory.CreateAccommodation(id, name, capacity, type, basePrice, matchedCost);

            return accommodation;

        }
    }
}
