using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp20
{
    // 1–3: מחלקת נקודה
    class Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        // 1. שיפוע בין שתי נקודות
        public double Slope(Point other)
        {
            if (X == other.X)
                throw new Exception("There is no slope – the line is straight");
            return (other.Y - Y) / (other.X - X);
        }

        // מרחק מראשית הצירים
        public double DistanceFromOrigin()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        // 2. נקודה שהמרחק שלה מהראשית הוא הגדול ביותר
        public static Point Farthest(Point[] arr)
        {
            Point farthest = arr[0];
            double max = farthest.DistanceFromOrigin();

            foreach (var p in arr)
            {
                double d = p.DistanceFromOrigin();
                if (d > max)
                {
                    max = d;
                    farthest = p;
                }
            }
            return farthest;
        }

        // 3. מערך נקודות אמצע בין נקודה לראשית הצירים
        public static Point[] MidPoints(Point[] arr)
        {
            Point[] mids = new Point[arr.Length];
            for (int i = 0; i < arr.Length; i++)
                mids[i] = new Point(arr[i].X / 2, arr[i].Y / 2);
            return mids;
        }

        public override string ToString() => $"({X}, {Y})";
    }

    // 4–5: מחלקת תאריך
    class Date
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public Date(int d, int m, int y)
        {
            Day = d; Month = m; Year = y;
        }

        // 4. האם השנה מעוברת
        public bool IsLeapYear()
        {
            return (Year % 400 == 0) || (Year % 4 == 0 && Year % 100 != 0);
        }

        // 5. מיון תאריכים
        public static void SortDates(Date[] dates)
        {
            Array.Sort(dates, (d1, d2) =>
            {
                if (d1.Year != d2.Year) return d1.Year.CompareTo(d2.Year);
                if (d1.Month != d2.Month) return d1.Month.CompareTo(d2.Month);
                return d1.Day.CompareTo(d2.Day);
            });
        }

        public override string ToString() => $"{Day:D2}/{Month:D2}/{Year}";
    }

    // 6: מחלקת שבר רציונלי
    class Rational
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        // פעולה בונה רגילה
        public Rational(int n, int d)
        {
            Numerator = n;

            if (d == 0)
                Denominator = 1; // אם המונה הוא 0, נשתמש ב־1 כדי למנוע חלוקה באפס
            else
                Denominator = d;
        }

        // פעולה בונה מעתיקה
        public Rational(Rational r)
        {
            Numerator = r.Numerator;
            Denominator = r.Denominator;
        }

        // פעולה בונה ממספר שלם
        public Rational(int num)
        {
            Numerator = num;
            Denominator = 1;
        }

        // הערך העשרוני
        public double GetDecimal()
        {
            return (double)Numerator / Denominator;
        }

        // צמצום השבר
        public void Reduct()
        {
            int g = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
            Numerator /= g;
            Denominator /= g;
        }

        private int GCD(int a, int b)
        {
            if (b == 0) { return a; }
            return GCD(b, a % b);
        }

        // חיבור
        public Rational Add(Rational other)
        {
            int n = Numerator * other.Denominator + other.Numerator * Denominator;
            int d = Denominator * other.Denominator;
            Rational res = new Rational(n, d);
            res.Reduct();
            return res;
        }

        // חיסור
        public Rational Subtract(Rational other)
        {
            int n = Numerator * other.Denominator - other.Numerator * Denominator;
            int d = Denominator * other.Denominator;
            Rational res = new Rational(n, d);
            res.Reduct();
            return res;
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        // 7: מחלקת מלבן
        class Rectangle
        {
            public double X { get; set; }
            public double Y { get; set; }
            public double Width { get; set; }
            public double Height { get; set; }

            public Rectangle(double x, double y, double w, double h)
            {
                X = x; Y = y; Width = w; Height = h;
            }

            // I. האם נקודה נמצאת במלבן
            public bool PointIsIn(Point p)
            {
                return (p.X >= X && p.X <= X + Width &&
                        p.Y >= Y && p.Y <= Y + Height);
            }

            // II. מרחק בין מרכזי מלבנים
            public double Distance(Rectangle other)
            {
                Point center1 = new Point(X + Width / 2, Y + Height / 2);
                Point center2 = new Point(other.X + other.Width / 2, other.Y + other.Height / 2);
                double dx = center1.X - center2.X;
                double dy = center1.Y - center2.Y;
                return Math.Sqrt(dx * dx + dy * dy);
            }
        }

        // 8: מחלקת דרכון
        class Passport
        {
            public string Name { get; set; }
            public Date ExpirationDate { get; set; }

            public Passport(string name, Date exp)
            {
                Name = name;
                ExpirationDate = exp;
            }

            public bool IsExpired()
            {
                Date today = new Date(13, 11, 2025);
                if (ExpirationDate.Year < today.Year)
                    return true;
                if (ExpirationDate.Year == today.Year && ExpirationDate.Month < today.Month)
                    return true;
                if (ExpirationDate.Year == today.Year && ExpirationDate.Month == today.Month && ExpirationDate.Day < today.Day)
                    return true;
                return false;
            }

            // 8. מחזיר רק דרכונים שפג תוקפם
            public static Passport[] ExpiredPassports(Passport[] arr)
            {
                int count = 0;
                foreach (var p in arr)
                    if (p.IsExpired())
                        count++;

                Passport[] result = new Passport[count];
                int index = 0;
                foreach (var p in arr)
                    if (p.IsExpired())
                        result[index++] = p;

                return result;
            }

            public override string ToString()
            {
                return $"{Name} – validity: {ExpirationDate}";
            }

            // ===== 9: מחלקת נסיעה =====
            class Traveler
            {
                public string Name { get; set; }
                public bool Paid { get; set; }
                public Passport Passport { get; set; }

                public Traveler(string n, bool paid, Passport p)
                {
                    Name = n; Paid = paid; Passport = p;
                }
            }

            class Travel
            {
                // 9. כמה נוסעים יכולים לנסוע
                public static int CountEligible(Traveler[] travelers)
                {
                    int count = 0;
                    foreach (var t in travelers)
                        if (t.Paid && !t.Passport.IsExpired())
                            count++;
                    return count;
                }
            }

            // ===== MAIN =====
            class Program
            {
                static void Main(string[] args)
                {
                    // 1:
                    Console.WriteLine("Question 1: ");
                    Point p1 = new Point(2, 3);
                    Point p2 = new Point(6, 7);
                    Console.WriteLine("Slope between p1 and p2: " + p1.Slope(p2));

                    // 2:
                    Console.WriteLine();
                    Console.WriteLine("Question 2: ");
                    Point[] arr = { p1, p2, new Point(8, 10) };
                    Console.WriteLine("The farthest point: " + Point.Farthest(arr));

                    // 3:
                    Console.WriteLine();
                    Console.WriteLine("Question 3: ");
                    Console.WriteLine("Midpoints: ");
                    Point[] mids = Point.MidPoints(arr);
                    for (int i = 0; i < mids.Length; i++)
                    {
                        Console.WriteLine(mids[i]);
                    }

                    // 4:
                    Console.WriteLine();
                    Console.WriteLine("Question 4: ");
                    Date d1 = new Date(13, 11, 2025);
                    Console.WriteLine("2025 is a leap year? " + d1.IsLeapYear());

                    // 5:
                    Console.WriteLine();
                    Console.WriteLine("Question 5: ");
                    Date[] dates = { new Date(1, 1, 2020), new Date(5, 3, 2019), new Date(10, 10, 2022) };
                    Date.SortDates(dates);
                    Console.WriteLine("Dates after sorting: ");
                    for (int i = 0; i < dates.Length; i++)
                    {
                        Console.WriteLine(dates[i]);
                    }

                    // 6:
                    Console.WriteLine();
                    Console.WriteLine("Question 6: ");
                    Rational r1 = new Rational(2, 3);
                    Rational r2 = new Rational(3, 4);
                    Console.WriteLine("Addition: " + r1.Add(r2));
                    Console.WriteLine("Subtraction: " + r1.Subtract(r2));

                    // 7:
                    Console.WriteLine();
                    Console.WriteLine("Question 7: ");
                    Rectangle rec1 = new Rectangle(0, 0, 4, 4);
                    Rectangle rec2 = new Rectangle(10, 10, 2, 2);
                    Console.WriteLine("Distance between rectangles: " + rec1.Distance(rec2));

                    // 8:
                    Console.WriteLine();
                    Console.WriteLine("Question 8: ");
                    Passport ps1 = new Passport("Sapir", new Date(1, 1, 2020));
                    Passport ps2 = new Passport("Adi", new Date(1, 1, 2026));
                    Passport[] passports = { ps1, ps2 };
                    Passport[] expired = Passport.ExpiredPassports(passports);
                    Console.WriteLine("Expired passports: ");
                    for (int i = 0; i < expired.Length; i++)
                    {
                        Console.WriteLine(expired[i]);
                    }

                    // 9:
                    Console.WriteLine();
                    Console.WriteLine("Question 9: ");
                    Traveler[] travelers = { new Traveler("Noam", true, ps1), new Traveler("Adi", true, ps2), new Traveler("Dani", false, ps2) };
                    Console.WriteLine("Passengers who can travel: " + Travel.CountEligible(travelers));
                }
            }
        }
    }
}

