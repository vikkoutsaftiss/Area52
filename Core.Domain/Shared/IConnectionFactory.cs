using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Shared
{
    public interface IConnectionFactory
    {
        MySqlConnection CreateConnection();
    }
}
