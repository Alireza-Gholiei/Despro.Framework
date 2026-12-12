using System.Globalization;
using System.Runtime.InteropServices;

namespace Despro.Framework.Base.BaseExtensions;

public static class DateTimeExtension
{
    private static readonly TimeZoneInfo IranTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
    private static readonly PersianCalendar PersianCalendar = new();

    extension(DateTime dateTime)
    {
        /// <summary>
        /// تبدیل زمان UTC به زمان محلی ایران (فقط تغییر ساعت و منطقه زمانی)
        /// </summary>
        public DateTime ToIranTimeZone()
        {
            if (dateTime.Kind == DateTimeKind.Local)
            {
                dateTime = dateTime.ToUniversalTime();
            }

            var timeZoneId = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ? "Iran Standard Time"
                : "Asia/Tehran";

            var iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

            return TimeZoneInfo.ConvertTimeFromUtc(dateTime, iranTimeZone);
        }

        public DateTime ToUtcZoneFromIran()
        {
            return TimeZoneInfo.ConvertTimeToUtc(dateTime, IranTimeZone);
        }

        public int GetPersianYear()
        {
            return PersianCalendar.GetYear(dateTime);
        }

        public int GetPersianMonth()
        {
            return PersianCalendar.GetMonth(dateTime);
        }

        public int GetPersianDay()
        {
            return PersianCalendar.GetDayOfMonth(dateTime);
        }

        public string ToShamsi()
        {
            return (PersianCalendar.GetYear(dateTime).ToString().PadLeft(4, '0') + "/" + PersianCalendar.GetMonth(dateTime).ToString("00").PadLeft(2, '0') +
                    "/" +
                    PersianCalendar.GetDayOfMonth(dateTime).ToString("00").PadLeft(2, '0')).ConvertNumPersianToEnglish();
        }

        public string ToShamsiWithTime()
        {
            return PersianCalendar.GetYear(dateTime) + "/" + PersianCalendar.GetMonth(dateTime).ToString("00").PadLeft(2, '0') + "/" +
                   PersianCalendar.GetDayOfMonth(dateTime).ToString("00").PadLeft(2, '0') + " " +
                   PersianCalendar.GetHour(dateTime).ToString().PadLeft(2, '0') + ":" + PersianCalendar.GetMinute(dateTime).ToString().PadLeft(2, '0') +
                   ":" + PersianCalendar.GetSecond(dateTime).ToString().PadLeft(2, '0');
        }

        public string ToTime()
        {
            return PersianCalendar.GetHour(dateTime) + ":" + PersianCalendar.GetMinute(dateTime) + ":" + PersianCalendar.GetSecond(dateTime);
        }

        public long GetCurrentSeasonFirstMonth()
        {
            var shamsiDate = dateTime.ToShamsi();

            var shamsiList = shamsiDate.Split("/");

            switch (shamsiList[1])
            {
                case "01":
                case "02":
                case "03":
                    shamsiList[1] = "01";
                    shamsiList[2] = "01";
                    shamsiDate = shamsiList[0] + "/" + shamsiList[1] + "/" + shamsiList[2];
                    return shamsiDate.ShamsiToMiladi().Ticks;
                case "04":
                case "05":
                case "06":
                    shamsiList[1] = "04";
                    shamsiList[2] = "01";
                    shamsiDate = shamsiList[0] + "/" + shamsiList[1] + "/" + shamsiList[2];
                    return shamsiDate.ShamsiToMiladi().Ticks;
                case "07":
                case "08":
                case "09":
                    shamsiList[1] = "07";
                    shamsiList[2] = "01";
                    shamsiDate = shamsiList[0] + "/" + shamsiList[1] + "/" + shamsiList[2];
                    return shamsiDate.ShamsiToMiladi().Ticks;
                case "10":
                case "11":
                case "12":
                    shamsiList[1] = "10";
                    shamsiList[2] = "01";
                    shamsiDate = shamsiList[0] + "/" + shamsiList[1] + "/" + shamsiList[2];
                    return shamsiDate.ShamsiToMiladi().Ticks;
                default:
                    return 0;
            }
        }

