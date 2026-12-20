using System;
using System.Text.Json.Serialization;

namespace PlanovacUloh
{
    /// <summary>
    /// Trieda Uloha predstavuje jednu školskú povinnosť
    /// (domácu úlohu, test, projekt alebo skúšanie).
    /// Obsahuje iba údaje – nič nezobrazuje, len si pamätá informácie.
    /// </summary>
    public class Uloha
    {
        // Každý riadok nižšie je VLASTNOSŤ (property).
        //   { get; set; } = hodnotu môžeme čítať (get) aj meniť (set).
        //   = ...;        = predvolená hodnota, ktorú má každá nová úloha.
        // Všetky vlastnosti s get aj set sa automaticky ukladajú do súboru JSON.

        // Jedinečný identifikátor – každá úloha dostane iné náhodné ID,
        // aby sme vedeli rozlíšiť aj dve úlohy s rovnakým názvom.
        public Guid Id { get; set; } = Guid.NewGuid();

        // Krátky názov úlohy, napr. "Pracovný list – zlomky".
        public string Nazov { get; set; } = "";

        // Školský predmet, ku ktorému úloha patrí.
        public string Predmet { get; set; } = "";

        // Druh povinnosti (Domáca úloha / Test / Projekt / Ústne skúšanie).
        public string Typ { get; set; } = "Domáca úloha";

        // Dátum, do kedy treba úlohu splniť.
        public DateTime Termin { get; set; } = DateTime.Today;

        // Dôležitosť od 1 (najmenej) do 5 (najviac).
        public int Priorita { get; set; } = 3;

        // Nepovinná poznámka (strany v učebnici, čo sa učiť a pod.).
        public string Poznamka { get; set; } = "";

        // true = úloha je už hotová.
        public bool Hotova { get; set; }

        // true = aplikácia už na túto úlohu upozornila,
        // aby sa pripomienka neopakovala každú minútu.
        public bool PripomienkaOdoslana { get; set; }

        // Počet dní, ktoré zostávajú do termínu (záporné číslo = termín už prešiel).
        // Hodnota sa vždy vypočíta znova, preto ju neukladáme do súboru ([JsonIgnore]).
        [JsonIgnore]
        public int ZostavaDni
        {
            get { return (Termin.Date - DateTime.Today).Days; }
        }
    }
}
