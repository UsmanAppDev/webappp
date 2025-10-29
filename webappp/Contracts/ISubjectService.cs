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
public interface ISubjectService : IDisposable
{
 IEnumerable<Subject> GetSubjects();
IQueryable<Subject> GetSubjects(Expression<Func<Subject, bool>> where);
Subject GetSubjectById(int id);
void InsertSubject(Subject objSubject);
void InsertBulkSubject(IEnumerable<Subject> objSubject);
void UpdateSubject(Subject objSubject);
void DeleteSubject(Subject objSubject);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