        public string ToShamsiWhitTime()
        {
            return PersianCalendar.GetHour(dateTime) + ":" + PersianCalendar.GetMinute(dateTime) + ":" + PersianCalendar.GetSecond(dateTime) + " " + PersianCalendar.GetYear(dateTime) +
                   "/" + PersianCalendar.GetMonth(dateTime).ToString("00") + "/" +
                   PersianCalendar.GetDayOfMonth(dateTime).ToString("00");
        }

        public string PersianDayOfWeek()
        {
            return dateTime.DayOfWeek switch
            {
                DayOfWeek.Saturday => "شنبه",
                DayOfWeek.Sunday => "یکشنبه",
                DayOfWeek.Monday => "دوشنبه",
                DayOfWeek.Tuesday => "سه شنبه",
                DayOfWeek.Wednesday => "چهارشنبه",
                DayOfWeek.Thursday => "پنج شنبه",
                DayOfWeek.Friday => "جمعه",
                _ => throw new Exception()
            };
        }

        public long GetFirstDayInMonth()
        {
            var pc = dateTime.ToShamsi();
            var first = pc[..8] + "01";
            return first.ShamsiToMiladi().Ticks;
        }

        public long GetLastDayInMonth()
        {
            var pc = dateTime.ToShamsi();
            var end = "";

            var month = Convert.ToInt32(pc.Substring(5, 2));

            end = month switch
            {
                <= 6 => pc[..8] + "31",
                > 6 and < 12 => pc[..8] + "30",
                _ => end
            };

            if (PersianCalendar.IsLeapYear(Convert.ToInt32(pc[..2])))
            {
                if (month == 12) end = pc[..8] + "30";
            }
            else
            {
                if (month == 12) end = pc[..8] + "29";
            }

            return end.ShamsiToMiladi().Ticks;
        }

        public bool IsBetween(DateTime startDate, DateTime endDate, bool compareTime = false)
        {
            if (!compareTime)
            {
                if (dateTime.Date >= startDate.Date)
                {
                    return dateTime.Date <= endDate.Date;
                }

                return false;
            }

            if (dateTime >= startDate)
            {
                return dateTime <= endDate;
            }

            return false;
        }

        public bool IsBetween(long startDate, long endDate, bool compareTime = false)
        {
            var startDateConvert = new DateTime(startDate);
            var endDateConvert = new DateTime(endDate);

            if (!compareTime)
            {
                if (dateTime.Date >= startDateConvert.Date)
                {
                    return dateTime.Date <= endDateConvert.Date;
                }

                return false;
            }

            if (dateTime >= startDateConvert)
            {
                return dateTime <= endDateConvert;
            }

            return false;
        }
    }

    extension(TimeSpan time)
    {
        /// <summary>
        /// اعمال اختلاف ساعت ایران روی یک زمانِ مبتنی بر UTC
        /// توجه: TimeSpan به تنهایی timezone ندارد؛ این فقط offset را اضافه می‌کند.
        /// </summary>
        public TimeSpan ToIranTimeFromUtc()
        {
            var timeZoneId = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ? "Iran Standard Time"
                : "Asia/Tehran";

            var iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

            var offset = iranTimeZone.GetUtcOffset(DateTime.UtcNow);

            return time.Add(offset);
        }

        /// <summary>
        /// تبدیل ساعت ایران به UTC با کم کردن offset
        /// </summary>
        public TimeSpan ToUtcFromIranTime()
        {
            var timeZoneId = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ? "Iran Standard Time"
                : "Asia/Tehran";

            var iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            var offset = iranTimeZone.GetUtcOffset(DateTime.UtcNow);

            return time.Subtract(offset);
        }
    }

    extension(string data)
    {
        public DateTime ShamsiToMiladi()
        {
            var date = data.Replace("/", "").Replace("-", "");

            var year = int.Parse(date[..4]);
            var month = int.Parse(date.Substring(4, 2));
            var day = int.Parse(date.Substring(6, 2));
            DateTime dt = new(year, month, day, PersianCalendar);
            return dt;
        }

