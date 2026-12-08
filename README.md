# E-Könyvtár – Online E-könyv Áruház Dokumentáció

## 1. A projekt célja és áttekintése

Az **E-Könyvtár** egy ASP.NET Core MVC alapú webalkalmazás, amely egy online e-könyv áruház és digitális könyvtár működését valósítja meg. A rendszer lehetővé teszi a digitális könyvek kategóriák szerinti böngészését, kosárba helyezését, megvásárlását, valamint a megvásárolt tartalmak elérését a felhasználó saját könyvtárában. Az adminisztrátorok külön jogosultsággal kezelhetik a kínálatot és a kategóriákat.

## 2. Felhasznált technológiák

* **Keretrendszer:** ASP.NET Core MVC (.NET)
* **Adatbázis és ORM:** SQL Server LocalDB, Entity Framework Core (Code First megközelítés, migrációk, `DbInitializer` tesztadatokkal)
* **Hitelesítés és jogosultságkezelés:** ASP.NET Core Identity (szerepkör-alapú hozzáférés-vezérlés)
* **Felhasználói felület (Frontend):** Razor nézetek, Bootstrap 5, egyedi CSS (`site.css`), egyedi háttérkép és ikonos navigáció

## 3. Rendszerarchitektúra és adatmodell

Az alkalmazás a klasszikus **MVC (Model–View–Controller)** mintát követi, elkülönítve az adatréteget (`Models`, `Data`), az üzleti logikát (`Controllers`: `EbooksController`, `CategoriesController`, `ShopController`, `HomeController`) és a megjelenítést (`Views`).

Az adatbázis az Identity táblákon kívül 5 fő üzleti táblából áll:

| Tábla (Modell) | Feladata és főbb mezői | Kapcsolatok |
| --- | --- | --- |
| **Category** | Könyvkategóriák tárolása (`Id`, `Name`). | 1:N kapcsolat az `Ebook` táblával. |
| **Ebook** | E-könyvek adatai (`Id`, `Title`, `Author`, `Description`, `Price`, `PageCount`, `CategoryId`). | N:1 kapcsolat a `Category` táblával. |
| **CartItem** | A bejelentkezett felhasználó aktuális kosarának tételei. | Kapcsolódik a felhasználóhoz és az `Ebook`-hoz. |
| **Order** | Leadott rendelések fejlécadatai (felhasználó, dátum, végösszeg). | 1:N kapcsolat az `OrderItem` táblával. |
| **OrderItem** | A megrendelt e-könyvek és a vásárláskori árak rögzítése. | N:1 kapcsolat az `Order` és `Ebook` táblákkal. |

## 4. Szerepkörök és funkciók

* **Vendég (nem bejelentkezett látogató):**
* Megtekintheti a kezdőlapot, az e-könyv kínálatot és a könyvek részletes adatlapját.
* Regisztrálhat új felhasználói fiókot, vagy bejelentkezhet.


* **Bejelentkezett vásárló (User):**
* Könyveket helyezhet a kosárba (beépített duplikáció-ellenőrzéssel: már megvásárolt vagy kosárban lévő könyvet a rendszer nem enged újra hozzáadni).
* Kezelheti a kosarát és leadhatja a rendelést.
* A sikeres vásárlás után a könyvek azonnal megjelennek a **Saját könyvtáram** menüpontban.
* Kezelheti saját profiladatait (Profil, E-mail, Jelszó).


* **Adminisztrátor (`Admin`):**
* Teljes CRUD (létrehozás, szerkesztés, törlés) jogosultsággal rendelkezik az e-könyvek és a kategóriák felett.
* A védett végpontok `[Authorize(Roles = "Admin")]` attribútummal vannak ellátva.



## 5. Fő üzleti folyamat (Vásárlás menete)

1. **Böngészés:** A felhasználó megtekinti az e-könyvek listáját és a választott könyv részleteit.
2. **Kosárba helyezés:** A *Kosárba* gombra kattintva a `ShopController` ellenőrzi, hogy a könyv nincs-e már a kosárban vagy a felhasználó saját könyvtárában.
3. **Rendelés leadása:** A *Kosaram* oldalon látható a tételek listája és a végösszeg. A rendelés megerősítésekor létrejön az `Order` és a hozzá tartozó `OrderItem` rekordok, a kosár pedig kiürül.
4. **Saját könyvtár:** A megvásárolt e-könyvek a rendelés pillanatától elérhetők a *Saját könyvtáram* felületen.

## 6. Telepítés és indítás

1. A projekt megnyitása **Visual Studio** fejlesztőkörnyezetben (`.sln` fájl).
2. Szükség esetén az adatbázis létrehozása a Package Manager Console-ban az `Update-Database` paranccsal.
3. Az alkalmazás indítása **`F5`** billentyűvel. Első indításkor a `DbInitializer` automatikusan feltölti a kezdő kategóriákat, teszt e-könyveket és létrehozza az alapértelmezett adminisztrátori fiókot:
* **Admin e-mail:** `admin@konyvtar.hu`
* **Admin jelszó:** `Admin123!`
