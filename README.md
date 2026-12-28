# TV Slagalica – mrežni kviz (PRMuIS 2026/27)

Klijent-server aplikacija u kojoj jedan ili dva igrača igraju igre kviza TV Slagalica:
**Moj broj**, **Skočko** i **Asocijacije**.

## Tim

| Ime i prezime | Broj indeksa |
|---|---|
| Ivana Radan | PR 15/2024 |
| Andrea Simić | PR 72/2024 |

## Struktura rešenja

| Projekat | Tip | Namena |
|---|---|---|
| `Server` | Console App (.NET Framework) | Kontrolor igre: prijava igrača, tok kviza, bodovanje |
| `Klijent` | Console App (.NET Framework) | Aplikacija igrača |
| `Zajednicko` | Class Library (.NET Framework) | Klase i konstante koje koriste i server i klijent |

## Komunikacija

- **UDP** – prijava igrača porukom `PRIJAVA: [ime], [lista igara]` (npr. `PRIJAVA: Ivana, mb,sk,as`)
- **TCP** – tok kviza (pozdrav, `SPREMAN`, odgovori i rezultati)
- Server istovremeno opslužuje više igrača pomoću `Socket.Select`

## Pokretanje

1. Pokrenuti `Server`.
2. Pokrenuti jedan ili dva `Klijent`-a.
3. Na klijentu uneti ime i igre koje igrač želi da igra.
