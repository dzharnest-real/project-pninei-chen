using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WcfServiceLibrary1
{//good
    [ServiceContract]
    public interface Imathhelpservice
    //Student
    {
        [OperationContract]
        string TestWordPicker();
        [OperationContract]
        void AddNewStudent(Student x);
        [OperationContract]

        void UpdateStudent(Student x);
        [OperationContract]
        
        List<Studentsubtopic> GetProgressByStudent(Student s);
        [OperationContract]
        void UpdateStudentScore(Student student, SubTopic subTopic, int newScore);
        [OperationContract]
        void CompletelyDeleteStudent(Student x);
        [OperationContract]
        Student FindStudent(int code);
        [OperationContract]
        List<Student> GetAllStudent();
        [OperationContract]
        void DeleteStudentPartially(Student x);
        [OperationContract]
        int GetStudentNextKey();
        [OperationContract]
        bool HasDoubleUsers (string studentmail);
        [OperationContract]
        bool CheckStudent(string email, string secretCode);
        [OperationContract]
        Student FindStudentincurrentSignIn(string email, string password);


        //Studentsubtopic
        [OperationContract]
        List<Studentsubtopic> GetAllStudentsubtopic();
        [OperationContract]
        void AddNewStudentsubtopic(Studentsubtopic x);
        [OperationContract]
        void UpdateStudentsubtopic(Studentsubtopic x);
        [OperationContract]
        void CompletelyDeleteStudentsubtopic(Studentsubtopic x);
        [OperationContract]
        Studentsubtopic FindStudentsubtopic(int code);

        [OperationContract]
        int GetStudentsubtopicNextKey();
       
        //StudentTargil
        [OperationContract]
        void AddNewStudentTargil(StudentTargil x);
        [OperationContract]
        void UpdateStudentTargil(StudentTargil x);
        [OperationContract]
        void CompletelyDeleteStudentTargil(StudentTargil x);
        [OperationContract]
        StudentTargil FindStudentTargil(int code);
        [OperationContract]

        int GetStudentTargilNextKey();


        //SubTopic
        [OperationContract]
        void AddNewSubTopic(SubTopic x);
        [OperationContract]
        void UpdateSubTopic(SubTopic x);
        [OperationContract]
        void CompletelyDeleteSubTopic(SubTopic x);
        [OperationContract]
        SubTopic FindSubTopic(int code);
        [OperationContract]
        List<SubTopic> GetAllSubTopic();
        [OperationContract]
        void DeleteSubTopicPartially(SubTopic x);
        [OperationContract]
        int GetSubTopicNextKey();
        [OperationContract]
        List<SubTopic> GetAllSubTopicForTopic(Topic t);
        [OperationContract]
        bool DoubleSubTopics(string subtopic);

         //Targil
         [OperationContract]
        void AddNewTargil(Targil x);
        [OperationContract]
        void UpdateTargil(Targil x);
        [OperationContract]
        void CompletelyDeleteTargil(Targil x);
        [OperationContract]
        Targil FindTargil(int code);
        [OperationContract]
        int GetTargilNextKey();

        //Tavnit
        [OperationContract]
        List<Tavnit> GetAllTAvnitForSubTopic(SubTopic subtopic);
        [OperationContract]
        List<Tavnit> GetAllTavnit();
        
        [OperationContract]
        Targil MakeTargilFromTavnit(Tavnit t);
        [OperationContract]
        void AddTavnit(Tavnit x);
        [OperationContract]
        void UpdateTavnit(Tavnit x);
        [OperationContract]
        void CompletelyDeleteTavnit(Tavnit x);
        [OperationContract]
        Tavnit FindTavnit(int code);
        [OperationContract]
        int GetTavnitNextKey();
       
        [OperationContract]
        bool DoubleTavnit(string tavnittext);
        [OperationContract]
        List<char> GetVariables(string text);
        [OperationContract]
        SubTopic FindSubTopicByName(SubTopic s);

        //TavnitRange
        [OperationContract]
        void AddTavnitRange(TavnitRange x);
        [OperationContract]
        List<TavnitRange> GetAllTavnitRange();
        [OperationContract]
        void UpdateTavnitRange(TavnitRange x);
        [OperationContract]
        void CompletelyDeleteTavnitRange(TavnitRange x);
        [OperationContract]
        TavnitRange FindTavnitRange(int code);
        [OperationContract]
        int GetTavnitRangeNextKey();

        //Topic
        [OperationContract]
        List<Topic> GetAllTopicForStudent(Student s);
        
      
        [OperationContract]
        void AddTopic(Topic x);
        [OperationContract]
        List<Topic> GetAllTopicByKita(string kita);
        [OperationContract]
        void UpdateTopic(Topic x);
        [OperationContract]
        void CompletelyDeleteTopic(Topic x);
        [OperationContract]
        Topic FindTopic(int code);
        [OperationContract]
        List<Topic> GetAllTopic();
        [OperationContract]
        void DeleteTopicPartially(Topic x);
        [OperationContract]
        int GetTopicNextKey();
       
        [OperationContract]
        byte[] GetImage(string fileName);
        [OperationContract]
        void SaveImage(byte[] imageArray, string fileName);
        [OperationContract]
        bool DoubleTopics(string topic);
       
       
       
    }
}