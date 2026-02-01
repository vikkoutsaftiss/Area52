using Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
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
    public class ReservationRepository : IRepository<AccommodationReservation>
    {
        private readonly IRepository<AccommodationCustomer> _customerRepository;
        private readonly IRepository<Accommodation> _accommodationRepository;
        private readonly IAccommodationReservationFactory _factory;
        private readonly IConnectionFactory _connectionFactory;

        public ReservationRepository(IRepository<AccommodationCustomer> custRepo, IRepository<Accommodation> acRepo, IAccommodationReservationFactory accommodationReservationFactory, IConnectionFactory connectionFactory)
        {
            _customerRepository = custRepo;
            _accommodationRepository = acRepo;
            _factory = accommodationReservationFactory;
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<AccommodationReservation> GetAll()
        {
            string query = "SELECT * FROM Area52.reservation";
            var reservations = new List<AccommodationReservation>();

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
                                Accommodation accommodation = _accommodationRepository.GetById(reader.GetInt32("accommodation"));
                                AccommodationCustomer cust = _customerRepository.GetById(reader.GetInt32("customer"));

                                var resId = reader.GetInt32("id");
                                var startDate = DateOnly.FromDateTime(reader.GetDateTime("start_date"));
                                var endDate = DateOnly.FromDateTime(reader.GetDateTime("end_date"));
                                var finalPrice = reader.GetDecimal("final_price");
                                var grossPrice = reader.GetDecimal("gross_price");
                                var discount = reader.GetDecimal("discount");
                                var personAmount = reader.GetInt32("person_amount");

                                var reservation = _factory.CreateReservation(resId, startDate, endDate, personAmount, accommodation, cust, finalPrice, grossPrice, discount);

                                reservations.Add(reservation);

                            }
                        }
                    }
                }
                return reservations;
            }
            catch (MySqlException ex)
            {
                throw new DatabaseException("Er is iets mis gegaan met de verbinding. Probeer het later opnieuw.", ex);
            }
            
        }

        public AccommodationReservation GetById(int id)
        {
            string query = "SELECT * FROM Area52.reservation WHERE id = @id";
            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Accommodation accommodation = _accommodationRepository.GetById(reader.GetInt32("accommodation"));
                                AccommodationCustomer cust = _customerRepository.GetById(reader.GetInt32("customer"));

                                var resId = reader.GetInt32("id");
                                var startDate = DateOnly.FromDateTime(reader.GetDateTime("start_date"));
                                var endDate = DateOnly.FromDateTime(reader.GetDateTime("end_date"));
                                var finalPrice = reader.GetDecimal("final_price");
                                var grossPrice = reader.GetDecimal("gross_price");
                                var discount = reader.GetDecimal("discount");
                                var personAmount = reader.GetInt32("person_amount");

                                var reservation = _factory.CreateReservation(resId, startDate, endDate, personAmount, accommodation, cust, finalPrice, grossPrice, discount);

                                return reservation;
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

        public AccommodationReservation Add(AccommodationReservation reservation)
        {
            string query = "INSERT INTO reservation (start_date, end_date, nights_amount, person_amount, accommodation, customer, final_price, discount, gross_price) " +
                            "VALUES (@start_date, @end_date, @nights_amount, @person_amount, @accommodation, @customer, @final_price, @discount, @gross_price) ";

            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@start_date", reservation.StartDate.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@end_date", reservation.EndDate.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@nights_amount", reservation.NightsAmount);
                        cmd.Parameters.AddWithValue("@person_amount", reservation.PersonAmount);
                        cmd.Parameters.AddWithValue("@customer", reservation.Customer.Id);
                        cmd.Parameters.AddWithValue("@final_price", reservation.Price);
                        cmd.Parameters.AddWithValue("@discount", reservation.Discount);
                        cmd.Parameters.AddWithValue("@gross_price", reservation.UndiscountedPrice);   
                        cmd.Parameters.AddWithValue("@accommodation", reservation.Accommodation.Id);

                        cmd.ExecuteNonQuery();

                        reservation.SetID((int)cmd.LastInsertedId);
                    }
                }
                return reservation;
            }
            catch (MySqlException ex)
            {
                throw new DatabaseException("Er is iets mis gegaan met de verbinding. Probeer het later opnieuw.", ex);
            }

        }

        public void Update (AccommodationReservation reservation)
        {
            throw new NotImplementedException();
        }

        public void Delete (int id)
        {
            throw new NotImplementedException();
        }

        
    }
}
