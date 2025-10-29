using System;
using System.Collections.Generic;
using webappp.Models;
using System.Collections;
using System.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace StudentService.Contracts
{
public interface ISchoolDbContextService : IDisposable
{
 IEnumerable<SchoolDbContext> GetSchoolDbContexts();
IQueryable<SchoolDbContext> GetSchoolDbContexts(Expression<Func<SchoolDbContext, bool>> where);
SchoolDbContext GetSchoolDbContextById(int id);
void InsertSchoolDbContext(SchoolDbContext objSchoolDbContext);
void InsertBulkSchoolDbContext(IEnumerable<SchoolDbContext> objSchoolDbContext);
void UpdateSchoolDbContext(SchoolDbContext objSchoolDbContext);
void DeleteSchoolDbContext(SchoolDbContext objSchoolDbContext);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
