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
public interface IEnrollmentService : IDisposable
{
 IEnumerable<Enrollment> GetEnrollments();
IQueryable<Enrollment> GetEnrollments(Expression<Func<Enrollment, bool>> where);
Enrollment GetEnrollmentById(int id);
void InsertEnrollment(Enrollment objEnrollment);
void InsertBulkEnrollment(IEnumerable<Enrollment> objEnrollment);
void UpdateEnrollment(Enrollment objEnrollment);
void DeleteEnrollment(Enrollment objEnrollment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
