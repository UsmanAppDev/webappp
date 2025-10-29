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
public interface ITeacherService : IDisposable
{
 IEnumerable<Teacher> GetTeachers();
IQueryable<Teacher> GetTeachers(Expression<Func<Teacher, bool>> where);
Teacher GetTeacherById(int id);
void InsertTeacher(Teacher objTeacher);
void InsertBulkTeacher(IEnumerable<Teacher> objTeacher);
void UpdateTeacher(Teacher objTeacher);
void DeleteTeacher(Teacher objTeacher);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
