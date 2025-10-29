//using DataAccess.BLL;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webappp.Models;


namespace webappp.DAL
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDbFactory : IDisposable
    {

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        SchoolDbContext Get();
    }
}
