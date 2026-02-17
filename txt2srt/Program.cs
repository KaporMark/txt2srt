using System.Text;
const string SrcPath = "..\\..\\..\\resources\\feliratok.txt";

List<IdozitettFelirat> feliratok = [];
using StreamReader sr = new(SrcPath, Encoding.UTF8);
while (!sr.EndOfStream)
{
    string idozites = sr.ReadLine();
    string felirat = sr.ReadLine();
    if (idozites != null && felirat != null)
        feliratok.Add(new(idozites.Trim(), felirat.Trim()));
}

// 5. feladat
Console.WriteLine($"5. felirat - Feliratok száma: {feliratok.Count}");

// 7. feladat
Console.WriteLine("\n7. feladat:");
var legtobSzavas = feliratok.MaxBy(f => f.SzavakSzama);
Console.WriteLine("Legtöbb szóból álló felirat:");
Console.WriteLine($"{legtobSzavas.Felirat}");

// 9. feladat:
Console.WriteLine("\n9. feladat:");
const string DstPath = "..\\..\\..\\resources\\felirat.srt";
using StreamWriter sw = new(DstPath);
int sorszam = 1;
foreach (var f in feliratok)
{
    sw.WriteLine(sorszam++);
    sw.WriteLine(f.SrtIdozites);
    sw.WriteLine(f.Felirat);
    sw.WriteLine();
}
