using System.Globalization;
namespace Cs_week_4;

public class PokeData
{
    /*
     * Cheatsheet for å lage modellen vår basert på CSV filen: 
     * Basert på linje 1 i CSV filen vår, så ser vi at vi kan hente ut forskjellig kundeinformasjon fra filen.
     * Linje 1 er ofte det som heter en "header", og inneholder metadata (informasjon om informasjonen) om hva filen inneholder.
     * I tilfellet her, forteller den oss hva hver kollonne heter.
     *
     * Hvis vi ikke har et konkret skjema som forteller oss hva datatypene er, må vi nesten prøve å bare gjøre det på egenhånd.
     * Et enkelt øyekast på linje 2, forteller oss mange antagelser vi kan gjøre.
     *
     * CustomerName er tekst, som representerer navnet på kunden -> string.
     * Species er tekst, som representerer hva fantasifigur kunden er -> string.
     * FavouriteDrink er tekst, som representerer navnet på hva favorittdrinken til figuren er -> string.
     * CupsOrdered er et tall, som representerer antall drikker figuren har bestilt totalt -> int.
     * HasLoyaltyCard er en boolean, som representerer om figuren har kundekort hos kafeen -> bool.
     * Rating er et tall, som representerer hva rating figuren gir kafeen -> int.
     * VisitDate er en DatTime, som representerer når figuren besøkte sist -> DateTime.
     *
     * Vell og merke, det kan hende vi treffer på situasjoner når modellen vår ikke matcher 1-1. Kanskje dataen er "skitten" i.e. en kollonne kan ha flere datatyper.
     * Siden vi her mangler annen dokumentasjon, er i allfall linje 1 en god stikkprøve på hva vi kan forvente at dataen er. 
     */

    public int Number;
    public string Name;
    public string Types;
    public string Type1;
    public string Type2;
    public double Height_m;
    public double Weight_kg;
    public double Male_Pct;
    public double Female_Pct;
    public int Capt_Rate;
    public int Exp_Points;
    public string Exp_Speed;
    public int Base_Total;
    public int HP;
    public int Attack;
    public int Defense;
    public int Special;
    public int Speed;
    public double Normal_Dmg;
    public double Fire_Dmg;
    public double Water_Dmg;
    public double Eletric_Dmg;
    public double Grass_Dmg;
    public double Ice_Dmg;
    public double Fight_Dmg;
    public double Poison_Dmg;
    public double Ground_Dmg;
    public double Flying_Dmg;
    public double Psychic_Dmg;
    public double Bug_Dmg;
    public double Rock_Dmg;
    public double Ghost_Dmg;
    public double Dragon_Dmg;
    public string Evolutions;
    public bool Legendary;


    public PokeData(string csvString)
    {
        var rawData = csvString.Split(',');
        _ = int.TryParse(rawData[0], out Number);
        Name = rawData[1];
        Types = rawData[2];
        Type1 = rawData[3];
        Type2 = rawData[4];
        _ = double.TryParse(rawData[5], CultureInfo.InvariantCulture, out Height_m);
        //Height_m = double.Parse(rawData[5], CultureInfo.InvariantCulture);
        _ = double.TryParse(rawData[6], out Weight_kg);
        _ = double.TryParse(rawData[7], out Male_Pct);
        _ = double.TryParse(rawData[8], out Female_Pct);
        _ = int.TryParse(rawData[9], out Capt_Rate);
        _ = int.TryParse(rawData[10], out Exp_Points);
        Exp_Speed = rawData[11];
        _ = int.TryParse(rawData[12], out Base_Total);
        _ = int.TryParse(rawData[13], out HP);
        _ = int.TryParse(rawData[14], out Attack);
        _ = int.TryParse(rawData[15], out Defense);
        _ = int.TryParse(rawData[16], out Special);
        _ = int.TryParse(rawData[17], out Speed);
        _ = double.TryParse(rawData[18], out Normal_Dmg);
        _ = double.TryParse(rawData[19], out Fire_Dmg);
        _ = double.TryParse(rawData[20], out Water_Dmg);
        _ = double.TryParse(rawData[21], out Eletric_Dmg);
        _ = double.TryParse(rawData[22], out Grass_Dmg);
        _ = double.TryParse(rawData[23], out Ice_Dmg);
        _ = double.TryParse(rawData[24], out Fight_Dmg);
        _ = double.TryParse(rawData[25], out Poison_Dmg);
        _ = double.TryParse(rawData[26], out Ground_Dmg);
        _ = double.TryParse(rawData[27], out Flying_Dmg);
        _ = double.TryParse(rawData[28], out Psychic_Dmg);
        _ = double.TryParse(rawData[29], out Bug_Dmg);
        _ = double.TryParse(rawData[30], out Rock_Dmg);
        _ = double.TryParse(rawData[31], out Ghost_Dmg);
        _ = double.TryParse(rawData[32], out Dragon_Dmg);
        Evolutions = rawData[33];
        // Her så måtte jeg lage annen egen logikk for å tolke forskjellige måter å si "sann" på i csv-filen (Eksempel: sånn at koden forsto 1 som "True" og 0 som "False")
        var legendaryField = rawData[34].Trim().ToLower();

        Legendary = legendaryField == "true" ||
        legendaryField == "1" ||
        legendaryField == "yes" ||
        legendaryField == "legendary";

    }
}

    /*
     * Vi lager så en constructor for denne classen, som tar inn en csvString, splitter den opp, og legger hvert element inn i rett felt basert på undersøkelsen vi gjorde av headerlinjen.
     * Vi prøver også her å parse ut verdiene til verdiene vi valgte.
     * _ = understreken før TryParse() betyr egentlig at vi ikke er interesert i booleanverdien vi får tilbake, men er fornøyd med defaultverdien vi ellers har.
     */
