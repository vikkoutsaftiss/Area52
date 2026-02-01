using Core.Domain.Accommodations.Models;
using Core.Domain.Exceptions;
using Core.Domain.Shared;
using Infrastructure.DataAccess.Factory;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess.AccommodationRepository
{
    public class CustomerRepository : IRepository<AccommodationCustomer>
    {
        private readonly IConnectionFactory _connectionFactory;

        public CustomerRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<AccommodationCustomer> GetAll()
        {
            string query = "SELECT * FROM Area52.customer;";
            var accommodationCustomers = new List<AccommodationCustomer>();

            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var customer = new AccommodationCustomer(
                                    Convert.ToInt32(reader["id"]),
                                    reader["name"].ToString(),
                                    reader["email"].ToString(),
                                    reader["telephone_number"].ToString()
                                    );
                                accommodationCustomers.Add(customer);
                            }
                        }
                    }
                }
                return accommodationCustomers;
            }
            catch (MySqlException ex)
            {
                throw new DatabaseException("Er is iets mis gegaan met de verbinding. Probeer het later opnieuw.", ex);
            }

        }

        public AccommodationCustomer GetById(int id)
        {
            string query = "SELECT * FROM Area52.customer WHERE id = @id;";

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
                                return new AccommodationCustomer(
                                    Convert.ToInt32(reader["id"]),
                                    reader["name"].ToString(),
                                    reader["email"].ToString(),
                                    reader["telephone_number"].ToString()
                                );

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

        public AccommodationCustomer Add(AccommodationCustomer customer)
        {
            string query = @"INSERT INTO customer (name, email, telephone_number) VALUES (@name, @email, @telephone_number); SELECT LAST_INSERT_ID();";
            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", customer.Name);
                        cmd.Parameters.AddWithValue("@email", customer.Email);
                        cmd.Parameters.AddWithValue("@telephone_number", customer.PhoneNumber);

                        cmd.ExecuteNonQuery();

                        var result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            customer.SetID(Convert.ToInt32(result));
                        }
                    }
                }
                return customer;
            }
            catch (MySqlException ex)
            {
                throw new DatabaseException("Er is iets mis gegaan met de verbinding. Probeer het later opnieuw.", ex);
            }
            
        }

        public void Update(AccommodationCustomer customer)
        {

        }

        public void Delete(int id)
        {

        }
    }
}
