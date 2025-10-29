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
public interface IAttendanceService : IDisposable
{
 IEnumerable<Attendance> GetAttendances();
IQueryable<Attendance> GetAttendances(Expression<Func<Attendance, bool>> where);
Attendance GetAttendanceById(int id);
void InsertAttendance(Attendance objAttendance);
void InsertBulkAttendance(IEnumerable<Attendance> objAttendance);
void UpdateAttendance(Attendance objAttendance);
void DeleteAttendance(Attendance objAttendance);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
