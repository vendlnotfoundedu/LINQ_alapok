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