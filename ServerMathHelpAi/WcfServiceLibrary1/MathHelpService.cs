using Model;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ViewModel1;
using System.Drawing;
using System;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;
using System.ServiceModel;

namespace WcfServiceLibrary1
{
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class MathHelpService : Imathhelpservice
    { //Student
      
        Random r = new Random(Guid.NewGuid().GetHashCode());
        private static readonly Random rng = new Random();
        private static readonly object rngLock = new object();
        private int NextRandom(int minInclusive, int maxExclusive)
        {
            lock (rngLock) { return rng.Next(minInclusive, maxExclusive); }
        }
        public void AddNewStudent(Student x)
        {
            MyDB.lstStudent.Add(x);
            MyDB.lstStudent.SaveChanges();
        }
        public void UpdateStudent(Student x)
        {
            Student a = MyDB.lstStudent.GetStudentByCode(x.codeStudent);
            a.userName = x.userName;
            a.secretCodeStudent = x.secretCodeStudent;
            a.statusStudent = x.statusStudent;
            a.studentKita = x.studentKita;
          
         
            a.studentEmail = x.studentEmail;

            MyDB.lstStudent.Update(a);
            MyDB.lstStudent.SaveChanges();
        }
        public bool HasDoubleUsers(string studentEmail)
        {
            List<Student> lst = MyDB.lstStudent.GetList().Where(x => x.studentEmail == studentEmail && x.statusStudent == true).ToList();
            if (lst.Count() > 0)
                return true;
            return false;
        }
        public void CompletelyDeleteStudent(Student x)
        {
            Student a = MyDB.lstStudent.GetStudentByCode(x.codeStudent);
            MyDB.lstStudent.Delete(a);
            MyDB.lstStudent.SaveChanges();
        }
        public Student FindStudent(int code)
        {
            Student a = MyDB.lstStudent.GetStudentByCode(code);
            return a;
        }
        public List<Student> GetAllStudent()
        {
            List<Student> lst = MyDB.lstStudent.GetList().Where(x => x.statusStudent == true).ToList();
            return lst;

        }
        public Student FindStudentincurrentSignIn(string email, string password)
        {

            Student a = MyDB.lstStudent.GetList().FirstOrDefault(x => x.studentEmail == email && x.secretCodeStudent == password && x.statusStudent == true);
            return a;

        }
        public bool CheckStudent(string email, string secretCode)
        {
            List<Student> lst1 = MyDB.lstStudent.GetList();
            List<Student> lst = MyDB.lstStudent.GetList().Where(x => x.studentEmail == email && x.secretCodeStudent == secretCode && x.statusStudent == true).ToList();
            if (lst.Count() > 0)
                return true;
            return false;
        }
        public void DeleteStudentPartially(Student x)
        {
            Student a = MyDB.lstStudent.GetStudentByCode(x.codeStudent);
            a.statusStudent = false;
            MyDB.lstStudent.Update(a);
            MyDB.lstStudent.SaveChanges();
        }
        public int GetStudentNextKey()//return next available code for Student
        {
            return MyDB.lstStudent.GetNextKey();
        }
        

        //Studentsubtopic
        public void AddNewStudentsubtopic(Studentsubtopic x)
        {
            MyDB.lstStudentsubtopic.Add(x);
            MyDB.lstStudentsubtopic.SaveChanges();
        }
        public void UpdateStudentsubtopic(Studentsubtopic x)
        {
            Studentsubtopic a = MyDB.lstStudentsubtopic.GetStudentsubtopicByCode(x.codeStudentsubtopic);
            a.codeStudent = x.codeStudent;
            a.codeSubTopic = x.codeSubTopic;
          
            a.numberStars= x.numberStars;
          

            MyDB.lstStudentsubtopic.Update(a);
            MyDB.lstStudentsubtopic.SaveChanges();
        }
         public List<Studentsubtopic> GetAllStudentsubtopic()
        { List<Studentsubtopic> lst = MyDB.lstStudentsubtopic.GetList().ToList();
            return lst;
            }
        public void UpdateStudentScore(Student student, SubTopic subTopic, int correctAnswers)
        {
            
            var progress = GetAllStudentsubtopic().FirstOrDefault(p =>
                p.codeStudent.codeStudent == student.codeStudent &&
                p.codeSubTopic.codeSubTopic == subTopic.codeSubTopic);

            // נגדיר שיעד המעבר הוא  7 תשובות נכונות מתוך 9
            int passingGrade = 7;

            if (progress == null)
            {
                Studentsubtopic new1 = new Studentsubtopic();

                new1.codeStudentsubtopic = MyDB.lstStudentsubtopic.GetNextKey();

                new1.codeStudent = student;
                new1.codeSubTopic = subTopic;

                // אם הוא עבר את הציון ברמה 1, הוא מקבל כוכב ראשון (רמה 1 הושלמה)
                new1.numberStars = (correctAnswers >= passingGrade) ? 1 : 0;

                AddNewStudentsubtopic(new1);
            }
            else
            {
                if (correctAnswers >= passingGrade)
                {
                    if (progress.numberStars < 3)
                    {
                        progress.numberStars += 1;
                        UpdateStudentsubtopic(progress);
                    }
                }
            }
        }



        public void CompletelyDeleteStudentsubtopic(Studentsubtopic x)
        {
            Studentsubtopic a = MyDB.lstStudentsubtopic.GetStudentsubtopicByCode(x.codeStudentsubtopic);
            MyDB.lstStudentsubtopic.Delete(a);
            MyDB.lstStudentsubtopic.SaveChanges();
        }
        public Studentsubtopic FindStudentsubtopic(int code)
        {
            Studentsubtopic a = MyDB.lstStudentsubtopic.GetStudentsubtopicByCode(code);
            return a;
        }

        public int GetStudentsubtopicNextKey()//return next available code for Studentsubtopic
        {
            return MyDB.lstStudentTargil.GetNextKey();
        }

        //StudentTargil
        public void AddNewStudentTargil(StudentTargil x)
        {
            MyDB.lstStudentTargil.Add(x);
            MyDB.lstStudentTargil.SaveChanges();
        }
        public void UpdateStudentTargil(StudentTargil x)
        {
            StudentTargil a = MyDB.lstStudentTargil.GetStudentTargilByCode(x.codeStudentTargil);
            a.codeStudent = x.codeStudent;
            a.codeTargil = x.codeTargil;
            a.goodAnswer = x.goodAnswer;
            a.taarih = x.taarih;
            a.zman = x.zman;

            MyDB.lstStudentTargil.Update(a);
            MyDB.lstStudentTargil.SaveChanges();
        }
        public void CompletelyDeleteStudentTargil(StudentTargil x)
        {
            StudentTargil a = MyDB.lstStudentTargil.GetStudentTargilByCode(x.codeStudentTargil);
            MyDB.lstStudentTargil.Delete(a);
            MyDB.lstStudentTargil.SaveChanges();
        }
        public StudentTargil FindStudentTargil(int code)
        {
            StudentTargil a = MyDB.lstStudentTargil.GetStudentTargilByCode(code);
            return a;
        }

        public int GetStudentTargilNextKey()//return next available code for StudentTargil
        {
            return MyDB.lstStudentTargil.GetNextKey();
        }
        // פונקציה  שמחזירה את כל הציונים של תלמיד מסוים
        public List<Studentsubtopic> GetProgressByStudent(Student s)
        {
            return GetAllStudentsubtopic().Where(p => p.codeStudent.codeStudent == s.codeStudent).ToList();
        }

        //Subtopic
        public void AddNewSubTopic(SubTopic x)
        {
            MyDB.lstSubTopic.Add(x);
            MyDB.lstSubTopic.SaveChanges();
        }
        public void UpdateSubTopic(SubTopic x)
        {
            SubTopic a = MyDB.lstSubTopic.GetSubTopicByCode(x.codeSubTopic);
            a.codeTopic = x.codeTopic;
            a.nameSubTopic = x.nameSubTopic;
            a.statusSubTopic = x.statusSubTopic;
            
          
            a.imageSubTopic = x.imageSubTopic;
          

            MyDB.lstSubTopic.Update(a);
            MyDB.lstSubTopic.SaveChanges();
        }
        public void CompletelyDeleteSubTopic(SubTopic x)
        {
           
            List<Tavnit> tavnitsToDelete = MyDB.lstTavnit.GetList()
                .Where(t => t.codeSubTopic != null && t.codeSubTopic.codeSubTopic == x.codeSubTopic)
                .ToList();

            foreach (Tavnit tavnit in tavnitsToDelete)
            {
                
                List<TavnitRange> rangesToDelete = MyDB.lstTavnitRange.GetList()
                    .Where(r => r.codeTavnit != null && r.codeTavnit.codeTavnit == tavnit.codeTavnit)
                    .ToList();

                foreach (TavnitRange range in rangesToDelete)
                {
                    MyDB.lstTavnitRange.Delete(range);
                }
                MyDB.lstTavnitRange.SaveChanges();

              
                List<Targil> targilsToDelete = MyDB.lstTargil.GetList()
                    .Where(tar => tar.codeTavnit != null && tar.codeTavnit.codeTavnit == tavnit.codeTavnit)
                    .ToList();

                foreach (Targil targil in targilsToDelete)
                {
                    List<StudentTargil> studentTargilsToDelete = MyDB.lstStudentTargil.GetList()
                        .Where(st => st.codeTargil != null && st.codeTargil.codeTargil == targil.codeTargil)
                        .ToList();

                    foreach (StudentTargil st in studentTargilsToDelete)
                    {
                        MyDB.lstStudentTargil.Delete(st);
                    }
                    MyDB.lstStudentTargil.SaveChanges();

                    
                    MyDB.lstTargil.Delete(targil);
                }
                MyDB.lstTargil.SaveChanges();

              
                MyDB.lstTavnit.Delete(tavnit);
            }
            MyDB.lstTavnit.SaveChanges();

           
            List<Studentsubtopic> progressToDelete = MyDB.lstStudentsubtopic.GetList()
                .Where(sp => sp.codeSubTopic != null && sp.codeSubTopic.codeSubTopic == x.codeSubTopic)
                .ToList();

            foreach (Studentsubtopic sp in progressToDelete)
            {
                MyDB.lstStudentsubtopic.Delete(sp);
            }
            MyDB.lstStudentsubtopic.SaveChanges();

            
            SubTopic subTopicToDelete = MyDB.lstSubTopic.GetSubTopicByCode(x.codeSubTopic);
            if (subTopicToDelete != null)
            {
                MyDB.lstSubTopic.Delete(subTopicToDelete);
                MyDB.lstSubTopic.SaveChanges();
            }
        }
        public SubTopic FindSubTopic(int code)
        {
            SubTopic a = MyDB.lstSubTopic.GetSubTopicByCode(code);
            return a;
        }
        
        public List<SubTopic> GetAllSubTopic()
        {
            List<SubTopic> lst = MyDB.lstSubTopic.GetList().Where(x => x.statusSubTopic == true).ToList();
            return lst;

        }
       
        public void DeleteSubTopicPartially(SubTopic x)
        {
            SubTopic a = MyDB.lstSubTopic.GetSubTopicByCode(x.codeSubTopic);
            a.statusSubTopic = false;
            MyDB.lstSubTopic.Update(a);
            MyDB.lstSubTopic.SaveChanges();
        }
        public int GetSubTopicNextKey()//return next available code for Student
        {
            return MyDB.lstSubTopic.GetNextKey();

        }
        public List<SubTopic> GetAllSubTopicForTopic(Topic x)
        {
            List<SubTopic> SubTopic1 = GetAllSubTopic();
            List<SubTopic> SubTopic2 = SubTopic1.Where(t => t.codeTopic.codeTopic == x.codeTopic).ToList();

            return (SubTopic2);


        }
        public List<Tavnit > GetAllTAvnitForSubTopic (SubTopic s)
        { List<Tavnit> Tavnit1 = GetAllTavnit();
            List<Tavnit> Tavnit2 = Tavnit1.Where(t => t.codeSubTopic.codeSubTopic== s.codeSubTopic && t.statusTavnit==true).ToList();
            return Tavnit2;

        }
        public SubTopic FindSubTopicByName(SubTopic s)
        {
            return MyDB.lstSubTopic
                .GetList()
                .FirstOrDefault(x => x.statusSubTopic == true && x.nameSubTopic == s.nameSubTopic);
        }
        public bool DoubleSubTopics(string subtopic)
        {
            List<SubTopic> lst = MyDB.lstSubTopic.GetList().Where(x => x.nameSubTopic == subtopic && x.statusSubTopic == true).ToList();
            if (lst.Count() > 0)
                return true;
            return false;
        }

        //Targil
        public void AddNewTargil(Targil x)
        {
            MyDB.lstTargil.Add(x);
            MyDB.lstTargil.SaveChanges();
        }
        public void UpdateTargil(Targil x)
        {
            Targil a = MyDB.lstTargil.GetTargilByCode(x.codeTargil);

            a.textTargil = x.textTargil;
            a.textAnswer = x.textAnswer;
           
            a.codeTavnit = x.codeTavnit;

            MyDB.lstTargil.Update(a);
            MyDB.lstTargil.SaveChanges();
        }
        public void CompletelyDeleteTargil(Targil x)
        {
            Targil a = MyDB.lstTargil.GetTargilByCode(x.codeTargil);
            MyDB.lstTargil.Delete(a);
            MyDB.lstTargil.SaveChanges();
        }
        public Targil FindTargil(int code)
        {
            Targil a = MyDB.lstTargil.GetTargilByCode(code);
            return a;
        }

        public int GetTargilNextKey()//return next available code for Targil
        {
            return MyDB.lstTargil.GetNextKey();
            
        }
         public Targil MakeTargilFromTavnit(Tavnit t )
        {
            try
            {
                List<TavnitRange> list1 = GetAllTavnitRange().Where(x => x.codeTavnit.codeTavnit == t.codeTavnit).ToList();
                string tar = t.tavnitText;
                string ans = t.nushaTavnit;
                //לעשות אותו דבר לנוסחה
                foreach (TavnitRange x in list1)
                {
                    if (x.nameVariablenumber != "")
                    {

                        int v = NextRandom((int)x.minValue, (int)x.maxValue + 1);
                        string s = x.nameVariablenumber;
                        tar = ChangeVariables(tar, v, s);
                        ans = ChangeVariablesNusha(ans, v, s);// משנה את הנוסחה עם מספרים 
                    }
                    if (x.nameVariablestring != "")
                    {
                        string word = x.words;
                        //לבחור מילה רנדומלי מהרשימה


                        string s = x.nameVariablestring;
                        tar = ChangeVariablesString(tar, word, s);

                    }

                }
                Targil tr = new Targil();
                tr.textTargil = tar;
                tr.codeTargil = GetTargilNextKey();
                tr.codetopic = t.codeSubTopic.codeTopic;
                tr.codeTavnit = t;

                tr.textAnswer = new System.Data.DataTable().Compute(ans, null).ToString();
                AddNewTargil(tr);
                return tr;
            }
            catch { }
            return null;
        }

        
        public string ChangeVariablesString(string tar, string word, string s)
        {//my project
            string targil = tar;
            string variable = "#"+s+"#";
          
            List<string> maListe = word.Split(',').ToList();
            int index = NextRandom(0, maListe.Count);
            
            string randomword=maListe[index];
            return (targil.Replace(variable, randomword)) ;

        }
        public string TestWordPicker()
        {
            string word = "aleph,bet,gimel,dalet,he,vav"; // paste a real list here

            List<string> maListe = word.Split(',').ToList();
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (string w in maListe)
                counts[w] = 0;

            for (int i = 0; i < 600; i++)
            {
                int index = NextRandom(0, maListe.Count);
                counts[maListe[index]]++;
            }

            string result = "";
            foreach (var pair in counts)
                result += pair.Key + ": " + pair.Value + "\n";
            return result;
        }
        public string ChangeVariables(string tar, int randomnumber, string s)
        { string targil = tar;
           string randomnumber1=randomnumber.ToString();
            string variable = "#" + s + "#";
            return (targil.Replace(variable, randomnumber1));
        }
        public string ChangeVariablesNusha(string tar, int randomnumber, string s)
        {
            string targil = tar;
            string randomnumber1 = randomnumber.ToString();
            string variable = s ;
            return (targil.Replace(variable, randomnumber1));
        }


        //Tavnit

        public void AddTavnit(Tavnit x)
        {
            MyDB.lstTavnit.Add(x);
            MyDB.lstTavnit.SaveChanges();
        }
        public void UpdateTavnit(Tavnit x)
        {
            Tavnit a = MyDB.lstTavnit.GetTavnitByCode(x.codeTavnit);
            a.tavnitText = x.tavnitText;
            a.codeSubTopic = x.codeSubTopic;
            a.textExplanation = x.textExplanation;
            a.nushaTavnit = x.nushaTavnit;
            a.statusTavnit = x.statusTavnit;
            MyDB.lstTavnit.Update(a);
            MyDB.lstTavnit.SaveChanges();
        }
        public void CompletelyDeleteTavnit(Tavnit x)
        {
            
            List<TavnitRange> rangesToDelete = MyDB.lstTavnitRange.GetList()
                .Where(r => r.codeTavnit != null && r.codeTavnit.codeTavnit == x.codeTavnit)
                .ToList();

            foreach (TavnitRange range in rangesToDelete)
            {
                MyDB.lstTavnitRange.Delete(range);
            }
            MyDB.lstTavnitRange.SaveChanges();

            
            List<Targil> targilsToDelete = MyDB.lstTargil.GetList()
                .Where(tar => tar.codeTavnit != null && tar.codeTavnit.codeTavnit == x.codeTavnit)
                .ToList();

            foreach (Targil targil in targilsToDelete)
            {
                
                List<StudentTargil> studentTargilsToDelete = MyDB.lstStudentTargil.GetList()
                    .Where(st => st.codeTargil != null && st.codeTargil.codeTargil == targil.codeTargil)
                    .ToList();

                foreach (StudentTargil st in studentTargilsToDelete)
                {
                    MyDB.lstStudentTargil.Delete(st);
                }
                MyDB.lstStudentTargil.SaveChanges();

                
                MyDB.lstTargil.Delete(targil);
            }
            MyDB.lstTargil.SaveChanges();

            
            Tavnit tavnitToDelete = MyDB.lstTavnit.GetTavnitByCode(x.codeTavnit);
            if (tavnitToDelete != null)
            {
                MyDB.lstTavnit.Delete(tavnitToDelete);
                MyDB.lstTavnit.SaveChanges();
            }
        }
        public Tavnit FindTavnit(int code)
        {
            Tavnit a = MyDB.lstTavnit.GetTavnitByCode(code);
            return a;
        }
        public List<char> GetVariables(string text)
        {
            int numsulamit = 0;
            int count = 0;
            List<char> list = new List<char>();
            while (count < text.Length)
            {
                if (text[count] == '#')
                {  numsulamit++;
                if( numsulamit % 2 == 1)
                    if (count + 1 < text.Length && !list.Contains(text[count + 1])) 
                        list.Add(text[count + 1]);
                   
                }
                count++;
            }
            return list;
        }

        public int GetTavnitNextKey()//return next available code for Tavnit
        {
            return MyDB.lstTavnit.GetNextKey();
        }
        public bool DoubleTavnit(string tavnittext)
        {
            List<Tavnit> lst = MyDB.lstTavnit.GetList().Where(x => x.tavnitText == tavnittext && x.statusTavnit == true).ToList();
            if (lst.Count() > 0)
                return true;
            return false;
            }
       public List<Tavnit> GetAllTavnitForSubTopic( SubTopic subtopic)
        {
            List<Tavnit> Tavnit = GetAllTavnit();
            List<Tavnit> Tavnit1 = Tavnit.Where(t => t.codeSubTopic.codeSubTopic == subtopic.codeSubTopic && t.statusTavnit == true).ToList();
            return Tavnit1;
        }
         public List<Tavnit> GetAllTavnit ()
        {
            List<Tavnit> lst = MyDB.lstTavnit.GetList().Where(x => x.statusTavnit == true).ToList();
            return lst;
        }

        //TavnitRange
        public List<TavnitRange> GetAllTavnitRange()
        {
            List<TavnitRange> lst = MyDB.lstTavnitRange.GetList().ToList();
            return lst;

        }
        public void AddTavnitRange(TavnitRange x)
        {
            MyDB.lstTavnitRange.Add(x);
            MyDB.lstTavnitRange.SaveChanges();
        }
        public void UpdateTavnitRange(TavnitRange x)
        {
            TavnitRange a = MyDB.lstTavnitRange.GetTavnitRangeByCode(x.codeTavnitRange);
            a.codeTavnit = x.codeTavnit;
            a.nameVariablenumber = x.nameVariablenumber;
            a.nameVariablestring = x.nameVariablestring;
            a.minValue = x.minValue;
            a.maxValue = x.maxValue;
            MyDB.lstTavnitRange.Update(a);
            MyDB.lstTavnitRange.SaveChanges();
        }
        public void CompletelyDeleteTavnitRange(TavnitRange x)
        {
            TavnitRange a = MyDB.lstTavnitRange.GetTavnitRangeByCode(x.codeTavnitRange);
            MyDB.lstTavnitRange.Delete(a);
            MyDB.lstTavnitRange.SaveChanges();
        }
        public TavnitRange FindTavnitRange(int code)
        {
            TavnitRange a = MyDB.lstTavnitRange.GetTavnitRangeByCode(code);
            return a;
        }

        public int GetTavnitRangeNextKey()//return next available code for TavnitRange
        {
            
            return MyDB.lstTavnitRange.GetNextKey();
        }
        public List<TavnitRange> GetTavnitRangeForTavnit(Tavnit k)
        {
            List<TavnitRange> TavnitRange = GetAllTavnitRange();
            List<TavnitRange> TavnitRange1 = TavnitRange.Where(t => t.codeTavnit.codeTavnit == k.codeTavnit && (t.codeTavnit.statusTavnit == true)).ToList();
            return TavnitRange1;
        }
        //Topic
        public List<Topic> GetAllTopicByKita(string kita)

        {
            List<Topic> Topic1 = GetAllTopic();

            List<Topic> Topic2 = Topic1.Where(t => t.kitaTopic.Trim() == kita.Trim() && (t.statusTopic == true)).ToList();

            return Topic2;

        }

        public void AddTopic(Topic x)
        {
            MyDB.lstTopic.Add(x);
            MyDB.lstTopic.SaveChanges();
        }
        public void UpdateTopic(Topic x)
        {
            Topic a = MyDB.lstTopic.GetTopicByCode(x.codeTopic);
            a.nameTopic = x.nameTopic;
            a.statusTopic = x.statusTopic;
            a.imageTopic = x.imageTopic;
            a.kitaTopic = x.kitaTopic;

            MyDB.lstTopic.Update(a);
            MyDB.lstTopic.SaveChanges();
        }
        public void CompletelyDeleteTopic(Topic x)
        {
            
            List<SubTopic> subTopicsToDelete = MyDB.lstSubTopic.GetList()
                .Where(st => st.codeTopic != null && st.codeTopic.codeTopic == x.codeTopic)
                .ToList();

            foreach (SubTopic subTopic in subTopicsToDelete)
            {
                
                List<Tavnit> tavnitsToDelete = MyDB.lstTavnit.GetList()
                    .Where(t => t.codeSubTopic != null && t.codeSubTopic.codeSubTopic == subTopic.codeSubTopic)
                    .ToList();

                foreach (Tavnit tavnit in tavnitsToDelete)
                {
                  
                    List<TavnitRange> rangesToDelete = MyDB.lstTavnitRange.GetList()
                        .Where(r => r.codeTavnit != null && r.codeTavnit.codeTavnit == tavnit.codeTavnit)
                        .ToList();

                    foreach (TavnitRange range in rangesToDelete)
                    {
                        MyDB.lstTavnitRange.Delete(range);
                    }
                    MyDB.lstTavnitRange.SaveChanges();

                    
                    List<Targil> targilsToDelete = MyDB.lstTargil.GetList()
                        .Where(tar => tar.codeTavnit != null && tar.codeTavnit.codeTavnit == tavnit.codeTavnit)
                        .ToList();

                    foreach (Targil targil in targilsToDelete)
                    {
                        
                        List<StudentTargil> studentTargilsToDelete = MyDB.lstStudentTargil.GetList()
                            .Where(st => st.codeTargil != null && st.codeTargil.codeTargil == targil.codeTargil)
                            .ToList();

                        foreach (StudentTargil st in studentTargilsToDelete)
                        {
                            MyDB.lstStudentTargil.Delete(st);
                        }
                        MyDB.lstStudentTargil.SaveChanges();

                       
                        MyDB.lstTargil.Delete(targil);
                    }
                    MyDB.lstTargil.SaveChanges();

                    MyDB.lstTavnit.Delete(tavnit);
                }
                MyDB.lstTavnit.SaveChanges();

                
                List<Studentsubtopic> progressToDelete = MyDB.lstStudentsubtopic.GetList()
                    .Where(sp => sp.codeSubTopic != null && sp.codeSubTopic.codeSubTopic == subTopic.codeSubTopic)
                    .ToList();

                foreach (Studentsubtopic sp in progressToDelete)
                {
                    MyDB.lstStudentsubtopic.Delete(sp);
                }
                MyDB.lstStudentsubtopic.SaveChanges();

              
                MyDB.lstSubTopic.Delete(subTopic);
            }
            MyDB.lstSubTopic.SaveChanges();

          
            Topic topicToDelete = MyDB.lstTopic.GetTopicByCode(x.codeTopic);
            if (topicToDelete != null)
            {
                MyDB.lstTopic.Delete(topicToDelete);
                MyDB.lstTopic.SaveChanges();
            }
        }

        public Topic FindTopic(int code)
        {
            Topic a = MyDB.lstTopic.GetTopicByCode(code);
            return a;
        }
        public List<Topic> GetAllTopic()
        {
            List<Topic> lst = MyDB.lstTopic.GetList().Where(x => x.statusTopic == true).ToList();
            return lst;

        }
        public void DeleteTopicPartially(Topic x)
        {
            Topic a = MyDB.lstTopic.GetTopicByCode(x.codeTopic);
            a.statusTopic = false;
            MyDB.lstTopic.Update(a);
            MyDB.lstTopic.SaveChanges();
        }
        public int GetTopicNextKey()//return next available code for Topic
        {
            return MyDB.lstTopic.GetNextKey();
        }
        public List<Topic> GetAllTopicForStudent(Student s)
        {
            List<Topic> topics = GetAllTopic();
            List<Topic> topics1 = topics.Where(t => t.kitaTopic == s.studentKita && (t.statusTopic == true)).ToList();
            return topics1;

        }
       
        public byte[] GetImage(string fileName) //get an image file
        {
            string path = BaseDB.GetCurrentPath() + @"ViewModel\Pictures\" + fileName;
            if (File.Exists(path))
                return (File.ReadAllBytes(path));//קורא את כל קובץ התמונה מהמקום שלהוממיר אותה לקובץ ביטים
            return null;
        }
        public void SaveImage(byte[] imageArray, string fileName) //save image file to project
        {
            var stream = new MemoryStream(imageArray);
            System.Drawing.Image img = System.Drawing.Image.FromStream(stream);
            string path = BaseDB.GetCurrentPath() + @"ViewModel\Pictures\" + fileName;
            img.Save(path);
        }

       
        public bool DoubleTopics (string topic)
        {
            List<Topic> lst = MyDB.lstTopic.GetList().Where(x => x.nameTopic == topic && x.statusTopic == true).ToList();
            if (lst.Count() > 0)
                return true;
            return false;
        }
    }
}

