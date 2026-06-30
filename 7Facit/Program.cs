var watch = System.Diagnostics.Stopwatch.StartNew();

for (int a = 0; a < 9999; a++)
{
    double antalKorn = 1;
    int antalRutor = 64;
    int ruta = 1;

    while (ruta <= antalRutor)
    {
        Console.WriteLine($"Ruta {ruta} :{antalKorn}");
        antalKorn *= 2;
        ruta++;
    } 
}
watch.Stop();
var elapsedMs = watch.ElapsedMilliseconds;
Console.WriteLine(elapsedMs);
//28340