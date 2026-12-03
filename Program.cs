using LINQ_alapok;

List<Auto> autok = new List<Auto>();
if (File.Exists("autok.txt"))
{
    foreach(string sor in File.ReadAllLines("autok.txt")) 
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Auto auto = new Auto(sor);
            autok.Add(auto);
            Console.WriteLine(auto);
        }
    }
}
Console.WriteLine($"Összes megtett kilométer: {autok.Sum(a => a.FutottKm)}");
double atlagDij = autok.Average(a => a.NapiDij);
int minKm = autok.Min(a => a.FutottKm);
int maxBerlet = autok.Max(a => a.NapiDij);
int teherDb = autok.Count(a => a.KategoriaEgyezik("Teherautó"));
int teherDb2 = autok.Count(a => a.Kategoria=="Teherautó");
bool vanOlcso = autok.Any(a => a.NapiDij < 10000);
Console.WriteLine($"Átlagos napi bérleti díj: {atlagDij}");
Console.WriteLine($"Legkevesebb futott kilométer: {minKm}");
Console.WriteLine($"Legmagasabb napi bérleti díj: {maxBerlet}");
Console.WriteLine($"Teherautók száma a flottában: {teherDb}");
Console.WriteLine($"Van 10 000 Ft alatti napi díjú autó? {(vanOlcso ? "Igen":"Nem")}");
//C
Console.Write("Add meg a keresett kategóriát (pl. Személyautó, Teherautó, SUV): ");
string keresettKategoria = Console.ReadLine();

Console.Write("Hány napra szeretnél autót bérelni? ");
if (int.TryParse(Console.ReadLine(), out int napok) && napok > 0)
{
    bool talalat = false;
    foreach(Auto auto in autok)
    {
        if (auto.KategoriaEgyezik(keresettKategoria) == true)
        {
            talalat = true;
            int berletiDij = auto.BerlesiDijKalkulator(napok);
            Console.WriteLine($"- {auto.Tipus} [{auto.Rendszam}]: {berletiDij} Ft ({napok})");
        }
    }
    if (!talalat) Console.WriteLine("Nem található ilye katgóriájú autó.");
}
else Console.WriteLine("Nem megfelelő érték!");
//D rész
List<string> teherauto = new List<string>();
foreach(Auto auto in autok)
{
    if (auto.KategoriaEgyezik("teherautó")) teherauto.Add(auto.ToString());
}
File.WriteAllLines("teherautok.txt", teherauto);
Console.WriteLine($"Sikeresen elmentve {teherauto.Count()} db teherautó a 'teherautok.txt' fájlba.");
