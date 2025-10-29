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
public class SubjectService : ISubjectService
{
private readonly ISubjectRepository _SubjectRepository;
private readonly IUnitofWork _unitOfWork;
public SubjectService(ISubjectRepository objSubjectRepository, IUnitofWork unitOfWork)
{
 _SubjectRepository = objSubjectRepository;
 _unitOfWork = unitOfWork;
}
#region ISubjectService Members
public IEnumerable<Subject> GetSubjects()
{
 return _SubjectRepository.GetAll();
}
public IQueryable<Subject> GetSubjects(Expression<Func<Subject, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _SubjectRepository.GetMany(where);
}
public Subject GetSubjectById(int id)
{
 return _SubjectRepository.GetById(id);
}
public void InsertSubject(Subject objSubject)
{
_SubjectRepository.Add(objSubject);
_unitOfWork.Commit();
}
public void InsertBulkSubject(IEnumerable<Subject> objSubject)
{
foreach (var item in objSubject)
{
 _SubjectRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateSubject(Subject objSubject)
{
   _SubjectRepository.Update(objSubject);
   _unitOfWork.Commit();
 }
public void DeleteSubject(Subject objSubject)
{
    _SubjectRepository.Delete(objSubject);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _SubjectRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _SubjectRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_SubjectRepository != null)
       {
           _SubjectRepository.Dispose();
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
 ~SubjectService()
 {
     Dispose();
 }
}
}
