using System;
using System.Collections.Generic;
 
namespace Факультатив
{
    public class Курс
    {
        private string Название;
 
        // За курсом закреплён ровно один преподаватель
        public Преподаватель Преподаватель { get; private set; }
 
        // Все записи студентов на этот курс
        public List<ЗаписьНаКурс> Записи { get; private set; }
 
        public Курс(string название, Преподаватель преподаватель)
        {
            if (преподаватель == null)
                throw new ArgumentNullException("преподаватель");
 
            Название = название;
            Преподаватель = преподаватель;
            Записи = new List<ЗаписьНаКурс>();
 
            // Курс сразу попадает в список курсов своего преподавателя
            преподаватель.Курсы.Add(this);
        }
 
        // Добавляет запись студента; вызывается из Студент.ЗаписатьсяНаКурс
        public void ДобавитьЗапись(ЗаписьНаКурс запись)
        {
            if (запись == null)
                throw new ArgumentNullException("запись");
 
            Записи.Add(запись);
        }
 
        public override string ToString()
        {
            return Название;
        }
    }
}
