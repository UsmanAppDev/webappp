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
public interface IClassService : IDisposable
{
 IEnumerable<Class> GetClasss();
IQueryable<Class> GetClasss(Expression<Func<Class, bool>> where);
Class GetClassById(int id);
void InsertClass(Class objClass);
void InsertBulkClass(IEnumerable<Class> objClass);
void UpdateClass(Class objClass);
void DeleteClass(Class objClass);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
