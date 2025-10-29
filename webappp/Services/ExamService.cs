using System.Collections.Generic;
//using StudentRepo.BLL;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using System.Data.SqlClient;
using System.Collections;
using StudentService.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
using webappp.Models;
namespace StudentService.Services
{
public class ExamService : IExamService
{
private readonly IExamRepository _ExamRepository;
private readonly IUnitofWork _unitOfWork;
public ExamService(IExamRepository objExamRepository, IUnitofWork unitOfWork)
{
 _ExamRepository = objExamRepository;
 _unitOfWork = unitOfWork;
}
#region IExamService Members
public IEnumerable<Exam> GetExams()
{
 return _ExamRepository.GetAll();
}
public IQueryable<Exam> GetExams(Expression<Func<Exam, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ExamRepository.GetMany(where);
}
public Exam GetExamById(int id)
{
 return _ExamRepository.GetById(id);
}
public void InsertExam(Exam objExam)
{
_ExamRepository.Add(objExam);
_unitOfWork.Commit();
}
public void InsertBulkExam(IEnumerable<Exam> objExam)
{
foreach (var item in objExam)
{
 _ExamRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateExam(Exam objExam)
{
   _ExamRepository.Update(objExam);
   _unitOfWork.Commit();
 }
public void DeleteExam(Exam objExam)
{
    _ExamRepository.Delete(objExam);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ExamRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ExamRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ExamRepository != null)
       {
           _ExamRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~ExamService()
 {
     Dispose();
 }
}
}
