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
public interface IExamService : IDisposable
{
 IEnumerable<Exam> GetExams();
IQueryable<Exam> GetExams(Expression<Func<Exam, bool>> where);
Exam GetExamById(int id);
void InsertExam(Exam objExam);
void InsertBulkExam(IEnumerable<Exam> objExam);
void UpdateExam(Exam objExam);
void DeleteExam(Exam objExam);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