        public DateTime? ShamsiToMiladi2(string time = "")
        {
            if (string.IsNullOrEmpty(data)) return null;

            if (!data.Contains($"/")) return data.ShamsiToMiladi(time);

            var dates = data.Split("/");

            var year = int.Parse(dates[0]);
            var month = int.Parse(dates[1]);
            var day = int.Parse(dates[2]);
            var hours = 0;
            var minutes = 0;

            if (!string.IsNullOrEmpty(time))
            {
                var times = time.Split(":").ToList();
                hours = int.Parse(times[0]);
                minutes = int.Parse(times[1]);
            }

            DateTime dt = new(year, month, day, hours, minutes, 0, PersianCalendar);

            return dt;
        }

        public DateTime ShamsiToMiladi(string time = "")
        {
            var date = data.Replace("/", "").Replace("-", "");

            var year = int.Parse(date[..4]);
            var month = int.Parse(date.Substring(4, 2));
            var day = int.Parse(date.Substring(6, 2));
            var hours = 0;
            var minutes = 0;

            if (!string.IsNullOrEmpty(time))
            {
                var times = time.Split(":").ToList();
                hours = int.Parse(times[0]);
                minutes = int.Parse(times[1]);
            }

            DateTime dt = new(year, month, day, hours, minutes, 0, PersianCalendar);

            return dt;
        }

        public long ToTimeTicks()
        {
            long time = 0;

            time += int.Parse(data[..2]) * TimeSpan.TicksPerHour;
            time += int.Parse(data.Substring(3, 2)) * TimeSpan.TicksPerMinute;

            return time;
        }
    }

    extension(long date)
    {
        public string ToTimeString()
        {
            var time = new DateTime(date).ToString("HH:mm");

            return time;
        }

        public long RemoveTimeFromDate()
        {
            DateTime dateTime = new(date);
            var t2 = DateTime.Parse(dateTime.ToShortDateString()).Ticks;

            return t2;
        }

        public int ToWeekDayNumber()
        {
            DateTime dateTime = new(date);
            var dayOfWeek = dateTime.DayOfWeek;
            var day = dayOfWeek.ToString();
            var dayNumber = (int)Enum.Parse(typeof(DayOfWeek), day);

            return dayNumber;
        }

        public bool IsBetween(long startDate, long endDate, bool compareTime = false)
        {
            var dateConvert = new DateTime(date);
            var startDateConvert = new DateTime(startDate);
            var endDateConvert = new DateTime(endDate);

            if (!compareTime)
            {
                if (dateConvert.Date >= startDateConvert.Date)
                {
                    return dateConvert.Date <= endDateConvert.Date;
                }

                return false;
            }

            if (dateConvert >= startDateConvert)
            {
                return dateConvert <= endDateConvert;
            }

            return false;
        }
    }

    public static int GetDaysInPersianMonth(int year, int month)
    {
        return PersianCalendar.GetDaysInMonth(year, month);
    }

    public static DateTime GetMiladiDate(int year, int month, int day)
    {
        var _Month = month.ToString();
        var _Day = day.ToString();

        if (_Month.Length < 2) _Month = "0" + _Month;

        if (_Day.Length < 2) _Day = "0" + _Day;

        var persianDate = year + _Month + _Day;

        var time = persianDate.ShamsiToMiladi();

        return time;
    }

    public static string CurrentPMonth(this int month)
    {
        return month switch
        {
            1 => "فروردین",
            2 => "اردیبهشت",
            3 => "خرداد",
            4 => "تیر",
            5 => "مرداد",
            6 => "شهریور",
            7 => "مهر",
            8 => "آبان",
            9 => "آذر",
            10 => "دی",
            11 => "بهمن",
            12 => "اسفند",
            _ => ""
        };
    }

    public static string ToPersianDayOfWeek(this DayOfWeek value)
    {
        return value switch
        {
            DayOfWeek.Saturday => "شنبه",
            DayOfWeek.Sunday => "یکشنبه",
            DayOfWeek.Monday => "دوشنبه",
            DayOfWeek.Tuesday => "سه شنبه",
            DayOfWeek.Wednesday => "چهارشنبه",
            DayOfWeek.Thursday => "پنجشنبه",
            DayOfWeek.Friday => "جمعه",
            _ => string.Empty
        };
    }
}