class IdozitettFelirat
{
    public string Idozites { get; set; }
    public string Felirat { get; set; }

    public int SzavakSzama =>
        Felirat.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

    public string SrtIdozites
    {
        get
        {
            var reszek = Idozites.Split(" - ");
            return $"{Atszamol(reszek[0])} --> {Atszamol(reszek[1])}";
        }
    }

    private static string Atszamol(string percMp)
    {
        var r = percMp.Trim().Split(':');
        int perc = int.Parse(r[0]), mp = int.Parse(r[1]);
        return $"{perc / 60:D2}:{perc % 60:D2}:{mp:D2}";
    }

    public override string ToString()
    {
        return $"{Idozites} | {Felirat}";
    }

    public IdozitettFelirat(string idozites, string felirat)
    {
        Idozites = idozites;
        Felirat = felirat;
    }
}
