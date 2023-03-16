using System;

public static class SunTimeCalculator
{
    private const double Zenith = 90.83333333333333; // The angle of the sun at civil twilight
    private const double longitude = 122.4194/* Your longitude here */;
    
    //NOT WORKING AS EXPEECTED
    public static DateTimeOffset CalculateSunsetTime(double latitude, DateTimeOffset date)
    {
        double offset = -60; // We want to know when the sun is this far below the horizon

        double N1 = Math.Floor(275.0 * date.Month / 9.0);
        double N2 = Math.Floor((date.Month + 9.0) / 12);
        double N3 = (1 + Math.Floor((date.Year - 4 * Math.Floor(date.Year / 4.0) + 2) / 3));
        double N = N1 - (N2 * N3) + date.Day - 30;

        double lngHour = longitude / 15;
        double t = N + ((18 - lngHour) / 24);
        double M = (0.9856 * t) - 3.289;
        double L = M + (1.916 * Math.Sin(Math.PI / 180 * M)) + (0.020 * Math.Sin(Math.PI / 180 * 2 * M)) + 282.634;
        double RA = 180 / Math.PI * Math.Atan(0.91764 * Math.Tan(Math.PI / 180 * L));
        double Lquadrant = (Math.Floor(L / 90)) * 90;
        double RAquadrant = (Math.Floor(RA / 90)) * 90;
        RA = RA + (Lquadrant - RAquadrant);
        RA = RA / 15;
        double sinDec = 0.39782 * Math.Sin(Math.PI / 180 * L);
        double cosDec = Math.Cos(Math.Asin(sinDec));
        double cosH = (Math.Cos(Math.PI / 180 * Zenith) - (sinDec * Math.Sin(Math.PI / 180 * latitude))) / (cosDec * Math.Cos(Math.PI / 180 * latitude));

        if (cosH < -1)
        {
            return DateTimeOffset.MinValue; // The sun never sets on this day
        }

        double H = Math.Acos(cosH) * 180 / Math.PI;
        double T = H + RA - (0.06571 * t) - 6.622;
        double UT = T - (longitude / 15);
        double sunsetHour = Math.Floor(UT);
        double sunsetMinute = (UT - sunsetHour) * 60;
        DateTimeOffset sunset = new DateTimeOffset(date.Year, date.Month, date.Day, (int)sunsetHour, (int)sunsetMinute, 0, date.Offset);
        return sunset;
    }
    //NOT WORKING AS EXPEECTED
    public static DateTimeOffset CalculateSunsetTime1(double latitude, DateTimeOffset date)
    {
        double n = Math.Floor(275 * date.Month / 9.0);
        double a = Math.Floor((date.Month + 9) / 12.0);
        double f = 1 / 60.0; // fraction of an hour
        double L = -0.83; // longitude correction for sun's zenith angle
        double sinL = Math.Sin(Math.PI * L / 180);
        double cosL = Math.Cos(Math.PI * L / 180);
        double sinPhi = Math.Sin(Math.PI * latitude / 180);
        double cosPhi = Math.Cos(Math.PI * latitude / 180);
        double cosH = (Math.Cos(Math.PI * 90.833 / 180) - sinPhi * sinL) / (cosPhi * cosL);
        double H = 360 - (180 / Math.PI) * Math.Atan(cosH / Math.Sqrt(1 - cosH * cosH));
        double T = H + (4 * longitude) - (60 * date.Offset.Hours); // local solar time
        double UT = T - (60 * date.Offset.Hours); // universal time
        double hourAngle = UT / 15.0; // hour angle of the sun
        double solarNoon = 12 - hourAngle; // solar noon in local time
        double sunsetTime = solarNoon - (H / 15.0); // sunset time in local time
        double sunsetHour = Math.Floor(sunsetTime);
        double sunsetMinute = Math.Floor((sunsetTime - sunsetHour) * 60.0);

        TimeSpan sunsetOffset = TimeSpan.FromHours(sunsetHour) + TimeSpan.FromMinutes(sunsetMinute);
        DateTimeOffset sunset = new DateTimeOffset(date.Year, date.Month, date.Day, 0, 0, 0, date.Offset) + sunsetOffset;

        return sunset;
    }

}
