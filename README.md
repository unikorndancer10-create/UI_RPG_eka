Šajā darbā tika izveidota vienkārša kaujas spēle Unity vidē, kur spēlētājs cīnās pret pretiniekiem, izmantojot dažādus ieročus un mehānikas.
Izmantotie OOP principi:

Mantošana (Inheritance)
Tika izveidota bāzes klase Character, no kuras manto:
Player
Enemy

Tas ļauj koplietot kopīgas īpašības (health, vārds) un metodes (TakeDamage, Attack).

-Enkapsulācija (Encapsulation)

Tika izmantoti getteri:
-CharName (lai droši piekļūtu vārdam)
-ActiveWeaponName
Tika kontrolēta piekļuve datiem, lai novērstu tiešu mainīšanu no ārpuses.

-Polimorfisms (Polymorphism)
Override:
Attack() metode tiek pārdefinēta Player un Enemy

Overload:
TakeDamage(float damage)
TakeDamage(Weapon weapon)

Tas ļauj izmantot vienu metodi dažādos veidos.

Abstrakcija (Abstraction)

-Tika izveidota ieroču sistēma:
bāzes klase Weapon
bērnu klases:
-Poison
-Sword
-FireWeapon

Katram ierocim ir sava uzbrukuma loģika (GetDamage()).

-Spēles funkcionalitāte
-Cīņas sistēma
Spēlētājs var uzbrukt pretiniekam
Pēc spēlētāja uzbrukuma pretinieks automātiski uzbrūk
-Vairoga sistēma
Spēlētājs var ieslēgt/izslēgt vairogu
Vairogs samazina saņemto damage
Pastāv iespēja, ka vairogs salūzt
-Ieroču sistēma

Spēlētājs var pārslēgties starp 3 ieročiem:

Sword — parasts uzbrukums
Poison — papildus poison damage
FireWeapon — burn damage vairākos sitienos

Pretinieki un līmeņi:
Spēlē ir 3 pretinieki
Kad viens pretinieks tiek uzvarēts → parādās nākamais
Katrs pretinieks = jauns līmenis

-Līmeņu sistēma
Ekrānā tiek attēlots aktuālais līmenis (Level 1, Level 2, Level 3)
Līmenis palielinās pēc katra uzvarēta pretinieka

Game Over sistēma:
Ja spēlētāja HP nokrīt līdz 0:
parādās Game Over panelis
spēle apstājas
iespējams sākt no jauna (Restart)

Skaņas efekti (papildinājums):

Spēlē tika pievienoti skaņas efekti:
uzbrukuma skaņas (piemēram, poison attack)
skaņas tiek atskaņotas, izmantojot AudioManager

Tas uzlabo spēles pieredzi un padara spēli dinamiskāku.

Izpildītie papildus uzdevumi

-Spēlētājs var uzbrukt un izmantot vairogu
-3 dažādi ieroču tipi
-3 pretinieki
-Līmeņu sistēma
-Game Over + Restart sistēma
-Skaņas efekti (papildus uzlabojums)
