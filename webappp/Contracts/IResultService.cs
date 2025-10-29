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
public interface IResultService : IDisposable
{
 IEnumerable<Result> GetResults();
IQueryable<Result> GetResults(Expression<Func<Result, bool>> where);
Result GetResultById(int id);
void InsertResult(Result objResult);
void InsertBulkResult(IEnumerable<Result> objResult);
void UpdateResult(Result objResult);
void DeleteResult(Result objResult);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
