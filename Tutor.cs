using System;
using System.Collections.Generic;
 
namespace Факультатив
{
    // Преподаватель: наследует ФИО от класса Персона
    public class Преподаватель : Персона
    {
        private string Должность;
 
        // Курсы, которые ведёт преподаватель
        public List<Курс> Курсы { get; private set; }
 
        public Преподаватель(string фамилия, string имя, string отчество,
            string должность)
            : base(фамилия, имя, отчество)
        {
            Должность = должность;
            Курсы = new List<Курс>();
        }
 
        // Выставляет оценку и отзыв по записи студента на курс
        public void ВыставитьОценку(ЗаписьНаКурс запись, int отметка,
            string отзыв)
        {
            if (запись == null)
                throw new ArgumentNullException("запись");
 
            // Оценку можно выставить только по своему курсу
            if (запись.Курс.Преподаватель != this)
                throw new InvalidOperationException(
                    "Преподаватель не ведёт этот курс.");
 
            // Десятибалльная шкала оценок
            if (отметка < 0 || отметка > 10)
                throw new ArgumentOutOfRangeException("отметка",
                    "Отметка должна быть от 0 до 10.");
 
            запись.УстановитьОценку(new Оценка(отметка, отзыв, DateTime.Now));
        }
 
        public override string ToString()
        {
            return ПолучитьФИО() + ", " + Должность;
        }
    }
}
