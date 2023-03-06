
public class BirthDetailsResponseModel
{
    public Planets planets { get; set; }
    public Houses houses { get; set; }
    public Vimshottaridasa vimshottariDasa { get; set; }
    public Info info { get; set; }
}

public class Planets
{
    public Mars Mars { get; set; }
    public Jupiter Jupiter { get; set; }
    public Saturn Saturn { get; set; }
    public Moon Moon { get; set; }
    public Venus Venus { get; set; }
    public Ketu Ketu { get; set; }
    public Rahu Rahu { get; set; }
    public Sun Sun { get; set; }
    public Mercury Mercury { get; set; }
}

public class Mars
{
    public string id { get; set; }
    public string name { get; set; }
    public Position position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Jupiter
{
    public string id { get; set; }
    public string name { get; set; }
    public Position1 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position1
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Saturn
{
    public string id { get; set; }
    public string name { get; set; }
    public Position2 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position2
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Moon
{
    public string id { get; set; }
    public string name { get; set; }
    public Position3 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position3
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Venus
{
    public string id { get; set; }
    public string name { get; set; }
    public Position4 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position4
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Ketu
{
    public string id { get; set; }
    public string name { get; set; }
    public Position5 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position5
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Rahu
{
    public string id { get; set; }
    public string name { get; set; }
    public Position6 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position6
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Sun
{
    public string id { get; set; }
    public string name { get; set; }
    public Position7 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position7
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Mercury
{
    public string id { get; set; }
    public string name { get; set; }
    public Position8 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position8
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Houses
{
    public _1 _1 { get; set; }
    public _2 _2 { get; set; }
    public _3 _3 { get; set; }
    public _4 _4 { get; set; }
    public _5 _5 { get; set; }
    public _6 _6 { get; set; }
    public _7 _7 { get; set; }
    public _8 _8 { get; set; }
    public _9 _9 { get; set; }
    public _10 _10 { get; set; }
    public _11 _11 { get; set; }
    public _12 _12 { get; set; }
}

public class _1
{
    public Position9 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position9
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _2
{
    public Position10 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position10
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _3
{
    public Position11 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position11
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _4
{
    public Position12 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position12
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _5
{
    public Position13 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position13
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _6
{
    public Position14 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position14
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _7
{
    public Position15 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position15
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _8
{
    public Position16 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position16
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _9
{
    public Position17 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position17
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _10
{
    public Position18 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position18
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _11
{
    public Position19 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position19
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class _12
{
    public Position20 position { get; set; }
    public int houseNum { get; set; }
    public string dasaLord { get; set; }
    public string starLord { get; set; }
    public string subLord { get; set; }
    public string subSubLord { get; set; }
}

public class Position20
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}

public class Vimshottaridasa
{
    public Dasaentry[] dasaEntries { get; set; }
}

public class Dasaentry
{
    public string dasaLord { get; set; }
    public string buktiLord { get; set; }
    public string sukshmaLord { get; set; }
    public string startDate { get; set; }
}

public class Info
{
    public string personName { get; set; }
    public string gender { get; set; }
    public Birthplace1 birthPlace { get; set; }
    public Birthtime birthTime { get; set; }
    public Settings settings { get; set; }
    public Ayanamsa1 ayanamsa { get; set; }
    public string horoscopeId { get; set; }
}

public class Birthplace1
{
    public string city { get; set; }
    public string state { get; set; }
    public string country { get; set; }
    public Latitude latitude { get; set; }
    public Longitude longitude { get; set; }
    public string timeZoneId { get; set; }
}

public class Latitude1
{
    public int degrees { get; set; }
    public int minutes { get; set; }
    public int seconds { get; set; }
    public string direction { get; set; }
}

public class Longitude1
{
    public int degrees { get; set; }
    public int minutes { get; set; }
    public int seconds { get; set; }
    public string direction { get; set; }
}

public class Birthtime1
{
    public int year { get; set; }
    public int month { get; set; }
    public int day { get; set; }
    public int hour { get; set; }
    public int minutes { get; set; }
    public int seconds { get; set; }
}

public class Settings1
{
    public Ayanamsa2 ayanamsa { get; set; }
    public string ayanamsaType { get; set; }
}

public class Ayanamsa2
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
}

public class Ayanamsa1
{
    public float degrees { get; set; }
    public float minutes { get; set; }
    public float seconds { get; set; }
    public int milliSeconds { get; set; }
    public float _decimal { get; set; }
}
