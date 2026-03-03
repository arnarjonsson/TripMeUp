namespace TripMeUp.Helpers;

public static class FlagHelper
{
    // ISO 3166-1 alpha-2 → emoji flag
    public static string ToEmoji(string isoCode)
    {
        isoCode = isoCode.ToUpper();
        return string.Concat(isoCode.Select(c => char.ConvertFromUtf32(0x1F1E6 + (c - 'A'))));
    }

    // Destination string → emoji flag (falls back to 🌍)
    public static string GetFlag(string destination)
    {
        if (string.IsNullOrWhiteSpace(destination)) return "🌍";

        var text = destination.ToLower();

        foreach (var (keyword, iso) in _lookup)
        {
            if (text.Contains(keyword))
                return ToEmoji(iso);
        }

        return "🌍";
    }

    // Ordered from most-specific (city) to least-specific (country).
    // Longer/more-specific entries first prevents "iran" matching "ukraine".
    private static readonly (string keyword, string iso)[] _lookup =
    [
        // ── Major cities (specificity first) ──────────────────────────────
        ("new york",        "US"), ("los angeles",    "US"), ("san francisco", "US"),
        ("chicago",         "US"), ("miami",          "US"), ("las vegas",     "US"),
        ("washington",      "US"), ("boston",         "US"), ("seattle",       "US"),
        ("houston",         "US"), ("dallas",         "US"), ("denver",        "US"),
        ("new orleans",     "US"), ("atlanta",        "US"), ("portland",      "US"),
        ("honolulu",        "US"), ("austin",         "US"), ("nashville",     "US"),
        ("san diego",       "US"), ("phoenix",        "US"),

        ("london",          "GB"), ("manchester",     "GB"), ("edinburgh",     "GB"),
        ("glasgow",         "GB"), ("liverpool",      "GB"), ("birmingham",    "GB"),
        ("bristol",         "GB"),

        ("paris",           "FR"), ("nice",           "FR"), ("lyon",          "FR"),
        ("marseille",       "FR"), ("bordeaux",       "FR"), ("strasbourg",    "FR"),

        ("barcelona",       "ES"), ("madrid",         "ES"), ("seville",       "ES"),
        ("valencia",        "ES"), ("bilbao",         "ES"), ("ibiza",         "ES"),
        ("mallorca",        "ES"), ("malaga",         "ES"),

        ("rome",            "IT"), ("milan",          "IT"), ("venice",        "IT"),
        ("florence",        ("IT")), ("naples",        "IT"), ("amalfi",       "IT"),
        ("sicily",          "IT"), ("sardinia",       "IT"), ("turin",         "IT"),
        ("bologna",         "IT"),

        ("berlin",          "DE"), ("munich",         "DE"), ("hamburg",       "DE"),
        ("frankfurt",       "DE"), ("cologne",        "DE"), ("düsseldorf",    "DE"),
        ("dusseldorf",      "DE"), ("stuttgart",      "DE"),

        ("amsterdam",       "NL"), ("rotterdam",      "NL"), ("the hague",     "NL"),

        ("tokyo",           "JP"), ("osaka",          "JP"), ("kyoto",         "JP"),
        ("hiroshima",       "JP"), ("sapporo",        "JP"), ("fukuoka",       "JP"),
        ("nagoya",          "JP"),

        ("beijing",         "CN"), ("shanghai",       "CN"), ("shenzhen",      "CN"),
        ("guangzhou",       "CN"), ("chengdu",        "CN"), ("xi'an",         "CN"),
        ("xian",            "CN"), ("chongqing",      "CN"),

        ("sydney",          "AU"), ("melbourne",      "AU"), ("brisbane",      "AU"),
        ("perth",           "AU"), ("adelaide",       "AU"), ("cairns",        "AU"),
        ("gold coast",      "AU"),

        ("toronto",         "CA"), ("vancouver",      "CA"), ("montreal",      "CA"),
        ("calgary",         "CA"), ("ottawa",         "CA"), ("quebec",        "CA"),

        ("dubai",           "AE"), ("abu dhabi",      "AE"),
        ("doha",            "QA"),
        ("istanbul",        "TR"), ("ankara",         "TR"), ("cappadocia",    "TR"),
        ("antalya",         "TR"),

        ("bangkok",         "TH"), ("phuket",         "TH"), ("chiang mai",    "TH"),
        ("koh samui",       "TH"),

        ("singapore",       "SG"),

        ("bali",            "ID"), ("jakarta",        "ID"), ("lombok",        "ID"),
        ("komodo",          "ID"),

        ("kuala lumpur",    "MY"), ("penang",         "MY"), ("langkawi",      "MY"),

        ("seoul",           "KR"), ("busan",          "KR"), ("jeju",          "KR"),

        ("hong kong",       "HK"),
        ("macau",           "MO"),
        ("taipei",          "TW"), ("kaohsiung",      "TW"),

        ("ho chi minh",     "VN"), ("hanoi",          "VN"), ("da nang",       "VN"),
        ("ha long",         "VN"),

        ("manila",          "PH"), ("cebu",           "PH"), ("palawan",       "PH"),
        ("boracay",         "PH"),

        ("mumbai",          "IN"), ("delhi",          "IN"), ("bangalore",     "IN"),
        ("bengaluru",       "IN"), ("goa",            "IN"), ("jaipur",        "IN"),
        ("agra",            "IN"), ("chennai",        "IN"), ("kolkata",       "IN"),
        ("hyderabad",       "IN"), ("varanasi",       "IN"), ("kerala",        "IN"),

        ("cairo",           "EG"), ("luxor",          "EG"), ("sharm",         "EG"),
        ("hurghada",        "EG"), ("aswan",          "EG"),

        ("cape town",       "ZA"), ("johannesburg",   "ZA"), ("durban",        "ZA"),
        ("kruger",          "ZA"),

        ("nairobi",         "KE"), ("mombasa",        "KE"), ("maasai mara",   "KE"),
        ("serengeti",       "TZ"), ("zanzibar",       "TZ"), ("kilimanjaro",   "TZ"),
        ("dar es salaam",   "TZ"),

        ("marrakech",       "MA"), ("marrakesh",      "MA"), ("casablanca",    "MA"),
        ("fes",             "MA"), ("fez",            "MA"),

        ("accra",           "GH"),
        ("lagos",           "NG"), ("abuja",          "NG"),
        ("addis ababa",     "ET"),

        ("mexico city",     "MX"), ("cancun",         "MX"), ("guadalajara",   "MX"),
        ("playa del carmen","MX"), ("oaxaca",         "MX"), ("tulum",         "MX"),

        ("rio de janeiro",  "BR"), ("são paulo",      "BR"), ("sao paulo",     "BR"),
        ("salvador",        "BR"), ("brasilia",       "BR"), ("iguazu",        "BR"),
        ("amazon",          "BR"),

        ("buenos aires",    "AR"), ("patagonia",      "AR"), ("mendoza",       "AR"),
        ("bariloche",       "AR"),

        ("lima",            "PE"), ("cusco",          "PE"), ("machu picchu",  "PE"),
        ("amazon river",    "PE"),

        ("bogota",          "CO"), ("cartagena",      "CO"), ("medellin",      "CO"),

        ("santiago",        "CL"), ("atacama",        "CL"), ("torres del paine","CL"),

        ("havana",          "CU"), ("trinidad",       "CU"),

        ("san jose",        "CR"),
        ("panama city",     "PA"),

        ("amsterdam schiphol","NL"),
        ("brussels",        "BE"), ("bruges",         "BE"), ("ghent",         "BE"),
        ("antwerp",         "BE"),

        ("vienna",          "AT"), ("salzburg",       "AT"), ("innsbruck",     "AT"),

        ("zurich",          "CH"), ("geneva",         "CH"), ("bern",          "CH"),
        ("interlaken",      "CH"), ("lucerne",        "CH"), ("zermatt",       "CH"),

        ("lisbon",          "PT"), ("porto",          "PT"), ("algarve",       "PT"),
        ("madeira",         "PT"), ("azores",         "PT"),

        ("prague",          "CZ"), ("brno",           "CZ"),
        ("budapest",        "HU"),
        ("warsaw",          "PL"), ("krakow",         "PL"), ("kraków",        "PL"),
        ("gdansk",          "PL"),

        ("athens",          "GR"), ("santorini",      "GR"), ("mykonos",       "GR"),
        ("crete",           "GR"), ("corfu",          "GR"), ("rhodes",        "GR"),
        ("thessaloniki",    "GR"),

        ("dubrovnik",       "HR"), ("split",          "HR"), ("zagreb",        "HR"),
        ("hvar",            "HR"),

        ("reykjavik",       "IS"), ("iceland",        "IS"),
        ("oslo",            "NO"), ("bergen",         "NO"), ("tromsø",        "NO"),
        ("tromso",          "NO"), ("stavanger",      "NO"),
        ("stockholm",       "SE"), ("gothenburg",     "SE"), ("malmö",         "SE"),
        ("malmo",           "SE"),
        ("copenhagen",      "DK"),
        ("helsinki",        "FI"), ("lapland",        "FI"),

        ("tallinn",         "EE"), ("riga",           "LV"), ("vilnius",       "LT"),

        ("moscow",          "RU"), ("saint petersburg","RU"), ("st. petersburg","RU"),
        ("st petersburg",   "RU"),

        ("kyiv",            "UA"), ("kiev",           "UA"), ("lviv",          "UA"),
        ("odessa",          "UA"),

        ("bucharest",       "RO"), ("transylvania",   "RO"),
        ("sofia",           "BG"),
        ("belgrade",        "RS"),
        ("sarajevo",        "BA"),
        ("skopje",          "MK"),
        ("tirana",          "AL"),
        ("podgorica",       "ME"), ("kotor",          "ME"),

        ("valletta",        "MT"),
        ("nicosia",         "CY"), ("paphos",         "CY"), ("limassol",      "CY"),

        ("tel aviv",        "IL"), ("jerusalem",      "IL"), ("haifa",         "IL"),

        ("amman",           "JO"), ("petra",          "JO"), ("wadi rum",      "JO"),

        ("muscat",          "OM"),
        ("riyadh",          "SA"), ("jeddah",         "SA"),
        ("kuwait city",     "KW"),
        ("manama",          "BH"),

        ("colombo",         "LK"),
        ("kathmandu",       "NP"), ("pokhara",        "NP"), ("everest",       "NP"),
        ("dhaka",           "BD"),
        ("islamabad",       "PK"), ("lahore",         "PK"), ("karachi",       "PK"),

        ("ulaanbaatar",     "MN"),
        ("tbilisi",         "GE"), ("batumi",         "GE"),
        ("yerevan",         "AM"),
        ("baku",            "AZ"),

        ("tashkent",        "UZ"), ("samarkand",      "UZ"),
        ("astana",          "KZ"), ("almaty",         "KZ"),

        ("phnom penh",      "KH"), ("siem reap",      "KH"), ("angkor",        "KH"),

        ("vientiane",       "LA"), ("luang prabang",  "LA"),
        ("yangon",          "MM"), ("bagan",          "MM"), ("mandalay",      "MM"),

        ("dili",            "TL"),

        ("male",            "MV"), ("maldives",       "MV"),

        ("suva",            "FJ"), ("fiji",           "FJ"),
        ("apia",            "WS"),
        ("nuku'alofa",      "TO"),
        ("port vila",       "VU"),
        ("noumea",          "NC"),
        ("papeete",         "PF"), ("tahiti",         "PF"), ("bora bora",     "PF"),

        ("auckland",        "NZ"), ("wellington",     "NZ"), ("christchurch",  "NZ"),
        ("queenstown",      "NZ"), ("rotorua",        "NZ"),

        ("bogotá",          "CO"),

        ("tunis",           "TN"), ("carthage",       "TN"),
        ("tripoli",         "LY"),
        ("algiers",         "DZ"),
        ("khartoum",        "SD"),
        ("maputo",          "MZ"), ("mozambique",     "MZ"),

        ("antananarivo",    "MG"), ("madagascar",     "MG"),
        ("victoria",        "SC"), ("seychelles",     "SC"),

        ("port louis",      "MU"), ("mauritius",      "MU"),

        ("windhoek",        "NA"), ("namibia",        "NA"),

        ("lusaka",          "ZM"), ("zambia",         "ZM"),
        ("harare",          "ZW"), ("zimbabwe",       "ZW"),
        ("lilongwe",        "MW"), ("malawi",         "MW"),
        ("kampala",         "UG"), ("uganda",         "UG"),
        ("kigali",          "RW"), ("rwanda",         "RW"),
        ("bujumbura",       "BI"),
        ("dakar",           "SN"), ("senegal",        "SN"),
        ("abidjan",         "CI"), ("ivory coast",    "CI"),
        ("freetown",        "SL"), ("sierra leone",   "SL"),
        ("monrovia",        "LR"), ("liberia",        "LR"),

        ("kingston",        "JM"), ("jamaica",        "JM"),
        ("bridgetown",      "BB"), ("barbados",       "BB"),
        ("nassau",          "BS"), ("bahamas",        "BS"),
        ("port of spain",   "TT"),
        ("santo domingo",   "DO"), ("punta cana",     "DO"),
        ("san juan",        "PR"),
        ("willemstad",      "CW"), ("curaçao",        "CW"), ("curacao",       "CW"),
        ("philipsburg",     "SX"),
        ("st. maarten",     "SX"),
        ("oranjestad",      "AW"), ("aruba",          "AW"),
        ("george town",     "KY"), ("cayman",         "KY"),

        ("belmopan",        "BZ"), ("belize",         "BZ"),
        ("tegucigalpa",     "HN"), ("honduras",       "HN"),
        ("managua",         "NI"), ("nicaragua",      "NI"),
        ("san salvador",    "SV"), ("el salvador",    "SV"),
        ("guatemala city",  "GT"), ("antigua",        "GT"),

        ("quito",           "EC"), ("galápagos",      "EC"), ("galapagos",     "EC"),

        ("asuncion",        "PY"), ("paraguay",       "PY"),
        ("montevideo",      "UY"), ("uruguay",        "UY"),
        ("la paz",          "BO"), ("bolivia",        "BO"), ("sucre",         "BO"),
        ("georgetown",      "GY"), ("guyana",         "GY"),
        ("paramaribo",      "SR"), ("suriname",       "SR"),

        // ── Countries (fallback when no city matched) ─────────────────────
        ("united states",   "US"), ("united kingdom", "GB"),
        ("france",          "FR"), ("germany",        "DE"), ("italy",         "IT"),
        ("spain",           "ES"), ("portugal",       "PT"), ("netherlands",   "NL"),
        ("belgium",         "BE"), ("switzerland",    "CH"), ("austria",       "AT"),
        ("sweden",          "SE"), ("norway",         "NO"), ("denmark",       "DK"),
        ("finland",         "FI"), ("ireland",        "IE"), ("scotland",      "GB"),
        ("wales",           "GB"), ("england",        "GB"),
        ("czech republic",  "CZ"), ("czechia",        "CZ"),
        ("hungary",         "HU"), ("poland",         "PL"), ("romania",       "RO"),
        ("bulgaria",        "BG"), ("croatia",        "HR"), ("slovenia",      "SI"),
        ("slovakia",        "SK"), ("serbia",         "RS"), ("albania",       "AL"),
        ("north macedonia", "MK"), ("montenegro",     "ME"),
        ("bosnia",          "BA"), ("luxembourg",     "LU"),
        ("malta",           "MT"), ("cyprus",         "CY"), ("liechtenstein", "LI"),
        ("estonia",         "EE"), ("latvia",         "LV"), ("lithuania",     "LT"),
        ("ukraine",         "UA"), ("russia",         "RU"), ("belarus",       "BY"),
        ("moldova",         "MD"),
        ("greece",          "GR"), ("turkey",         "TR"),
        ("israel",          "IL"), ("jordan",         "JO"), ("lebanon",       "LB"),
        ("saudi arabia",    "SA"), ("oman",           "OM"),
        ("united arab emirates","AE"),
        ("qatar",           "QA"), ("kuwait",         "KW"), ("bahrain",       "BH"),
        ("iraq",            "IQ"), ("iran",           "IR"),
        ("japan",           "JP"), ("china",          "CN"), ("south korea",   "KR"),
        ("korea",           "KR"), ("taiwan",         "TW"),
        ("thailand",        "TH"), ("vietnam",        "VN"), ("cambodia",      "KH"),
        ("laos",            "LA"), ("myanmar",        "MM"), ("burma",         "MM"),
        ("indonesia",       "ID"), ("malaysia",       "MY"), ("philippines",   "PH"),
        ("brunei",          "BN"), ("east timor",     "TL"),
        ("india",           "IN"), ("sri lanka",      "LK"), ("nepal",         "NP"),
        ("bhutan",          "BT"), ("bangladesh",     "BD"), ("pakistan",      "PK"),
        ("afghanistan",     "AF"), ("mongolia",       "MN"),
        ("georgia",         "GE"), ("armenia",        "AM"), ("azerbaijan",    "AZ"),
        ("kazakhstan",      "KZ"), ("uzbekistan",     "UZ"), ("kyrgyzstan",    "KG"),
        ("tajikistan",      "TJ"), ("turkmenistan",   "TM"),
        ("australia",       "AU"), ("new zealand",    "NZ"),
        ("canada",          "CA"), ("mexico",         "MX"),
        ("brazil",          "BR"), ("argentina",      "AR"), ("chile",         "CL"),
        ("peru",            "PE"), ("colombia",       "CO"), ("ecuador",       "EC"),
        ("bolivia",         "BO"), ("paraguay",       "PY"), ("uruguay",       "UY"),
        ("venezuela",       "VE"), ("guyana",         "GY"), ("suriname",      "SR"),
        ("cuba",            "CU"), ("haiti",          "HT"), ("dominican republic","DO"),
        ("jamaica",         "JM"), ("puerto rico",    "PR"), ("barbados",      "BB"),
        ("trinidad",        "TT"), ("bahamas",        "BS"), ("aruba",         "AW"),
        ("costa rica",      "CR"), ("panama",         "PA"), ("belize",        "BZ"),
        ("guatemala",       "GT"), ("honduras",       "HN"), ("nicaragua",     "NI"),
        ("el salvador",     "SV"),
        ("egypt",           "EG"), ("morocco",        "MA"), ("tunisia",       "TN"),
        ("algeria",         "DZ"), ("libya",          "LY"),
        ("ethiopia",        "ET"), ("kenya",          "KE"), ("tanzania",      "TZ"),
        ("uganda",          "UG"), ("rwanda",         "RW"),
        ("south africa",    "ZA"), ("namibia",        "NA"), ("botswana",      "BW"),
        ("zambia",          "ZM"), ("zimbabwe",       "ZW"),
        ("mozambique",      "MZ"), ("madagascar",     "MG"),
        ("ghana",           "GH"), ("nigeria",        "NG"), ("senegal",       "SN"),
        ("ivory coast",     "CI"), ("mali",           "ML"), ("niger",         "NE"),
        ("cameroon",        "CM"), ("congo",          "CG"),
        ("sudan",           "SD"), ("somalia",        "SO"),
        ("maldives",        "MV"), ("seychelles",     "SC"), ("mauritius",     "MU"),
        ("iceland",         "IS"),
        ("cayman islands",  "KY"), ("virgin islands", "VI"),
        ("fiji",            "FJ"), ("samoa",          "WS"), ("tonga",         "TO"),
        ("vanuatu",         "VU"), ("french polynesia","PF"),
    ];
}
