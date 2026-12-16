# Tietovarastot

Ohjelmistokehittäjänä toimiminen, PELI24B. Unity 6000.3.3f1, projekti on kansiossa `Player Prefs`.

## Harjoitukset

| Harjoitus | Scene (`Assets/Scenes`) | Koodi (`Assets/Scripts`) |
|---|---|---|
| PlayerPrefs: asetukset | `Settings` | `PlayerPrefs/SettingsManager.cs` |
| PlayerPrefs: ClickerManager | `Clicker` | `Clicker/ClickerManager.cs` |
| JSON 1–5 | `JSON` | `JSON/` |
| API: leaderboard | `API` | `API/` |

## Ohjaus (JSON-scene)

| Näppäin | Toiminto |
|---|---|
| WASD / nuolet | liiku |
| T | vahinko |
| H | parannus ja 1 piste |
| Y | tallenna |

Sininen risti tallentaa pelin, keltainen pallo antaa 10 pistettä. Tallennus: `Assets/playerData.json`.

## API-palvelin

Palvelimen koodi on palautettu itsiin (`DotNet.zip`). Käynnistä se kansiossa `DotNet` komennolla `dotnet run` (portti 5139) ja paina `API`-scenessä "Hae leaderboard".
