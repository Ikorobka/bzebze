using System;
 
namespace Факультатив
{
    public class Оценка
    {
        private int Отметка;
        private string Отзыв;
        private DateTime Дата;
 
        // Конструктор сохраняет отметку, отзыв и дату выставления
        public Оценка(int отметка, string отзыв, DateTime дата)
        {
            Отметка = отметка;
            Отзыв = отзыв;
            Дата = дата;
        }
 
        public override string ToString()
        {
            return Отметка + " (отзыв: " + Отзыв + ", "
                + Дата.ToString("dd.MM.yyyy") + ")";
        }
    }
}
