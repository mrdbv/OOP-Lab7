using System;

namespace SimpleClassLibrary
{
    public class Airplane
    {
        private const double KmPerMile = 1.60934;

        private string departureCity;
        private string arrivalCity;
        private Date departureDate;
        private Date arrivalDate;
        private double distanceKm;

        public string DepartureCity { get => departureCity; set => departureCity = value; }
        public string ArrivalCity { get => arrivalCity; set => arrivalCity = value; }
        public Date DepartureDate { get => departureDate; set => departureDate = value; }
        public Date ArrivalDate { get => arrivalDate; set => arrivalDate = value; }
        public double DistanceKm
        {
            get => distanceKm;
            set => distanceKm = value >= 0 ? value : 0;
        }

        public double DistanceMeters
        {
            get => distanceKm * 1000.0;
            set => distanceKm = value >= 0 ? value / 1000.0 : 0;
        }

        public double DistanceMiles
        {
            get => distanceKm / KmPerMile;
            set => distanceKm = value >= 0 ? value * KmPerMile : 0;
        }
        public Airplane()
        {
            departureCity = "Undefined";
            arrivalCity = "Undefined";
            departureDate = new Date();
            arrivalDate = new Date();
            distanceKm = 0;
        }

        public Airplane(string departureCity, string arrivalCity, Date departureDate, Date arrivalDate, double distanceKm = 0)
        {
            this.departureCity = departureCity;
            this.arrivalCity = arrivalCity;
            this.departureDate = new Date(departureDate);
            this.arrivalDate = new Date(arrivalDate);
            DistanceKm = distanceKm;
        }

        public Airplane(string departureCity, string arrivalCity,
            int depYear, int depMonth, int depDay, int depHours, int depMinutes,
            int arrYear, int arrMonth, int arrDay, int arrHours, int arrMinutes,
            double distanceKm = 0)
            : this(departureCity, arrivalCity,
                   new Date(depYear, depMonth, depDay, depHours, depMinutes),
                   new Date(arrYear, arrMonth, arrDay, arrHours, arrMinutes),
                   distanceKm)
        {
        }
        public Airplane(Airplane other)
        {
            departureCity = other.departureCity;
            arrivalCity = other.arrivalCity;
            departureDate = new Date(other.departureDate);
            arrivalDate = new Date(other.arrivalDate);
            distanceKm = other.distanceKm;
        }

        public int GetTotalTime()
        {
            TimeSpan diff = arrivalDate.ToDateTime() - departureDate.ToDateTime();
            return (int)diff.TotalMinutes;
        }

        public bool IsArrivingToday()
        {
            return departureDate.IsSameDayAs(arrivalDate);
        }
        public void ReadDistance()
        {
            while (true)
            {
                Console.WriteLine("Оберіть одиниці вимірювання дальності польоту:");
                Console.WriteLine("  1 - Кілометри (км)");
                Console.WriteLine("  2 - Метри (м)");
                Console.WriteLine("  3 - Милі (mi)");
                Console.Write("Ваш вибір: ");
                string unitChoice = Console.ReadLine();

                if (unitChoice != "1" && unitChoice != "2" && unitChoice != "3")
                {
                    Console.WriteLine("Невірний вибір одиниць вимірювання. Спробуйте ще раз.");
                    continue;
                }

                Console.Write("Введіть значення дальності: ");
                if (!double.TryParse(Console.ReadLine(), out double value) || value < 0)
                {
                    Console.WriteLine("Помилка: дальність має бути невід'ємним числом.");
                    continue;
                }

                switch (unitChoice)
                {
                    case "1":
                        DistanceKm = value;
                        break;
                    case "2":
                        DistanceMeters = value;
                        break;
                    case "3":
                        DistanceMiles = value;
                        break;
                }
                break;
            }
        }
        public void PrintDistance()
        {
            Console.WriteLine($"Дальність рейсу ({DepartureCity} -> {ArrivalCity}): " +
                              $"{DistanceKm:F2} км | {DistanceMeters:F0} м | {DistanceMiles:F2} миль");
        }

        public override string ToString()
        {
            return $"Рейс: {DepartureCity} -> {ArrivalCity} | " +
                   $"Відправлення: {DepartureDate} | Прибуття: {ArrivalDate} | " +
                   $"Тривалість: {GetTotalTime()} хв. | В той же день: {IsArrivingToday()} | " +
                   $"Дальність: {DistanceKm:F2} км ({DistanceMeters:F0} м / {DistanceMiles:F2} миль)";
        }
    }
}