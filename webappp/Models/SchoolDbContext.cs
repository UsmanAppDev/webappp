using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace webappp.Models;

public partial class SchoolDbContext : DbContext
{
    public SchoolDbContext()
    {
    }

    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<Result> Results { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=USMAN-SHAHID;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.Seq).HasName("PK__Attendan__CA1E3C88D57A5C6F");

            entity.ToTable("Attendance");

            entity.Property(e => e.FkClassSeq).HasColumnName("FK_Class_Seq");
            entity.Property(e => e.FkStudentSeq).HasColumnName("FK_Student_Seq");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.FkClassSeqNavigation).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.FkClassSeq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Class");

            entity.HasOne(d => d.FkStudentSeqNavigation).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.FkStudentSeq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Student");
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Seq).HasName("PK__Class__CA1E3C88CF7137EF");

            entity.ToTable("Class");

            entity.Property(e => e.ClassName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Class_Name");
            entity.Property(e => e.FkTeacherSeq).HasColumnName("FK_Teacher_Seq");
            entity.Property(e => e.Section)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.FkTeacherSeqNavigation).WithMany(p => p.Classes)
                .HasForeignKey(d => d.FkTeacherSeq)
                .HasConstraintName("FK_Class_Teacher");
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.Seq).HasName("PK__Enrollme__CA1E3C88A66676E9");

            entity.ToTable("Enrollment");

            entity.Property(e => e.EnrollmentDate).HasColumnName("Enrollment_Date");
            entity.Property(e => e.FkClassSeq).HasColumnName("FK_Class_Seq");
            entity.Property(e => e.FkStudentSeq).HasColumnName("FK_Student_Seq");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.FkClassSeqNavigation).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.FkClassSeq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollment_Class");

            entity.HasOne(d => d.FkStudentSeqNavigation).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.FkStudentSeq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollment_Student");
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.Seq).HasName("PK__Exam__CA1E3C883F730F4C");

            entity.ToTable("Exam");

            entity.Property(e => e.ExamName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Exam_Name");
            entity.Property(e => e.FkClassSeq).HasColumnName("FK_Class_Seq");

            entity.HasOne(d => d.FkClassSeqNavigation).WithMany(p => p.Exams)
                .HasForeignKey(d => d.FkClassSeq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Exam_Class");
        });

        modelBuilder.Entity<Result>(entity =>
        {
            entity.HasKey(e => e.Seq).HasName("PK__Result__CA1E3C889E328A02");

            entity.ToTable("Result");

            entity.Property(e => e.FkExamSeq).HasColumnName("FK_Exam_Seq");
            entity.Property(e => e.FkStudentSeq).HasColumnName("FK_Student_Seq");
            entity.Property(e => e.FkSubjectSeq).HasColumnName("FK_Subject_Seq");
            entity.Property(e => e.Grade)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.MarksObtained)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("Marks_Obtained");

            entity.HasOne(d => d.FkExamSeqNavigation).WithMany(p => p.Results)
                .HasForeignKey(d => d.FkExamSeq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Result_Exam");

            entity.HasOne(d => d.FkStudentSeqNavigation).WithMany(p => p.Results)
                .HasForeignKey(d => d.FkStudentSeq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Result_Student");

            entity.HasOne(d => d.FkSubjectSeqNavigation).WithMany(p => p.Results)
                .HasForeignKey(d => d.FkSubjectSeq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Result_Subject");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Seq).HasName("PK__Student__CA1E3C886A0F2178");

            entity.ToTable("Student");

            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ContactNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Contact_No");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("First_Name");
            entity.Property(e => e.FkClassSeq).HasColumnName("FK_Class_Seq");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Last_Name");

            entity.HasOne(d => d.FkClassSeqNavigation).WithMany(p => p.Students)
                .HasForeignKey(d => d.FkClassSeq)
                .HasConstraintName("FK_Student_Class");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Seq).HasName("PK__Subject__CA1E3C8866FA3C3D");

            entity.ToTable("Subject");

            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Subject_Name");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.Seq).HasName("PK__Teacher__CA1E3C884FFAE107");

            entity.ToTable("Teacher");

            entity.Property(e => e.ContactNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Contact_No");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("First_Name");
            entity.Property(e => e.FkSubjectSeq).HasColumnName("FK_Subject_Seq");
            entity.Property(e => e.HireDate).HasColumnName("Hire_Date");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Last_Name");

            entity.HasOne(d => d.FkSubjectSeqNavigation).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.FkSubjectSeq)
                .HasConstraintName("FK_Teacher_Subject");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
