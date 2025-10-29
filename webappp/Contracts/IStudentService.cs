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
public interface IStudentService : IDisposable
{
 IEnumerable<Student> GetStudents();
IQueryable<Student> GetStudents(Expression<Func<Student, bool>> where);
Student GetStudentById(int id);
void InsertStudent(Student objStudent);
void InsertBulkStudent(IEnumerable<Student> objStudent);
void UpdateStudent(Student objStudent);
void DeleteStudent(Student objStudent);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
