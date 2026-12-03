using System;

namespace SimpleClassLibrary
{
    public class Date
    {
        private int year;
        private int month;
        private int day;
        private int hours;
        private int minutes;

        public int Year { get => year; set => year = value; }
        public int Month { get => month; set => month = value; }
        public int Day { get => day; set => day = value; }
        public int Hours { get => hours; set => hours = value; }
        public int Minutes { get => minutes; set => minutes = value; }

        public Date()
        {
            year = 2000;
            month = 1;
            day = 1;
            hours = 0;
            minutes = 0;
        }

        public Date(int year, int month, int day, int hours, int minutes)
        {
            this.year = 2000;
            this.month = 1;
            this.day = 1;
            this.hours = 0;
            this.minutes = 0;

            try
            {
                if (year < 1 || year > 9999)
                    throw new ArgumentException("Рік має бути від 1 до 9999");
                if (month < 1 || month > 12)
                    throw new ArgumentException("Місяць має бути від 1 до 12");
                if (day < 1 || day > DateTime.DaysInMonth(year, month))
                    throw new ArgumentException($"У цьому місяці днів має бути від 1 до {DateTime.DaysInMonth(year, month)}");
                if (hours < 0 || hours > 23)
                    throw new ArgumentException("Години мають бути від 0 до 23");
                if (minutes < 0 || minutes > 59)
                    throw new ArgumentException("Хвилини мають бути від 0 до 59");

                this.year = year;
                this.month = month;
                this.day = day;
                this.hours = hours;
                this.minutes = minutes;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Помилка в Date: " + e.Message + ". Встановлено значення за замовчуванням.");
            }
        }

        public Date(int year, int month, int day) : this(year, month, day, 0, 0)
        {
        }

        public Date(Date other)
        {
            year = other.year;
            month = other.month;
            day = other.day;
            hours = other.hours;
            minutes = other.minutes;
        }

        public override string ToString()
        {
            return $"{Year:D4}-{Month:D2}-{Day:D2} {Hours:D2}:{Minutes:D2}";
        }

        public DateTime ToDateTime()
        {
            return new DateTime(Year, Month, Day, Hours, Minutes, 0);
        }

        public bool IsSameDayAs(Date other)
        {
            return Year == other.Year && Month == other.Month && Day == other.Day;
        }
    }
}