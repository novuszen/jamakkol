
public class Rootobject
{
    public Birthdetails birthDetails { get; set; }
    public string userId { get; set; } = "";
}

public class Birthdetails
{
    public string personName { get; set; } = "Sample";
    public string gender { get; set; } = "male";
    public Birthplace birthPlace { get; set; }
    public Birthtime birthTime { get; set; }
    public Settings settings { get; set; }
}

public class Birthplace
{
    public string city { get; set; } = "Canberra ACT, Australia";
    public string state { get; set; } = "";
    public string country { get; set; } = "";
    public Latitude latitude { get; set; }
    public Longitude longitude { get; set; }
    public string timeZoneId { get; set; }
}

public class Latitude
{
    public int degrees { get; set; }
    public int minutes { get; set; }
    public int seconds { get; set; }
    public string direction { get; set; }
}

public class Longitude
{
    public int degrees { get; set; }
    public int minutes { get; set; }
    public float seconds { get; set; }
    public string direction { get; set; }
}

public class Birthtime
{
    public int year { get; set; }
    public int month { get; set; }
    public int day { get; set; }
    public int hour { get; set; }
    public int minutes { get; set; }
    public int seconds { get; set; }
}

public class Settings
{
    public string ayanamsaType { get; set; } = "KPSTLA";
    public Ayanamsa ayanamsa { get; set; }
}

public class Ayanamsa
{
    public string degrees { get; set; } = "";
    public string minutes { get; set; } = "";
    public string seconds { get; set; } = "";
}

public enum AyanamsaType
{
    LAHIRI,
    RAMAN,
    KRISHNAMURTHI,
    KPSTLA
}